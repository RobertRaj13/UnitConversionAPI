using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Application.DTOs;
using UnitConversion.Application.Interfaces;
using UnitConversion.Domain.Models;


namespace UnitConversion.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _conversionService;

    private readonly IValidator<ConvertRequestDto> _validator;

    public ConversionController(
        IConversionService conversionService, IValidator<ConvertRequestDto> validator)
    {
        _conversionService = conversionService;
        _validator = validator;
    }

    [HttpPost]
    public async Task<ActionResult<ConvertResponseDto>> Convert(
    [FromBody] ConvertRequestDto request)
    {
        var validationResult = await _validator.ValidateAsync(request);

        if (!validationResult.IsValid)
        {
            return BadRequest(validationResult.Errors);
        }
        var domainRequest = new ConversionRequest
        {
            Value = request.Value,
            FromUnit = request.FromUnit,
            ToUnit = request.ToUnit,
            Category = request.Category
        };

        var result =
            _conversionService.Convert(domainRequest);
        var response = new ConvertResponseDto
        {
            Result = result.Result,
            Unit = result.Unit
        };

        return Ok(response);
    }
}