using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record SearchDto
{
    /// <summary>
    /// Category filters
    /// </summary>
    [JsonPropertyName("categories")]
    public IEnumerable<string>? Categories { get; set; }

    /// <summary>
    /// Country code
    /// </summary>
    [JsonPropertyName("country")]
    public string? Country { get; set; }

    /// <summary>
    /// Maximum number of results
    /// </summary>
    [JsonPropertyName("limit")]
    public double? Limit { get; set; }

    /// <summary>
    /// Location for geo-targeting
    /// </summary>
    [JsonPropertyName("location")]
    public string? Location { get; set; }

    /// <summary>
    /// Search query
    /// </summary>
    [JsonPropertyName("query")]
    public required string Query { get; set; }

    /// <summary>
    /// Source types to search
    /// </summary>
    [JsonPropertyName("sources")]
    public IEnumerable<string>? Sources { get; set; }

    /// <summary>
    /// Time-based filter (e.g., qdr:d for past day)
    /// </summary>
    [JsonPropertyName("tbs")]
    public string? Tbs { get; set; }

    /// <summary>
    /// Timeout for search operation in milliseconds
    /// </summary>
    [JsonPropertyName("timeout")]
    public double? Timeout { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
