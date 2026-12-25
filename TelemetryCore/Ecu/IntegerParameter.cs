using System.Collections.Generic;
using System.Globalization;

namespace TelemetryCore.Ecu
{
    /// <summary>Signed whole number stored on 1, 2, 4 or 8 bytes.</summary>
    public class IntegerParameter : EcuParameter
    {
        public IntegerParameter(string name, uint startAddress, int length, string value)
            : base(name, startAddress, length, value)
        {
        }

        public override ParameterType Type
        {
            get { return ParameterType.Integer; }
        }

        public override IEnumerable<string> GetValueErrors()
        {
            if (Length != 1 && Length != 2 && Length != 4 && Length != 8)
            {
                yield return "An integer parameter must have a length of 1, 2, 4 or 8 bytes.";
                yield break;
            }

            long number;
            if (!long.TryParse(Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out number))
            {
                yield return $"'{Value}' is not a valid integer.";
                yield break;
            }

            // Example for 1 byte: max = 127, min = -128.
            long max = long.MaxValue >> (64 - Length * 8);
            long min = -max - 1;
            if (number < min || number > max)
            {
                yield return $"{number} does not fit in {Length} byte(s). Allowed range: {min} to {max}.";
            }
        }
    }
}
