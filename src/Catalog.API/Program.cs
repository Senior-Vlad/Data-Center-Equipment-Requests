using Application.Options;
using Catalog.API.Endpoints;
using Infrastructure;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace Catalog.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddOpenApi();
            builder.Services.AddHealthChecks();
            builder.Services.AddCatalogInfrastructure();
            builder.Services.AddProblemDetails();

            builder.Services.AddOptions<CatalogSeedOptions>().Bind(builder.Configuration.GetSection(CatalogSeedOptions.SectionName)).ValidateDataAnnotations().ValidateOnStart();

            var app = builder.Build();
            app.UseExceptionHandler();
            app.UseStatusCodePages();
            app.MapCatalogEndpoints();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }
            app.MapHealthChecks("/health/live", new HealthCheckOptions
            {
                Predicate = _ => false
            });

            app.Run();
        }
    }
}
