using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record ParseDto
{
    [JsonPropertyName("timeout")]
    public double? Timeout { get; set; }

    /// <summary>
    /// Public PDF, Word document, or spreadsheet URL
    /// </summary>
    [JsonPropertyName("url")]
    public required string Url { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
