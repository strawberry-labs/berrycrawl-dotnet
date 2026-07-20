using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(JsonFormatDtoType.JsonFormatDtoTypeSerializer))]
[Serializable]
public readonly record struct JsonFormatDtoType : IStringEnum
{
    public static readonly JsonFormatDtoType Json = new(Values.Json);

    public JsonFormatDtoType(string value)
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
    public static JsonFormatDtoType FromCustom(string value)
    {
        return new JsonFormatDtoType(value);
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

    public static bool operator ==(JsonFormatDtoType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(JsonFormatDtoType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(JsonFormatDtoType value) => value.Value;

    public static explicit operator JsonFormatDtoType(string value) => new(value);

    internal class JsonFormatDtoTypeSerializer : JsonConverter<JsonFormatDtoType>
    {
        public override JsonFormatDtoType Read(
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
            return new JsonFormatDtoType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            JsonFormatDtoType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override JsonFormatDtoType ReadAsPropertyName(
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
            return new JsonFormatDtoType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            JsonFormatDtoType value,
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
        public const string Json = "json";
    }
}
