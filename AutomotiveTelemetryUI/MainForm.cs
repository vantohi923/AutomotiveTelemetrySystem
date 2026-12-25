using System;
using System.Windows.Forms;
using TelemetryCore.Ecu;

namespace AutomotiveTelemetryUI
{
    /// <summary>Main window: shows the parameters and sends the user actions to the service.</summary>
    public partial class MainForm : Form
    {
        private readonly EcuParameterService _service;

        public MainForm(EcuParameterService service)
        {
            InitializeComponent();
            parametersGrid.AutoGenerateColumns = false;

            _service = service;
            _service.ParametersChanged += Service_ParametersChanged;
            RefreshGrid();
        }

        private EcuParameter SelectedParameter
        {
            get { return parametersGrid.CurrentRow?.DataBoundItem as EcuParameter; }
        }

        private void Service_ParametersChanged(object sender, ParametersChangedEventArgs e)
        {
            RefreshGrid();
            statusLabel.Text = e.Message;
        }

        private void RefreshGrid()
        {
            parametersGrid.DataSource = _service.GetAll();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new ParameterEditForm(_service, null))
            {
                form.ShowDialog(this);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            EditSelectedParameter();
        }

        private void parametersGrid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // RowIndex is -1 when the user double-clicks the header.
            if (e.RowIndex >= 0) EditSelectedParameter();
        }

        private void EditSelectedParameter()
        {
            EcuParameter parameter = SelectedParameter;
            if (parameter == null) return;

            using (var form = new ParameterEditForm(_service, parameter))
            {
                form.ShowDialog(this);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            EcuParameter parameter = SelectedParameter;
            if (parameter == null) return;

            DialogResult answer = MessageBox.Show(this, $"Delete parameter '{parameter.Name}'?", "Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer == DialogResult.Yes)
            {
                _service.Delete(parameter.Name);
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                OperationResult result = _service.ImportValuesFromFile(dialog.FileName);
                if (!result.Success)
                {
                    MessageBox.Show(this,
                        "Nothing was imported. Problems found:\n\n" + string.Join("\n", result.Errors),
                        "Import failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
