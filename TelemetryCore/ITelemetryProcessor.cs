using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelemetryCore
{
    public interface ITelemetryProcessor
    {
        string EvaluateRisk(double distance, double speed);
        List<SensorTelemetry> ProcessRawData(List<SensorTelemetry> rawData);
    }
}
