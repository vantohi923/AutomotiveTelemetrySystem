using System;
using System.Windows.Forms;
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
            var service = new EcuParameterService(new InMemoryParameterRepository(), new ParameterValidator());
            AddSampleParameters(service);

            Application.Run(new MainForm(service));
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
