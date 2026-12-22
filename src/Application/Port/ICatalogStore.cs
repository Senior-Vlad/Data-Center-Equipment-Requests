using Application.DTOs;

namespace Application.Port
{
    public interface ICatalogStore
    {
        Task<CatalogValidationResponse> IsSupportedAsync(string dataCenter, string equipmentType, CancellationToken ct);
        void ReplaceCatalog(Dictionary<string, HashSet<string>> catalog);
        Task<IReadOnlyDictionary<string, int>> GetRegionSummaryAsync(CancellationToken ct);
    }
}
