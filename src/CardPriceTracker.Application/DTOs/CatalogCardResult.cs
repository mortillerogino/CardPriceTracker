namespace CardPriceTracker.Application.DTOs;

public record CatalogCardResult(string ExternalId, string Name, string SetName, string CardNumber, string? ImageUrl, string? Rarity);
