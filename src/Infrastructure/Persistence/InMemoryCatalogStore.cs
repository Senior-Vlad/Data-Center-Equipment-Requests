using Application.DTOs;
using Application.Port;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class InMemoryCatalogStore : ICatalogStore
    {
        Dictionary<string, HashSet<string>> _catalog = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

        public Task<CatalogValidationResponse> IsSupportedAsync(string dataCenter, string equipmentType, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return Task.FromCanceled<CatalogValidationResponse>(ct);
            if (!this._catalog.TryGetValue(dataCenter, out var equipment)) return Task.FromResult(new CatalogValidationResponse(false,"This server is unsupported by the data server."));
            return Task.FromResult(new CatalogValidationResponse(true, null));
        }
    }
}
