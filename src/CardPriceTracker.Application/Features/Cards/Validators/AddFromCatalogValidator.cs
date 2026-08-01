using CardPriceTracker.Application.Features.Cards.DTOs;
using FluentValidation;

namespace CardPriceTracker.Application.Features.Cards.Validators;

public class AddFromCatalogValidator : AbstractValidator<AddFromCatalogDto>
{
    public AddFromCatalogValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.SetName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.CardNumber).NotEmpty().MaximumLength(50);
    }
}
