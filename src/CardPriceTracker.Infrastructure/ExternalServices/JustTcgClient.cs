using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using CardPriceTracker.Application.Features.Cards.DTOs;
using CardPriceTracker.Application.Features.Cards.Interfaces;

namespace CardPriceTracker.Infrastructure.ExternalServices;

public class JustTcgClient : IPriceLookupClient
{
    private const string GameId = "riftbound-league-of-legends-trading-card-game";

    // JustTCG's free tier caps batch requests at 20 cards; a conservative default that also
    // works unchanged on paid plans (which allow more).
    private const int BatchSize = 20;

    // Free tier allows 10 requests/min. The limit is per API key, not per HttpClient instance,
    // so the throttle state is shared (static) across every JustTcgClient created by DI.
    private static readonly SemaphoreSlim ThrottleGate = new(1, 1);
    private static readonly TimeSpan MinRequestInterval = TimeSpan.FromMilliseconds(6500);
    private static DateTime _lastRequestUtc = DateTime.MinValue;

    private readonly HttpClient _httpClient;

    public JustTcgClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Different named variants of the same card (e.g. "(Signature)" vs "(Overnumbered)") can
    // share the same base collector number, so an exact name match is the most reliable key —
    // set name and card number are only used to disambiguate when the name isn't an exact hit.
    public async Task<PriceLookupResult?> ResolveAsync(string name, string setName, string cardNumber, CancellationToken cancellationToken = default)
    {
        var requestUri = $"cards?game={GameId}&q={Uri.EscapeDataString(name)}&limit=10&include_null_prices=false";
        var response = await GetJsonAsync<JustTcgSearchResponse>(requestUri, cancellationToken);

        var candidates = response?.Data ?? [];

        var card = candidates.FirstOrDefault(c => NameMatches(c.Name, name) && SetMatches(c.SetName, setName))
            ?? candidates.FirstOrDefault(c => NameMatches(c.Name, name))
            ?? candidates.FirstOrDefault(c => SetMatches(c.SetName, setName) && NumberMatches(c.Number, cardNumber))
            ?? candidates.FirstOrDefault(c => SetMatches(c.SetName, setName))
            ?? candidates.FirstOrDefault();

        return card is null ? null : new PriceLookupResult(card.Id, CheapestNearMintPrice(card.Variants));
    }

    public async Task<IReadOnlyDictionary<string, decimal?>> GetPricesByIdAsync(IReadOnlyCollection<string> externalIds, CancellationToken cancellationToken = default)
    {
        var prices = new Dictionary<string, decimal?>();

        foreach (var batch in externalIds.Chunk(BatchSize))
        {
            var body = batch.Select(id => new { cardId = id });
            var response = await PostJsonAsync<JustTcgSearchResponse>("cards", body, cancellationToken);

            foreach (var card in response?.Data ?? [])
                prices[card.Id] = CheapestNearMintPrice(card.Variants);
        }

        return prices;
    }

    private static decimal? CheapestNearMintPrice(List<JustTcgVariant>? variants)
    {
        if (variants is null || variants.Count == 0)
            return null;

        var pricedVariants = variants.Where(v => v.Price.HasValue).ToList();
        var variant = pricedVariants.Where(v => v.Condition == "Near Mint").OrderBy(v => v.Price).FirstOrDefault()
            ?? pricedVariants.OrderBy(v => v.Price).FirstOrDefault();

        return variant?.Price;
    }

    private static bool NameMatches(string? candidateName, string name) =>
        !string.IsNullOrWhiteSpace(candidateName) && string.Equals(candidateName, name, StringComparison.OrdinalIgnoreCase);

    private static bool SetMatches(string? candidateSetName, string setName) =>
        !string.IsNullOrWhiteSpace(candidateSetName) && string.Equals(candidateSetName, setName, StringComparison.OrdinalIgnoreCase);

    private static bool NumberMatches(string? candidateNumber, string cardNumber)
    {
        if (string.IsNullOrWhiteSpace(candidateNumber))
            return false;

        var candidate = candidateNumber.Split('/')[0].Trim();
        if (string.Equals(candidate, cardNumber, StringComparison.OrdinalIgnoreCase))
            return true;

        return int.TryParse(candidate, out var candidateValue)
            && int.TryParse(cardNumber, out var cardNumberValue)
            && candidateValue == cardNumberValue;
    }

    private async Task<T?> GetJsonAsync<T>(string requestUri, CancellationToken cancellationToken)
    {
        var response = await SendWithRetryAsync(() => _httpClient.GetAsync(requestUri, cancellationToken), cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
    }

    private async Task<T?> PostJsonAsync<T>(string requestUri, object body, CancellationToken cancellationToken)
    {
        var response = await SendWithRetryAsync(() => _httpClient.PostAsJsonAsync(requestUri, body, cancellationToken), cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<T>(cancellationToken: cancellationToken);
    }

    // Throttles to stay under the per-minute rate limit, and on a 429 honors Retry-After (or
    // backs off exponentially from 1s up to a 30s cap) per JustTCG's documented guidance.
    private static async Task<HttpResponseMessage> SendWithRetryAsync(Func<Task<HttpResponseMessage>> sendRequest, CancellationToken cancellationToken)
    {
        const int maxAttempts = 5;
        var backoff = TimeSpan.FromSeconds(1);

        for (var attempt = 1; attempt <= maxAttempts; attempt++)
        {
            await ThrottleAsync(cancellationToken);
            var response = await sendRequest();

            if (response.StatusCode != HttpStatusCode.TooManyRequests || attempt == maxAttempts)
                return response;

            var wait = response.Headers.RetryAfter?.Delta ?? backoff;
            await Task.Delay(wait, cancellationToken);
            backoff = TimeSpan.FromSeconds(Math.Min(backoff.TotalSeconds * 2, 30));
        }

        throw new InvalidOperationException("Unreachable: loop always returns before exceeding maxAttempts.");
    }

    private static async Task ThrottleAsync(CancellationToken cancellationToken)
    {
        await ThrottleGate.WaitAsync(cancellationToken);
        try
        {
            var wait = MinRequestInterval - (DateTime.UtcNow - _lastRequestUtc);
            if (wait > TimeSpan.Zero)
                await Task.Delay(wait, cancellationToken);
            _lastRequestUtc = DateTime.UtcNow;
        }
        finally
        {
            ThrottleGate.Release();
        }
    }

    private record JustTcgSearchResponse(
        [property: JsonPropertyName("data")] List<JustTcgCard>? Data);

    private record JustTcgCard(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("set_name")] string? SetName,
        [property: JsonPropertyName("number")] string? Number,
        [property: JsonPropertyName("variants")] List<JustTcgVariant>? Variants);

    private record JustTcgVariant(
        [property: JsonPropertyName("condition")] string? Condition,
        [property: JsonPropertyName("price")] decimal? Price);
}
