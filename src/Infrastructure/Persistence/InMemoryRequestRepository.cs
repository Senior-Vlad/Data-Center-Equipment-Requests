using Application.Port;
using Domain;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class InMemoryRequestRepository : IRequestRepository
    {
        private readonly ConcurrentDictionary<Guid, EquipmentRequest> _memory;

        public InMemoryRequestRepository()
        {
            this._memory = new();
        }

        public Task AddRequestAsync(EquipmentRequest request, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return Task.FromCanceled(ct);
            this._memory.TryAdd(request.Id, request);
            return Task.CompletedTask;
        }

        public Task<EquipmentRequest?> GetByIdRequestAsync(Guid id, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return Task.FromCanceled<EquipmentRequest?>(ct);
            if (!this._memory.TryGetValue(id, out var request)) return Task.FromResult<EquipmentRequest?>(null);
            return Task.FromResult(request)!;
        }

        public Task<DomainResult> UpdateRequestAsync(EquipmentRequest request, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return Task.FromCanceled<DomainResult>(ct);
            if (!this._memory.TryGetValue(request.Id, out var result)) return Task.FromResult(DomainResult.Failure(DomainResult.NotFound, "Request doesn't exist."));
            if (!this._memory.TryUpdate(request.Id, request, result)) return Task.FromResult(DomainResult.Failure(DomainResult.InvalidState, "The request was modified concurrently. Please retry."));//Conflict, technically
            return Task.FromResult(DomainResult.Success());
        }
    }
}
