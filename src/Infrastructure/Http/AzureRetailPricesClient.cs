using Application.Options;
using Microsoft.Extensions.Options;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace Infrastructure.Http
{
    public class AzureRetailPricesClient(HttpClient httpClient, IOptions<CatalogSeedOptions> options)
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly IOptions<CatalogSeedOptions> _options = options;

        public async Task<Dictionary<string, HashSet<string>>> FetchCatalogAsync(CancellationToken ct)
        {
            var catalog = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var region in _options.Value.Regions)
            {
                var normalizedRegion = region.Trim().ToLowerInvariant();
                var skus = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                string? nextUrl = $"{_options.Value.RetailPricesBaseUrl}?$filter={Uri.EscapeDataString($"serviceName eq 'Virtual Machines' and armRegionName eq '{normalizedRegion}' and priceType eq 'Consumption'")}";//ex
                var pageCount = 0;
                while(!string.IsNullOrWhiteSpace(nextUrl) && pageCount < _options.Value.MaxPagesPerRegion)
                {
                    using var response = await _httpClient.GetAsync(nextUrl,ct);
                    response.EnsureSuccessStatusCode();
                    var page = await response.Content.ReadFromJsonAsync<RetailPricesPage>(ct);
                    foreach (var item in page?.Items ?? [])
                    {
                        if (!string.IsNullOrWhiteSpace(item.ArmSkuName)) skus.Add(item.ArmSkuName.Trim());
                    }
                    nextUrl = page?.NextPageLink;
                    pageCount++;
                }
                catalog[normalizedRegion] = skus;
            }
            return catalog;
        }

        private sealed record RetailPricesPage([property: JsonPropertyName("Items")] List<RetailPriceItem>? Items, [property: JsonPropertyName("NextPageLink")] string? NextPageLink);
        private sealed record RetailPriceItem([property: JsonPropertyName("armRegionName")] string? ArmRegionName, [property: JsonPropertyName("armSkuName")] string? ArmSkuName);
    }

    
}
