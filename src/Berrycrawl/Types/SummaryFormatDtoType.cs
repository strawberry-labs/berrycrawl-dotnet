using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(SummaryFormatDtoType.SummaryFormatDtoTypeSerializer))]
[Serializable]
public readonly record struct SummaryFormatDtoType : IStringEnum
{
    public static readonly SummaryFormatDtoType Summary = new(Values.Summary);

    public SummaryFormatDtoType(string value)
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
    public static SummaryFormatDtoType FromCustom(string value)
    {
        return new SummaryFormatDtoType(value);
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

    public static bool operator ==(SummaryFormatDtoType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(SummaryFormatDtoType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(SummaryFormatDtoType value) => value.Value;

    public static explicit operator SummaryFormatDtoType(string value) => new(value);

    internal class SummaryFormatDtoTypeSerializer : JsonConverter<SummaryFormatDtoType>
    {
        public override SummaryFormatDtoType Read(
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
            return new SummaryFormatDtoType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            SummaryFormatDtoType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override SummaryFormatDtoType ReadAsPropertyName(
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
            return new SummaryFormatDtoType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            SummaryFormatDtoType value,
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
        public const string Summary = "summary";
    }
}
