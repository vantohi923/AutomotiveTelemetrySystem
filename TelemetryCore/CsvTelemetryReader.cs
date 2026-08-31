using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TelemetryCore
{
    public static class CsvTelemetryReader
    {
        public static List<SensorTelemetry> ParseCsv(string csvContent)
        {
            if (string.IsNullOrWhiteSpace(csvContent))
            {
                throw new ArgumentException("CSV content is empty.", nameof(csvContent));
            }

            var telemetryList = new List<SensorTelemetry>();

            using (var reader = new StringReader(csvContent))
            {
                string line;
                bool isHeader = true;

                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // Ignoră header-ul dacă există
                    if (isHeader && (line.StartsWith("Timestamp") || line.StartsWith("Time")))
                    {
                        isHeader = false;
                        continue;
                    }
                    isHeader = false;

                    var parts = line.Split(',');
                    if (parts.Length >= 3)
                    {
                        var entry = new SensorTelemetry
                        {
                            TimestampSeconds = int.Parse(parts[0].Trim()),
                            DistanceMeters = double.Parse(parts[1].Trim(), CultureInfo.InvariantCulture),
                            SpeedKmph = double.Parse(parts[2].Trim(), CultureInfo.InvariantCulture)
                        };

                        telemetryList.Add(entry);
                    }
                }
            }

            return telemetryList;
        }
    }
}
