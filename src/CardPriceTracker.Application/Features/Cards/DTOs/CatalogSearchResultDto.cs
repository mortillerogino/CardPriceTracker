namespace CardPriceTracker.Application.Features.Cards.DTOs;

public record CatalogSearchResultDto(
    string ExternalId,
    string Name,
    string SetName,
    string CardNumber,
    string? ImageUrl,
    string? Rarity,
    int OwnedQuantity);
