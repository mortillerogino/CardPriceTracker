namespace CardPriceTracker.Application.Features.Cards.DTOs;

public record CardDto(Guid Id, string Name, string SetName, string CardNumber, int Quantity, string? ImageUrl, decimal? Price, DateTime CreatedAtUtc);
