using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(ListJobsRequestStatus.ListJobsRequestStatusSerializer))]
[Serializable]
public readonly record struct ListJobsRequestStatus : IStringEnum
{
    public static readonly ListJobsRequestStatus Pending = new(Values.Pending);

    public static readonly ListJobsRequestStatus Running = new(Values.Running);

    public static readonly ListJobsRequestStatus Completed = new(Values.Completed);

    public static readonly ListJobsRequestStatus Failed = new(Values.Failed);

    public static readonly ListJobsRequestStatus Cancelled = new(Values.Cancelled);

    public ListJobsRequestStatus(string value)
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
    public static ListJobsRequestStatus FromCustom(string value)
    {
        return new ListJobsRequestStatus(value);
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

    public static bool operator ==(ListJobsRequestStatus value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(ListJobsRequestStatus value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(ListJobsRequestStatus value) => value.Value;

    public static explicit operator ListJobsRequestStatus(string value) => new(value);

    internal class ListJobsRequestStatusSerializer : JsonConverter<ListJobsRequestStatus>
    {
        public override ListJobsRequestStatus Read(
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
            return new ListJobsRequestStatus(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            ListJobsRequestStatus value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override ListJobsRequestStatus ReadAsPropertyName(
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
            return new ListJobsRequestStatus(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            ListJobsRequestStatus value,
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
        public const string Pending = "PENDING";

        public const string Running = "RUNNING";

        public const string Completed = "COMPLETED";

        public const string Failed = "FAILED";

        public const string Cancelled = "CANCELLED";
    }
}
