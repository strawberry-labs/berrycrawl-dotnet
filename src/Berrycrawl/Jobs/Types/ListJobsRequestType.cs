using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ListJobsRequestType.ListJobsRequestTypeSerializer))]
[Serializable]
public readonly record struct ListJobsRequestType : IStringEnum
{
    public static readonly ListJobsRequestType Crawl = new(Values.Crawl);

    public static readonly ListJobsRequestType Extract = new(Values.Extract);

    public ListJobsRequestType(string value)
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
    public static ListJobsRequestType FromCustom(string value)
    {
        return new ListJobsRequestType(value);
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

    public static bool operator ==(ListJobsRequestType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListJobsRequestType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListJobsRequestType value) => value.Value;

    public static explicit operator ListJobsRequestType(string value) => new(value);

    internal class ListJobsRequestTypeSerializer : JsonConverter<ListJobsRequestType>
    {
        public override ListJobsRequestType Read(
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
            return new ListJobsRequestType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListJobsRequestType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListJobsRequestType ReadAsPropertyName(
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
            return new ListJobsRequestType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListJobsRequestType value,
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
        public const string Crawl = "crawl";

        public const string Extract = "extract";
    }
}
