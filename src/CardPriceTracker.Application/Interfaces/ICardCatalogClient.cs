using CardPriceTracker.Application.DTOs;

namespace CardPriceTracker.Application.Interfaces;

public interface ICardCatalogClient
{
    Task<IReadOnlyList<CatalogCardResult>> SearchAsync(string query, int size, CancellationToken cancellationToken = default);
}
