using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record CrawlDto
{
    /// <summary>
    /// Whether to allow crawling external domains
    /// </summary>
    [JsonPropertyName("allowExternalLinks")]
    public bool? AllowExternalLinks { get; set; }

    /// <summary>
    /// Whether to allow crawling subdomains
    /// </summary>
    [JsonPropertyName("allowSubdomains")]
    public bool? AllowSubdomains { get; set; }

    /// <summary>
    /// Whether to crawl entire domain or just subtree
    /// </summary>
    [JsonPropertyName("crawlEntireDomain")]
    public bool? CrawlEntireDomain { get; set; }

    /// <summary>
    /// Deduplicate similar URLs using intelligent matching
    /// </summary>
    [JsonPropertyName("deduplicateSimilarURLs")]
    public bool? DeduplicateSimilarUrLs { get; set; }

    /// <summary>
    /// Delay between page scrapes in milliseconds
    /// </summary>
    [JsonPropertyName("delay")]
    public double? Delay { get; set; }

    /// <summary>
    /// Regex patterns to exclude paths
    /// </summary>
    [JsonPropertyName("excludePaths")]
    public IEnumerable<string>? ExcludePaths { get; set; }

    /// <summary>
    /// Ignore query parameters when deduplicating URLs
    /// </summary>
    [JsonPropertyName("ignoreQueryParameters")]
    public bool? IgnoreQueryParameters { get; set; }

    /// <summary>
    /// Regex patterns to include paths
    /// </summary>
    [JsonPropertyName("includePaths")]
    public IEnumerable<string>? IncludePaths { get; set; }

    /// <summary>
    /// Maximum number of pages to crawl
    /// </summary>
    [JsonPropertyName("limit")]
    public double? Limit { get; set; }

    /// <summary>
    /// Maximum number of concurrent scrapes for this crawl
    /// </summary>
    [JsonPropertyName("maxConcurrency")]
    public double? MaxConcurrency { get; set; }

    /// <summary>
    /// Maximum depth for URL discovery
    /// </summary>
    [JsonPropertyName("maxDiscoveryDepth")]
    public double? MaxDiscoveryDepth { get; set; }

    /// <summary>
    /// Natural language instructions for crawl configuration
    /// </summary>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }

    /// <summary>
    /// Scrape options to apply to each page. actions accepts at most 25 bounded browser actions. zeroDataRetention: true is currently rejected with 400 ZERO_DATA_RETENTION_NOT_SUPPORTED.
    /// </summary>
    [JsonPropertyName("scrapeOptions")]
    public Dictionary<string, object?>? ScrapeOptions { get; set; }

    /// <summary>
    /// Sitemap handling strategy
    /// </summary>
    [JsonPropertyName("sitemap")]
    public CrawlDtoSitemap? Sitemap { get; set; }

    /// <summary>
    /// Starting URL to crawl
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <summary>
    /// Webhook configuration
    /// </summary>
    [JsonPropertyName("webhook")]
    public WebhookConfigDto? Webhook { get; set; }

    /// <summary>
    /// Reserved for a future zero-data-retention mode. true is currently rejected with 400 ZERO_DATA_RETENTION_NOT_SUPPORTED; omit or use false.
    /// </summary>
    [JsonPropertyName("zeroDataRetention")]
    public bool? ZeroDataRetention { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
