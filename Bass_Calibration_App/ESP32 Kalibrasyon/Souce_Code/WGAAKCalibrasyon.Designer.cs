namespace Bass_Calibration_App
{
    partial class WGAAKCalibrasyon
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WGAAKCalibrasyon));
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            panelChart = new Panel();
            lblPolyEq = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            lblR2 = new Label();
            btnFit = new Button();
            lblDurum = new Label();
            btnCihazOku = new Button();
            btnGonder = new Button();
            lblDegree = new Label();
            lblColK = new Label();
            cmbDegree = new Guna.UI2.WinForms.Guna2ComboBox();
            lblColDP = new Label();
            lblTitle = new Label();
            lblN1 = new Label();
            txtDP1 = new TextBox();
            lblN2 = new Label();
            lblN3 = new Label();
            txtK5 = new TextBox();
            lblN4 = new Label();
            txtK4 = new TextBox();
            lblN5 = new Label();
            txtK3 = new TextBox();
            txtK2 = new TextBox();
            btnOku1 = new Button();
            txtK1 = new TextBox();
            btnOku2 = new Button();
            txtDP2 = new TextBox();
            btnOku3 = new Button();
            btnOku4 = new Button();
            txtDP5 = new TextBox();
            btnOku5 = new Button();
            txtDP3 = new TextBox();
            txtDP4 = new TextBox();
            imageButtonConnection = new PictureBox();
            panelLeft = new Panel();
            panelChart.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)imageButtonConnection).BeginInit();
            panelLeft.SuspendLayout();
            SuspendLayout();
            // 
            // panelChart
            // 
            panelChart.BackColor = SystemColors.Control;
            panelChart.Controls.Add(lblPolyEq);
            panelChart.Location = new Point(284, 401);
            panelChart.Name = "panelChart";
            panelChart.Size = new Size(950, 357);
            panelChart.TabIndex = 1;
            // 
            // lblPolyEq
            // 
            lblPolyEq.AutoSize = true;
            lblPolyEq.Location = new Point(649, 16);
            lblPolyEq.Name = "lblPolyEq";
            lblPolyEq.Size = new Size(56, 15);
            lblPolyEq.TabIndex = 27;
            lblPolyEq.Text = "K(DP) = ?";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1234, 98);
            panel1.TabIndex = 31;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(8, 15);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(364, 69);
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // lblR2
            // 
            lblR2.Font = new Font("Segoe UI", 9.75F);
            lblR2.ForeColor = Color.FromArgb(68, 88, 112);
            lblR2.Location = new Point(947, 350);
            lblR2.Name = "lblR2";
            lblR2.Size = new Size(268, 20);
            lblR2.TabIndex = 99;
            lblR2.Text = "R² = ?";
            // 
            // btnFit
            // 
            btnFit.BackColor = Color.FromArgb(29, 77, 109);
            btnFit.FlatAppearance.BorderSize = 0;
            btnFit.FlatStyle = FlatStyle.Flat;
            btnFit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnFit.ForeColor = Color.White;
            btnFit.Location = new Point(303, 339);
            btnFit.Name = "btnFit";
            btnFit.Size = new Size(268, 36);
            btnFit.TabIndex = 98;
            btnFit.Text = "Polinom Uydur";
            btnFit.UseVisualStyleBackColor = false;
            // 
            // lblDurum
            // 
            lblDurum.Font = new Font("Segoe UI", 9F);
            lblDurum.ForeColor = Color.FromArgb(68, 88, 112);
            lblDurum.Location = new Point(800, 378);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(268, 20);
            lblDurum.TabIndex = 102;
            lblDurum.Text = "Hazır.";
            // 
            // btnCihazOku
            // 
            btnCihazOku.BackColor = Color.FromArgb(72, 116, 145);
            btnCihazOku.FlatAppearance.BorderSize = 0;
            btnCihazOku.FlatStyle = FlatStyle.Flat;
            btnCihazOku.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCihazOku.ForeColor = Color.White;
            btnCihazOku.Location = new Point(800, 337);
            btnCihazOku.Name = "btnCihazOku";
            btnCihazOku.Size = new Size(130, 38);
            btnCihazOku.TabIndex = 101;
            btnCihazOku.Text = "Cihazdan Oku";
            btnCihazOku.UseVisualStyleBackColor = false;
            // 
            // btnGonder
            // 
            btnGonder.BackColor = Color.FromArgb(29, 77, 109);
            btnGonder.FlatAppearance.BorderSize = 0;
            btnGonder.FlatStyle = FlatStyle.Flat;
            btnGonder.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGonder.ForeColor = Color.White;
            btnGonder.Location = new Point(629, 339);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(130, 38);
            btnGonder.TabIndex = 100;
            btnGonder.Text = "Cihaza Gönder";
            btnGonder.UseVisualStyleBackColor = false;
            // 
            // lblDegree
            // 
            lblDegree.AutoSize = true;
            lblDegree.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblDegree.ForeColor = Color.FromArgb(29, 77, 109);
            lblDegree.Location = new Point(625, 289);
            lblDegree.Name = "lblDegree";
            lblDegree.Size = new Size(134, 18);
            lblDegree.TabIndex = 96;
            lblDegree.Text = "Polinom Derece:";
            // 
            // lblColK
            // 
            lblColK.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblColK.ForeColor = Color.FromArgb(124, 141, 181);
            lblColK.Location = new Point(446, 128);
            lblColK.Name = "lblColK";
            lblColK.Size = new Size(22, 20);
            lblColK.TabIndex = 76;
            lblColK.Text = "K";
            // 
            // cmbDegree
            // 
            cmbDegree.BackColor = Color.Transparent;
            cmbDegree.CustomizableEdges = customizableEdges1;
            cmbDegree.DrawMode = DrawMode.OwnerDrawFixed;
            cmbDegree.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDegree.FocusedColor = Color.FromArgb(94, 148, 255);
            cmbDegree.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            cmbDegree.Font = new Font("Segoe UI", 10F);
            cmbDegree.ForeColor = Color.FromArgb(68, 88, 112);
            cmbDegree.ItemHeight = 30;
            cmbDegree.Items.AddRange(new object[] { "2", "3", "4" });
            cmbDegree.Location = new Point(787, 283);
            cmbDegree.Margin = new Padding(4);
            cmbDegree.Name = "cmbDegree";
            cmbDegree.ShadowDecoration.CustomizableEdges = customizableEdges2;
            cmbDegree.Size = new Size(72, 36);
            cmbDegree.TabIndex = 97;
            // 
            // lblColDP
            // 
            lblColDP.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblColDP.ForeColor = Color.FromArgb(124, 141, 181);
            lblColDP.Location = new Point(356, 128);
            lblColDP.Name = "lblColDP";
            lblColDP.Size = new Size(84, 20);
            lblColDP.TabIndex = 75;
            lblColDP.Text = "Değer";
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(29, 77, 109);
            lblTitle.Location = new Point(290, 101);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(268, 28);
            lblTitle.TabIndex = 74;
            lblTitle.Text = "Kalibrasyon Noktaları";
            // 
            // lblN1
            // 
            lblN1.AutoSize = true;
            lblN1.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblN1.ForeColor = Color.FromArgb(124, 141, 181);
            lblN1.Location = new Point(303, 154);
            lblN1.Name = "lblN1";
            lblN1.Size = new Size(29, 18);
            lblN1.TabIndex = 77;
            lblN1.Text = "N1";
            // 
            // txtDP1
            // 
            txtDP1.Font = new Font("Segoe UI", 10F);
            txtDP1.ForeColor = Color.FromArgb(68, 88, 112);
            txtDP1.Location = new Point(356, 151);
            txtDP1.Name = "txtDP1";
            txtDP1.Size = new Size(82, 25);
            txtDP1.TabIndex = 103;
            // 
            // lblN2
            // 
            lblN2.AutoSize = true;
            lblN2.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblN2.ForeColor = Color.FromArgb(124, 141, 181);
            lblN2.Location = new Point(303, 187);
            lblN2.Name = "lblN2";
            lblN2.Size = new Size(29, 18);
            lblN2.TabIndex = 78;
            lblN2.Text = "N2";
            // 
            // lblN3
            // 
            lblN3.AutoSize = true;
            lblN3.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblN3.ForeColor = Color.FromArgb(124, 141, 181);
            lblN3.Location = new Point(303, 220);
            lblN3.Name = "lblN3";
            lblN3.Size = new Size(29, 18);
            lblN3.TabIndex = 79;
            lblN3.Text = "N3";
            // 
            // txtK5
            // 
            txtK5.Font = new Font("Segoe UI", 10F);
            txtK5.ForeColor = Color.FromArgb(68, 88, 112);
            txtK5.Location = new Point(446, 283);
            txtK5.Name = "txtK5";
            txtK5.Size = new Size(62, 25);
            txtK5.TabIndex = 90;
            // 
            // lblN4
            // 
            lblN4.AutoSize = true;
            lblN4.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblN4.ForeColor = Color.FromArgb(124, 141, 181);
            lblN4.Location = new Point(303, 253);
            lblN4.Name = "lblN4";
            lblN4.Size = new Size(29, 18);
            lblN4.TabIndex = 80;
            lblN4.Text = "N4";
            // 
            // txtK4
            // 
            txtK4.Font = new Font("Segoe UI", 10F);
            txtK4.ForeColor = Color.FromArgb(68, 88, 112);
            txtK4.Location = new Point(446, 250);
            txtK4.Name = "txtK4";
            txtK4.Size = new Size(62, 25);
            txtK4.TabIndex = 89;
            // 
            // lblN5
            // 
            lblN5.AutoSize = true;
            lblN5.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Bold);
            lblN5.ForeColor = Color.FromArgb(124, 141, 181);
            lblN5.Location = new Point(303, 286);
            lblN5.Name = "lblN5";
            lblN5.Size = new Size(29, 18);
            lblN5.TabIndex = 81;
            lblN5.Text = "N5";
            // 
            // txtK3
            // 
            txtK3.Font = new Font("Segoe UI", 10F);
            txtK3.ForeColor = Color.FromArgb(68, 88, 112);
            txtK3.Location = new Point(446, 217);
            txtK3.Name = "txtK3";
            txtK3.Size = new Size(62, 25);
            txtK3.TabIndex = 88;
            // 
            // txtK2
            // 
            txtK2.Font = new Font("Segoe UI", 10F);
            txtK2.ForeColor = Color.FromArgb(68, 88, 112);
            txtK2.Location = new Point(446, 184);
            txtK2.Name = "txtK2";
            txtK2.Size = new Size(62, 25);
            txtK2.TabIndex = 87;
            // 
            // btnOku1
            // 
            btnOku1.BackColor = Color.FromArgb(29, 77, 109);
            btnOku1.FlatAppearance.BorderSize = 0;
            btnOku1.FlatStyle = FlatStyle.Flat;
            btnOku1.Font = new Font("Segoe UI", 8.25F);
            btnOku1.ForeColor = Color.White;
            btnOku1.Location = new Point(525, 151);
            btnOku1.Name = "btnOku1";
            btnOku1.Size = new Size(62, 26);
            btnOku1.TabIndex = 91;
            btnOku1.Text = "DP Oku";
            btnOku1.UseVisualStyleBackColor = false;
            // 
            // txtK1
            // 
            txtK1.Font = new Font("Segoe UI", 10F);
            txtK1.ForeColor = Color.FromArgb(68, 88, 112);
            txtK1.Location = new Point(446, 151);
            txtK1.Name = "txtK1";
            txtK1.Size = new Size(62, 25);
            txtK1.TabIndex = 86;
            // 
            // btnOku2
            // 
            btnOku2.BackColor = Color.FromArgb(29, 77, 109);
            btnOku2.FlatAppearance.BorderSize = 0;
            btnOku2.FlatStyle = FlatStyle.Flat;
            btnOku2.Font = new Font("Segoe UI", 8.25F);
            btnOku2.ForeColor = Color.White;
            btnOku2.Location = new Point(525, 184);
            btnOku2.Name = "btnOku2";
            btnOku2.Size = new Size(62, 26);
            btnOku2.TabIndex = 92;
            btnOku2.Text = "DP Oku";
            btnOku2.UseVisualStyleBackColor = false;
            // 
            // txtDP2
            // 
            txtDP2.Font = new Font("Segoe UI", 10F);
            txtDP2.ForeColor = Color.FromArgb(68, 88, 112);
            txtDP2.Location = new Point(356, 184);
            txtDP2.Name = "txtDP2";
            txtDP2.Size = new Size(82, 25);
            txtDP2.TabIndex = 82;
            // 
            // btnOku3
            // 
            btnOku3.BackColor = Color.FromArgb(29, 77, 109);
            btnOku3.FlatAppearance.BorderSize = 0;
            btnOku3.FlatStyle = FlatStyle.Flat;
            btnOku3.Font = new Font("Segoe UI", 8.25F);
            btnOku3.ForeColor = Color.White;
            btnOku3.Location = new Point(525, 217);
            btnOku3.Name = "btnOku3";
            btnOku3.Size = new Size(62, 26);
            btnOku3.TabIndex = 93;
            btnOku3.Text = "DP Oku";
            btnOku3.UseVisualStyleBackColor = false;
            // 
            // btnOku4
            // 
            btnOku4.BackColor = Color.FromArgb(29, 77, 109);
            btnOku4.FlatAppearance.BorderSize = 0;
            btnOku4.FlatStyle = FlatStyle.Flat;
            btnOku4.Font = new Font("Segoe UI", 8.25F);
            btnOku4.ForeColor = Color.White;
            btnOku4.Location = new Point(525, 250);
            btnOku4.Name = "btnOku4";
            btnOku4.Size = new Size(62, 26);
            btnOku4.TabIndex = 94;
            btnOku4.Text = "DP Oku";
            btnOku4.UseVisualStyleBackColor = false;
            // 
            // txtDP5
            // 
            txtDP5.Font = new Font("Segoe UI", 10F);
            txtDP5.ForeColor = Color.FromArgb(68, 88, 112);
            txtDP5.Location = new Point(356, 283);
            txtDP5.Name = "txtDP5";
            txtDP5.Size = new Size(82, 25);
            txtDP5.TabIndex = 85;
            // 
            // btnOku5
            // 
            btnOku5.BackColor = Color.FromArgb(29, 77, 109);
            btnOku5.FlatAppearance.BorderSize = 0;
            btnOku5.FlatStyle = FlatStyle.Flat;
            btnOku5.Font = new Font("Segoe UI", 8.25F);
            btnOku5.ForeColor = Color.White;
            btnOku5.Location = new Point(525, 283);
            btnOku5.Name = "btnOku5";
            btnOku5.Size = new Size(62, 26);
            btnOku5.TabIndex = 95;
            btnOku5.Text = "DP Oku";
            btnOku5.UseVisualStyleBackColor = false;
            // 
            // txtDP3
            // 
            txtDP3.Font = new Font("Segoe UI", 10F);
            txtDP3.ForeColor = Color.FromArgb(68, 88, 112);
            txtDP3.Location = new Point(356, 217);
            txtDP3.Name = "txtDP3";
            txtDP3.Size = new Size(82, 25);
            txtDP3.TabIndex = 83;
            // 
            // txtDP4
            // 
            txtDP4.Font = new Font("Segoe UI", 10F);
            txtDP4.ForeColor = Color.FromArgb(68, 88, 112);
            txtDP4.Location = new Point(356, 250);
            txtDP4.Name = "txtDP4";
            txtDP4.Size = new Size(82, 25);
            txtDP4.TabIndex = 84;
            // 
            // imageButtonConnection
            // 
            imageButtonConnection.Image = Properties.Resources.Connection;
            imageButtonConnection.Location = new Point(8, 428);
            imageButtonConnection.Name = "imageButtonConnection";
            imageButtonConnection.Size = new Size(249, 287);
            imageButtonConnection.SizeMode = PictureBoxSizeMode.AutoSize;
            imageButtonConnection.TabIndex = 160;
            imageButtonConnection.TabStop = false;
            imageButtonConnection.Click += imageButtonConnection_Click;
            // 
            // panelLeft
            // 
            panelLeft.BackColor = Color.White;
            panelLeft.Controls.Add(imageButtonConnection);
            panelLeft.Location = new Point(0, 0);
            panelLeft.Name = "panelLeft";
            panelLeft.Size = new Size(284, 761);
            panelLeft.TabIndex = 0;
            // 
            // WGAAKCalibrasyon
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = SystemColors.Control;
            ClientSize = new Size(1234, 761);
            Controls.Add(lblR2);
            Controls.Add(btnFit);
            Controls.Add(lblDurum);
            Controls.Add(btnCihazOku);
            Controls.Add(btnGonder);
            Controls.Add(lblDegree);
            Controls.Add(lblColK);
            Controls.Add(cmbDegree);
            Controls.Add(lblColDP);
            Controls.Add(lblTitle);
            Controls.Add(lblN1);
            Controls.Add(txtDP1);
            Controls.Add(lblN2);
            Controls.Add(lblN3);
            Controls.Add(txtK5);
            Controls.Add(lblN4);
            Controls.Add(txtK4);
            Controls.Add(lblN5);
            Controls.Add(txtK3);
            Controls.Add(txtK2);
            Controls.Add(btnOku1);
            Controls.Add(txtK1);
            Controls.Add(btnOku2);
            Controls.Add(txtDP2);
            Controls.Add(btnOku3);
            Controls.Add(btnOku4);
            Controls.Add(txtDP5);
            Controls.Add(btnOku5);
            Controls.Add(txtDP3);
            Controls.Add(txtDP4);
            Controls.Add(panel1);
            Controls.Add(panelLeft);
            Controls.Add(panelChart);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "WGAAKCalibrasyon";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bass Calibration";
            Load += WGAAKCalibrasyon_Load;
            panelChart.ResumeLayout(false);
            panelChart.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)imageButtonConnection).EndInit();
            panelLeft.ResumeLayout(false);
            panelLeft.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Panel                       panelChart;
        private Label lblPolyEq;
        private Panel panel1;
        private Label lblR2;
        private Button btnFit;
        private Label lblDurum;
        private Button btnCihazOku;
        private Button btnGonder;
        private Label lblDegree;
        private Label lblColK;
        private Guna.UI2.WinForms.Guna2ComboBox cmbDegree;
        private Label lblColDP;
        private Label lblTitle;
        private Label lblN1;
        private TextBox txtDP1;
        private Label lblN2;
        private Label lblN3;
        private TextBox txtK5;
        private Label lblN4;
        private TextBox txtK4;
        private Label lblN5;
        private TextBox txtK3;
        private TextBox txtK2;
        private Button btnOku1;
        private TextBox txtK1;
        private Button btnOku2;
        private TextBox txtDP2;
        private Button btnOku3;
        private Button btnOku4;
        private TextBox txtDP5;
        private Button btnOku5;
        private TextBox txtDP3;
        private TextBox txtDP4;
        private PictureBox pictureBox1;
        private PictureBox imageButtonConnection;
        private Panel panelLeft;
    }
}
