using global::Berrycrawl.Core;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record UpdateWebhookDto
{
    [JsonIgnore]
    public required string Id { get; set; }

    /// <summary>
    /// Event types to subscribe to
    /// </summary>
    [JsonPropertyName("events")]
    public IEnumerable<string>? Events { get; set; }

    /// <summary>
    /// Enable or disable webhook
    /// </summary>
    [JsonPropertyName("isActive")]
    public bool? IsActive { get; set; }

    /// <summary>
    /// Webhook URL to send events to
    /// </summary>
    [JsonPropertyName("url")]
    public string? Url { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
