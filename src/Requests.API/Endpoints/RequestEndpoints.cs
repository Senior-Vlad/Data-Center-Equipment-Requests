using Application.DTOs;
using Application.Service;
using Domain;
using Microsoft.AspNetCore.Http.HttpResults;

namespace Requests.API.Endpoints
{
    public static class RequestEndpoints
    {
        public static RouteGroupBuilder MapRequestEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/requests").WithTags("Requests");
            group.MapPost("", CreateRequestAsync).WithName("CreateRequest");
            group.MapPost("/{id:guid}/submit", SubmitRequestAsync).WithName("SubmitRequest");
            group.MapGet("/{id:guid}", GetRequestByIdAsync).WithName("GetRequestById");

            return group;
        }

        private static async Task<Results<Created<EquipmentRequestResponse>, ProblemHttpResult>> CreateRequestAsync
            (CreateEquipmentRequestDto dto, IRequestService service, CancellationToken ct)
        {
            var result = await service.CreateDraftAsync(dto, ct);
            if (!result.IsSuccess) return ToProblem(result);
            else return TypedResults.Created($"/requests/{result.Value!.Id}", result.Value!);
        }

        private static async Task<Results<Ok<EquipmentRequestResponse>, ProblemHttpResult>> SubmitRequestAsync
            (Guid id, IRequestService service, CancellationToken ct)
        {
            //var request = await service.GetByIdAsync(id, ct);
            var request = await service.SubmitAsync(id, ct);
            return request.IsSuccess ? TypedResults.Ok(request.Value!) : ToProblem(request);

            //if (!request.IsSuccess) return ToProblem(request);
            //else
            //{
            //    var submitResult = await service.SubmitAsync(id, ct);
            //    return submitResult.IsSuccess ? TypedResults.Ok(submitResult.Value!) : ToProblem(submitResult);
            //}
        }

        private static async Task<Results<Ok<EquipmentRequestResponse>, ProblemHttpResult>> GetRequestByIdAsync
            (Guid id, IRequestService service, CancellationToken ct)
        {
            var result = await service.GetByIdAsync(id,ct);
            if (!result.IsSuccess) return ToProblem(result);
            else return TypedResults.Ok(result.Value!);
        }

        private static ProblemHttpResult ToProblem(DomainResult result)
        {
            (int statusCode, string title) = result.ErrorCode switch
            {
                DomainResult.InvalidState => (StatusCodes.Status409Conflict, "Invalid resource state."),
                DomainResult.ValidationFailed => (StatusCodes.Status400BadRequest, "Resource validation failed."),
                DomainResult.NotFound => (StatusCodes.Status404NotFound, "Resource not found."),
                DomainResult.CatalogUnavailable => (StatusCodes.Status503ServiceUnavailable, "Catalog service is unavailable."),
                _ => (StatusCodes.Status400BadRequest, "Request failed")
            };

            return TypedResults.Problem(detail: result.ErrorMessage, statusCode: statusCode, title: title, extensions: new Dictionary<string, object?>
            {
                ["errorCode"] = result.ErrorCode,
                ["message"] = result.ErrorMessage
            }
            );
        }
    }
}
