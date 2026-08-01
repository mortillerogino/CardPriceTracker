using CardPriceTracker.Application.Features.Cards.Interfaces;
using CardPriceTracker.Infrastructure.ExternalServices;
using CardPriceTracker.Infrastructure.Persistence;
using CardPriceTracker.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CardPriceTracker.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CardPriceTrackerDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICardRepository, CardRepository>();

        services.AddHttpClient<ICardCatalogClient, RiftCodexClient>(client =>
        {
            client.BaseAddress = new Uri("https://api.riftcodex.com/");
        });

        var justTcgApiKey = configuration["JustTcg:ApiKey"];
        services.AddHttpClient<IPriceLookupClient, JustTcgClient>(client =>
        {
            client.BaseAddress = new Uri("https://api.justtcg.com/v1/");
            if (!string.IsNullOrWhiteSpace(justTcgApiKey))
                client.DefaultRequestHeaders.Add("x-api-key", justTcgApiKey);
        });

        return services;
    }
}
