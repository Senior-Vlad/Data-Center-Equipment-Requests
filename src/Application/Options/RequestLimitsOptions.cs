using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Application.Options
{
    public class RequestLimitsOptions
    {
        public const string SectionName = "RequestLimits";
        [Range(1, 10000)]
        public int MaxQuantityRequest { get; init; } = 100;
        [Range(1, 500)]
        public int MaxCommentLength { get; init; } = 50;
    }
}
