using Application.DTOs;
using Application.Port;

namespace Infrastructure.Persistence
{
    public class InMemoryCatalogStore : ICatalogStore
    {
        private volatile Dictionary<string, HashSet<string>> _catalog = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        //{
        //    ["westeurope"] = new HashSet<string>(["Standard_D4s_v5", "Standard_B2s"], StringComparer.OrdinalIgnoreCase),
        //    ["eastus"] = new HashSet<string>(["Standard_D4s_v5"], StringComparer.OrdinalIgnoreCase),
        //    ["northeurope"] = new HashSet<string>(["Standard_A2s_v7", "Standard_D3s_v1"], StringComparer.OrdinalIgnoreCase)
        //};

        public Task<IReadOnlyDictionary<string, int>> GetRegionSummaryAsync(CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return Task.FromCanceled<IReadOnlyDictionary<string, int>>(ct);
            var snapshot = this._catalog;
            Dictionary<string, int> summary = new Dictionary<string, int>();
            foreach (var region in snapshot)
            {
                summary[region.Key] = region.Value.Count;
            }
            return Task.FromResult<IReadOnlyDictionary<string,int>>(summary);

        }

        public Task<CatalogValidationResponse> IsSupportedAsync(string dataCenter, string equipmentType, CancellationToken ct)
        {
            var fresh = _catalog;
            if (ct.IsCancellationRequested) return Task.FromCanceled<CatalogValidationResponse>(ct);
            if (!fresh.TryGetValue(dataCenter, out var equipment)) return Task.FromResult(new CatalogValidationResponse(false,"The data center doesn't exist."));
            else if (!equipment.TryGetValue(equipmentType, out _)) return Task.FromResult(new CatalogValidationResponse(false, "This server is unsupported by the data center."));
            return Task.FromResult(new CatalogValidationResponse(true, null));
        }

        public void ReplaceCatalog(Dictionary<string, HashSet<string>> catalog)
        {
            var fresh = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
            foreach (var region in catalog)
            {
                fresh[region.Key] = new HashSet<string>(region.Value,StringComparer.OrdinalIgnoreCase);
            }
            this._catalog = fresh;
        }
    }
}
