using CardPriceTracker.Application.Features.Cards.DTOs;

namespace CardPriceTracker.Application.Features.Cards.Interfaces;

public interface ICardCatalogClient
{
    Task<IReadOnlyList<CatalogCardResult>> GetCardsBySetAsync(string setId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogSetDto>> GetSetsAsync(CancellationToken cancellationToken = default);
}
