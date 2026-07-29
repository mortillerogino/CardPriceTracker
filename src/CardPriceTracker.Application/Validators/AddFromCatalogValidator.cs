using CardPriceTracker.Application.DTOs;
using FluentValidation;

namespace CardPriceTracker.Application.Validators;

public class AddFromCatalogValidator : AbstractValidator<AddFromCatalogDto>
{
    public AddFromCatalogValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SetName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CardNumber).NotEmpty().MaximumLength(50);
    }
}
