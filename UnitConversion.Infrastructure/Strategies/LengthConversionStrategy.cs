using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Infrastructure.Strategies;

public class LengthConversionStrategy : IConversionStrategy
{
    public ConversionCategory Category
        => ConversionCategory.Length;

    public double Convert(
        double value,
        string fromUnit,
        string toUnit)
    {
        fromUnit = fromUnit.Trim();
        toUnit = toUnit.Trim();
        if (!_lengthFactors.ContainsKey(fromUnit))
        {
            throw new InvalidUnitException($"Invalid From Unit: {fromUnit}");
        }

        if (!_lengthFactors.ContainsKey(toUnit))
        {
            throw new InvalidUnitException($"Invalid To Unit: {toUnit}");
        }

        double baseValue = value * _lengthFactors[fromUnit];

        double result = baseValue / _lengthFactors[toUnit];

        return result;
    }

    private readonly Dictionary<string, double> _lengthFactors =
        new(StringComparer.OrdinalIgnoreCase)
        {
           { "Meter", 1 },
           { "Kilometer", 1000 },
           { "Centimeter", 0.01 },
           { "Millimeter", 0.001 },
           { "Feet", 0.3048 },
           { "Inch", 0.0254 },
           { "Yard", 0.9144 },
           { "Mile", 1609.34 }
        };
}