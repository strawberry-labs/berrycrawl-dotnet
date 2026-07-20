using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record MapDto
{
    /// <summary>
    /// Ignore query parameters when discovering URLs
    /// </summary>
    [JsonPropertyName("ignoreQueryParameters")]
    public bool? IgnoreQueryParameters { get; set; }

    /// <summary>
    /// Include subdomains in the map
    /// </summary>
    [JsonPropertyName("includeSubdomains")]
    public bool? IncludeSubdomains { get; set; }

    /// <summary>
    /// Maximum number of URLs to return
    /// </summary>
    [JsonPropertyName("limit")]
    public double? Limit { get; set; }

    /// <summary>
    /// Location configuration
    /// </summary>
    [JsonPropertyName("location")]
    public LocationDto? Location { get; set; }

    /// <summary>
    /// Search filter for URLs
    /// </summary>
    [JsonPropertyName("search")]
    public string? Search { get; set; }

    /// <summary>
    /// How to handle sitemaps
    /// </summary>
    [JsonPropertyName("sitemap")]
    public MapDtoSitemap? Sitemap { get; set; }

    /// <summary>
    /// Timeout for map operation in milliseconds
    /// </summary>
    [JsonPropertyName("timeout")]
    public double? Timeout { get; set; }

    /// <summary>
    /// URL to map
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
