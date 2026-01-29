using System;
using DatatypeLibrary.Base_Quantities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DatatypeLibrary.ValueConverter;

public class TemperatureValueConverter:ValueConverter<Temperature,decimal>
{
    public TemperatureValueConverter():base(
        t=>t.Kelvin,
        t=>new Temperature(t)
    )
    {
        
    }
}
