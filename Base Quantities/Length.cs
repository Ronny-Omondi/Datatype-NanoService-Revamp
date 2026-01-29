using System;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection.Metadata;
using System.Text.Json.Serialization;
using DatatypeLibrary.Enumerations;
using DatatypeLibrary.Serialization;

namespace DatatypeLibrary.Base_Quantities;

/// <summary>
/// Represents Length, in meters,as a decimal number
/// </summary>
// [Serializable]
[JsonConverter(typeof(LengthJsonConverter))]
public readonly struct Length :
                            IEquatable<Length>,
                            IComparable<Length>,
                            // IComparable,
                            IAdditionOperators<Length, Length, Length>,
                            ISubtractionOperators<Length, Length, Length>,
                            // IMultiplyOperators<Length, Length, Length>,
                            IDivisionOperators<Length, Length, decimal>,
                            IEqualityOperators<Length, Length, bool>
{
    /// <summary>
    /// Represents the SI unit for length
    /// </summary>
    public readonly decimal meter;
    // public decimal Meter => meter;
    // public readonly string unit{get;}

    //1 cm = 0.01 meter
    private const decimal Centimeter = 0.01m;
    //1 foot = 0.3048 meter
    private const decimal Foot = 0.3048m;
    //1 inch = 0.0254 meter
    private const decimal Inch = 0.0254m;
    //1 kilometer = 1000 meter
    private const decimal Kilometer = 1000;
    //1 micrometer = 1e-6 meter
    private const decimal Micrometer = 0.000001m;
    //1 mile = 1609.34 meter
    private const decimal Mile = 1609.34m;
    //1 millimeter = 0.001 meter
    private const decimal Millimeter = 0.001m;
    //1 yard = 0.9144 meter
    private const decimal Yard = 0.9144m;

    public Length(decimal meterValue)
    {
        if (meterValue < 0)
            throw new ArgumentOutOfRangeException("Length cannot be negative or zero");

        meter = meterValue;
    }

    //Implicit casting
    public static implicit operator Length(decimal value) => new Length(value);

    //Explicit casting
    public static explicit operator decimal(Length length) => new decimal((double)length.meter);
    public int CompareTo(Length other) => meter.CompareTo(other.meter);
    // public int CompareTo(object? obj)
    // {
    //     return 
    // }

    public bool Equals(Length other) => meter.Equals(other.meter);
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Length other && Equals(other);
    public override int GetHashCode() => meter.GetHashCode();
    public override string ToString() => $"{meter}m";
    //Operators
    //Arithmetic operators
    public static Length operator +(Length left, Length right) => new Length(left.meter + right.meter);

    public static Length operator -(Length left, Length right)
    {
        if (right.meter > left.meter)
            throw new InvalidOperationException("Result cannot be negative");
        return new(left.meter - right.meter);
    }

    // public static Length operator *(Length left, Length right)//returns area
    // {
    //     return new Length(left.meter * right.meter);
    // }

    //Scalar multiplication
    public static Length operator *(Length length, decimal scalar) => length.meter * scalar;

    public static Length operator *(decimal scalar, Length length) => scalar * length.meter;

    //Scalar division
    public static Length operator /(Length length, decimal scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("You cannot divide by zero");
        return length.meter / scalar;
    }

    public static decimal operator /(Length left, Length right)
    {
        if (right.meter == 0)
            throw new DivideByZeroException("You cannot divide by zero");
        return left.meter / right.meter;
    }

    //Unary operator
    // public static Length operator -(Length length) => new(-length.meter);

    //comparison operators
    public static bool operator ==(Length left, Length right) => left.meter == right.meter;

    public static bool operator !=(Length left, Length right) => left.meter != right.meter;

    public static bool operator >(Length left, Length right) => left.meter > right.meter;

    public static bool operator <(Length left, Length right) => left.meter < right.meter;

    public static bool operator >=(Length left, Length right) => left.meter >= right.meter;

    public static bool operator <=(Length left, Length right) => left.meter <= right.meter;

    //conversions
    /// <summary>
    /// Convert from centimete to Meter
    /// </summary>
    /// <param name="value">Represents centimeter value</param>
    /// <returns>Returns Meter</returns>
    public static Length ConvertFromCentimeter(decimal value) => new Length(value * Centimeter);

    /// <summary>
    /// Convert from feet to Meter
    /// </summary>
    /// <param name="value">Represents feet value</param>
    /// <returns>Returns Meter</returns>
    public static Length ConvertFromFeet(decimal value) => new Length(value * Foot);

    // public static Length ConvertToDecimeter(){throw new NotImplementedException();}

    // public static Length ConvertToHectometer(){throw new NotImplementedException();}

    /// <summary>
    /// Convert from inches to meter
    /// </summary>
    /// <param name="value">Represents inch value</param>
    /// <returns>Returns meter</returns>
    public static Length ConvertFromInches(decimal value) => new Length(value * Inch);

    /// <summary>
    /// Convert from Kilometer to meter
    /// </summary>
    /// <param name="value">Represents kilometer value</param>
    /// <returns>Returns meter</returns>
    public static Length ConvertFromKilometer(decimal value) => new Length(value * Kilometer);

    /// <summary>
    /// Convert from meter to meter
    /// </summary>
    /// <param name="value">Represents meter value</param>
    /// <returns>Returns meter</returns>
    public static Length ConvertFromMeter(decimal value) => new(value);

    /// <summary>
    /// Convert from micrometer to meter
    /// </summary>
    /// <param name="value">Represents micrometer value</param>
    /// <returns>Retuns meter</returns>
    public static Length ConvertFromMicrometer(decimal value) => new(value * Micrometer);

    /// <summary>
    /// Convert from miles to meter
    /// </summary>
    /// <param name="value">Represents miles value</param>
    /// <returns>Returns meter</returns>
    public static Length ConvertFromMiles(decimal value) => new(value * Mile);

    /// <summary>
    /// Convert from millimeter to meter
    /// </summary>
    /// <param name="value">Represents millimeter value</param>
    /// <returns>Retuns meter</returns>
    public static Length ConvertFromMillimeter(decimal value) => new(value * Millimeter);

    /// <summary>
    /// Convert from yard to meter
    /// </summary>
    /// <param name="value">Represents yard value</param>
    /// <returns>Returns meter</returns>
    public static Length ConvertFromYard(decimal value) => new(value * Yard);

    // public static Length ConvertToPicometer(){throw new NotImplementedException();}

    // public static Length ConvertToNanometer(){throw new NotImplementedException();}

    /// <summary>
    /// Convert meter to kilometer
    /// </summary>
    public decimal ToKilometer => meter / Kilometer;

    /// <summary>
    /// Convert meter to inch
    /// </summary>
    public decimal ToInch => meter / Inch;

    /// <summary>
    /// Convert meter to meter
    /// </summary>
    public decimal Tometer => meter;

    /// <summary>
    /// Convert meter to micrometer
    /// </summary>
    public decimal ToMicrometer => meter / Micrometer;

    /// <summary>
    /// Convert meter to miles
    /// </summary>
    public decimal ToMiles => meter / Mile;

    /// <summary>
    /// Convert meter to millimeter
    /// </summary>
    public decimal ToMillimeter => meter / Millimeter;

    /// <summary>
    /// Convert meter to yard
    /// </summary>
    public decimal ToYard => meter / Yard;

    /// <summary>
    /// Convert meter to centimeter
    /// </summary>
    public decimal ToCentimeter => meter / Centimeter;

}
