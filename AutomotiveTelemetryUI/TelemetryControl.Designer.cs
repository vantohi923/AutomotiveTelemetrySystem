namespace AutomotiveTelemetryUI
{
    partial class TelemetryControl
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

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.buttonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.telemetryGrid = new System.Windows.Forms.DataGridView();
            this.chart = new LiveCharts.WinForms.CartesianChart();
            this.buttonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.telemetryGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonsPanel
            // 
            this.buttonsPanel.Controls.Add(this.btnLoadCsv);
            this.buttonsPanel.Controls.Add(this.btnAnalyze);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.buttonsPanel.Location = new System.Drawing.Point(0, 0);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Padding = new System.Windows.Forms.Padding(4);
            this.buttonsPanel.Size = new System.Drawing.Size(776, 40);
            this.buttonsPanel.TabIndex = 0;
            // 
            // btnLoadCsv
            // 
            this.btnLoadCsv.Location = new System.Drawing.Point(7, 7);
            this.btnLoadCsv.Name = "btnLoadCsv";
            this.btnLoadCsv.Size = new System.Drawing.Size(140, 26);
            this.btnLoadCsv.TabIndex = 0;
            this.btnLoadCsv.Text = "Import CSV log...";
            this.btnLoadCsv.UseVisualStyleBackColor = true;
            this.btnLoadCsv.Click += new System.EventHandler(this.btnLoadCsv_Click);
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(153, 7);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(140, 26);
            this.btnAnalyze.TabIndex = 1;
            this.btnAnalyze.Text = "Run risk analysis";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            this.btnAnalyze.Click += new System.EventHandler(this.btnAnalyze_Click);
            // 
            // telemetryGrid
            // 
            this.telemetryGrid.AllowUserToAddRows = false;
            this.telemetryGrid.AllowUserToDeleteRows = false;
            this.telemetryGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.telemetryGrid.BackgroundColor = System.Drawing.SystemColors.Window;
            this.telemetryGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.telemetryGrid.Dock = System.Windows.Forms.DockStyle.Top;
            this.telemetryGrid.Location = new System.Drawing.Point(0, 40);
            this.telemetryGrid.Name = "telemetryGrid";
            this.telemetryGrid.ReadOnly = true;
            this.telemetryGrid.RowHeadersVisible = false;
            this.telemetryGrid.Size = new System.Drawing.Size(776, 165);
            this.telemetryGrid.TabIndex = 1;
            // 
            // chart
            // 
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chart.Location = new System.Drawing.Point(0, 205);
            this.chart.Name = "chart";
            this.chart.Size = new System.Drawing.Size(776, 208);
            this.chart.TabIndex = 2;
            // 
            // TelemetryControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.chart);
            this.Controls.Add(this.telemetryGrid);
            this.Controls.Add(this.buttonsPanel);
            this.Name = "TelemetryControl";
            this.Size = new System.Drawing.Size(776, 413);
            this.buttonsPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.telemetryGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel buttonsPanel;
        private System.Windows.Forms.Button btnLoadCsv;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.DataGridView telemetryGrid;
        private LiveCharts.WinForms.CartesianChart chart;
    }
}
