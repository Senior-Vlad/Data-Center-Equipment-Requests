using Application.DTOs;
using Application.Options;
using Application.Port;
using Domain;
using Microsoft.Extensions.Options;

namespace Application.Service
{
    public class RequestService : IRequestService
    {
        private readonly IRequestRepository _repository;
        private readonly IOptions<RequestLimitsOptions> _limitsOptions;
        private readonly ICatalogClient _catalogClient;
        public RequestService(IRequestRepository repository, IOptions<RequestLimitsOptions> limitsOptions, ICatalogClient catalogClient)
        {
            this._repository = repository;
            this._limitsOptions = limitsOptions;
            this._catalogClient = catalogClient;
        }

        public async Task<DomainResult<EquipmentRequestResponse>> CreateDraftAsync(CreateEquipmentRequestDto dto, CancellationToken ct)
        {
            if (dto.Quantity > this._limitsOptions.Value.MaxQuantityRequest || (dto.Comment is not null && dto.Comment.Trim().Length > this._limitsOptions.Value.MaxCommentLength)) return DomainResult<EquipmentRequestResponse>.Failure(DomainResult.ValidationFailed, $"Quantity can't exceed {this._limitsOptions.Value.MaxQuantityRequest} and comment length can't exceed {this._limitsOptions.Value.MaxCommentLength}");
            var domainResult = EquipmentRequest.CreateDraft(dto.DataCenter ?? string.Empty, dto.EquipmentType ?? string.Empty, dto.Quantity, dto.Comment);
            if (!domainResult.IsSuccess) return DomainResult<EquipmentRequestResponse>.Failure(domainResult.ErrorCode!, domainResult.ErrorMessage!);
            await this._repository.AddRequestAsync(domainResult.Value!, ct);
            return DomainResult<EquipmentRequestResponse>.Success(ToResponse(domainResult.Value!));
        }

        public async Task<DomainResult<EquipmentRequestResponse>> GetByIdAsync(Guid id, CancellationToken ct)
        {
            var requestById = await this._repository.GetByIdRequestAsync(id, ct);
            if (requestById is null) return DomainResult<EquipmentRequestResponse>.Failure(DomainResult.NotFound, "The request wasn't found.");
            return DomainResult<EquipmentRequestResponse>.Success(ToResponse(requestById));
        }

        public async Task<DomainResult<EquipmentRequestResponse>> SubmitAsync(Guid id, CancellationToken ct)
        {
            var requestById = await this._repository.GetByIdRequestAsync(id, ct);
            if (requestById is null) return DomainResult<EquipmentRequestResponse>.Failure(DomainResult.NotFound, "The request wasn't found.");
            if (requestById.Status is not RequestStatus.Draft) return DomainResult<EquipmentRequestResponse>.Failure(DomainResult.InvalidState, "Only requests in a draft state can be submitted");

            var validationResult = await this._catalogClient.ValidateEquipmentAsync(requestById.DataCenter, requestById.EquipmentType, ct);
            if (!validationResult.IsSuccess) return DomainResult<EquipmentRequestResponse>.Failure(validationResult.ErrorCode!, validationResult.ErrorMessage!);
            if (!validationResult.Value!.IsSupported) return DomainResult<EquipmentRequestResponse>.Failure(DomainResult.ValidationFailed, validationResult.Value.Reason ?? "Equipment type is not supported in this data center.");

            var result = requestById.Submit();
            if (!result.IsSuccess) return DomainResult<EquipmentRequestResponse>.Failure(result.ErrorCode!, result.ErrorMessage!);
            var updateResult = await this._repository.UpdateRequestAsync(requestById, ct);
            if (!updateResult.IsSuccess) return DomainResult<EquipmentRequestResponse>.Failure(updateResult.ErrorCode!, updateResult.ErrorMessage!);

            return DomainResult<EquipmentRequestResponse>.Success(ToResponse(requestById));
        }

        private static EquipmentRequestResponse ToResponse(EquipmentRequest request)
        {
            return new EquipmentRequestResponse
            {
                Id = request.Id,
                DataCenter = request.DataCenter,
                EquipmentType = request.EquipmentType,
                Quantity = request.Quantity,
                Status = request.Status.ToString(),
                Comment = request.Comment,
                CreatedAtUtc = request.CreatedAtUtc,
                UpdatedAtUtc = request.UpdatedAtUtc,
                ResultSummary = request.ResultSummary,
                FailureReason = request.FailureReason
            };
        }
    }
}
