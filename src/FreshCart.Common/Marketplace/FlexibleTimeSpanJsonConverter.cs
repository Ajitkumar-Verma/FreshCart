using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FreshCart.Common.Marketplace;

/// <summary>Reads time values such as 09:00 or 09:00:00 and writes the standard TimeSpan form.</summary>
public sealed class FlexibleTimeSpanJsonConverter : JsonConverter<TimeSpan>
{
    public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String &&
            TimeSpan.TryParse(reader.GetString(), CultureInfo.InvariantCulture, out var value))
            return value;

        throw new JsonException("Time values must use HH:mm or HH:mm:ss format.");
    }

    public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("c", CultureInfo.InvariantCulture));
    }
}
