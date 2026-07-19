using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;

namespace UnitConversion.Infrastructure.Strategies;

public class WeightConversionStrategy : IConversionStrategy
{
    private readonly Dictionary<string, double> _weightFactors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "Kilogram", 1 },
            { "Gram", 0.001 },
            { "Milligram", 0.000001 },
            { "Pound", 0.453592 },
            { "Ounce", 0.0283495 }
        };

    public ConversionCategory Category => ConversionCategory.Weight;

    public double Convert(double value, string fromUnit, string toUnit)
    {
        fromUnit = fromUnit.Trim();
        toUnit = toUnit.Trim();
        if (!_weightFactors.ContainsKey(fromUnit))
            throw new InvalidUnitException($"Invalid From Unit: {fromUnit}");

        if (!_weightFactors.ContainsKey(toUnit))
            throw new InvalidUnitException($"Invalid To Unit: {toUnit}");

        double baseValue = value * _weightFactors[fromUnit];

        return baseValue / _weightFactors[toUnit];
    }
}