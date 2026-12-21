using Application.DTOs;
using Application.Port;
using Domain;
using System.Net.Http.Json;

namespace Infrastructure.Http
{
    public class HttpCatalogClient : ICatalogClient
    {
        private readonly HttpClient _httpClient;
        public HttpCatalogClient(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }

        public async Task<DomainResult<CatalogValidationResponse>> ValidateEquipmentAsync(string dataCenter, string equipmentType, CancellationToken ct)
        {
            var url = $"/catalog/validate?dataCenter={Uri.EscapeDataString(dataCenter)}&equipmentType={Uri.EscapeDataString(equipmentType)}";
            try
            {
                using var responseMessage = await this._httpClient.GetAsync(url, ct);
                if (!responseMessage.IsSuccessStatusCode) return DomainResult<CatalogValidationResponse>.Failure(DomainResult.CatalogUnavailable, "Catalog service couldn't retrieve data. Verify if the request is valid");
                var content = await responseMessage.Content.ReadFromJsonAsync<CatalogValidationResponse>(ct);
                return content is not null ? DomainResult<CatalogValidationResponse>.Success(content) : DomainResult<CatalogValidationResponse>.Failure(DomainResult.CatalogUnavailable, "Catalog service couldn't retrieve data. Verify if the request is valid");
            }
            catch(OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch(OperationCanceledException)
            {
                return DomainResult<CatalogValidationResponse>.Failure(DomainResult.CatalogUnavailable, "Catalog service request timed out.");
            }
            catch(HttpRequestException)
            {
                return DomainResult<CatalogValidationResponse>.Failure(DomainResult.CatalogUnavailable, "Catalog service is currently unavailable.");
            }
        }
    }
}
