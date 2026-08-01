using System.Net.Http.Json;
using System.Text.Json;
using CardPriceTracker.Application.Features.Cards.DTOs;
using CardPriceTracker.Application.Features.Cards.Interfaces;

namespace CardPriceTracker.Infrastructure.ExternalServices;

public class RiftCodexClient : ICardCatalogClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    private readonly HttpClient _httpClient;

    public RiftCodexClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // RiftCodex's /cards/search endpoint does full-text matching against rules/flavor text
    // rather than the card name, and is unreliable even for exact-name queries (both confirmed
    // against the live API — it's documented as WIP). /cards is a plain paginated listing with
    // no query param, so we page through the whole set once and let the caller filter by name/number.
    public async Task<IReadOnlyList<CatalogCardResult>> GetCardsBySetAsync(string setId, CancellationToken cancellationToken = default)
    {
        const int pageSize = 100;
        const int maxPages = 5;

        var results = new List<CatalogCardResult>();

        for (var page = 1; page <= maxPages; page++)
        {
            var requestUri = $"cards?set_id={Uri.EscapeDataString(setId)}&size={pageSize}&page={page}";
            var response = await _httpClient.GetFromJsonAsync<RiftCodexSearchResponse>(requestUri, JsonOptions, cancellationToken);

            if (response?.Items is null || response.Items.Count == 0)
                break;

            results.AddRange(response.Items.Select(item => new CatalogCardResult(
                item.Id,
                item.Name,
                item.Set.Label,
                item.CollectorNumber.ToString(),
                item.Media?.ImageUrl,
                item.Classification?.Rarity)));

            if (response.Items.Count < pageSize)
                break;
        }

        return results;
    }

    public async Task<IReadOnlyList<CatalogSetDto>> GetSetsAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetFromJsonAsync<RiftCodexSetsResponse>("sets?page=1&size=100", JsonOptions, cancellationToken);

        if (response?.Items is null)
            return [];

        return response.Items
            .Select(item => new CatalogSetDto(item.SetId, item.Name))
            .ToList();
    }

    private record RiftCodexSearchResponse(List<RiftCodexCardItem> Items);

    private record RiftCodexCardItem(
        string Id,
        string Name,
        int CollectorNumber,
        RiftCodexClassification? Classification,
        RiftCodexSet Set,
        RiftCodexMedia? Media);

    private record RiftCodexClassification(string? Rarity);

    private record RiftCodexSet(string SetId, string Label);

    private record RiftCodexMedia(string? ImageUrl);

    private record RiftCodexSetsResponse(List<RiftCodexSetItem> Items);

    private record RiftCodexSetItem(string SetId, string Name);
}
