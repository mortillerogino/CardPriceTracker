using CardPriceTracker.Application.Features.Cards.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CardPriceTracker.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<CardService>();

        return services;
    }
}
