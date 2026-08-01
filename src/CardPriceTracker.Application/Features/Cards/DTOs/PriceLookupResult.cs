namespace CardPriceTracker.Application.Features.Cards.DTOs;

public record PriceLookupResult(string ExternalId, decimal? Price);
