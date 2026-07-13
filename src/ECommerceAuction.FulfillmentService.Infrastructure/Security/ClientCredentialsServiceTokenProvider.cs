using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Security
{
    public sealed class ClientCredentialsServiceTokenProvider(
        HttpClient httpClient,
        IOptions<ServiceTokenOptions> options,
        TimeProvider timeProvider) : IServiceTokenProvider
    {
        private sealed record CachedToken(string AccessToken, DateTimeOffset RefreshAtUtc);
        private sealed record TokenResponse(
            [property: JsonPropertyName("access_token")] string AccessToken,
            [property: JsonPropertyName("token_type")] string TokenType,
            [property: JsonPropertyName("expires_in")] int ExpiresIn);

        private readonly ServiceTokenOptions _options = options.Value;
        private readonly ConcurrentDictionary<string, CachedToken> _cache = new();
        private readonly ConcurrentDictionary<string, SemaphoreSlim> _locks = new();

        public async Task<string> GetAccessTokenAsync(
            string audience,
            string scope,
            CancellationToken cancellationToken)
        {
            string cacheKey = $"{audience}|{scope}";
            DateTimeOffset now = timeProvider.GetUtcNow();

            if (_cache.TryGetValue(cacheKey, out CachedToken? cached) && cached.RefreshAtUtc > now)
            {
                return cached.AccessToken;
            }

            SemaphoreSlim gate = _locks.GetOrAdd(cacheKey, _ => new SemaphoreSlim(1, 1));
            await gate.WaitAsync(cancellationToken);
            try
            {
                now = timeProvider.GetUtcNow();
                if (_cache.TryGetValue(cacheKey, out cached) && cached.RefreshAtUtc > now)
                {
                    return cached.AccessToken;
                }

                using var request = new HttpRequestMessage(HttpMethod.Post, _options.TokenEndpoint)
                {
                    Content = new FormUrlEncodedContent(new Dictionary<string, string>
                    {
                        ["grant_type"] = "client_credentials",
                        ["client_id"] = _options.ClientId,
                        ["client_secret"] = _options.ClientSecret,
                        ["audience"] = audience,
                        ["scope"] = scope
                    })
                };

                using HttpResponseMessage response = await httpClient.SendAsync(request, cancellationToken);
                response.EnsureSuccessStatusCode();

                TokenResponse token = await response.Content.ReadFromJsonAsync<TokenResponse>(
                    cancellationToken: cancellationToken)
                    ?? throw new InvalidOperationException("Token endpoint returned an empty response.");

                if (!string.Equals(token.TokenType, "Bearer", StringComparison.OrdinalIgnoreCase) ||
                    string.IsNullOrWhiteSpace(token.AccessToken))
                {
                    throw new InvalidOperationException("Token endpoint returned an invalid bearer token.");
                }

                int refreshSeconds = Math.Max(
                    1,
                    token.ExpiresIn - _options.RefreshBeforeExpirySeconds);

                _cache[cacheKey] = new CachedToken(
                    token.AccessToken,
                    now.AddSeconds(refreshSeconds));

                return token.AccessToken;
            }
            finally
            {
                gate.Release();
            }
        }
    }

}
