using System;
using System.Globalization;

namespace TelemetryCore.Ecu
{
    public static class AddressParser
    {
        /// <summary>Accepts hexadecimal with the 0x prefix ("0x1000") or decimal ("4096").</summary>
        public static bool TryParse(string text, out uint address)
        {
            text = (text ?? string.Empty).Trim();

            if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            {
                return uint.TryParse(text.Substring(2), NumberStyles.AllowHexSpecifier,
                    CultureInfo.InvariantCulture, out address);
            }

            return uint.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out address);
        }
    }
}
