using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Models;

public class ConversionRequest
{
    public double Value { get; set; }

    public string FromUnit { get; set; } = string.Empty;

    public string ToUnit { get; set; } = string.Empty;

    public ConversionCategory Category { get; set; }
}