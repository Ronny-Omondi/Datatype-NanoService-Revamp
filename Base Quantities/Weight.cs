using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.Serialization;
using System.Security.AccessControl;
using System.Text.Json.Serialization;
using DatatypeLibrary.Serialization;

namespace DatatypeLibrary.Base_Quantities;
/// <summary>
/// Represents Weight, in Kilogram,as a decimal number
/// </summary>
[JsonConverter(typeof(WeightJsonConvert))]
public readonly struct Weight : IComparable<Weight>, IEquatable<Weight>, IEqualityOperators<Weight, Weight, bool>
{
    /// <summary>
    /// Represents SI unit of weight
    /// </summary>
    public readonly decimal Kilogram;
    public Weight(decimal value)
    {
        if (value < 0)
            throw new ArgumentOutOfRangeException("Kilogram cannot be zero");
        Kilogram = value;
    }

    //Implicit conversion of datatype
    public static implicit operator Weight(decimal value) => new(value);
    //Explicit conversion
    public static explicit operator decimal(Weight weight) => weight.Kilogram;

    //1kg = 10hg
    private const decimal Hectogram = 10;
    //1kg = 1000g
    private const decimal Gram = 1000;
    //1kg = 100000cg
    private const decimal Centigram = 100000;
    //1kg = 1000000 mg
    private const decimal Milligram = 1000000;
    // 1kg = 1000000000μg
    private const decimal Microgram = 1000000000;
    //1kg = 0.001t
    private const decimal Ton = 0.001m;
    //1kg = 5000ct
    private const decimal Carat = 5000;
    //1kg = 2.2046lb
    private const decimal Pound = 2.2046m;
    //1kg = 35.274oz
    private const decimal Ounce = 35.274m;
    //1kg = 15432.3584gr
    private const decimal Grain = 15432.3584m;
    //1kg = 0.1575Stones
    private const decimal Stone = 0.1575m;
    //long tons
    //short tons
    //Hundred weights
    public int CompareTo(Weight other) => Kilogram.CompareTo(other.Kilogram);
    public bool Equals(Weight other) => Kilogram.Equals(other.Kilogram);
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Weight other && Equals(other);
    public override int GetHashCode() => Kilogram.GetHashCode();
    public override string ToString() => $"{Kilogram}kg";

    //operator overloading
    //comparison operators
    public static bool operator ==(Weight left, Weight right) => left.Kilogram == right.Kilogram;

    public static bool operator !=(Weight left, Weight right) => left.Kilogram != right.Kilogram;

    public static bool operator >(Weight left, Weight right) => left.Kilogram > right.Kilogram;

    public static bool operator <(Weight left, Weight right) => left.Kilogram < right.Kilogram;

    public static bool operator >=(Weight left, Weight right) => left.Kilogram >= right.Kilogram;

    public static bool operator <=(Weight left, Weight right) => left.Kilogram <= right.Kilogram;

    //arithmetic operators
    public static Weight operator +(Weight left, Weight right) => new(left.Kilogram + right.Kilogram);

    public static Weight operator -(Weight left, Weight right)
    {
        if (right.Kilogram > left.Kilogram)
        {
            throw new InvalidOperationException("Result cannot be negative");
        }
        return new(left.Kilogram - right.Kilogram);
    }

    //scalar division 
    public static Weight operator /(Weight weight, decimal scalar)
    {
        if (scalar == 0)
            throw new DivideByZeroException("You cannot divide by zero");
        return new(weight.Kilogram / scalar);
    }
    //Scalar multiplication
    public static Weight operator *(Weight left, decimal scalar) => left.Kilogram * scalar;

    public static Weight operator *(decimal scalar, Weight weight) => scalar * weight.Kilogram;

    //Ratio
    public static decimal operator /(Weight left, Weight right)
    {
        if (right.Kilogram == 0)
            throw new DivideByZeroException("You cannot divide by zero");
        return left.Kilogram / right.Kilogram;
    }

    //conversions
    /// <summary>
    /// Convert from hectogram to kilogram
    /// </summary>
    /// <param name="value">Represents hectogram value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromHectogram(decimal value) => new(value / Hectogram);

    /// <summary>
    /// Convert from gram to kilogram
    /// </summary>
    /// <param name="value">Represents gram value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromGram(decimal value) => new(value / Gram);

    /// <summary>
    /// Convert from centigram to kilogram
    /// </summary>
    /// <param name="value">Represents centigram value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromCentigram(decimal value) => new(value / Centigram);

    /// <summary>
    /// Convert from milligram to kilogram
    /// </summary>
    /// <param name="value">Represents milligram value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromMilligram(decimal value) => new(value / Milligram);

    /// <summary>
    /// Convert from microgram to Kilogram
    /// </summary>
    /// <param name="value">Represents microgram value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromMicrogram(decimal value) => new(value / Microgram);

    /// <summary>
    /// Convert from ton to kilogram
    /// </summary>
    /// <param name="value">Represents ton value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromTon(decimal value) => new(value / Ton);

    /// <summary>
    /// Convert from carat to kilogram
    /// </summary>
    /// <param name="value">Represents carat value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromCarat(decimal value) => new(value / Carat);

    /// <summary>
    /// Convert from Pound to Kilogram
    /// </summary>
    /// <param name="value">Represents pound value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromPound(decimal value) => new(value / Pound);

    /// <summary>
    /// Convert from ounce to Kilogram
    /// </summary>
    /// <param name="value">Represents ounce value</param>
    /// <returns>Returns Kilogram</returns>
    public static Weight ConvertFromOunce(decimal value) => new(value / Ounce);

    /// <summary>
    /// Convert from Grain to kilogram
    /// </summary>
    /// <param name="value">Represents grain value</param>
    /// <returns>Returns Kilogram</returns>
    public static Weight ConvertFromGrain(decimal value) => new(value / Grain);

    /// <summary>
    /// Convert from Stone to kilogram
    /// </summary>
    /// <param name="value">Represents stone value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromStone(decimal value) => new(value / Stone);

    /// <summary>
    /// Convert from kilogram to kilogram
    /// </summary>
    /// <param name="value">Represents kilogram value</param>
    /// <returns>Returns kilogram</returns>
    public static Weight ConvertFromKilogram(decimal value) => new(value);

    /// <summary>
    /// Convert kilogram to hectogram
    /// </summary>
    public decimal ToHectogram => Kilogram * Hectogram;

    /// <summary>
    /// Convert kilogram to gram
    /// </summary>
    public decimal ToGram => Kilogram * Gram;

    /// <summary>
    /// Convert kilogram to centigram
    /// </summary>
    public decimal ToCentigram => Kilogram * Centigram;

    /// <summary>
    /// Convert kilogram to milligram
    /// </summary>
    public decimal ToMilligram => Kilogram * Milligram;

    /// <summary>
    /// Convert kilogram to microgram
    /// </summary>
    public decimal ToMicrogram => Kilogram * Microgram;

    /// <summary>
    /// Convert kilogram to tonne
    /// </summary>
    public decimal ToTonne => Kilogram * Ton;

    /// <summary>
    /// Convert kilogram to Carat
    /// </summary>
    public decimal ToCarat => Kilogram * Carat;

    /// <summary>
    /// Convert kilogram to pound
    /// </summary>
    public decimal ToPound => Kilogram * Pound;

    /// <summary>
    /// Convert kilogram to ounce
    /// </summary>
    public decimal ToOunce => Kilogram * Ounce;

    /// <summary>
    /// Convert kilogram to grain
    /// </summary>
    public decimal ToGrain => Kilogram * Grain;

    /// <summary>
    /// Convert kilogram to stone
    /// </summary>
    public decimal ToStone => Kilogram * Stone;

    /// <summary>
    /// Convert kilogram to kilogram
    /// </summary>
    public decimal ToKilogram => Kilogram;
}
