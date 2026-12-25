using System;
using System.Windows.Forms;
using TelemetryCore.Ecu;

namespace AutomotiveTelemetryUI
{
    /// <summary>Dialog used both for adding a new parameter and for editing an existing one.</summary>
    public partial class ParameterEditForm : Form
    {
        private readonly EcuParameterService _service;
        private readonly EcuParameter _existing;

        /// <param name="service">Validates and saves the parameter.</param>
        /// <param name="existing">The parameter to edit, or null to add a new one.</param>
        public ParameterEditForm(EcuParameterService service, EcuParameter existing)
        {
            InitializeComponent();
            _service = service;
            _existing = existing;

            typeComboBox.DataSource = Enum.GetValues(typeof(ParameterType));
            Text = existing == null ? "Add parameter" : "Edit parameter";
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (_existing == null) return;

            nameTextBox.Text = _existing.Name;
            typeComboBox.SelectedItem = _existing.Type;
            addressTextBox.Text = $"0x{_existing.StartAddress:X8}";
            lengthTextBox.Text = _existing.Length.ToString();
            valueTextBox.Text = _existing.Value;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Here we only convert text to numbers; the business rules are in the service.
            uint address;
            if (!AddressParser.TryParse(addressTextBox.Text, out address))
            {
                ShowError("Start address must be hexadecimal (0x1000) or decimal (4096).");
                return;
            }

            int length;
            if (!int.TryParse(lengthTextBox.Text, out length))
            {
                ShowError("Length must be a whole number of bytes.");
                return;
            }

            EcuParameter parameter = EcuParameterFactory.Create(
                (ParameterType)typeComboBox.SelectedItem, nameTextBox.Text, address, length, valueTextBox.Text);

            OperationResult result = _existing == null
                ? _service.Add(parameter)
                : _service.Update(_existing.Name, parameter);

            if (result.Success)
            {
                DialogResult = DialogResult.OK; // This also closes the dialog.
            }
            else
            {
                ShowError(string.Join("\n", result.Errors));
            }
        }

        private void ShowError(string message)
        {
            MessageBox.Show(this, message, "Invalid parameter", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
