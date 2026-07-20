using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoFormat.ScreenshotDtoFormatSerializer))]
[Serializable]
public readonly record struct ScreenshotDtoFormat : IStringEnum
{
    public static readonly ScreenshotDtoFormat Png = new(Values.Png);

    public static readonly ScreenshotDtoFormat Jpeg = new(Values.Jpeg);

    public static readonly ScreenshotDtoFormat Webp = new(Values.Webp);

    public ScreenshotDtoFormat(string value)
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
    public static ScreenshotDtoFormat FromCustom(string value)
    {
        return new ScreenshotDtoFormat(value);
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

    public static bool operator ==(ScreenshotDtoFormat value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoFormat value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoFormat value) => value.Value;

    public static explicit operator ScreenshotDtoFormat(string value) => new(value);

    internal class ScreenshotDtoFormatSerializer : JsonConverter<ScreenshotDtoFormat>
    {
        public override ScreenshotDtoFormat Read(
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
            return new ScreenshotDtoFormat(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoFormat value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoFormat ReadAsPropertyName(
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
            return new ScreenshotDtoFormat(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoFormat value,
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
        public const string Png = "png";

        public const string Jpeg = "jpeg";

        public const string Webp = "webp";
    }
}
