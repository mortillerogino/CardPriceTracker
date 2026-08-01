namespace CardPriceTracker.Domain.Entities;

public class Card
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string SetName { get; private set; } = string.Empty;
    public string CardNumber { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public string? ImageUrl { get; private set; }
    public decimal? Price { get; private set; }
    public string? ExternalPriceId { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }

    private Card()
    {
    }

    public Card(string name, string setName, string cardNumber)
    {
        SetDetails(name, setName, cardNumber);
        Id = Guid.NewGuid();
        Quantity = 0;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(string name, string setName, string cardNumber)
    {
        SetDetails(name, setName, cardNumber);
    }

    public void IncrementQuantity()
    {
        Quantity++;
    }

    public void DecrementQuantity()
    {
        if (Quantity > 0)
            Quantity--;
    }

    public void SetImageUrl(string? imageUrl)
    {
        ImageUrl = imageUrl;
    }

    public void SetPrice(decimal? price)
    {
        Price = price;
    }

    public void SetExternalPriceId(string? externalPriceId)
    {
        ExternalPriceId = externalPriceId;
    }

    private void SetDetails(string name, string setName, string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Card name is required.", nameof(name));
        if (string.IsNullOrWhiteSpace(setName))
            throw new ArgumentException("Set name is required.", nameof(setName));
        if (string.IsNullOrWhiteSpace(cardNumber))
            throw new ArgumentException("Card number is required.", nameof(cardNumber));

        Name = name;
        SetName = setName;
        CardNumber = cardNumber;
    }
}
