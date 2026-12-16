using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed record EquipmentRequestResponse
    {
        public Guid Id { get; init; }
        public required string DataCenter { get; init; }
        public required string EquipmentType { get; init; }
        public int Quantity { get; init; }
        public string? Comment { get; init; }
        public required string Status { get; init; }
        public string? ResultSummary { get; init; }
        public string? FailureReason { get; init; }
        public DateTimeOffset CreatedAtUtc { get; init; }
        public DateTimeOffset UpdatedAtUtc { get; init; }
    }
}
