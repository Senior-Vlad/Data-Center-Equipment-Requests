using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class EquipmentRequest
    {
        private readonly object _lock = new();
        public Guid Id { get; } = Guid.NewGuid();
        public string DataCenter { get; private set; }
        public string EquipmentType { get; private set; }
        public int Quantity { get; private set; }
        public string? Comment { get; private set; }
        public RequestStatus Status { get; private set; }
        public string? ResultSummary { get; private set; }
        public string? FailureReason { get; private set; }
        public DateTimeOffset CreatedAtUtc { get; }
        public DateTimeOffset UpdatedAtUtc { get; private set; }
        
        private EquipmentRequest (string dataCenter, string equipmentType, int quantity, string? comment)
        {
            this.DataCenter = dataCenter.Trim();
            this.EquipmentType = equipmentType.Trim();
            this.Quantity = quantity;
            this.Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
            this.Status = RequestStatus.Draft;
            var now = DateTimeOffset.UtcNow;
            this.CreatedAtUtc = now;
            this.UpdatedAtUtc = now;
        }

        public static DomainResult<EquipmentRequest> CreateDraft(string dataCenter, string equipmentType, int quantity, string? comment)
        {
            var verificationResult = VerifyInputRequest(dataCenter, equipmentType, quantity, comment);
            if (!verificationResult.IsSuccess) return DomainResult<EquipmentRequest>.Failure(verificationResult.ErrorCode!,verificationResult.ErrorMessage!);

            var result = new EquipmentRequest(dataCenter, equipmentType, quantity, comment);

            return DomainResult<EquipmentRequest>.Success(result);
        }

        public DomainResult UpdateDraft(string dataCenter, string equipmentType, int quantity, string? comment)//depends, if I'd need to return the same object. Don't think so.
        {
            lock(_lock)
            {
                if (!IsStatus(RequestStatus.Draft)) return DomainResult.Failure(DomainResult.InvalidState, "Only requests in a draft state can be updated.");

                var verificationResult = VerifyInputRequest(dataCenter, equipmentType, quantity, comment);
                if (!verificationResult.IsSuccess) return DomainResult<EquipmentRequest>.Failure(verificationResult.ErrorCode!, verificationResult.ErrorMessage!);


                this.DataCenter = dataCenter.Trim();
                this.EquipmentType = equipmentType.Trim();
                this.Quantity = quantity;
                this.Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
                this.UpdatedAtUtc = DateTimeOffset.UtcNow;

                return DomainResult.Success();
            }
            
        }

        public DomainResult EnsureCanDelete()
        {
            if (!IsStatus(RequestStatus.Draft))
            {
                return DomainResult.Failure(DomainResult.InvalidState, "Only requests in a draft state can be deleted.");
            }
            return DomainResult.Success();
        }

        public DomainResult Submit()
        {
            lock(_lock)
            {
                if (!IsStatus(RequestStatus.Draft))
                {
                    return DomainResult.Failure(DomainResult.InvalidState, "Only requests in a draft state can be submitted.");
                }
                this.Status = RequestStatus.Submitted;
                this.UpdatedAtUtc = DateTimeOffset.UtcNow;
                return DomainResult.Success();
            }
        }

        public DomainResult StartProcessing()
        {
            lock(_lock)
            {
                if (!IsStatus(RequestStatus.Submitted))
                {
                    return DomainResult.Failure(DomainResult.InvalidState, "Only requests in a submitted state can be processed.");
                }

                this.Status = RequestStatus.Processing;
                this.UpdatedAtUtc = DateTimeOffset.UtcNow;

                return DomainResult.Success();
            }
        }

        public DomainResult MarkSucceeded(string? summary = null)
        {
            lock(_lock)
            {
                if (!IsStatus(RequestStatus.Processing))
                {
                    return DomainResult.Failure(DomainResult.InvalidState, "Only requests in a processing state can be marked as succeeded.");
                }

                this.Status = RequestStatus.Succeeded;
                this.UpdatedAtUtc = DateTimeOffset.UtcNow;

                if (!string.IsNullOrWhiteSpace(summary)) this.ResultSummary = summary.Trim();

                return DomainResult.Success();
            }
        }

        public DomainResult MarkFailed(string reason)
        {
            lock(_lock)
            {
                if (!IsStatus(RequestStatus.Processing)) return DomainResult.Failure(DomainResult.InvalidState, "Only requests in a processing state can be marked as failed.");
                if (string.IsNullOrWhiteSpace(reason)) return DomainResult.Failure(DomainResult.ValidationFailed, "In order to mark a failed - a reason is required.");
                this.Status = RequestStatus.Failed;
                this.FailureReason = reason.Trim();
                this.UpdatedAtUtc = DateTimeOffset.UtcNow;

                return DomainResult.Success();
            }
        }

        private bool IsStatus(RequestStatus status) => this.Status == status;

        private static DomainResult VerifyInputRequest(string dataCenter, string equipmentType, int quantity, string? comment)
        {
            if (string.IsNullOrWhiteSpace(dataCenter) && string.IsNullOrWhiteSpace(equipmentType) && quantity <= 0) return DomainResult.Failure(DomainResult.ValidationFailed, "A request can't be processed. Verify your request input date one more time, please.");
            if (string.IsNullOrWhiteSpace(dataCenter) && string.IsNullOrWhiteSpace(equipmentType)) return DomainResult.Failure(DomainResult.ValidationFailed, "A request can't be processed. Verify your request input data center and equipment types one more time, please.");
            if (string.IsNullOrWhiteSpace(dataCenter) && quantity <= 0) return DomainResult.Failure(DomainResult.ValidationFailed, "A request can't be processed. Verify your request input data center type and quantity one more time, please.");
            if (string.IsNullOrWhiteSpace(equipmentType) && quantity <= 0) return DomainResult.Failure(DomainResult.ValidationFailed, "A request can't be processed. Verify your request input equipment type and quantity one more time, please.");
            if (string.IsNullOrWhiteSpace(dataCenter)) return DomainResult.Failure(DomainResult.ValidationFailed,"Data center type can't be empty.");
            if (string.IsNullOrWhiteSpace(equipmentType)) return DomainResult.Failure(DomainResult.ValidationFailed, "Equipment type can't be empty.");
            if (quantity <= 0) return DomainResult.Failure(DomainResult.ValidationFailed, "The quantity can't be negative or zero.");

            return DomainResult.Success();
        }

    }
}
