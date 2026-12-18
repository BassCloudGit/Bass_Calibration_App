namespace Bass_Senses_Monitora
{
    partial class connectionSettings
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
         //   base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            titleLabel = new Label();
            subtitleLabel = new Label();
            sectionSerialLabel = new Label();
            labelCom = new Label();
            comboPort = new Guna.UI2.WinForms.Guna2ComboBox();
            refreshPortsButton = new Bass_Calibration_App.IconButton();
            label1 = new Label();
            comboBaudrate = new Guna.UI2.WinForms.Guna2ComboBox();
            labelDataBits = new Label();
            comboDataBits = new Guna.UI2.WinForms.Guna2ComboBox();
            labelStop = new Label();
            comboStopBits = new Guna.UI2.WinForms.Guna2ComboBox();
            labelParity = new Label();
            comboParity = new Guna.UI2.WinForms.Guna2ComboBox();
            separatorPanel = new Panel();
            sectionProjectLabel = new Label();
            label6 = new Label();
            projectNameBox = new TextBox();
            labelSerial = new Label();
            serialNumberBox = new TextBox();
            savePreviewLabel = new Label();
            statusLabel = new Label();
            connectionButton = new Bass_Calibration_App.IconButton();
            SuspendLayout();
            //
            // titleLabel
            //
            titleLabel.AutoSize = true;
            titleLabel.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(29, 77, 109);
            titleLabel.Location = new Point(26, 18);
            titleLabel.Name = "titleLabel";
            titleLabel.Text = "Bağlantı Ayarları";
            //
            // subtitleLabel
            //
            subtitleLabel.AutoSize = true;
            subtitleLabel.Font = new Font("Segoe UI", 9F);
            subtitleLabel.ForeColor = Color.FromArgb(110, 125, 140);
            subtitleLabel.Location = new Point(28, 52);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Text = "Cihazla seri port bağlantısını kurun ve kayıt bilgilerini girin.";
            //
            // sectionSerialLabel
            //
            sectionSerialLabel.AutoSize = true;
            sectionSerialLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            sectionSerialLabel.ForeColor = Color.FromArgb(124, 141, 181);
            sectionSerialLabel.Location = new Point(28, 88);
            sectionSerialLabel.Name = "sectionSerialLabel";
            sectionSerialLabel.Text = "SERİ PORT";
            //
            // labelCom
            //
            labelCom.AutoSize = true;
            labelCom.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelCom.ForeColor = Color.FromArgb(68, 88, 112);
            labelCom.Location = new Point(28, 112);
            labelCom.Name = "labelCom";
            labelCom.Text = "COM Port";
            //
            // comboPort
            //
            comboPort.BackColor = Color.Transparent;
            comboPort.BorderColor = Color.FromArgb(206, 214, 224);
            comboPort.BorderRadius = 8;
            comboPort.DrawMode = DrawMode.OwnerDrawFixed;
            comboPort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboPort.FocusedColor = Color.FromArgb(29, 77, 109);
            comboPort.FocusedState.BorderColor = Color.FromArgb(29, 77, 109);
            comboPort.Font = new Font("Segoe UI", 10F);
            comboPort.ForeColor = Color.FromArgb(38, 50, 66);
            comboPort.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            comboPort.ItemHeight = 30;
            comboPort.Location = new Point(28, 132);
            comboPort.Name = "comboPort";
            comboPort.Size = new Size(338, 36);
            comboPort.TabIndex = 0;
            //
            // refreshPortsButton
            //
            refreshPortsButton.CornerRadius = 8;
            refreshPortsButton.FillColor = Color.FromArgb(232, 239, 245);
            refreshPortsButton.HoverColor = Color.FromArgb(214, 226, 236);
            refreshPortsButton.PressedColor = Color.FromArgb(200, 214, 228);
            refreshPortsButton.TextColor = Color.FromArgb(29, 77, 109);
            refreshPortsButton.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            refreshPortsButton.Glyph = '\uE895';
            refreshPortsButton.Location = new Point(374, 132);
            refreshPortsButton.Name = "refreshPortsButton";
            refreshPortsButton.Size = new Size(38, 39);
            refreshPortsButton.TabIndex = 1;
            refreshPortsButton.TabStop = false;
            refreshPortsButton.Text = "";
            refreshPortsButton.Click += refreshPortsButton_Click;
            //
            // label1
            //
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(68, 88, 112);
            label1.Location = new Point(28, 180);
            label1.Name = "label1";
            label1.Text = "Baud Hızı";
            //
            // comboBaudrate
            //
            comboBaudrate.BackColor = Color.Transparent;
            comboBaudrate.BorderColor = Color.FromArgb(206, 214, 224);
            comboBaudrate.BorderRadius = 8;
            comboBaudrate.DrawMode = DrawMode.OwnerDrawFixed;
            comboBaudrate.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBaudrate.FocusedColor = Color.FromArgb(29, 77, 109);
            comboBaudrate.FocusedState.BorderColor = Color.FromArgb(29, 77, 109);
            comboBaudrate.Font = new Font("Segoe UI", 10F);
            comboBaudrate.ForeColor = Color.FromArgb(38, 50, 66);
            comboBaudrate.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            comboBaudrate.ItemHeight = 30;
            comboBaudrate.Location = new Point(28, 200);
            comboBaudrate.Name = "comboBaudrate";
            comboBaudrate.Size = new Size(188, 36);
            comboBaudrate.TabIndex = 2;
            //
            // labelDataBits
            //
            labelDataBits.AutoSize = true;
            labelDataBits.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelDataBits.ForeColor = Color.FromArgb(68, 88, 112);
            labelDataBits.Location = new Point(224, 180);
            labelDataBits.Name = "labelDataBits";
            labelDataBits.Text = "Veri Biti";
            //
            // comboDataBits
            //
            comboDataBits.BackColor = Color.Transparent;
            comboDataBits.BorderColor = Color.FromArgb(206, 214, 224);
            comboDataBits.BorderRadius = 8;
            comboDataBits.DrawMode = DrawMode.OwnerDrawFixed;
            comboDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDataBits.FocusedColor = Color.FromArgb(29, 77, 109);
            comboDataBits.FocusedState.BorderColor = Color.FromArgb(29, 77, 109);
            comboDataBits.Font = new Font("Segoe UI", 10F);
            comboDataBits.ForeColor = Color.FromArgb(38, 50, 66);
            comboDataBits.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            comboDataBits.ItemHeight = 30;
            comboDataBits.Location = new Point(224, 200);
            comboDataBits.Name = "comboDataBits";
            comboDataBits.Size = new Size(188, 36);
            comboDataBits.TabIndex = 3;
            //
            // labelStop
            //
            labelStop.AutoSize = true;
            labelStop.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelStop.ForeColor = Color.FromArgb(68, 88, 112);
            labelStop.Location = new Point(28, 248);
            labelStop.Name = "labelStop";
            labelStop.Text = "Durma Biti";
            //
            // comboStopBits
            //
            comboStopBits.BackColor = Color.Transparent;
            comboStopBits.BorderColor = Color.FromArgb(206, 214, 224);
            comboStopBits.BorderRadius = 8;
            comboStopBits.DrawMode = DrawMode.OwnerDrawFixed;
            comboStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboStopBits.FocusedColor = Color.FromArgb(29, 77, 109);
            comboStopBits.FocusedState.BorderColor = Color.FromArgb(29, 77, 109);
            comboStopBits.Font = new Font("Segoe UI", 10F);
            comboStopBits.ForeColor = Color.FromArgb(38, 50, 66);
            comboStopBits.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            comboStopBits.ItemHeight = 30;
            comboStopBits.Location = new Point(28, 268);
            comboStopBits.Name = "comboStopBits";
            comboStopBits.Size = new Size(188, 36);
            comboStopBits.TabIndex = 4;
            //
            // labelParity
            //
            labelParity.AutoSize = true;
            labelParity.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelParity.ForeColor = Color.FromArgb(68, 88, 112);
            labelParity.Location = new Point(224, 248);
            labelParity.Name = "labelParity";
            labelParity.Text = "Parite";
            //
            // comboParity
            //
            comboParity.BackColor = Color.Transparent;
            comboParity.BorderColor = Color.FromArgb(206, 214, 224);
            comboParity.BorderRadius = 8;
            comboParity.DrawMode = DrawMode.OwnerDrawFixed;
            comboParity.DropDownStyle = ComboBoxStyle.DropDownList;
            comboParity.FocusedColor = Color.FromArgb(29, 77, 109);
            comboParity.FocusedState.BorderColor = Color.FromArgb(29, 77, 109);
            comboParity.Font = new Font("Segoe UI", 10F);
            comboParity.ForeColor = Color.FromArgb(38, 50, 66);
            comboParity.HoverState.BorderColor = Color.FromArgb(150, 170, 190);
            comboParity.ItemHeight = 30;
            comboParity.Location = new Point(224, 268);
            comboParity.Name = "comboParity";
            comboParity.Size = new Size(188, 36);
            comboParity.TabIndex = 5;
            //
            // separatorPanel
            //
            separatorPanel.BackColor = Color.FromArgb(230, 234, 238);
            separatorPanel.Location = new Point(28, 324);
            separatorPanel.Name = "separatorPanel";
            separatorPanel.Size = new Size(384, 1);
            //
            // sectionProjectLabel
            //
            sectionProjectLabel.AutoSize = true;
            sectionProjectLabel.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            sectionProjectLabel.ForeColor = Color.FromArgb(124, 141, 181);
            sectionProjectLabel.Location = new Point(28, 340);
            sectionProjectLabel.Name = "sectionProjectLabel";
            sectionProjectLabel.Text = "KAYIT BİLGİLERİ";
            //
            // label6
            //
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(68, 88, 112);
            label6.Location = new Point(28, 364);
            label6.Name = "label6";
            label6.Text = "Firma / Proje Adı";
            //
            // projectNameBox
            //
            projectNameBox.Location = new Point(28, 384);
            projectNameBox.Name = "projectNameBox";
            projectNameBox.Size = new Size(384, 36);
            projectNameBox.TabIndex = 6;
            projectNameBox.TextChanged += ProjectInfo_TextChanged;
            //
            // labelSerial
            //
            labelSerial.AutoSize = true;
            labelSerial.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            labelSerial.ForeColor = Color.FromArgb(68, 88, 112);
            labelSerial.Location = new Point(28, 432);
            labelSerial.Name = "labelSerial";
            labelSerial.Text = "Seri Numarası";
            //
            // serialNumberBox
            //
            serialNumberBox.Location = new Point(28, 452);
            serialNumberBox.Name = "serialNumberBox";
            serialNumberBox.Size = new Size(384, 36);
            serialNumberBox.TabIndex = 7;
            serialNumberBox.TextChanged += ProjectInfo_TextChanged;
            //
            // savePreviewLabel
            //
            savePreviewLabel.Font = new Font("Segoe UI", 8.5F);
            savePreviewLabel.ForeColor = Color.FromArgb(110, 125, 140);
            savePreviewLabel.Location = new Point(28, 496);
            savePreviewLabel.Name = "savePreviewLabel";
            savePreviewLabel.Size = new Size(384, 36);
            savePreviewLabel.Text = "";
            //
            // statusLabel
            //
            statusLabel.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            statusLabel.ForeColor = Color.FromArgb(211, 47, 47);
            statusLabel.Location = new Point(28, 540);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(384, 22);
            statusLabel.Text = "● Bağlı değil";
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;
            //
            // connectionButton
            //
            connectionButton.Font = new Font("Segoe UI Semibold", 11.5F, FontStyle.Bold);
            connectionButton.Glyph = '\uE71B';
            connectionButton.Location = new Point(28, 568);
            connectionButton.Name = "connectionButton";
            connectionButton.Size = new Size(384, 52);
            connectionButton.TabIndex = 8;
            connectionButton.Text = "Bağlan";
            connectionButton.Click += connectionButton_Click;
            //
            // connectionSettings
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(440, 642);
            Controls.Add(titleLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(sectionSerialLabel);
            Controls.Add(labelCom);
            Controls.Add(comboPort);
            Controls.Add(refreshPortsButton);
            Controls.Add(label1);
            Controls.Add(comboBaudrate);
            Controls.Add(labelDataBits);
            Controls.Add(comboDataBits);
            Controls.Add(labelStop);
            Controls.Add(comboStopBits);
            Controls.Add(labelParity);
            Controls.Add(comboParity);
            Controls.Add(separatorPanel);
            Controls.Add(sectionProjectLabel);
            Controls.Add(label6);
            Controls.Add(projectNameBox);
            Controls.Add(labelSerial);
            Controls.Add(serialNumberBox);
            Controls.Add(savePreviewLabel);
            Controls.Add(statusLabel);
            Controls.Add(connectionButton);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "connectionSettings";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bağlantı";
            Load += connectionSettings_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label sectionSerialLabel;
        private System.Windows.Forms.Label labelCom;
        private Guna.UI2.WinForms.Guna2ComboBox comboPort;
        private Bass_Calibration_App.IconButton refreshPortsButton;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2ComboBox comboBaudrate;
        private System.Windows.Forms.Label labelDataBits;
        private Guna.UI2.WinForms.Guna2ComboBox comboDataBits;
        private System.Windows.Forms.Label labelStop;
        private Guna.UI2.WinForms.Guna2ComboBox comboStopBits;
        private System.Windows.Forms.Label labelParity;
        private Guna.UI2.WinForms.Guna2ComboBox comboParity;
        private System.Windows.Forms.Panel separatorPanel;
        private System.Windows.Forms.Label sectionProjectLabel;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox projectNameBox;
        private System.Windows.Forms.Label labelSerial;
        private System.Windows.Forms.TextBox serialNumberBox;
        private System.Windows.Forms.Label savePreviewLabel;
        private System.Windows.Forms.Label statusLabel;
        private Bass_Calibration_App.IconButton connectionButton;
    }
}
