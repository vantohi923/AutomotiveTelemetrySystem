using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelemetryCore
{
    public class SensorTelemetry
    {
        public int TimestampSeconds { get; set; }
        public double DistanceMeters { get; set; }
        public double SpeedKmph { get; set; }
        public string WarningLevel { get; set; } = "Unknown";
    }
}
