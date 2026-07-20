using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScreenshotDtoFullPageAlgorithm.ScreenshotDtoFullPageAlgorithmSerializer))]
[Serializable]
public readonly record struct ScreenshotDtoFullPageAlgorithm : IStringEnum
{
    public static readonly ScreenshotDtoFullPageAlgorithm Auto = new(Values.Auto);

    public static readonly ScreenshotDtoFullPageAlgorithm Native = new(Values.Native);

    public static readonly ScreenshotDtoFullPageAlgorithm Stitch = new(Values.Stitch);

    public ScreenshotDtoFullPageAlgorithm(string value)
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
    public static ScreenshotDtoFullPageAlgorithm FromCustom(string value)
    {
        return new ScreenshotDtoFullPageAlgorithm(value);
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

    public static bool operator ==(ScreenshotDtoFullPageAlgorithm value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScreenshotDtoFullPageAlgorithm value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScreenshotDtoFullPageAlgorithm value) => value.Value;

    public static explicit operator ScreenshotDtoFullPageAlgorithm(string value) => new(value);

    internal class ScreenshotDtoFullPageAlgorithmSerializer
        : JsonConverter<ScreenshotDtoFullPageAlgorithm>
    {
        public override ScreenshotDtoFullPageAlgorithm Read(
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
            return new ScreenshotDtoFullPageAlgorithm(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScreenshotDtoFullPageAlgorithm value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScreenshotDtoFullPageAlgorithm ReadAsPropertyName(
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
            return new ScreenshotDtoFullPageAlgorithm(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScreenshotDtoFullPageAlgorithm value,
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
        public const string Auto = "auto";

        public const string Native = "native";

        public const string Stitch = "stitch";
    }
}
