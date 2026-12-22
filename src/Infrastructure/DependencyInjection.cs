using Application.Options;
using Application.Port;
using Infrastructure.Http;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            return services.AddSingleton<IRequestRepository, InMemoryRequestRepository>();
        }

        public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services)
        {
            return services.AddSingleton<ICatalogStore, InMemoryCatalogStore>().AddHttpClient<AzureRetailPricesClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<CatalogSeedOptions>>().Value;
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            }).Services.AddHostedService<CatalogSeedHostedService>();
        }

        public static IServiceCollection AddCatalogHttpClient(this IServiceCollection services)
        {
            return services.AddHttpClient<ICatalogClient, HttpCatalogClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<CatalogApiOptions>>().Value;
                client.BaseAddress = new Uri(options.BaseUrl);
                client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
            }).Services;
        }
    }
}
