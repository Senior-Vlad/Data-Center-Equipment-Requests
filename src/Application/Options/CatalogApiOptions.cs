using System.ComponentModel.DataAnnotations;
namespace Application.Options
{
    public class CatalogApiOptions
    {
        public const string SectionName = "CatalogApi";
        [Required, Url]
        public string BaseUrl { get; init; } = string.Empty;
        [Range(1,60)]
        public int TimeoutSeconds { get; init; } = 5;
    }
}

