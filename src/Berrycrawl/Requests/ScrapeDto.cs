using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;
using OneOf;

namespace Berrycrawl;

[Serializable]
public record ScrapeDto
{
    /// <summary>
    /// Browser actions to execute
    /// </summary>
    [JsonPropertyName("actions")]
    public IEnumerable<ActionDto>? Actions { get; set; }

    /// <summary>
    /// Enable ad-blocking and cookie popup blocking
    /// </summary>
    [JsonPropertyName("blockAds")]
    public bool? BlockAds { get; set; }

    /// <summary>
    /// Domain to scrape. Normalized to https://domain when url is omitted.
    /// </summary>
    [JsonPropertyName("domain")]
    public string? Domain { get; set; }

    /// <summary>
    /// CSS selectors to exclude
    /// </summary>
    [JsonPropertyName("excludeTags")]
    public IEnumerable<string>? ExcludeTags { get; set; }

    /// <summary>
    /// Schema for structured data extraction (used with json format)
    /// </summary>
    [JsonPropertyName("extractionSchema")]
    public Dictionary<string, object?>? ExtractionSchema { get; set; }

    /// <summary>
    /// Output formats - can be simple strings or format objects with options
    /// </summary>
    [JsonPropertyName("formats")]
    public IEnumerable<
        OneOf<ScrapeDtoFormatsItemZero, JsonFormatDto, SummaryFormatDto, ChangeTrackingFormatDto>
    >? Formats { get; set; }

    /// <summary>
    /// Custom headers
    /// </summary>
    [JsonPropertyName("headers")]
    public Dictionary<string, object?>? Headers { get; set; }

    /// <summary>
    /// CSS selectors to include
    /// </summary>
    [JsonPropertyName("includeTags")]
    public IEnumerable<string>? IncludeTags { get; set; }

    /// <summary>
    /// Location settings
    /// </summary>
    [JsonPropertyName("location")]
    public LocationDto? Location { get; set; }

    /// <summary>
    /// Cache max age in milliseconds
    /// </summary>
    [JsonPropertyName("maxAge")]
    public double? MaxAge { get; set; }

    /// <summary>
    /// Emulate mobile device for scraping
    /// </summary>
    [JsonPropertyName("mobile")]
    public bool? Mobile { get; set; }

    /// <summary>
    /// Extract only main content
    /// </summary>
    [JsonPropertyName("onlyMainContent")]
    public bool? OnlyMainContent { get; set; }

    /// <summary>
    /// Proxy mode. auto starts direct and escalates only when blocked. basic is an alias for none.
    /// </summary>
    [JsonPropertyName("proxy")]
    public ScrapeDtoProxy? Proxy { get; set; }

    /// <summary>
    /// Remove base64 images from output (keeps alt text)
    /// </summary>
    [JsonPropertyName("removeBase64Images")]
    public bool? RemoveBase64Images { get; set; }

    /// <summary>
    /// Return screenshot/PDF output inline as a base64 data URL instead of an uploaded CDN URL. Default false (a CDN URL is returned).
    /// </summary>
    [JsonPropertyName("screenshotAsBase64")]
    public bool? ScreenshotAsBase64 { get; set; }

    /// <summary>
    /// Skip TLS certificate verification
    /// </summary>
    [JsonPropertyName("skipTlsVerification")]
    public bool? SkipTlsVerification { get; set; }

    /// <summary>
    /// Store result in cache
    /// </summary>
    [JsonPropertyName("storeInCache")]
    public bool? StoreInCache { get; set; }

    /// <summary>
    /// Request timeout in milliseconds
    /// </summary>
    [JsonPropertyName("timeout")]
    public double? Timeout { get; set; }

    /// <summary>
    /// URL to scrape. Either url or domain is required.
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <summary>
    /// Wait time before scraping (ms)
    /// </summary>
    [JsonPropertyName("waitFor")]
    public double? WaitFor { get; set; }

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
