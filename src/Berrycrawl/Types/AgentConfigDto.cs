using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record AgentConfigDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Model routing mode. "default" uses the fast default model; "smart" uses the higher-latency reasoning model.
    /// </summary>
    [JsonPropertyName("mode")]
    public AgentConfigDtoMode? Mode { get; set; }

    /// <summary>
    /// Explicit AI model to use. Omit for the configured default, or set "smart" to use the configured smart model.
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonIgnore]
    public ReadOnlyAdditionalProperties AdditionalProperties { get; private set; } = new();

    void IJsonOnDeserialized.OnDeserialized() =>
        AdditionalProperties.CopyFromExtensionData(_extensionData);

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
