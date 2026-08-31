using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using LiveCharts.Wpf;
using LiveCharts;
using TelemetryCore;

namespace AutomotiveTelemetryUI
{
    public partial class Form1 : Form
    {


        private readonly ITelemetryProcessor _processor;
        private List<SensorTelemetry> _telemetryData;

        public Form1()
        {
            InitializeComponent();
            _processor = new TelemetryProcessor();
            _telemetryData = new List<SensorTelemetry>();

            // Legături directe pentru evenimente:
            this.Load += Form1_Load;
            this.btnAnalyze.Click += btnAnalyze_Click;
            this.btnLoadCsv.Click += btnLoadCsv_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _telemetryData = new List<SensorTelemetry>
            {
                new SensorTelemetry { TimestampSeconds = 1, DistanceMeters = 35.0, SpeedKmph = 50.0 },
                new SensorTelemetry { TimestampSeconds = 2, DistanceMeters = 22.0, SpeedKmph = 52.0 },
                new SensorTelemetry { TimestampSeconds = 3, DistanceMeters = 14.0, SpeedKmph = 55.0 },
                new SensorTelemetry { TimestampSeconds = 4, DistanceMeters = 8.0,  SpeedKmph = 48.0 },
                new SensorTelemetry { TimestampSeconds = 5, DistanceMeters = 3.5,  SpeedKmph = 40.0 },
                new SensorTelemetry { TimestampSeconds = 6, DistanceMeters = 0.5,  SpeedKmph = 0.0 }
            };

            telemetryBindingSource.DataSource = _telemetryData;
            dataGridView1.DataSource = telemetryBindingSource;

            cartesianChart1.AxisX.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Time (seconds)"
            });

            cartesianChart1.AxisY.Add(new LiveCharts.Wpf.Axis
            {
                Title = "Metrics (Distance / Speed)",
                LabelFormatter = val => val.ToString("N1")
            });

            cartesianChart1.LegendLocation = LiveCharts.LegendLocation.Right;
        }

        private void btnAnalyze_Click(object sender, EventArgs e)
        {
            if (_telemetryData == null || _telemetryData.Count == 0) return;

            _telemetryData = _processor.ProcessRawData(_telemetryData);
            telemetryBindingSource.ResetBindings(false);

            cartesianChart1.Series.Clear();

            var speedValues = new ChartValues<double>(_telemetryData.Select(x => x.SpeedKmph));
            var distanceValues = new ChartValues<double>(_telemetryData.Select(x => x.DistanceMeters));

            cartesianChart1.Series = new SeriesCollection
            {
                new LineSeries { Title = "Speed (km/h)", Values = speedValues },
                new LineSeries { Title = "Distance (m)", Values = distanceValues }
            };
        }

        private void btnLoadCsv_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string content = System.IO.File.ReadAllText(ofd.FileName);
                    _telemetryData = CsvTelemetryReader.ParseCsv(content);
                    telemetryBindingSource.DataSource = _telemetryData;
                    telemetryBindingSource.ResetBindings(false);
                }
            }
        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}