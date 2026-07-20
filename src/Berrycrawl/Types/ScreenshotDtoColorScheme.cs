using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoColorScheme.ScreenshotDtoColorSchemeSerializer))]
[Serializable]
public readonly record struct ScreenshotDtoColorScheme : IStringEnum
{
    public static readonly ScreenshotDtoColorScheme Light = new(Values.Light);

    public static readonly ScreenshotDtoColorScheme Dark = new(Values.Dark);

    public ScreenshotDtoColorScheme(string value)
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
    public static ScreenshotDtoColorScheme FromCustom(string value)
    {
        return new ScreenshotDtoColorScheme(value);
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

    public static bool operator ==(ScreenshotDtoColorScheme value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoColorScheme value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoColorScheme value) => value.Value;

    public static explicit operator ScreenshotDtoColorScheme(string value) => new(value);

    internal class ScreenshotDtoColorSchemeSerializer : JsonConverter<ScreenshotDtoColorScheme>
    {
        public override ScreenshotDtoColorScheme Read(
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
            return new ScreenshotDtoColorScheme(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoColorScheme value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoColorScheme ReadAsPropertyName(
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
            return new ScreenshotDtoColorScheme(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoColorScheme value,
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
        public const string Light = "light";

        public const string Dark = "dark";
    }
}
