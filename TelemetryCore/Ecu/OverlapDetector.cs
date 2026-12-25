using System;

namespace TelemetryCore.Ecu
{
    public static class OverlapDetector
    {
        /// <summary>
        /// Two parameters overlap when they share at least one byte of memory:
        /// each one starts before (or exactly where) the other one ends.
        /// </summary>
        public static bool AreOverlapping(EcuParameter first, EcuParameter second)
        {
            if (first == null) throw new ArgumentNullException(nameof(first));
            if (second == null) throw new ArgumentNullException(nameof(second));

            return first.StartAddress <= second.EndAddress
                && second.StartAddress <= first.EndAddress;
        }
    }
}
