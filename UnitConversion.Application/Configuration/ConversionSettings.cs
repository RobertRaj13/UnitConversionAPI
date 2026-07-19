namespace UnitConversion.Application.Configuration;

public class ConversionSettings
{
    public int DecimalPlaces { get; set; }

    public string DefaultLengthUnit { get; set; } = string.Empty;

    public string DefaultWeightUnit { get; set; } = string.Empty;

    public string DefaultTemperatureUnit { get; set; } = string.Empty;
}