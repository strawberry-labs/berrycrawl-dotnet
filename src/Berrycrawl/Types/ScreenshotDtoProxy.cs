using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoProxy.ScreenshotDtoProxySerializer))]
[Serializable]
public readonly record struct ScreenshotDtoProxy : IStringEnum
{
    public static readonly ScreenshotDtoProxy None = new(Values.None);

    public static readonly ScreenshotDtoProxy Basic = new(Values.Basic);

    public static readonly ScreenshotDtoProxy Datacenter = new(Values.Datacenter);

    public static readonly ScreenshotDtoProxy Residential = new(Values.Residential);

    public static readonly ScreenshotDtoProxy Stealth = new(Values.Stealth);

    public static readonly ScreenshotDtoProxy Auto = new(Values.Auto);

    public ScreenshotDtoProxy(string value)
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
    public static ScreenshotDtoProxy FromCustom(string value)
    {
        return new ScreenshotDtoProxy(value);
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

    public static bool operator ==(ScreenshotDtoProxy value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoProxy value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoProxy value) => value.Value;

    public static explicit operator ScreenshotDtoProxy(string value) => new(value);

    internal class ScreenshotDtoProxySerializer : JsonConverter<ScreenshotDtoProxy>
    {
        public override ScreenshotDtoProxy Read(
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
            return new ScreenshotDtoProxy(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoProxy value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoProxy ReadAsPropertyName(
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
            return new ScreenshotDtoProxy(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoProxy value,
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
        public const string None = "none";

        public const string Basic = "basic";

        public const string Datacenter = "datacenter";

        public const string Residential = "residential";

        public const string Stealth = "stealth";

        public const string Auto = "auto";
    }
}
