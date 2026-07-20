using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ScrapeDtoProxy.ScrapeDtoProxySerializer))]
[Serializable]
public readonly record struct ScrapeDtoProxy : IStringEnum
{
    public static readonly ScrapeDtoProxy None = new(Values.None);

    public static readonly ScrapeDtoProxy Basic = new(Values.Basic);

    public static readonly ScrapeDtoProxy Datacenter = new(Values.Datacenter);

    public static readonly ScrapeDtoProxy Residential = new(Values.Residential);

    public static readonly ScrapeDtoProxy Stealth = new(Values.Stealth);

    public static readonly ScrapeDtoProxy Auto = new(Values.Auto);

    public ScrapeDtoProxy(string value)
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
    public static ScrapeDtoProxy FromCustom(string value)
    {
        return new ScrapeDtoProxy(value);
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

    public static bool operator ==(ScrapeDtoProxy value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ScrapeDtoProxy value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ScrapeDtoProxy value) => value.Value;

    public static explicit operator ScrapeDtoProxy(string value) => new(value);

    internal class ScrapeDtoProxySerializer : JsonConverter<ScrapeDtoProxy>
    {
        public override ScrapeDtoProxy Read(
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
            return new ScrapeDtoProxy(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ScrapeDtoProxy value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ScrapeDtoProxy ReadAsPropertyName(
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
            return new ScrapeDtoProxy(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ScrapeDtoProxy value,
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
