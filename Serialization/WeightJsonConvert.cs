using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using DatatypeLibrary.Base_Quantities;

namespace DatatypeLibrary.Serialization;

public class WeightJsonConvert : JsonConverter<Weight>
{
    public override Weight Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var value = reader.GetDecimal();
        return new Weight(value);
    }

    public override void Write(Utf8JsonWriter writer, Weight value, JsonSerializerOptions options)
    {
        writer.WriteNumberValue(value.Kilogram);
    }
}
