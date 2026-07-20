using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScrapeDtoFormatsItemZero.ScrapeDtoFormatsItemZeroSerializer))]
[Serializable]
public readonly record struct ScrapeDtoFormatsItemZero : IStringEnum
{
    public static readonly ScrapeDtoFormatsItemZero Markdown = new(Values.Markdown);

    public static readonly ScrapeDtoFormatsItemZero Html = new(Values.Html);

    public static readonly ScrapeDtoFormatsItemZero Rawhtml = new(Values.Rawhtml);

    public static readonly ScrapeDtoFormatsItemZero Links = new(Values.Links);

    public static readonly ScrapeDtoFormatsItemZero Images = new(Values.Images);

    public static readonly ScrapeDtoFormatsItemZero Summary = new(Values.Summary);

    public static readonly ScrapeDtoFormatsItemZero Json = new(Values.Json);

    public static readonly ScrapeDtoFormatsItemZero ChangeTracking = new(Values.ChangeTracking);

    public ScrapeDtoFormatsItemZero(string value)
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
    public static ScrapeDtoFormatsItemZero FromCustom(string value)
    {
        return new ScrapeDtoFormatsItemZero(value);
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

    public static bool operator ==(ScrapeDtoFormatsItemZero value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScrapeDtoFormatsItemZero value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScrapeDtoFormatsItemZero value) => value.Value;

    public static explicit operator ScrapeDtoFormatsItemZero(string value) => new(value);

    internal class ScrapeDtoFormatsItemZeroSerializer : JsonConverter<ScrapeDtoFormatsItemZero>
    {
        public override ScrapeDtoFormatsItemZero Read(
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
            return new ScrapeDtoFormatsItemZero(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScrapeDtoFormatsItemZero value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScrapeDtoFormatsItemZero ReadAsPropertyName(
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
            return new ScrapeDtoFormatsItemZero(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScrapeDtoFormatsItemZero value,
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
        public const string Markdown = "markdown";

        public const string Html = "html";

        public const string Rawhtml = "rawhtml";

        public const string Links = "links";

        public const string Images = "images";

        public const string Summary = "summary";

        public const string Json = "json";

        public const string ChangeTracking = "changeTracking";
    }
}
