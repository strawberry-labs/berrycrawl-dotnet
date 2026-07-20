using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoDevice.ScreenshotDtoDeviceSerializer))]
[Serializable]
public readonly record struct ScreenshotDtoDevice : IStringEnum
{
    public static readonly ScreenshotDtoDevice Desktop = new(Values.Desktop);

    public static readonly ScreenshotDtoDevice DesktopHd = new(Values.DesktopHd);

    public static readonly ScreenshotDtoDevice Tablet = new(Values.Tablet);

    public static readonly ScreenshotDtoDevice Iphone15 = new(Values.Iphone15);

    public static readonly ScreenshotDtoDevice Pixel8 = new(Values.Pixel8);

    public ScreenshotDtoDevice(string value)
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
    public static ScreenshotDtoDevice FromCustom(string value)
    {
        return new ScreenshotDtoDevice(value);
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

    public static bool operator ==(ScreenshotDtoDevice value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoDevice value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoDevice value) => value.Value;

    public static explicit operator ScreenshotDtoDevice(string value) => new(value);

    internal class ScreenshotDtoDeviceSerializer : JsonConverter<ScreenshotDtoDevice>
    {
        public override ScreenshotDtoDevice Read(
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
            return new ScreenshotDtoDevice(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoDevice value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoDevice ReadAsPropertyName(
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
            return new ScreenshotDtoDevice(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoDevice value,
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
        public const string Desktop = "desktop";

        public const string DesktopHd = "desktop-hd";

        public const string Tablet = "tablet";

        public const string Iphone15 = "iphone-15";

        public const string Pixel8 = "pixel-8";
    }
}
