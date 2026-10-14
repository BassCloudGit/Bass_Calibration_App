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
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges1 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges2 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges3 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges4 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges5 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges6 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges7 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges8 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges9 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            Guna.UI2.WinForms.Suite.CustomizableEdges customizableEdges10 = new Guna.UI2.WinForms.Suite.CustomizableEdges();
            labelDataBits = new Label();
            labelParity = new Label();
            labelStop = new Label();
            label1 = new Label();
            labelCom = new Label();
            connectionButton = new Button();
            comboPort = new Guna.UI2.WinForms.Guna2ComboBox();
            comboBaudrate = new Guna.UI2.WinForms.Guna2ComboBox();
            comboStopBits = new Guna.UI2.WinForms.Guna2ComboBox();
            comboParity = new Guna.UI2.WinForms.Guna2ComboBox();
            comboDataBits = new Guna.UI2.WinForms.Guna2ComboBox();
            projectNameBox = new TextBox();
            label6 = new Label();
            SuspendLayout();
            // 
            // labelDataBits
            // 
            labelDataBits.AutoSize = true;
            labelDataBits.Font = new Font("Microsoft Sans Serif", 15F);
            labelDataBits.ForeColor = Color.FromArgb(29, 77, 109);
            labelDataBits.Location = new Point(70, 341);
            labelDataBits.Margin = new Padding(4, 0, 4, 0);
            labelDataBits.Name = "labelDataBits";
            labelDataBits.Size = new Size(90, 25);
            labelDataBits.TabIndex = 21;
            labelDataBits.Text = "Data Bits";
            // 
            // labelParity
            // 
            labelParity.AutoSize = true;
            labelParity.Font = new Font("Microsoft Sans Serif", 15F);
            labelParity.ForeColor = Color.FromArgb(29, 77, 109);
            labelParity.Location = new Point(70, 266);
            labelParity.Margin = new Padding(4, 0, 4, 0);
            labelParity.Name = "labelParity";
            labelParity.Size = new Size(61, 25);
            labelParity.TabIndex = 20;
            labelParity.Text = "Parity";
            // 
            // labelStop
            // 
            labelStop.AutoSize = true;
            labelStop.Font = new Font("Microsoft Sans Serif", 15F);
            labelStop.ForeColor = Color.FromArgb(29, 77, 109);
            labelStop.Location = new Point(70, 191);
            labelStop.Margin = new Padding(4, 0, 4, 0);
            labelStop.Name = "labelStop";
            labelStop.Size = new Size(90, 25);
            labelStop.TabIndex = 19;
            labelStop.Text = "Stop Bits";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 15F);
            label1.ForeColor = Color.FromArgb(29, 77, 109);
            label1.Location = new Point(70, 116);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 18;
            label1.Text = "Baudrate";
            // 
            // labelCom
            // 
            labelCom.AutoSize = true;
            labelCom.Font = new Font("Microsoft Sans Serif", 15F);
            labelCom.ForeColor = Color.FromArgb(29, 77, 109);
            labelCom.Location = new Point(70, 40);
            labelCom.Margin = new Padding(4, 0, 4, 0);
            labelCom.Name = "labelCom";
            labelCom.Size = new Size(60, 25);
            labelCom.TabIndex = 17;
            labelCom.Text = "COM";
            // 
            // connectionButton
            // 
            connectionButton.BackColor = Color.FromArgb(29, 77, 109);
            connectionButton.FlatStyle = FlatStyle.Flat;
            connectionButton.ForeColor = Color.White;
            connectionButton.Location = new Point(70, 492);
            connectionButton.Margin = new Padding(4);
            connectionButton.Name = "connectionButton";
            connectionButton.Size = new Size(365, 70);
            connectionButton.TabIndex = 16;
            connectionButton.Text = "Bağlan";
            connectionButton.UseVisualStyleBackColor = false;
            connectionButton.Click += connectionButton_Click;
            // 
            // comboPort
            // 
            comboPort.BackColor = Color.Transparent;
            comboPort.CustomizableEdges = customizableEdges1;
            comboPort.DrawMode = DrawMode.OwnerDrawFixed;
            comboPort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboPort.FocusedColor = Color.FromArgb(94, 148, 255);
            comboPort.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            comboPort.Font = new Font("Segoe UI", 10F);
            comboPort.ForeColor = Color.FromArgb(68, 88, 112);
            comboPort.ItemHeight = 30;
            comboPort.Location = new Point(70, 69);
            comboPort.Margin = new Padding(4);
            comboPort.Name = "comboPort";
            comboPort.ShadowDecoration.CustomizableEdges = customizableEdges2;
            comboPort.Size = new Size(299, 36);
            comboPort.TabIndex = 22;
            // 
            // comboBaudrate
            // 
            comboBaudrate.BackColor = Color.Transparent;
            comboBaudrate.CustomizableEdges = customizableEdges3;
            comboBaudrate.DrawMode = DrawMode.OwnerDrawFixed;
            comboBaudrate.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBaudrate.FocusedColor = Color.FromArgb(94, 148, 255);
            comboBaudrate.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            comboBaudrate.Font = new Font("Segoe UI", 10F);
            comboBaudrate.ForeColor = Color.FromArgb(68, 88, 112);
            comboBaudrate.ItemHeight = 30;
            comboBaudrate.Location = new Point(70, 144);
            comboBaudrate.Margin = new Padding(4);
            comboBaudrate.Name = "comboBaudrate";
            comboBaudrate.ShadowDecoration.CustomizableEdges = customizableEdges4;
            comboBaudrate.Size = new Size(162, 36);
            comboBaudrate.TabIndex = 23;
            // 
            // comboStopBits
            // 
            comboStopBits.BackColor = Color.Transparent;
            comboStopBits.CustomizableEdges = customizableEdges5;
            comboStopBits.DrawMode = DrawMode.OwnerDrawFixed;
            comboStopBits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboStopBits.FocusedColor = Color.FromArgb(94, 148, 255);
            comboStopBits.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            comboStopBits.Font = new Font("Segoe UI", 10F);
            comboStopBits.ForeColor = Color.FromArgb(68, 88, 112);
            comboStopBits.ItemHeight = 30;
            comboStopBits.Location = new Point(70, 219);
            comboStopBits.Margin = new Padding(4);
            comboStopBits.Name = "comboStopBits";
            comboStopBits.ShadowDecoration.CustomizableEdges = customizableEdges6;
            comboStopBits.Size = new Size(162, 36);
            comboStopBits.TabIndex = 24;
            // 
            // comboParity
            // 
            comboParity.BackColor = Color.Transparent;
            comboParity.CustomizableEdges = customizableEdges7;
            comboParity.DrawMode = DrawMode.OwnerDrawFixed;
            comboParity.DropDownStyle = ComboBoxStyle.DropDownList;
            comboParity.FocusedColor = Color.FromArgb(94, 148, 255);
            comboParity.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            comboParity.Font = new Font("Segoe UI", 10F);
            comboParity.ForeColor = Color.FromArgb(68, 88, 112);
            comboParity.ItemHeight = 30;
            comboParity.Location = new Point(70, 294);
            comboParity.Margin = new Padding(4);
            comboParity.Name = "comboParity";
            comboParity.ShadowDecoration.CustomizableEdges = customizableEdges8;
            comboParity.Size = new Size(162, 36);
            comboParity.TabIndex = 25;
            // 
            // comboDataBits
            // 
            comboDataBits.BackColor = Color.Transparent;
            comboDataBits.CustomizableEdges = customizableEdges9;
            comboDataBits.DrawMode = DrawMode.OwnerDrawFixed;
            comboDataBits.DropDownStyle = ComboBoxStyle.DropDownList;
            comboDataBits.FocusedColor = Color.FromArgb(94, 148, 255);
            comboDataBits.FocusedState.BorderColor = Color.FromArgb(94, 148, 255);
            comboDataBits.Font = new Font("Segoe UI", 10F);
            comboDataBits.ForeColor = Color.FromArgb(68, 88, 112);
            comboDataBits.ItemHeight = 30;
            comboDataBits.Location = new Point(70, 369);
            comboDataBits.Margin = new Padding(4);
            comboDataBits.Name = "comboDataBits";
            comboDataBits.ShadowDecoration.CustomizableEdges = customizableEdges10;
            comboDataBits.Size = new Size(162, 36);
            comboDataBits.TabIndex = 26;
            // 
            // projectNameBox
            // 
            projectNameBox.BorderStyle = BorderStyle.FixedSingle;
            projectNameBox.Location = new Point(70, 443);
            projectNameBox.Multiline = true;
            projectNameBox.Name = "projectNameBox";
            projectNameBox.Size = new Size(394, 37);
            projectNameBox.TabIndex = 31;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 15F);
            label6.ForeColor = Color.FromArgb(29, 77, 109);
            label6.Location = new Point(69, 415);
            label6.Name = "label6";
            label6.Size = new Size(97, 25);
            label6.TabIndex = 32;
            label6.Text = "Proje İsmi";
            // 
            // connectionSettings
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(556, 584);
            Controls.Add(projectNameBox);
            Controls.Add(label6);
            Controls.Add(comboDataBits);
            Controls.Add(comboParity);
            Controls.Add(comboStopBits);
            Controls.Add(comboBaudrate);
            Controls.Add(comboPort);
            Controls.Add(labelDataBits);
            Controls.Add(labelParity);
            Controls.Add(labelStop);
            Controls.Add(label1);
            Controls.Add(labelCom);
            Controls.Add(connectionButton);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "connectionSettings";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Connection";
            Load += connectionSettings_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelDataBits;
        private System.Windows.Forms.Label labelParity;
        private System.Windows.Forms.Label labelStop;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelCom;
        private System.Windows.Forms.Button connectionButton;
        private Guna.UI2.WinForms.Guna2ComboBox comboPort;
        private Guna.UI2.WinForms.Guna2ComboBox comboBaudrate;
        private Guna.UI2.WinForms.Guna2ComboBox comboStopBits;
        private Guna.UI2.WinForms.Guna2ComboBox comboParity;
        private Guna.UI2.WinForms.Guna2ComboBox comboDataBits;
        private TextBox projectNameBox;
        private Label label6;
    }
}