using System.ComponentModel.DataAnnotations;

namespace Application.Options
{
    public class CatalogSeedOptions
    {
        public const string SectionName = "CatalogSeed";
        [Required, Url]
        public string RetailPricesBaseUrl { get; init; } = "https://prices.azure.com/api/retail/prices";
        [MinLength(1)]
        public string[] Regions { get; init; } = ["westeurope","eastus","northeurope"];
        [Range(1,60)]
        public int TimeoutSeconds { get; init; } = 15;
        [Range(1,80)]
        public int MaxPagesPerRegion { get; init; } = 20;
    }
}
