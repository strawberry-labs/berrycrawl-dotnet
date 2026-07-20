using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoWaitUntil.ScreenshotDtoWaitUntilSerializer))]
[Serializable]
public readonly record struct ScreenshotDtoWaitUntil : IStringEnum
{
    public static readonly ScreenshotDtoWaitUntil Domcontentloaded = new(Values.Domcontentloaded);

    public static readonly ScreenshotDtoWaitUntil Load = new(Values.Load);

    public static readonly ScreenshotDtoWaitUntil Networkidle = new(Values.Networkidle);

    public ScreenshotDtoWaitUntil(string value)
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
    public static ScreenshotDtoWaitUntil FromCustom(string value)
    {
        return new ScreenshotDtoWaitUntil(value);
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

    public static bool operator ==(ScreenshotDtoWaitUntil value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoWaitUntil value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoWaitUntil value) => value.Value;

    public static explicit operator ScreenshotDtoWaitUntil(string value) => new(value);

    internal class ScreenshotDtoWaitUntilSerializer : JsonConverter<ScreenshotDtoWaitUntil>
    {
        public override ScreenshotDtoWaitUntil Read(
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
            return new ScreenshotDtoWaitUntil(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoWaitUntil value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoWaitUntil ReadAsPropertyName(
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
            return new ScreenshotDtoWaitUntil(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoWaitUntil value,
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
        public const string Domcontentloaded = "domcontentloaded";

        public const string Load = "load";

        public const string Networkidle = "networkidle";
    }
}
