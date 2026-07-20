using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotCookieDtoSameSite.ScreenshotCookieDtoSameSiteSerializer))]
[Serializable]
public readonly record struct ScreenshotCookieDtoSameSite : IStringEnum
{
    public static readonly ScreenshotCookieDtoSameSite Strict = new(Values.Strict);

    public static readonly ScreenshotCookieDtoSameSite Lax = new(Values.Lax);

    public static readonly ScreenshotCookieDtoSameSite None = new(Values.None);

    public ScreenshotCookieDtoSameSite(string value)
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
    public static ScreenshotCookieDtoSameSite FromCustom(string value)
    {
        return new ScreenshotCookieDtoSameSite(value);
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

    public static bool operator ==(ScreenshotCookieDtoSameSite value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotCookieDtoSameSite value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotCookieDtoSameSite value) => value.Value;

    public static explicit operator ScreenshotCookieDtoSameSite(string value) => new(value);

    internal class ScreenshotCookieDtoSameSiteSerializer
        : JsonConverter<ScreenshotCookieDtoSameSite>
    {
        public override ScreenshotCookieDtoSameSite Read(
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
            return new ScreenshotCookieDtoSameSite(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotCookieDtoSameSite value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotCookieDtoSameSite ReadAsPropertyName(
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
            return new ScreenshotCookieDtoSameSite(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotCookieDtoSameSite value,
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
        public const string Strict = "Strict";

        public const string Lax = "Lax";

        public const string None = "None";
    }
}
