using Application.Port;
using Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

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
            return services.AddSingleton<ICatalogStore, InMemoryCatalogStore>();
        }
    }
}
