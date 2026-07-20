using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(AgentConfigDtoMode.AgentConfigDtoModeSerializer))]
[Serializable]
public readonly record struct AgentConfigDtoMode : IStringEnum
{
    public static readonly AgentConfigDtoMode Default = new(Values.Default);

    public static readonly AgentConfigDtoMode Smart = new(Values.Smart);

    public AgentConfigDtoMode(string value)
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
    public static AgentConfigDtoMode FromCustom(string value)
    {
        return new AgentConfigDtoMode(value);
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

    public static bool operator ==(AgentConfigDtoMode value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(AgentConfigDtoMode value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(AgentConfigDtoMode value) => value.Value;

    public static explicit operator AgentConfigDtoMode(string value) => new(value);

    internal class AgentConfigDtoModeSerializer : JsonConverter<AgentConfigDtoMode>
    {
        public override AgentConfigDtoMode Read(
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
            return new AgentConfigDtoMode(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            AgentConfigDtoMode value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override AgentConfigDtoMode ReadAsPropertyName(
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
            return new AgentConfigDtoMode(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            AgentConfigDtoMode value,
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
        public const string Default = "default";

        public const string Smart = "smart";
    }
}
