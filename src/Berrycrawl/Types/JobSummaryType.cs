using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(JobSummaryType.JobSummaryTypeSerializer))]
[Serializable]
public readonly record struct JobSummaryType : IStringEnum
{
    public static readonly JobSummaryType Crawl = new(Values.Crawl);

    public static readonly JobSummaryType Extract = new(Values.Extract);

    public JobSummaryType(string value)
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
    public static JobSummaryType FromCustom(string value)
    {
        return new JobSummaryType(value);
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

    public static bool operator ==(JobSummaryType value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(JobSummaryType value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(JobSummaryType value) => value.Value;

    public static explicit operator JobSummaryType(string value) => new(value);

    internal class JobSummaryTypeSerializer : JsonConverter<JobSummaryType>
    {
        public override JobSummaryType Read(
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
            return new JobSummaryType(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            JobSummaryType value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override JobSummaryType ReadAsPropertyName(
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
            return new JobSummaryType(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            JobSummaryType value,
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
