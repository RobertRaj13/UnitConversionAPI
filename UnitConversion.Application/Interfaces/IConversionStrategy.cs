using System;
using System.Collections.Generic;
using System.Text;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Application.Interfaces
{
    public interface IConversionStrategy
    {
        ConversionCategory Category { get; }

        double Convert(
            double value,
            string fromUnit,
            string toUnit);
    }
}
