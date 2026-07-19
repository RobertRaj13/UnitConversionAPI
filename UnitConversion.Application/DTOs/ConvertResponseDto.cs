using System;
using System.Collections.Generic;
using System.Text;

namespace UnitConversion.Application.DTOs
{
    public class ConvertResponseDto
    {
        public double Result { get; set; }

        public string Unit { get; set; } = string.Empty;
    }
}
