using System;

namespace TelemetryCore.Ecu
{
    /// <summary>The only place that knows which class belongs to which ParameterType.</summary>
    public static class EcuParameterFactory
    {
        public static EcuParameter Create(ParameterType type, string name, uint startAddress, int length, string value)
        {
            switch (type)
            {
                case ParameterType.String:
                    return new StringParameter(name, startAddress, length, value);
                case ParameterType.Integer:
                    return new IntegerParameter(name, startAddress, length, value);
                case ParameterType.Boolean:
                    return new BooleanParameter(name, startAddress, length, value);
                default:
                    throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown parameter type.");
            }
        }
    }
}
