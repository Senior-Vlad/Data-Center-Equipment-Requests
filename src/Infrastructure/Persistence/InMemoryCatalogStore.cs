using Application.DTOs;
using Application.Port;

namespace Infrastructure.Persistence
{
    public class InMemoryCatalogStore : ICatalogStore
    {
        Dictionary<string, HashSet<string>> _catalog = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
        {
            ["westeurope"] = new HashSet<string>(["Standard_D4s_v5", "Standard_B2s"], StringComparer.OrdinalIgnoreCase),
            ["eastus"] = new HashSet<string>(["Standard_D4s_v5"], StringComparer.OrdinalIgnoreCase),
            ["northeurope"] = new HashSet<string>(["Standard_A2s_v7", "Standard_D3s_v1"], StringComparer.OrdinalIgnoreCase)
        };

        public Task<CatalogValidationResponse> IsSupportedAsync(string dataCenter, string equipmentType, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return Task.FromCanceled<CatalogValidationResponse>(ct);
            if (!this._catalog.TryGetValue(dataCenter, out var equipment)) return Task.FromResult(new CatalogValidationResponse(false,"The data center doesn't exist."));
            else if (!equipment.TryGetValue(equipmentType, out _)) return Task.FromResult(new CatalogValidationResponse(false, "This server is unsupported by the data server."));
            return Task.FromResult(new CatalogValidationResponse(true, null));
        }
    }
}
