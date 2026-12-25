using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using LiveCharts;
using LiveCharts.Wpf;
using TelemetryCore;

namespace AutomotiveTelemetryUI
{
    /// <summary>Telemetry tab: loads a CSV log, evaluates the risk and draws the chart.</summary>
    public partial class TelemetryControl : UserControl
    {
        private readonly ITelemetryProcessor _processor = new TelemetryProcessor();
        private List<SensorTelemetry> _telemetryData = new List<SensorTelemetry>();

        public TelemetryControl()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            chart.AxisX.Add(new Axis { Title = "Time (seconds)" });
            chart.AxisY.Add(new Axis { Title = "Distance / Speed", LabelFormatter = value => value.ToString("N1") });
            chart.LegendLocation = LegendLocation.Right;

            _telemetryData = new List<SensorTelemetry>
            {
                new SensorTelemetry { TimestampSeconds = 1, DistanceMeters = 35.0, SpeedKmph = 50.0 },
                new SensorTelemetry { TimestampSeconds = 2, DistanceMeters = 22.0, SpeedKmph = 52.0 },
                new SensorTelemetry { TimestampSeconds = 3, DistanceMeters = 14.0, SpeedKmph = 55.0 },
                new SensorTelemetry { TimestampSeconds = 4, DistanceMeters = 8.0, SpeedKmph = 48.0 },
                new SensorTelemetry { TimestampSeconds = 5, DistanceMeters = 3.5, SpeedKmph = 40.0 },
                new SensorTelemetry { TimestampSeconds = 6, DistanceMeters = 0.5, SpeedKmph = 0.0 }
            };
            telemetryGrid.DataSource = _telemetryData;
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            _telemetryData = _processor.ProcessRawData(_telemetryData);
            telemetryGrid.Refresh();

            chart.AxisX[0].Labels = _telemetryData.Select(x => x.TimestampSeconds.ToString()).ToList();
            chart.Series = new SeriesCollection
            {
                new LineSeries
                {
                    Title = "Speed (km/h)",
                    Values = new ChartValues<double>(_telemetryData.Select(x => x.SpeedKmph))
                },
                new LineSeries
                {
                    Title = "Distance (m)",
                    Values = new ChartValues<double>(_telemetryData.Select(x => x.DistanceMeters))
                }
            };
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    _telemetryData = CsvTelemetryReader.ParseCsv(File.ReadAllText(dialog.FileName));
                    telemetryGrid.DataSource = _telemetryData;
                    chart.Series = new SeriesCollection();
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException
                    || ex is FormatException || ex is OverflowException || ex is ArgumentException)
                {
                    MessageBox.Show(this, "The CSV file could not be loaded:\n" + ex.Message, "Import failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
