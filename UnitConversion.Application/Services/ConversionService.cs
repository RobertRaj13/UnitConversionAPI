using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UnitConversion.Application.Configuration;
namespace UnitConversion.Application.Services;

public class ConversionService : IConversionService
{
    private readonly IEnumerable<IConversionStrategy> _strategies;
    private readonly ILogger<ConversionService> _logger;
    private readonly ConversionSettings _settings;

    public ConversionService(
    IEnumerable<IConversionStrategy> strategies,
    ILogger<ConversionService> logger,
    IOptions<ConversionSettings> options)
    {
        _strategies = strategies;
        _logger = logger;
        _settings = options.Value;
    }

    public ConversionResult Convert(
        ConversionRequest request)
    {
        _logger.LogInformation( "Conversion started. Category: {Category}, From: {From}, To: {To}, Value: {Value}",
            request.Category,
            request.FromUnit,
            request.ToUnit,
            request.Value);
        var strategy =
        _strategies.FirstOrDefault(x =>
        x.Category == request.Category);

        _logger.LogInformation(
            "Strategy selected: {Strategy}",
            strategy?.GetType().Name);

        if (strategy == null)
        {
            _logger.LogWarning( "No strategy found for category {Category}",request.Category);
            throw new InvalidOperationException(
                $"No strategy found for category {request.Category}");
        }

        var result =
        strategy.Convert(
        request.Value,
        request.FromUnit,
        request.ToUnit);

        _logger.LogInformation("Conversion completed. Result: {Result}",result);
        return new ConversionResult
        {
            Result = Math.Round(result, _settings.DecimalPlaces),
            Unit = request.ToUnit
        };
    }
}