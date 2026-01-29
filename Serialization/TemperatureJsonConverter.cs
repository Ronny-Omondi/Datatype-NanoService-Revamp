using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DatatypeLibrary.Base_Quantities;

namespace DatatypeLibrary.Serialization;

public class TemperatureJsonConverter : JsonConverter<Temperature>
{
    public override Temperature Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return new (reader.GetDecimal());
    }

    public override void Write(Utf8JsonWriter writer, Temperature value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Kelvin);
    }
}
