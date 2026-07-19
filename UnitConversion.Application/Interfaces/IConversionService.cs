using System;
using System.Collections.Generic;
using System.Text;
using UnitConversion.Application.DTOs;
using UnitConversion.Domain.Models;

namespace UnitConversion.Application.Interfaces
{
    public interface IConversionService
    {
        ConversionResult Convert(ConversionRequest request);
    }
}
