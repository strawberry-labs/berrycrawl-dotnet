using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoScale.ScreenshotDtoScaleSerializer))]
[Serializable]
public readonly record struct ScreenshotDtoScale : IStringEnum
{
    public static readonly ScreenshotDtoScale Css = new(Values.Css);

    public static readonly ScreenshotDtoScale Device = new(Values.Device);

    public ScreenshotDtoScale(string value)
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
    public static ScreenshotDtoScale FromCustom(string value)
    {
        return new ScreenshotDtoScale(value);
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

    public static bool operator ==(ScreenshotDtoScale value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoScale value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoScale value) => value.Value;

    public static explicit operator ScreenshotDtoScale(string value) => new(value);

    internal class ScreenshotDtoScaleSerializer : JsonConverter<ScreenshotDtoScale>
    {
        public override ScreenshotDtoScale Read(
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
            return new ScreenshotDtoScale(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoScale value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoScale ReadAsPropertyName(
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
            return new ScreenshotDtoScale(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoScale value,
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
        public const string Css = "css";

        public const string Device = "device";
    }
}
