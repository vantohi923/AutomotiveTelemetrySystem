using System.Collections.Generic;

namespace TelemetryCore.Ecu
{
    /// <summary>
    /// A named value stored in the ECU memory, starting at StartAddress and taking Length bytes.
    /// The object is immutable: to change something we create a new parameter,
    /// so every change has to go through the validation in EcuParameterService.
    /// </summary>
    public abstract class EcuParameter
    {
        protected EcuParameter(string name, uint startAddress, int length, string value)
        {
            Name = (name ?? string.Empty).Trim();
            StartAddress = startAddress;
            Length = length;
            Value = (value ?? string.Empty).Trim();
        }

        public string Name { get; }

        public uint StartAddress { get; }

        /// <summary>Size in bytes.</summary>
        public int Length { get; }

        /// <summary>The value as text, exactly as the user or the file provided it.</summary>
        public string Value { get; }

        /// <summary>
        /// Last byte used by the parameter. It is a long because
        /// StartAddress + Length can be bigger than the maximum uint.
        /// </summary>
        public long EndAddress
        {
            get { return (long)StartAddress + Length - 1; }
        }

        public abstract ParameterType Type { get; }

        /// <summary>Each parameter type has its own rules for Value and Length.</summary>
        public abstract IEnumerable<string> GetValueErrors();
    }
}
