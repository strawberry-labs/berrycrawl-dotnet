using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record ExtractDto
{
    /// <summary>
    /// Agent configuration
    /// </summary>
    [JsonPropertyName("agent")]
    public AgentConfigDto? Agent { get; set; }

    /// <summary>
    /// Enable web search for URL discovery
    /// </summary>
    [JsonPropertyName("enableWebSearch")]
    public bool? EnableWebSearch { get; set; }

    /// <summary>
    /// Ignore invalid URLs and process remaining valid ones
    /// </summary>
    [JsonPropertyName("ignoreInvalidURLs")]
    public bool? IgnoreInvalidUrLs { get; set; }

    /// <summary>
    /// Ignore sitemap during URL discovery
    /// </summary>
    [JsonPropertyName("ignoreSitemap")]
    public bool? IgnoreSitemap { get; set; }

    /// <summary>
    /// Include subdomains in extraction
    /// </summary>
    [JsonPropertyName("includeSubdomains")]
    public bool? IncludeSubdomains { get; set; }

    /// <summary>
    /// Natural language prompt describing what to extract. Maximum 16384 UTF-8 bytes.
    /// </summary>
    [JsonPropertyName("prompt")]
    public required string Prompt { get; set; }

    /// <summary>
    /// JSON Schema for structured output. Serialized schema is limited to 65536 UTF-8 bytes.
    /// </summary>
    [JsonPropertyName("schema")]
    public Dictionary<string, object?>? Schema { get; set; }

    /// <summary>
    /// Scrape options for each URL. zeroDataRetention: true is currently rejected with 400 ZERO_DATA_RETENTION_NOT_SUPPORTED.
    /// </summary>
    [JsonPropertyName("scrapeOptions")]
    public Dictionary<string, object?>? ScrapeOptions { get; set; }

    /// <summary>
    /// Include source citations in response
    /// </summary>
    [JsonPropertyName("showSources")]
    public bool? ShowSources { get; set; }

    /// <summary>
    /// 1–20 unique public HTTP(S) URLs. May be omitted only when enableWebSearch is true. Each URL is limited to 2048 UTF-8 bytes.
    /// </summary>
    [JsonPropertyName("urls")]
    public IEnumerable<string>? Urls { get; set; }

    /// <summary>
    /// Webhook configuration
    /// </summary>
    [JsonPropertyName("webhook")]
    public ExtractWebhookConfigDto? Webhook { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
