using System;
using System.Collections.Generic;

namespace TelemetryCore.Ecu
{
    /// <summary>Checks a parameter before it is added or edited.</summary>
    public class ParameterValidator
    {
        /// <param name="parameter">The new or edited parameter.</param>
        /// <param name="others">
        /// The other stored parameters. When editing, the old version must not be in this list,
        /// otherwise the parameter would overlap with itself.
        /// </param>
        /// <returns>All the problems found; an empty list means the parameter is valid.</returns>
        public List<string> Validate(EcuParameter parameter, IEnumerable<EcuParameter> others)
        {
            if (parameter == null) throw new ArgumentNullException(nameof(parameter));
            if (others == null) throw new ArgumentNullException(nameof(others));

            var errors = new List<string>();

            if (parameter.Name.Length == 0)
            {
                errors.Add("Name is required.");
            }
            else if (parameter.Name.IndexOfAny(new[] { '=', ';', '#', '\r', '\n' }) >= 0)
            {
                // These characters have a special meaning in the import file.
                errors.Add("Name cannot contain '=', ';', '#' or line breaks.");
            }

            if (parameter.Value.Length == 0)
            {
                errors.Add("Value is required.");
            }

            if (parameter.Length <= 0)
            {
                errors.Add("Length must be at least 1 byte.");
                return errors; // The checks below make no sense without a valid length.
            }

            if (parameter.EndAddress > uint.MaxValue)
            {
                errors.Add("The parameter goes past the end of the 32-bit address space (0xFFFFFFFF).");
            }

            if (parameter.Value.Length > 0)
            {
                errors.AddRange(parameter.GetValueErrors());
            }

            foreach (EcuParameter other in others)
            {
                if (string.Equals(parameter.Name, other.Name, StringComparison.OrdinalIgnoreCase))
                {
                    errors.Add($"A parameter named '{other.Name}' already exists.");
                }

                if (OverlapDetector.AreOverlapping(parameter, other))
                {
                    errors.Add($"Memory overlap with '{other.Name}' (0x{other.StartAddress:X8} - 0x{other.EndAddress:X8}).");
                }
            }

            return errors;
        }
    }
}
