using Application.DTOs;
using Domain;

namespace Application.Service
{
    public interface IRequestService
    {
        Task<DomainResult<EquipmentRequestResponse>> CreateDraftAsync(CreateEquipmentRequestDto dto, CancellationToken ct);
        Task<DomainResult<EquipmentRequestResponse>> GetByIdAsync(Guid id, CancellationToken ct);
        Task<DomainResult<EquipmentRequestResponse>> SubmitAsync(Guid id, CancellationToken ct);
    }
}
