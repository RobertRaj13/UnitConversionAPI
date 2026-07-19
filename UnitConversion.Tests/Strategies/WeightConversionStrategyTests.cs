using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.Tests.Strategies;

public class WeightConversionStrategyTests
{
    private readonly WeightConversionStrategy _strategy;

    public WeightConversionStrategyTests()
    {
        _strategy = new WeightConversionStrategy();
    }

    [Fact]
    public void Convert_Kilogram_To_Pound_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 1;

        // Act
        double result = _strategy.Convert(value, "Kilogram", "Pound");

        // Assert
        Assert.Equal(2.20462, result, 4);
    }

    [Fact]
    public void Convert_Pound_To_Kilogram_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 2.20462;

        // Act
        double result = _strategy.Convert(value, "Pound", "Kilogram");

        // Assert
        Assert.Equal(1, result, 4);
    }

    [Fact]
    public void Convert_Kilogram_To_Kilogram_Should_Return_Same_Value()
    {
        // Arrange
        double value = 25;

        // Act
        double result = _strategy.Convert(value, "Kilogram", "Kilogram");

        // Assert
        Assert.Equal(25, result);
    }

    [Fact]
    public void Convert_LowerCase_Units_Should_Work()
    {
        // Arrange
        double value = 10;

        // Act
        double result = _strategy.Convert(value, "kilogram", "pound");

        // Assert
        Assert.Equal(22.0462, result, 4);
    }

    [Fact]
    public void Convert_Invalid_FromUnit_Should_Throw_Exception()
    {
        // Arrange
        double value = 10;

        // Act & Assert
        Assert.Throws<InvalidUnitException>(() =>
            _strategy.Convert(value, "Stone", "Pound"));
    }

    [Theory]
    [InlineData(1, "Kilogram", "Pound", 2.20462)]
    [InlineData(2.20462, "Pound", "Kilogram", 1)]
    [InlineData(5, "Kilogram", "Kilogram", 5)]
    public void Convert_Weight_Units_Should_Return_Correct_Result(
    double value,
    string fromUnit,
    string toUnit,
    double expected)
    {
        // Act
        double result = _strategy.Convert(value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expected, result, 4);
    }
}