using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelemetryCore
{
    public class TelemetryProcessor : ITelemetryProcessor
    {
        public string EvaluateRisk(double distance, double speed)
        {
            if (speed <= 0) return "Idle";
            if (distance < 5.0 && speed > 30.0) return "EmergencyBrake";
            if (distance < 15.0 && speed > 50.0) return "Warning";
            return "Safe";
        }

        public List<SensorTelemetry> ProcessRawData(List<SensorTelemetry> rawData)
        {
            if (rawData == null)
            {
                throw new ArgumentNullException(nameof(rawData), "Input telemetry list cannot be null.");
            }

            foreach (var item in rawData)
            {
                item.WarningLevel = EvaluateRisk(item.DistanceMeters, item.SpeedKmph);
            }

            return rawData;
        }
    }
}
