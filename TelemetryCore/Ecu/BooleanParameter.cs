using System.Collections.Generic;

namespace TelemetryCore.Ecu
{
    /// <summary>True/false value stored on one byte.</summary>
    public class BooleanParameter : EcuParameter
    {
        public BooleanParameter(string name, uint startAddress, int length, string value)
            : base(name, startAddress, length, value)
        {
        }

        public override ParameterType Type
        {
            get { return ParameterType.Boolean; }
        }

        public override IEnumerable<string> GetValueErrors()
        {
            if (Length != 1)
            {
                yield return "A boolean parameter must have a length of 1 byte.";
            }

            bool ignored;
            if (!bool.TryParse(Value, out ignored))
            {
                yield return $"'{Value}' is not a valid boolean. Use true or false.";
            }
        }
    }
}
