using System;
using DatatypeLibrary.Base_Quantities;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace DatatypeLibrary.ValueConverter;

public class LengthValueConverter:ValueConverter<Length,decimal>
{
    public LengthValueConverter():base(
        v=>v.meter,
        v=>new Length(v)
    )
    {
        
    }
}
