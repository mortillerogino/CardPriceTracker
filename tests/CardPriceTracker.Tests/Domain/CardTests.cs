using CardPriceTracker.Domain.Entities;

namespace CardPriceTracker.Tests.Domain;

public class CardTests
{
    [Fact]
    public void Constructor_WithValidDetails_SetsProperties()
    {
        var card = new Card("Charizard", "Base Set", "4/102");

        Assert.NotEqual(Guid.Empty, card.Id);
        Assert.Equal("Charizard", card.Name);
        Assert.Equal("Base Set", card.SetName);
        Assert.Equal("4/102", card.CardNumber);
    }

    [Theory]
    [InlineData("", "Base Set", "4/102")]
    [InlineData("Charizard", "", "4/102")]
    [InlineData("Charizard", "Base Set", "")]
    public void Constructor_WithMissingRequiredField_Throws(string name, string setName, string cardNumber)
    {
        Assert.Throws<ArgumentException>(() => new Card(name, setName, cardNumber));
    }

    [Fact]
    public void UpdateDetails_WithValidDetails_UpdatesProperties()
    {
        var card = new Card("Charizard", "Base Set", "4/102");

        card.UpdateDetails("Charizard Holo", "Base Set", "4/102");

        Assert.Equal("Charizard Holo", card.Name);
    }

    [Fact]
    public void Constructor_SetsQuantityToZero()
    {
        var card = new Card("Charizard", "Base Set", "4/102");

        Assert.Equal(0, card.Quantity);
    }

    [Fact]
    public void IncrementQuantity_IncreasesQuantityByOne()
    {
        var card = new Card("Charizard", "Base Set", "4/102");

        card.IncrementQuantity();
        card.IncrementQuantity();

        Assert.Equal(2, card.Quantity);
    }

    [Fact]
    public void DecrementQuantity_DecreasesQuantityByOne()
    {
        var card = new Card("Charizard", "Base Set", "4/102");
        card.IncrementQuantity();
        card.IncrementQuantity();

        card.DecrementQuantity();

        Assert.Equal(1, card.Quantity);
    }

    [Fact]
    public void DecrementQuantity_AtZero_StaysAtZero()
    {
        var card = new Card("Charizard", "Base Set", "4/102");

        card.DecrementQuantity();

        Assert.Equal(0, card.Quantity);
    }

    [Fact]
    public void SetImageUrl_UpdatesImageUrl()
    {
        var card = new Card("Charizard", "Base Set", "4/102");

        card.SetImageUrl("https://example.com/charizard.png");

        Assert.Equal("https://example.com/charizard.png", card.ImageUrl);
    }
}
