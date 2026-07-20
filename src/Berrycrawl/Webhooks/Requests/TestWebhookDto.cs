using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record TestWebhookDto
{
    [JsonIgnore]
    public required string Id { get; set; }

    /// <summary>
    /// Event type to test
    /// </summary>
    [JsonPropertyName("event")]
    public required string Event { get; set; }

    /// <summary>
    /// Optional custom payload for testing
    /// </summary>
    [JsonPropertyName("payload")]
    public Dictionary<string, object?>? Payload { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
