using System;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Text.Json.Serialization;
using DatatypeLibrary.Serialization;

namespace DatatypeLibrary.Base_Quantities;

///<summary>
/// Represents temperature in Kelvin,as a decimal number
/// </summary>
[JsonConverter(typeof(TemperatureJsonConverter))]
public readonly struct Temperature : IComparable<Temperature>, IEquatable<Temperature>
{
    /// <summary>
    /// Represents SI unit of Temperature
    /// </summary>
    public readonly decimal Kelvin;

    public Temperature(decimal kelvinValue)
    {
        if (kelvinValue < 0)
            throw new ArgumentOutOfRangeException("Kelvin cannot be negative");
        Kelvin = kelvinValue;
    }

    public static implicit operator Temperature(decimal value) => new(value);
    public int CompareTo(Temperature other) => Kelvin.CompareTo(other.Kelvin);
    public bool Equals(Temperature other) => Kelvin.Equals(other.Kelvin);
    public override bool Equals([NotNullWhen(true)] object? obj) => obj is Temperature other && Equals(other);
    public override int GetHashCode() => Kelvin.GetHashCode();
    public override string ToString() => $"{Kelvin}K";

    //Operator overloading
    //comparison operator
    public static bool operator ==(Temperature left, Temperature right) => left.Kelvin == right.Kelvin;

    public static bool operator !=(Temperature left, Temperature right) => left.Kelvin != right.Kelvin;

    public static bool operator >(Temperature left, Temperature right) => left.Kelvin > right.Kelvin;

    public static bool operator <(Temperature left, Temperature right) => left.Kelvin < right.Kelvin;

    public static bool operator >=(Temperature left, Temperature right) => left.Kelvin >= right.Kelvin;

    public static bool operator <=(Temperature left, Temperature right) => left.Kelvin <= right.Kelvin;

    //Arithmetic conversion
    public static Temperature operator +(Temperature left, Temperature right) => new(left.Kelvin + right.Kelvin);

    public static Temperature operator -(Temperature left, Temperature right)
    {
        if (right.Kelvin > left.Kelvin)
            throw new InvalidOperationException("You cannot negative result");
        return new(left.Kelvin - right.Kelvin);
    }

    //scalar division
    public static decimal operator /(Temperature left, Temperature right)
    {
        if (right.Kelvin == 0)
            throw new DivideByZeroException("You cannot divide by zero");
        return left.Kelvin / right.Kelvin;
    }

    //conversion
    /// <summary>
    /// Convert from Kelvin to Kelvin
    /// </summary>
    /// <param name="value">Represents kelvin value</param>
    /// <returns>Returns kelvin</returns>
    public static Temperature ConvertFromKelvin(decimal value) => new(value);
    /// <summary>
    /// Convert from Celsius to kelvin
    /// </summary>
    /// <param name="value">Represents celsius value</param>
    /// <returns>Returns kelvin</returns>
    public static Temperature ConvertFromCelsius(decimal value) => new(value + 273.15m);
    /// <summary>
    /// Convert from Fahrenheit to Kelvin
    /// </summary>
    /// <param name="value">Represnets Fahrenheit value</param>
    /// <returns>Returns kelvin</returns>
    public static Temperature ConvertFromFahrenheit(decimal value) => new((value - 32) / 1.8m + 273.15m);
    /// <summary>
    /// Convert kelvin to Kelvin
    /// </summary>
    public decimal ToKelvin => Kelvin;
    /// <summary>
    /// Convert Kelvin to Fahrenheit
    /// </summary>
    public decimal ToFahrenheit => (Kelvin * 1.8m) - 459.67m;
    /// <summary>
    /// Convert Kelvin to Celsius
    /// </summary>
    public decimal ToCelsius => Kelvin - 273.15m;
}
