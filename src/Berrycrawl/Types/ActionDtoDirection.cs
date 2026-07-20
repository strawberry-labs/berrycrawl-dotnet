using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ActionDtoDirection.ActionDtoDirectionSerializer))]
[Serializable]
public readonly record struct ActionDtoDirection : IStringEnum
{
    public static readonly ActionDtoDirection Up = new(Values.Up);

    public static readonly ActionDtoDirection Down = new(Values.Down);

    public ActionDtoDirection(string value)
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
    public static ActionDtoDirection FromCustom(string value)
    {
        return new ActionDtoDirection(value);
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

    public static bool operator ==(ActionDtoDirection value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ActionDtoDirection value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ActionDtoDirection value) => value.Value;

    public static explicit operator ActionDtoDirection(string value) => new(value);

    internal class ActionDtoDirectionSerializer : JsonConverter<ActionDtoDirection>
    {
        public override ActionDtoDirection Read(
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
            return new ActionDtoDirection(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ActionDtoDirection value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ActionDtoDirection ReadAsPropertyName(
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
            return new ActionDtoDirection(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ActionDtoDirection value,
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
        public const string Up = "up";

        public const string Down = "down";
    }
}
