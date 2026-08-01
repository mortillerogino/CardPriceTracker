using CardPriceTracker.Application.Features.Cards.DTOs;
using CardPriceTracker.Application.Features.Cards.Interfaces;
using CardPriceTracker.Domain.Entities;

namespace CardPriceTracker.Application.Features.Cards.Services;

public class CardService
{
    private readonly ICardRepository _cardRepository;
    private readonly ICardCatalogClient _cardCatalogClient;
    private readonly IPriceLookupClient _priceLookupClient;

    public CardService(ICardRepository cardRepository, ICardCatalogClient cardCatalogClient, IPriceLookupClient priceLookupClient)
    {
        _cardRepository = cardRepository;
        _cardCatalogClient = cardCatalogClient;
        _priceLookupClient = priceLookupClient;
    }

    public async Task<CardDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var card = await _cardRepository.GetByIdAsync(id, cancellationToken);
        return card is null ? null : ToDto(card);
    }

    public async Task<IReadOnlyList<CardDto>> SearchAsync(string? searchTerm, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var cards = await _cardRepository.SearchAsync(searchTerm, page, pageSize, cancellationToken);
        return cards.Select(ToDto).ToList();
    }

    public async Task<IReadOnlyList<CardDto>> GetOwnedAsync(CancellationToken cancellationToken = default)
    {
        var cards = await _cardRepository.GetOwnedAsync(cancellationToken);
        return cards.Select(ToDto).ToList();
    }

    public async Task<CardDto> CreateAsync(CreateCardDto dto, CancellationToken cancellationToken = default)
    {
        var card = new Card(dto.Name, dto.SetName, dto.CardNumber);
        await _cardRepository.AddAsync(card, cancellationToken);
        await _cardRepository.SaveChangesAsync(cancellationToken);
        return ToDto(card);
    }

    public async Task<bool> UpdateAsync(Guid id, UpdateCardDto dto, CancellationToken cancellationToken = default)
    {
        var card = await _cardRepository.GetByIdAsync(id, cancellationToken);
        if (card is null)
            return false;

        card.UpdateDetails(dto.Name, dto.SetName, dto.CardNumber);
        _cardRepository.Update(card);
        await _cardRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var card = await _cardRepository.GetByIdAsync(id, cancellationToken);
        if (card is null)
            return false;

        _cardRepository.Remove(card);
        await _cardRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<CardDto?> IncrementQuantityAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var card = await _cardRepository.GetByIdAsync(id, cancellationToken);
        if (card is null)
            return null;

        card.IncrementQuantity();
        _cardRepository.Update(card);
        await _cardRepository.SaveChangesAsync(cancellationToken);
        return ToDto(card);
    }

    public async Task<CardDto?> DecrementQuantityAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var card = await _cardRepository.GetByIdAsync(id, cancellationToken);
        if (card is null)
            return null;

        card.DecrementQuantity();
        _cardRepository.Update(card);
        await _cardRepository.SaveChangesAsync(cancellationToken);
        return ToDto(card);
    }

    public async Task<IReadOnlyList<CatalogSetDto>> GetCatalogSetsAsync(CancellationToken cancellationToken = default)
    {
        var sets = await _cardCatalogClient.GetSetsAsync(cancellationToken);
        return sets.OrderBy(s => s.Name).ToList();
    }

    public async Task<IReadOnlyList<CatalogSearchResultDto>> CatalogSearchAsync(string query, string setId, CancellationToken cancellationToken = default)
    {
        var pool = await _cardCatalogClient.GetCardsBySetAsync(setId, cancellationToken);

        var results = pool
            .Where(r => r.Name.Contains(query, StringComparison.OrdinalIgnoreCase) || r.CardNumber.Contains(query, StringComparison.OrdinalIgnoreCase))
            .Take(9)
            .ToList();

        var dtos = new List<CatalogSearchResultDto>(results.Count);
        foreach (var result in results)
        {
            var existing = await _cardRepository.FindByDetailsAsync(result.Name, result.SetName, result.CardNumber, cancellationToken);
            dtos.Add(new CatalogSearchResultDto(
                result.ExternalId,
                result.Name,
                result.SetName,
                result.CardNumber,
                result.ImageUrl,
                result.Rarity,
                existing?.Quantity ?? 0));
        }

        return dtos;
    }

    public async Task<CardDto> AddOrIncrementAsync(AddFromCatalogDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _cardRepository.FindByDetailsAsync(dto.Name, dto.SetName, dto.CardNumber, cancellationToken);
        if (existing is null)
        {
            var newCard = new Card(dto.Name, dto.SetName, dto.CardNumber);
            newCard.IncrementQuantity();
            newCard.SetImageUrl(dto.ImageUrl);
            await _cardRepository.AddAsync(newCard, cancellationToken);
            await _cardRepository.SaveChangesAsync(cancellationToken);
            return ToDto(newCard);
        }

        existing.IncrementQuantity();
        existing.SetImageUrl(dto.ImageUrl);
        _cardRepository.Update(existing);
        await _cardRepository.SaveChangesAsync(cancellationToken);
        return ToDto(existing);
    }

    public async Task<int> RefreshPricesAsync(CancellationToken cancellationToken = default)
    {
        var cards = await _cardRepository.GetOwnedAsync(cancellationToken);
        var updatedCount = 0;

        // Cards without a cached JustTCG id have to be resolved individually via name search —
        // that's unavoidable on their first refresh. Once resolved, the id is cached on the card
        // so every later refresh can fetch its price through the cheaper, rate-limit-friendly
        // batch endpoint instead of repeating the search.
        var unresolvedCards = cards.Where(c => c.ExternalPriceId is null).ToList();
        var alreadyResolvedCards = cards.Where(c => c.ExternalPriceId is not null).ToList();

        foreach (var card in unresolvedCards)
        {
            PriceLookupResult? result;
            try
            {
                result = await _priceLookupClient.ResolveAsync(card.Name, card.SetName, card.CardNumber, cancellationToken);
            }
            catch (HttpRequestException)
            {
                // A single lookup failing (rate limit exhausted, transient network error, etc.)
                // shouldn't abort pricing the rest of the collection.
                continue;
            }

            if (result is null)
                continue;

            card.SetExternalPriceId(result.ExternalId);
            if (result.Price is not null)
            {
                card.SetPrice(result.Price);
                updatedCount++;
            }

            _cardRepository.Update(card);
        }

        updatedCount += await BatchRefreshAsync(alreadyResolvedCards, cancellationToken);

        if (updatedCount > 0)
            await _cardRepository.SaveChangesAsync(cancellationToken);

        return updatedCount;
    }

    private async Task<int> BatchRefreshAsync(IReadOnlyList<Card> cards, CancellationToken cancellationToken)
    {
        if (cards.Count == 0)
            return 0;

        var cardsByExternalId = cards.GroupBy(c => c.ExternalPriceId!).ToDictionary(g => g.Key, g => g.ToList());

        IReadOnlyDictionary<string, decimal?> prices;
        try
        {
            prices = await _priceLookupClient.GetPricesByIdAsync(cardsByExternalId.Keys, cancellationToken);
        }
        catch (HttpRequestException)
        {
            return 0;
        }

        var updatedCount = 0;
        foreach (var (externalId, price) in prices)
        {
            if (price is null || !cardsByExternalId.TryGetValue(externalId, out var matchingCards))
                continue;

            foreach (var card in matchingCards)
            {
                card.SetPrice(price);
                _cardRepository.Update(card);
                updatedCount++;
            }
        }

        return updatedCount;
    }

    private static CardDto ToDto(Card card) =>
        new(card.Id, card.Name, card.SetName, card.CardNumber, card.Quantity, card.ImageUrl, card.Price, card.CreatedAtUtc);
}
