using System;
using System.IO;
using System.Windows.Forms;
using TelemetryCore.Data;
using TelemetryCore.Ecu;

namespace AutomotiveTelemetryUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // The objects are created here and passed through constructors (dependency injection).
            // Swapping the storage is this one line: InMemoryParameterRepository -> SqliteParameterRepository.
            var service = new EcuParameterService(new SqliteParameterRepository(DatabasePath()), new ParameterValidator());

            // The sample parameters are added only the first time, when the database is empty.
            if (service.GetAll().Count == 0)
            {
                AddSampleParameters(service);
            }

            Application.Run(new MainForm(service));
        }

        /// <summary>%LOCALAPPDATA%\AutomotiveTelemetry\ecu-parameters.db: a per-user folder where the app may write.</summary>
        private static string DatabasePath()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutomotiveTelemetry");
            Directory.CreateDirectory(folder);
            return Path.Combine(folder, "ecu-parameters.db");
        }

        private static void AddSampleParameters(EcuParameterService service)
        {
            service.Add(new StringParameter("SW Version", 0x1000, 8, "1234"));
            service.Add(new StringParameter("HW Version", 0x1008, 8, "5678"));
            service.Add(new StringParameter("Serial No", 0x1010, 16, "ABC123"));
            service.Add(new IntegerParameter("Max Speed", 0x1020, 2, "180"));
            service.Add(new BooleanParameter("ABS Enabled", 0x1022, 1, "true"));
        }
    }
}
