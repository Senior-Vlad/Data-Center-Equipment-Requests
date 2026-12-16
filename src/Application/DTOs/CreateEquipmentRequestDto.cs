using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public sealed record CreateEquipmentRequestDto
    {
        public string? DataCenter { get; set; }
        public string? EquipmentType { get; set; }
        public int Quantity { get; set; }
        public string? Comment { get; set; }
    }
}
