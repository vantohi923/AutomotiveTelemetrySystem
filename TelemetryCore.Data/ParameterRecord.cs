using TelemetryCore.Ecu;

namespace TelemetryCore.Data
{
    /// <summary>
    /// One row of the Parameters table. It is kept separate from EcuParameter on purpose:
    /// EcuParameter is immutable and has three subclasses, while a table row is simple and has setters.
    /// The repository converts between the two.
    /// </summary>
    public class ParameterRecord
    {
        public string Name { get; set; } = string.Empty;

        public uint StartAddress { get; set; }

        public int Length { get; set; }

        public string Value { get; set; } = string.Empty;

        public ParameterType Type { get; set; }
    }
}
