namespace Bass_Calibration_App
{
    partial class flowRangeCalculator
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(flowRangeCalculator));
            lblHeader = new Label();
            lblFormula = new Label();
            lblGas = new Label();
            cmbGas = new ComboBox();
            lblDN = new Label();
            cmbDN = new ComboBox();
            lblUnit = new Label();
            cmbUnit = new ComboBox();
            grpResults = new GroupBox();
            lblKFactorTitle = new Label();
            lblKFactor = new Label();
            lblMinTitle = new Label();
            lblMin = new Label();
            lblMaxTitle = new Label();
            lblMax = new Label();
            lblVMaxTitle = new Label();
            lblVMax = new Label();
            grpResults.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(37, 57, 111);
            lblHeader.Location = new Point(20, 15);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(520, 28);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Akış Aralığı Hesaplayıcı";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            lblHeader.Click += lblHeader_Click;
            // 
            // lblFormula
            // 
            lblFormula.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic);
            lblFormula.ForeColor = Color.Gray;
            lblFormula.Location = new Point(20, 43);
            lblFormula.Name = "lblFormula";
            lblFormula.Size = new Size(520, 18);
            lblFormula.TabIndex = 1;
            lblFormula.Text = "Q_gaz = Q_hava × K   |   v_max = Q_max / (A × 3600)   (0°C, 1.013 bar a)";
            // 
            // lblGas
            // 
            lblGas.AutoSize = true;
            lblGas.Font = new Font("Segoe UI", 10F);
            lblGas.Location = new Point(25, 80);
            lblGas.Name = "lblGas";
            lblGas.Size = new Size(35, 19);
            lblGas.TabIndex = 2;
            lblGas.Text = "Gaz:";
            // 
            // cmbGas
            // 
            cmbGas.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGas.Font = new Font("Segoe UI", 10F);
            cmbGas.FormattingEnabled = true;
            cmbGas.Location = new Point(170, 77);
            cmbGas.Name = "cmbGas";
            cmbGas.Size = new Size(345, 25);
            cmbGas.TabIndex = 3;
            // 
            // lblDN
            // 
            lblDN.AutoSize = true;
            lblDN.Font = new Font("Segoe UI", 10F);
            lblDN.Location = new Point(25, 118);
            lblDN.Name = "lblDN";
            lblDN.Size = new Size(97, 19);
            lblDN.TabIndex = 4;
            lblDN.Text = "Hat Çapı (DN):";
            // 
            // cmbDN
            // 
            cmbDN.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDN.Font = new Font("Segoe UI", 10F);
            cmbDN.FormattingEnabled = true;
            cmbDN.Location = new Point(170, 115);
            cmbDN.Name = "cmbDN";
            cmbDN.Size = new Size(345, 25);
            cmbDN.TabIndex = 5;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Segoe UI", 10F);
            lblUnit.Location = new Point(25, 156);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(43, 19);
            lblUnit.TabIndex = 6;
            lblUnit.Text = "Birim:";
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.Font = new Font("Segoe UI", 10F);
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Location = new Point(170, 153);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(345, 25);
            cmbUnit.TabIndex = 7;
            // 
            // grpResults
            // 
            grpResults.Controls.Add(lblKFactorTitle);
            grpResults.Controls.Add(lblKFactor);
            grpResults.Controls.Add(lblMinTitle);
            grpResults.Controls.Add(lblMin);
            grpResults.Controls.Add(lblMaxTitle);
            grpResults.Controls.Add(lblMax);
            grpResults.Controls.Add(lblVMaxTitle);
            grpResults.Controls.Add(lblVMax);
            grpResults.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpResults.ForeColor = Color.FromArgb(37, 57, 111);
            grpResults.Location = new Point(25, 200);
            grpResults.Name = "grpResults";
            grpResults.Size = new Size(490, 200);
            grpResults.TabIndex = 8;
            grpResults.TabStop = false;
            grpResults.Text = "Sonuç";
            // 
            // lblKFactorTitle
            // 
            lblKFactorTitle.AutoSize = true;
            lblKFactorTitle.Font = new Font("Segoe UI", 10F);
            lblKFactorTitle.ForeColor = Color.Black;
            lblKFactorTitle.Location = new Point(20, 35);
            lblKFactorTitle.Name = "lblKFactorTitle";
            lblKFactorTitle.Size = new Size(62, 19);
            lblKFactorTitle.TabIndex = 0;
            lblKFactorTitle.Text = "K-faktör:";
            // 
            // lblKFactor
            // 
            lblKFactor.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblKFactor.ForeColor = Color.FromArgb(37, 57, 111);
            lblKFactor.Location = new Point(230, 33);
            lblKFactor.Name = "lblKFactor";
            lblKFactor.Size = new Size(245, 24);
            lblKFactor.TabIndex = 1;
            lblKFactor.Text = "—";
            // 
            // lblMinTitle
            // 
            lblMinTitle.AutoSize = true;
            lblMinTitle.Font = new Font("Segoe UI", 10F);
            lblMinTitle.ForeColor = Color.Black;
            lblMinTitle.Location = new Point(20, 75);
            lblMinTitle.Name = "lblMinTitle";
            lblMinTitle.Size = new Size(63, 19);
            lblMinTitle.TabIndex = 2;
            lblMinTitle.Text = "Min akış:";
            // 
            // lblMin
            // 
            lblMin.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblMin.ForeColor = Color.FromArgb(37, 57, 111);
            lblMin.Location = new Point(230, 73);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(245, 24);
            lblMin.TabIndex = 3;
            lblMin.Text = "—";
            // 
            // lblMaxTitle
            // 
            lblMaxTitle.AutoSize = true;
            lblMaxTitle.Font = new Font("Segoe UI", 10F);
            lblMaxTitle.ForeColor = Color.Black;
            lblMaxTitle.Location = new Point(20, 115);
            lblMaxTitle.Name = "lblMaxTitle";
            lblMaxTitle.Size = new Size(65, 19);
            lblMaxTitle.TabIndex = 4;
            lblMaxTitle.Text = "Maks. akış:";
            // 
            // lblMax
            // 
            lblMax.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblMax.ForeColor = Color.FromArgb(37, 57, 111);
            lblMax.Location = new Point(230, 113);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(245, 24);
            lblMax.TabIndex = 5;
            lblMax.Text = "—";
            // 
            // lblVMaxTitle
            // 
            lblVMaxTitle.AutoSize = true;
            lblVMaxTitle.Font = new Font("Segoe UI", 10F);
            lblVMaxTitle.ForeColor = Color.Black;
            lblVMaxTitle.Location = new Point(20, 155);
            lblVMaxTitle.Name = "lblVMaxTitle";
            lblVMaxTitle.Size = new Size(135, 19);
            lblVMaxTitle.TabIndex = 6;
            lblVMaxTitle.Text = "Maks. hız (std. şartlar):";
            // 
            // lblVMax
            // 
            lblVMax.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            lblVMax.ForeColor = Color.FromArgb(37, 57, 111);
            lblVMax.Location = new Point(230, 153);
            lblVMax.Name = "lblVMax";
            lblVMax.Size = new Size(245, 24);
            lblVMax.TabIndex = 7;
            lblVMax.Text = "—";
            // 
            // flowRangeCalculator
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(540, 430);
            Controls.Add(lblHeader);
            Controls.Add(lblFormula);
            Controls.Add(lblGas);
            Controls.Add(cmbGas);
            Controls.Add(lblDN);
            Controls.Add(cmbDN);
            Controls.Add(lblUnit);
            Controls.Add(cmbUnit);
            Controls.Add(grpResults);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "flowRangeCalculator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " Akış Aralığı Hesaplayıcı";
            Load += flowRangeCalculator_Load;
            grpResults.ResumeLayout(false);
            grpResults.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private Label lblHeader;
        private Label lblFormula;
        private Label lblGas;
        private ComboBox cmbGas;
        private Label lblDN;
        private ComboBox cmbDN;
        private Label lblUnit;
        private ComboBox cmbUnit;
        private GroupBox grpResults;
        private Label lblKFactorTitle;
        private Label lblKFactor;
        private Label lblMinTitle;
        private Label lblMin;
        private Label lblMaxTitle;
        private Label lblMax;
        private Label lblVMaxTitle;
        private Label lblVMax;
    }
}
