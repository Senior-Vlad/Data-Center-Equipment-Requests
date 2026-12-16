using Application.DTOs;
using Application.Options;
using Application.Port;
using Domain;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Service
{
    public interface IRequestService
    {
        Task<DomainResult<EquipmentRequestResponse>> CreateDraftAsync(CreateEquipmentRequestDto dto, CancellationToken ct);
        Task<DomainResult<EquipmentRequestResponse>> GetByIdAsync(Guid id, CancellationToken ct);
        Task<DomainResult<EquipmentRequestResponse>> SubmitAsync(Guid id, CancellationToken ct);
    }
}
