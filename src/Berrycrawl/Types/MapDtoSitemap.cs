using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(MapDtoSitemap.MapDtoSitemapSerializer))]
[Serializable]
public readonly record struct MapDtoSitemap : IStringEnum
{
    public static readonly MapDtoSitemap Include = new(Values.Include);

    public static readonly MapDtoSitemap Skip = new(Values.Skip);

    public static readonly MapDtoSitemap Only = new(Values.Only);

    public MapDtoSitemap(string value)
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
    public static MapDtoSitemap FromCustom(string value)
    {
        return new MapDtoSitemap(value);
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

    public static bool operator ==(MapDtoSitemap value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(MapDtoSitemap value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(MapDtoSitemap value) => value.Value;

    public static explicit operator MapDtoSitemap(string value) => new(value);

    internal class MapDtoSitemapSerializer : JsonConverter<MapDtoSitemap>
    {
        public override MapDtoSitemap Read(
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
            return new MapDtoSitemap(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            MapDtoSitemap value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override MapDtoSitemap ReadAsPropertyName(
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
            return new MapDtoSitemap(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            MapDtoSitemap value,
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
