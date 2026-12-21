using Application.Options;
using Application.Service;
using Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Requests.API.Endpoints;
using Requests.API.Middleware;

namespace Requests.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddOpenApi().AddHealthChecks();
            builder.Services.AddCatalogHttpClient();
            builder.Services.AddInfrastructure();
            builder.Services.AddScoped<IRequestService, RequestService>();
            
            builder.Services.AddOptions<RequestLimitsOptions>().Bind(builder.Configuration.GetSection(RequestLimitsOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
            builder.Services.AddOptions<CatalogApiOptions>().Bind(builder.Configuration.GetSection(CatalogApiOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();
            //branches, prq
            builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context => 
            {
                context.ProblemDetails.Extensions["correlationId"] = context.HttpContext.Items[CorrelationIdMiddleware.ItemKey] ?? context.HttpContext.TraceIdentifier;
                context.ProblemDetails.Extensions.TryGetValue("errorCode", out var errorCode);
                if (errorCode is null || string.IsNullOrWhiteSpace(errorCode.ToString()))
                {
                    context.ProblemDetails.Extensions["errorCode"] = context.ProblemDetails.Status switch
                    {
                        503 => "CatalogUnavailable",
                        500 => "InternalError",
                        404 => "NotFound",
                        400 => "ValidationFailed",
                        _ => "RequestError"
                    };
                }
                context.ProblemDetails.Extensions.TryGetValue("message",out var message);
                if (message is null || string.IsNullOrWhiteSpace(message.ToString()))
                {
                    context.ProblemDetails.Extensions["message"] = context.ProblemDetails.Detail ?? context.ProblemDetails.Title ?? "An error occurred";
                }

            });

            var app = builder.Build();

            app.UseMiddleware<CorrelationIdMiddleware>();
            app.UseExceptionHandler();
            app.UseStatusCodePages();
            app.MapRequestEndpoints();


            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });

            app.MapHealthChecks("/health/ready", new HealthCheckOptions
            {
                Predicate = r => r.Tags.Contains("ready")//
            });

            app.Run();
        }
    }
}
