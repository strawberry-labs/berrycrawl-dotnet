using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[Serializable]
public record JobResponseData : IJsonOnDeserialized
{
    [JsonExtensionData]
    private readonly IDictionary<string, JsonElement> _extensionData =
        new Dictionary<string, JsonElement>();

    [JsonPropertyName("errors")]
    public IEnumerable<JobResponseDataErrorsItem> Errors { get; set; } =
        new List<JobResponseDataErrorsItem>();

    [JsonPropertyName("result")]
    public object? Result { get; set; }

    [JsonPropertyName("resultPagination")]
    public required Pagination ResultPagination { get; set; }

    [JsonPropertyName("results")]
    public IEnumerable<Dictionary<string, object?>> Results { get; set; } =
        new List<Dictionary<string, object?>>();

    [JsonPropertyName("completed")]
    public int? Completed { get; set; }

    [JsonPropertyName("completedAt")]
    public DateTime? CompletedAt { get; set; }

    [JsonPropertyName("createdAt")]
    public required DateTime CreatedAt { get; set; }

    [JsonPropertyName("creditsUsed")]
    public required int CreditsUsed { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }

    [JsonPropertyName("failed")]
    public int? Failed { get; set; }

    [JsonPropertyName("id")]
    public required string Id { get; set; }

    [JsonPropertyName("startedAt")]
    public DateTime? StartedAt { get; set; }

    [JsonPropertyName("status")]
    public required string Status { get; set; }

    [JsonPropertyName("total")]
    public required int Total { get; set; }

    [JsonPropertyName("type")]
    public required JobSummaryType Type { get; set; }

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
