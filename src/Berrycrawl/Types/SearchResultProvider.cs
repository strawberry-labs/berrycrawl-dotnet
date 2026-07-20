using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(SearchResultProvider.SearchResultProviderSerializer))]
[Serializable]
public readonly record struct SearchResultProvider : IStringEnum
{
    public static readonly SearchResultProvider Parallel = new(Values.Parallel);

    public SearchResultProvider(string value)
    {
        Value = value;
    }

    /// <summary>
    /// The string value of the enum.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Create a string enum with the given value.
    /// </summary>
    public static SearchResultProvider FromCustom(string value)
    {
        return new SearchResultProvider(value);
    }

    public bool Equals(string? other)
    {
        return Value.Equals(other);
    }

    /// <summary>
    /// Returns the string value of the enum.
    /// </summary>
    public override string ToString()
    {
        return Value;
    }

    public static bool operator ==(SearchResultProvider value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SearchResultProvider value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SearchResultProvider value) => value.Value;

    public static explicit operator SearchResultProvider(string value) => new(value);

    internal class SearchResultProviderSerializer : JsonConverter<SearchResultProvider>
    {
        public override SearchResultProvider Read(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON value could not be read as a string."
                );
            return new SearchResultProvider(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SearchResultProvider value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SearchResultProvider ReadAsPropertyName(
            ref Utf8JsonReader reader,
            Type typeToConvert,
            JsonSerializerOptions options
        )
        {
            var stringValue =
                reader.GetString()
                ?? throw new global::System.Exception(
                    "The JSON property name could not be read as a string."
                );
            return new SearchResultProvider(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SearchResultProvider value,
            JsonSerializerOptions options
        )
        {
            writer.WritePropertyName(value.Value);
        }
    }

    /// <summary>
    /// Constant strings for enum values
    /// </summary>
    [Serializable]
    public static class Values
    {
        public const string Parallel = "parallel";
    }
}
