using Application.DTOs;
using Application.Port;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Catalog.API.Endpoints
{
    public static class CatalogEndpoints
    {
        public static RouteGroupBuilder MapCatalogEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/catalog").WithTags("Catalog");
            group.MapGet("/validate", GetValidateAsync).WithName("GetValidateAsync");
            group.MapGet("/regions", GetRegionsAsync).WithName("GetCatalogRegions");
            return group;
        }

        private static async Task<Results<Ok<CatalogValidationResponse>, ProblemHttpResult>> GetValidateAsync(string? dataCenter, string? equipmentType, ICatalogStore store, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(dataCenter) || string.IsNullOrWhiteSpace(equipmentType)) return TypedResults.Problem(detail: "Not all fields are filled", statusCode: StatusCodes.Status400BadRequest, title:"Request failed", extensions: new Dictionary<string, object?>
            {
                ["errorCode"] = StatusCodes.Status400BadRequest,
                ["message"] = "Not all fields are filled"
            });
            var result = await store.IsSupportedAsync(dataCenter.Trim(), equipmentType.Trim(), ct);

            return TypedResults.Ok(result);
        }

        private static async Task<Results<Ok<IReadOnlyDictionary<string, int>>, ProblemHttpResult>> GetRegionsAsync(ICatalogStore store, CancellationToken ct)
        {
            return TypedResults.Ok(await store.GetRegionSummaryAsync(ct));
        }
    }
}
