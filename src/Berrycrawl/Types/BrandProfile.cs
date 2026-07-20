using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record BrandProfile : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("branding")]
    public BrandDesignSystem? Branding { get; set; }

    [JsonPropertyName("colors")]
    public IEnumerable<BrandProfileColorsItem> Colors { get; set; } =
        new List<BrandProfileColorsItem>();

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [JsonPropertyName("domain")]
    public required string Domain { get; set; }

    [JsonPropertyName("fonts")]
    public IEnumerable<BrandProfileFontsItem> Fonts { get; set; } =
        new List<BrandProfileFontsItem>();

    [JsonPropertyName("images")]
    public IEnumerable<BrandAsset> Images { get; set; } = new List<BrandAsset>();

    [JsonPropertyName("language")]
    public string? Language { get; set; }

    [JsonPropertyName("logos")]
    public IEnumerable<BrandAsset> Logos { get; set; } = new List<BrandAsset>();

    [JsonPropertyName("name")]
    public required string Name { get; set; }

    [JsonPropertyName("socials")]
    public IEnumerable<BrandProfileSocialsItem> Socials { get; set; } =
        new List<BrandProfileSocialsItem>();

    [JsonPropertyName("tagline")]
    public string? Tagline { get; set; }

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
