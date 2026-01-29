using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DatatypeLibrary.Base_Quantities;

namespace DatatypeLibrary.Serialization;

public class LengthJsonConverter : JsonConverter<Length>
{
    public override Length Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value=reader.GetDecimal();
        return new Length(value);
    }

    public override void Write(Utf8JsonWriter writer, Length value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.meter);
    }
}
