using System;
using DatatypeLibrary.Base_Quantities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DatatypeLibrary.ValueConverter;

public class WeightValueConverter:ValueConverter<Weight,decimal>
{
    public WeightValueConverter():base(
        v=>v.Kilogram,
        v=>new Weight(v)
    )
    {
        
    }
}
