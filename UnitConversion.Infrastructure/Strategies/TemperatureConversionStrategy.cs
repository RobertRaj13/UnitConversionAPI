using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Infrastructure.Strategies;

public class TemperatureConversionStrategy : IConversionStrategy
{
    public ConversionCategory Category
        => ConversionCategory.Temperature;

    //public double Convert(
    //    double value,
    //    string fromUnit,
    //    string toUnit)
    //{
    //    if (fromUnit == toUnit)
    //        return value;

    //    if (fromUnit == "Celsius" && toUnit == "Fahrenheit")
    //        return (value * 9 / 5) + 32;

    //    if (fromUnit == "Fahrenheit" && toUnit == "Celsius")
    //        return (value - 32) * 5 / 9;

    //    if (fromUnit == "Celsius" && toUnit == "Kelvin")
    //        return value + 273.15;

    //    if (fromUnit == "Kelvin" && toUnit == "Celsius")
    //        return value - 273.15;

    //    if (fromUnit == "Kelvin" && toUnit == "Fahrenheit")
    //        return (value - 273.15) * 9 / 5 + 32;

    //    if (fromUnit == "Fahrenheit" && toUnit == "Kelvin")
    //        return (value - 32) * 5 / 9 + 273.15;

    //    throw new InvalidUnitException("Unsupported temperature conversion.");
    //}

    public double Convert(
    double value,
    string fromUnit,
    string toUnit)
    {
        fromUnit = fromUnit.Trim();
        toUnit = toUnit.Trim();

        if (fromUnit.Equals(toUnit, StringComparison.OrdinalIgnoreCase))
            return value;

        return (fromUnit.ToLowerInvariant(), toUnit.ToLowerInvariant()) switch
        {
            ("celsius", "fahrenheit") => (value * 9 / 5) + 32,

            ("fahrenheit", "celsius") => (value - 32) * 5 / 9,

            ("celsius", "kelvin") => value + 273.15,

            ("kelvin", "celsius") => value - 273.15,

            ("kelvin", "fahrenheit") => (value - 273.15) * 9 / 5 + 32,

            ("fahrenheit", "kelvin") => (value - 32) * 5 / 9 + 273.15,

            _ => throw new InvalidUnitException("Unsupported temperature conversion.")
        };
    }
}