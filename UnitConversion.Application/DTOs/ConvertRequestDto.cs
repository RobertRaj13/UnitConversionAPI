using System;
using System.Collections.Generic;
using System.Text;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Application.DTOs
{
    /// <summary>
    /// Represents a unit conversion request.
    /// </summary>
    public class ConvertRequestDto
    {
        /// <summary>
        /// Value to convert.
        /// </summary>
        public double Value { get; set; }

        /// <summary>
        /// Source unit.
        /// </summary>
        public string FromUnit { get; set; } = string.Empty;

        /// <summary>
        /// Destination unit.
        /// </summary>
        public string ToUnit { get; set; } = string.Empty;

        /// <summary>
        /// Conversion category.
        /// </summary>
        public ConversionCategory Category { get; set; }
    }
}
