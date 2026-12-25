using System.Collections.Generic;
using System.Linq;

namespace TelemetryCore.Ecu
{
    /// <summary>Text value, one byte per character (ASCII).</summary>
    public class StringParameter : EcuParameter
    {
        public StringParameter(string name, uint startAddress, int length, string value)
            : base(name, startAddress, length, value)
        {
        }

        public override ParameterType Type
        {
            get { return ParameterType.String; }
        }

        public override IEnumerable<string> GetValueErrors()
        {
            if (Value.Any(c => c < 32 || c > 126))
            {
                yield return "Value can contain only printable ASCII characters.";
            }

            if (Value.Length > Length)
            {
                yield return $"Value needs {Value.Length} bytes, but the parameter has only {Length}.";
            }
        }
    }
}
