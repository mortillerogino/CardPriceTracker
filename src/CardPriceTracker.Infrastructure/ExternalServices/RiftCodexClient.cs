using System.Net.Http.Json;
using System.Text.Json;
using CardPriceTracker.Application.DTOs;
using CardPriceTracker.Application.Interfaces;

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

    public async Task<IReadOnlyList<CatalogCardResult>> SearchAsync(string query, int size, CancellationToken cancellationToken = default)
    {
        var requestUri = $"cards/search?query={Uri.EscapeDataString(query)}&size={size}";
        var response = await _httpClient.GetFromJsonAsync<RiftCodexSearchResponse>(requestUri, JsonOptions, cancellationToken);

        if (response?.Items is null)
            return [];

        return response.Items
            .Select(item => new CatalogCardResult(
                item.Id,
                item.Name,
                item.Set.Label,
                item.CollectorNumber.ToString(),
                item.Media?.ImageUrl,
                item.Classification?.Rarity))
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
}
