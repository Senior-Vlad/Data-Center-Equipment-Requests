using Domain;

namespace Application.Port
{
    public interface IRequestRepository
    {
        Task AddRequestAsync(EquipmentRequest request, CancellationToken ct);
        Task<EquipmentRequest?> GetByIdRequestAsync(Guid id,CancellationToken ct);
        Task<DomainResult> UpdateRequestAsync(EquipmentRequest request, CancellationToken ct);
    }
}
