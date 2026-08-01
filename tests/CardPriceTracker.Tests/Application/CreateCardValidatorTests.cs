using CardPriceTracker.Application.Features.Cards.DTOs;
using CardPriceTracker.Application.Features.Cards.Validators;
using FluentValidation.TestHelper;

namespace CardPriceTracker.Tests.Application;

public class CreateCardValidatorTests
{
    private readonly CreateCardValidator _validator = new();

    [Fact]
    public void Validate_WithValidDto_HasNoErrors()
    {
        var dto = new CreateCardDto("Charizard", "Base Set", "4/102");

        var result = _validator.TestValidate(dto);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyName_HasError()
    {
        var dto = new CreateCardDto("", "Base Set", "4/102");

        var result = _validator.TestValidate(dto);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }
}
