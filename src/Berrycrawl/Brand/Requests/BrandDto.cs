using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record BrandDto
{
    /// <summary>
    /// Ignore a cached profile and fetch the website again
    /// </summary>
    [JsonPropertyName("refresh")]
    public bool? Refresh { get; set; }

    /// <summary>
    /// Maximum time to spend building the profile, in milliseconds
    /// </summary>
    [JsonPropertyName("timeout")]
    public double? Timeout { get; set; }

    /// <summary>
    /// The public website whose brand profile should be extracted
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
