using CardPriceTracker.Application.DTOs;
using CardPriceTracker.Application.Interfaces;
using CardPriceTracker.Domain.Entities;

namespace CardPriceTracker.Application.Services;

public class CardService
{
    private readonly ICardRepository _cardRepository;

    public CardService(ICardRepository cardRepository)
    {
        _cardRepository = cardRepository;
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

    private static CardDto ToDto(Card card) =>
        new(card.Id, card.Name, card.SetName, card.CardNumber, card.Quantity, card.CreatedAtUtc);
}
