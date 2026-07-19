using FluentValidation;
using UnitConversion.Application.DTOs;

namespace UnitConversion.Application.Validators;

public class ConvertRequestValidator
    : AbstractValidator<ConvertRequestDto>
{
    public ConvertRequestValidator()
    {


        RuleFor(x => x.Value).GreaterThan(0).WithMessage("Value must be greater than zero.");

        RuleFor(x => x.FromUnit).NotEmpty().WithMessage("FromUnit is required.");

        RuleFor(x => x.ToUnit).NotEmpty().WithMessage("ToUnit is required.");

        RuleFor(x => x.Category).IsInEnum().WithMessage("Invalid conversion category.");
    }
}