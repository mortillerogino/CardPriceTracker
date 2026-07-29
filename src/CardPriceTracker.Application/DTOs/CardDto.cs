namespace CardPriceTracker.Application.DTOs;

public record CardDto(Guid Id, string Name, string SetName, string CardNumber, int Quantity, string? ImageUrl, DateTime CreatedAtUtc);
