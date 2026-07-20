using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record BrandDesignSystem : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("colors")]
    public required BrandDesignSystemColors Colors { get; set; }

    [JsonPropertyName("colorScheme")]
    public required BrandDesignSystemColorScheme ColorScheme { get; set; }

    [JsonPropertyName("components")]
    public required BrandDesignSystemComponents Components { get; set; }

    [JsonPropertyName("images")]
    public required BrandDesignSystemImages Images { get; set; }

    [JsonPropertyName("spacing")]
    public required BrandDesignSystemSpacing Spacing { get; set; }

    [JsonPropertyName("typography")]
    public required BrandDesignSystemTypography Typography { get; set; }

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
