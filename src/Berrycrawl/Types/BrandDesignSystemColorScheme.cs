using global::Berrycrawl.Core;
using global::System.Text.Json;
using global::System.Text.Json.Serialization;

namespace Berrycrawl;

[JsonConverter(typeof(BrandDesignSystemColorScheme.BrandDesignSystemColorSchemeSerializer))]
[Serializable]
public readonly record struct BrandDesignSystemColorScheme : IStringEnum
{
    public static readonly BrandDesignSystemColorScheme Light = new(Values.Light);

    public static readonly BrandDesignSystemColorScheme Dark = new(Values.Dark);

    public BrandDesignSystemColorScheme(string value)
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
    public static BrandDesignSystemColorScheme FromCustom(string value)
    {
        return new BrandDesignSystemColorScheme(value);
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

    public static bool operator ==(BrandDesignSystemColorScheme value1, string value2) =>
        value1.Value.Equals(value2);

    public static bool operator !=(BrandDesignSystemColorScheme value1, string value2) =>
        !value1.Value.Equals(value2);

    public static explicit operator string(BrandDesignSystemColorScheme value) => value.Value;

    public static explicit operator BrandDesignSystemColorScheme(string value) => new(value);

    internal class BrandDesignSystemColorSchemeSerializer
        : JsonConverter<BrandDesignSystemColorScheme>
    {
        public override BrandDesignSystemColorScheme Read(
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
            return new BrandDesignSystemColorScheme(stringValue);
        }

        public override void Write(
            Utf8JsonWriter writer,
            BrandDesignSystemColorScheme value,
            JsonSerializerOptions options
        )
        {
            writer.WriteStringValue(value.Value);
        }

        public override BrandDesignSystemColorScheme ReadAsPropertyName(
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
            return new BrandDesignSystemColorScheme(stringValue);
        }

        public override void WriteAsPropertyName(
            Utf8JsonWriter writer,
            BrandDesignSystemColorScheme value,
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
        public const string Light = "light";

        public const string Dark = "dark";
    }
}
