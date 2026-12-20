using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public record CatalogValidationResponse(bool IsSupported, string? Reason)
    {

    }
}
