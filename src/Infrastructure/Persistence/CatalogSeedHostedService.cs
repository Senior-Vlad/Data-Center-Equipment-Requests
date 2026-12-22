using Application.Port;
using Infrastructure.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Persistence
{
    public class CatalogSeedHostedService : IHostedService
    {
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ICatalogStore _catalogStore;
        private readonly ILogger<CatalogSeedHostedService> _logger;
        public CatalogSeedHostedService(IServiceScopeFactory serviceScopeFactory, ICatalogStore catalogStore, ILogger<CatalogSeedHostedService> logger)
        {
            this._serviceScopeFactory = serviceScopeFactory;
            this._catalogStore = catalogStore;
            this._logger = logger;
        }
        public async Task StartAsync(CancellationToken ct)
        {
            try
            {
                await using var scope = this._serviceScopeFactory.CreateAsyncScope();
                var client = scope.ServiceProvider.GetRequiredService<AzureRetailPricesClient>();
                var catalog = await client.FetchCatalogAsync(ct);
                this._catalogStore.ReplaceCatalog(catalog);
                foreach(var (region, skus) in catalog)
                {
                    this._logger.LogInformation("The catalog has been seeded.\nRegion:{Region} with {skus} unique VM SKUs.", region, skus.Count);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                throw;
            }
            catch(Exception ex)
            {
                this._logger.LogError(ex, "Failed to seed catalog fromn Azure Retail Prices API.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
