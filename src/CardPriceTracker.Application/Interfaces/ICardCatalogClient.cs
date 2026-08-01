using CardPriceTracker.Application.DTOs;

namespace CardPriceTracker.Application.Interfaces;

public interface ICardCatalogClient
{
    Task<IReadOnlyList<CatalogCardResult>> GetCardsBySetAsync(string setId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogSetDto>> GetSetsAsync(CancellationToken cancellationToken = default);
}
