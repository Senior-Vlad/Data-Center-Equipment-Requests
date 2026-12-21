using Application.DTOs;
using Domain;

namespace Application.Port
{
    public interface ICatalogClient
    {
        Task<DomainResult<CatalogValidationResponse>> ValidateEquipmentAsync(string dataCenter, string equipmentType, CancellationToken ct);
    }
}
