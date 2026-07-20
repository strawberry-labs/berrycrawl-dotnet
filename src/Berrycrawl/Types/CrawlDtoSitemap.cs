using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(CrawlDtoSitemap.CrawlDtoSitemapSerializer))]
[Serializable]
public readonly record struct CrawlDtoSitemap : IStringEnum
{
    public static readonly CrawlDtoSitemap Include = new(Values.Include);

    public static readonly CrawlDtoSitemap Skip = new(Values.Skip);

    public static readonly CrawlDtoSitemap Only = new(Values.Only);

    public CrawlDtoSitemap(string value)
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
    public static CrawlDtoSitemap FromCustom(string value)
    {
        return new CrawlDtoSitemap(value);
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

    public static bool operator ==(CrawlDtoSitemap value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(CrawlDtoSitemap value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(CrawlDtoSitemap value) => value.Value;

    public static explicit operator CrawlDtoSitemap(string value) => new(value);

    internal class CrawlDtoSitemapSerializer : JsonConverter<CrawlDtoSitemap>
    {
        public override CrawlDtoSitemap Read(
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
            return new CrawlDtoSitemap(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            CrawlDtoSitemap value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override CrawlDtoSitemap ReadAsPropertyName(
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
            return new CrawlDtoSitemap(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            CrawlDtoSitemap value,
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
        public const string Include = "include";

        public const string Skip = "skip";

        public const string Only = "only";
    }
}
