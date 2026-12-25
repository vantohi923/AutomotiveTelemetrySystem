namespace AutomotiveTelemetryUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle addressStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle endAddressStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new System.Windows.Forms.TabControl();
            this.parametersTab = new System.Windows.Forms.TabPage();
            this.parametersGrid = new System.Windows.Forms.DataGridView();
            this.nameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startAddressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endAddressColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lengthColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.valueColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.telemetryTab = new System.Windows.Forms.TabPage();
            this.telemetryControl = new AutomotiveTelemetryUI.TelemetryControl();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl.SuspendLayout();
            this.parametersTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.parametersGrid)).BeginInit();
            this.buttonsPanel.SuspendLayout();
            this.telemetryTab.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.parametersTab);
            this.tabControl.Controls.Add(this.telemetryTab);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(784, 439);
            this.tabControl.TabIndex = 0;
            // 
            // parametersTab
            // 
            this.parametersTab.Controls.Add(this.parametersGrid);
            this.parametersTab.Controls.Add(this.buttonsPanel);
            this.parametersTab.Location = new System.Drawing.Point(4, 22);
            this.parametersTab.Name = "parametersTab";
            this.parametersTab.Size = new System.Drawing.Size(776, 413);
            this.parametersTab.TabIndex = 0;
            this.parametersTab.Text = "ECU Parameters";
            this.parametersTab.UseVisualStyleBackColor = true;
            // 
            // parametersGrid
            // 
            this.parametersGrid.AllowUserToAddRows = false;
            this.parametersGrid.AllowUserToDeleteRows = false;
            this.parametersGrid.AllowUserToResizeRows = false;
            this.parametersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.parametersGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            this.parametersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.parametersGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.nameColumn,
            this.typeColumn,
            this.startAddressColumn,
            this.endAddressColumn,
            this.lengthColumn,
            this.valueColumn});
            this.parametersGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.parametersGrid.Location = new System.Drawing.Point(0, 40);
            this.parametersGrid.MultiSelect = false;
            this.parametersGrid.Name = "parametersGrid";
            this.parametersGrid.ReadOnly = true;
            this.parametersGrid.RowHeadersVisible = false;
            this.parametersGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.parametersGrid.Size = new System.Drawing.Size(776, 373);
            this.parametersGrid.TabIndex = 1;
            this.parametersGrid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.parametersGrid_CellDoubleClick);
            // 
            // nameColumn
            // 
            this.nameColumn.DataPropertyName = "Name";
            this.nameColumn.HeaderText = "Name";
            this.nameColumn.Name = "nameColumn";
            this.nameColumn.ReadOnly = true;
            // 
            // typeColumn
            // 
            this.typeColumn.DataPropertyName = "Type";
            this.typeColumn.HeaderText = "Type";
            this.typeColumn.Name = "typeColumn";
            this.typeColumn.ReadOnly = true;
            // 
            // startAddressColumn
            // 
            this.startAddressColumn.DataPropertyName = "StartAddress";
            addressStyle.Format = "X8";
            this.startAddressColumn.DefaultCellStyle = addressStyle;
            this.startAddressColumn.HeaderText = "Start address (hex)";
            this.startAddressColumn.Name = "startAddressColumn";
            this.startAddressColumn.ReadOnly = true;
            // 
            // endAddressColumn
            // 
            this.endAddressColumn.DataPropertyName = "EndAddress";
            endAddressStyle.Format = "X8";
            this.endAddressColumn.DefaultCellStyle = endAddressStyle;
            this.endAddressColumn.HeaderText = "End address (hex)";
            this.endAddressColumn.Name = "endAddressColumn";
            this.endAddressColumn.ReadOnly = true;
            // 
            // lengthColumn
            // 
            this.lengthColumn.DataPropertyName = "Length";
            this.lengthColumn.HeaderText = "Length (bytes)";
            this.lengthColumn.Name = "lengthColumn";
            this.lengthColumn.ReadOnly = true;
            // 
            // valueColumn
            // 
            this.valueColumn.DataPropertyName = "Value";
            this.valueColumn.HeaderText = "Value";
            this.valueColumn.Name = "valueColumn";
            this.valueColumn.ReadOnly = true;
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Controls.Add(this.btnAdd);
            this.buttonsPanel.Controls.Add(this.btnEdit);
            this.buttonsPanel.Controls.Add(this.btnDelete);
            this.buttonsPanel.Controls.Add(this.btnImport);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonsPanel.Location = new System.Drawing.Point(0, 0);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Padding = new System.Windows.Forms.Padding(4);
            this.buttonsPanel.Size = new System.Drawing.Size(776, 40);
            this.buttonsPanel.TabIndex = 0;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(7, 7);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(85, 26);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "Add...";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(98, 7);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(85, 26);
            this.btnEdit.TabIndex = 1;
            this.btnEdit.Text = "Edit...";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(189, 7);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(85, 26);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(280, 7);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(180, 26);
            this.btnImport.TabIndex = 3;
            this.btnImport.Text = "Load values from file...";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // telemetryTab
            // 
            this.telemetryTab.Controls.Add(this.telemetryControl);
            this.telemetryTab.Location = new System.Drawing.Point(4, 22);
            this.telemetryTab.Name = "telemetryTab";
            this.telemetryTab.Size = new System.Drawing.Size(776, 413);
            this.telemetryTab.TabIndex = 1;
            this.telemetryTab.Text = "Telemetry";
            this.telemetryTab.UseVisualStyleBackColor = true;
            // 
            // telemetryControl
            // 
            this.telemetryControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.telemetryControl.Location = new System.Drawing.Point(0, 0);
            this.telemetryControl.Name = "telemetryControl";
            this.telemetryControl.Size = new System.Drawing.Size(776, 413);
            this.telemetryControl.TabIndex = 0;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 439);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(784, 22);
            this.statusStrip.TabIndex = 1;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(42, 17);
            this.statusLabel.Text = "Ready.";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.statusStrip);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ECU Parameter Manager";
            this.tabControl.ResumeLayout(false);
            this.parametersTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.parametersGrid)).EndInit();
            this.buttonsPanel.ResumeLayout(false);
            this.telemetryTab.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage parametersTab;
        private System.Windows.Forms.TabPage telemetryTab;
        private System.Windows.Forms.DataGridView parametersGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startAddressColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endAddressColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn lengthColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn valueColumn;
        private System.Windows.Forms.FlowLayoutPanel buttonsPanel;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnImport;
        private AutomotiveTelemetryUI.TelemetryControl telemetryControl;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}
