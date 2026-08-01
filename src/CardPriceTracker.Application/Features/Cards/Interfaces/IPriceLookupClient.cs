using CardPriceTracker.Application.Features.Cards.DTOs;

namespace CardPriceTracker.Application.Features.Cards.Interfaces;

public interface IPriceLookupClient
{
    Task<PriceLookupResult?> ResolveAsync(string name, string setName, string cardNumber, CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<string, decimal?>> GetPricesByIdAsync(IReadOnlyCollection<string> externalIds, CancellationToken cancellationToken = default);
}
