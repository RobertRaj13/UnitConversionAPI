using UnitConversion.Infrastructure.Strategies;
using UnitConversion.Domain.Exceptions;
namespace UnitConversion.Tests.Strategies;

public class LengthConversionStrategyTests
{
    private readonly LengthConversionStrategy _strategy;

    public LengthConversionStrategyTests()
    {
        _strategy = new LengthConversionStrategy();
    }

    [Fact]
    public void Convert_Meter_To_Feet_Should_Return_Correct_Value()
    {
        // Arrange
        double value = 1;

        // Act
        double result =
            _strategy.Convert(value, "Meter", "Feet");

        // Assert
        Assert.Equal(3.28084, result, 5);
    }

    [Fact]
    public void Convert_Meter_To_Meter_Should_Return_Same_Value()
    {
        // Arrange
        double value = 10;

        // Act
        double result =
            _strategy.Convert(value, "Meter", "Meter");

        // Assert
        Assert.Equal(10, result);
    }

    [Fact]
    public void Convert_LowerCase_Units_Should_Work()
    {
        // Arrange
        double value = 5;

        // Act
        double result =
            _strategy.Convert(value, "meter", "feet");

        // Assert
        Assert.Equal(16.4042, result, 4);
    }

    [Fact]
    public void Convert_Invalid_FromUnit_Should_Throw_Exception()
    {
        // Arrange
        double value = 10;

        // Act & Assert
        Assert.Throws<InvalidUnitException>(() =>
            _strategy.Convert(value, "Moon", "Feet"));
    }


    [Theory]
    [InlineData(1, "Meter", "Feet", 3.28084)]
    [InlineData(1000, "Meter", "Kilometer", 1)]
    [InlineData(1, "Kilometer", "Meter", 1000)]
    public void Convert_Length_Units_Should_Return_Correct_Result(
    double value,
    string fromUnit,
    string toUnit,
    double expected)
    {
        // Arrange
        // (Input comes from InlineData)

        // Act
        double result = _strategy.Convert(value, fromUnit, toUnit);

        // Assert
        Assert.Equal(expected, result, 4);
    }
}