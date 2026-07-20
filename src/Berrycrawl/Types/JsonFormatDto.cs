using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record JsonFormatDto : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    /// <summary>
    /// Natural language prompt for extraction guidance
    /// </summary>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }

    /// <summary>
    /// JSON schema for structured extraction
    /// </summary>
    [JsonPropertyName("schema")]
    public Dictionary<string, object?> Schema { get; set; } = new Dictionary<string, object?>();

    /// <summary>
    /// Format type
    /// </summary>
    [JsonPropertyName("type")]
    public required JsonFormatDtoType Type { get; set; }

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
