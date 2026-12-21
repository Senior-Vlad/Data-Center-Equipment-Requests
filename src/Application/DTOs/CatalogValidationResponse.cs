namespace Application.DTOs
{
    public sealed record CatalogValidationResponse(bool IsSupported, string? Reason)
    {

    }
}
