using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.Tests.Strategies;

public class TemperatureConversionStrategyTests
{
    private readonly TemperatureConversionStrategy _strategy;

    public TemperatureConversionStrategyTests()
    {
        _strategy = new TemperatureConversionStrategy();
    }

    [Fact]
    public void Convert_Celsius_To_Fahrenheit_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 100;

        // Act
        double result = _strategy.Convert(value, "Celsius", "Fahrenheit");

        // Assert
        Assert.Equal(212, result);
    }

    [Fact]
    public void Convert_Fahrenheit_To_Celsius_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 212;

        // Act
        double result = _strategy.Convert(value, "Fahrenheit", "Celsius");

        // Assert
        Assert.Equal(100, result);
    }

    [Fact]
    public void Convert_Celsius_To_Kelvin_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 100;

        // Act
        double result = _strategy.Convert(value, "Celsius", "Kelvin");

        // Assert
        Assert.Equal(373.15, result, 2);
    }

    [Fact]
    public void Convert_Kelvin_To_Celsius_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 373.15;

        // Act
        double result = _strategy.Convert(value, "Kelvin", "Celsius");

        // Assert
        Assert.Equal(100, result, 2);
    }

    [Fact]
    public void Convert_Celsius_To_Celsius_Should_Return_Same_Value()
    {
        // Arrange
        double value = 25;

        // Act
        double result = _strategy.Convert(value, "Celsius", "Celsius");

        // Assert
        Assert.Equal(25, result);
    }

    [Fact]
    public void Convert_LowerCase_Units_Should_Work()
    {
        // Arrange
        double value = 0;

        // Act
        double result = _strategy.Convert(value, "celsius", "fahrenheit");

        // Assert
        Assert.Equal(32, result);
    }
    [Fact]
    public void Convert_Invalid_Units_Should_Throw_Exception()
    {
        Assert.Throws<InvalidUnitException>(() =>
            _strategy.Convert(10, "Moon", "Celsius"));
    }

    [Theory]
    [InlineData(100, "Celsius", "Fahrenheit", 212)]
    [InlineData(212, "Fahrenheit", "Celsius", 100)]
    [InlineData(100, "Celsius", "Kelvin", 373.15)]
    [InlineData(373.15, "Kelvin", "Celsius", 100)]
    public void Convert_Temperature_Units_Should_Return_Correct_Result(
    double value,
    string fromUnit,
    string toUnit,
    double expected)
    {
        // Act
        double result = _strategy.Convert(value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expected, result, 2);
    }
}