using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ActionDtoType.ActionDtoTypeSerializer))]
[Serializable]
public readonly record struct ActionDtoType : IStringEnum
{
    public static readonly ActionDtoType Wait = new(Values.Wait);

    public static readonly ActionDtoType Click = new(Values.Click);

    public static readonly ActionDtoType Write = new(Values.Write);

    public static readonly ActionDtoType Press = new(Values.Press);

    public static readonly ActionDtoType Scroll = new(Values.Scroll);

    public static readonly ActionDtoType Scrape = new(Values.Scrape);

    public static readonly ActionDtoType Screenshot = new(Values.Screenshot);

    public static readonly ActionDtoType Pdf = new(Values.Pdf);

    public ActionDtoType(string value)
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
    public static ActionDtoType FromCustom(string value)
    {
        return new ActionDtoType(value);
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

    public static bool operator ==(ActionDtoType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ActionDtoType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ActionDtoType value) => value.Value;

    public static explicit operator ActionDtoType(string value) => new(value);

    internal class ActionDtoTypeSerializer : JsonConverter<ActionDtoType>
    {
        public override ActionDtoType Read(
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
            return new ActionDtoType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ActionDtoType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ActionDtoType ReadAsPropertyName(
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
            return new ActionDtoType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ActionDtoType value,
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
        public const string Wait = "wait";

        public const string Click = "click";

        public const string Write = "write";

        public const string Press = "press";

        public const string Scroll = "scroll";

        public const string Scrape = "scrape";

        public const string Screenshot = "screenshot";

        public const string Pdf = "pdf";
    }
}
