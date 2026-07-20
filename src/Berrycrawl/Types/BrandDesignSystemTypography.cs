using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record BrandDesignSystemTypography : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("fontFamilies")]
    public required BrandDesignSystemTypographyFontFamilies FontFamilies { get; set; }

    [JsonPropertyName("fontSizes")]
    public required BrandDesignSystemTypographyFontSizes FontSizes { get; set; }

    [JsonPropertyName("fontStacks")]
    public required BrandDesignSystemTypographyFontStacks FontStacks { get; set; }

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
