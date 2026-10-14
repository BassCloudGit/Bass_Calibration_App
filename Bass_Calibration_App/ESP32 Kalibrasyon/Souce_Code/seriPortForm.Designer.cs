namespace Bass_Calibration_App
{
    partial class seriPortForm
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
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            stateLabel = new Label();
            connectionButton = new Button();
            connectionLabel = new Label();
            baudCombo = new ComboBox();
            portCombo = new ComboBox();
            label1 = new Label();
            stopBitsCombo = new ComboBox();
            parityCombo = new ComboBox();
            projectNameBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cancelButton = new Button();
            label6 = new Label();
            dataBits = new Label();
            dataBitsCombo = new ComboBox();
            SuspendLayout();
            // 
            // stateLabel
            // 
            stateLabel.AutoSize = true;
            stateLabel.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            stateLabel.ForeColor = Color.DarkBlue;
            stateLabel.Location = new Point(59, 145);
            stateLabel.Name = "stateLabel";
            stateLabel.Size = new Size(0, 30);
            stateLabel.TabIndex = 18;
            // 
            // connectionButton
            // 
            connectionButton.Location = new Point(34, 457);
            connectionButton.Name = "connectionButton";
            connectionButton.Size = new Size(187, 45);
            connectionButton.TabIndex = 17;
            connectionButton.Text = "Connect";
            connectionButton.UseVisualStyleBackColor = true;
            connectionButton.Click += connectionButton_Click;
            // 
            // connectionLabel
            // 
            connectionLabel.AutoSize = true;
            connectionLabel.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            connectionLabel.ForeColor = SystemColors.Desktop;
            connectionLabel.Location = new Point(53, 258);
            connectionLabel.Name = "connectionLabel";
            connectionLabel.Size = new Size(0, 30);
            connectionLabel.TabIndex = 16;
            // 
            // baudCombo
            // 
            baudCombo.DropDownWidth = 130;
            baudCombo.FormattingEnabled = true;
            baudCombo.Location = new Point(34, 120);
            baudCombo.Name = "baudCombo";
            baudCombo.Size = new Size(130, 23);
            baudCombo.TabIndex = 13;
            // 
            // portCombo
            // 
            portCombo.DropDownWidth = 130;
            portCombo.FormattingEnabled = true;
            portCombo.Location = new Point(34, 55);
            portCombo.Name = "portCombo";
            portCombo.Size = new Size(275, 23);
            portCombo.TabIndex = 12;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            label1.ForeColor = SystemColors.Desktop;
            label1.Location = new Point(56, 367);
            label1.Name = "label1";
            label1.Size = new Size(0, 30);
            label1.TabIndex = 23;
            // 
            // stopBitsCombo
            // 
            stopBitsCombo.DropDownWidth = 130;
            stopBitsCombo.FormattingEnabled = true;
            stopBitsCombo.Location = new Point(34, 310);
            stopBitsCombo.Name = "stopBitsCombo";
            stopBitsCombo.Size = new Size(130, 23);
            stopBitsCombo.TabIndex = 20;
            // 
            // parityCombo
            // 
            parityCombo.DropDownWidth = 130;
            parityCombo.FormattingEnabled = true;
            parityCombo.Location = new Point(34, 245);
            parityCombo.Name = "parityCombo";
            parityCombo.Size = new Size(130, 23);
            parityCombo.TabIndex = 19;
            // 
            // projectNameBox
            // 
            projectNameBox.BorderStyle = BorderStyle.FixedSingle;
            projectNameBox.Location = new Point(35, 400);
            projectNameBox.Multiline = true;
            projectNameBox.Name = "projectNameBox";
            projectNameBox.Size = new Size(394, 37);
            projectNameBox.TabIndex = 24;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.ForeColor = Color.FromArgb(124, 141, 181);
            label2.Location = new Point(34, 25);
            label2.Name = "label2";
            label2.Size = new Size(57, 25);
            label2.TabIndex = 25;
            label2.Text = "PORT";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 14.25F);
            label3.ForeColor = Color.FromArgb(124, 141, 181);
            label3.Location = new Point(34, 90);
            label3.Name = "label3";
            label3.Size = new Size(103, 25);
            label3.TabIndex = 26;
            label3.Text = "BAUDRATE";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 14.25F);
            label4.ForeColor = Color.FromArgb(124, 141, 181);
            label4.Location = new Point(34, 215);
            label4.Name = "label4";
            label4.Size = new Size(71, 25);
            label4.TabIndex = 27;
            label4.Text = "PARİTY";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F);
            label5.ForeColor = Color.FromArgb(124, 141, 181);
            label5.Location = new Point(34, 280);
            label5.Name = "label5";
            label5.Size = new Size(97, 25);
            label5.TabIndex = 28;
            label5.Text = "STOP BITS";
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(258, 457);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(187, 45);
            cancelButton.TabIndex = 29;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 14.25F);
            label6.ForeColor = Color.FromArgb(124, 141, 181);
            label6.Location = new Point(34, 367);
            label6.Name = "label6";
            label6.Size = new Size(145, 25);
            label6.TabIndex = 30;
            label6.Text = "PROJECT NAME";
            // 
            // dataBits
            // 
            dataBits.AutoSize = true;
            dataBits.Font = new Font("Segoe UI", 14.25F);
            dataBits.ForeColor = Color.FromArgb(124, 141, 181);
            dataBits.Location = new Point(34, 150);
            dataBits.Name = "dataBits";
            dataBits.Size = new Size(98, 25);
            dataBits.TabIndex = 32;
            dataBits.Text = "DATA BITS";
            // 
            // dataBitsCombo
            // 
            dataBitsCombo.DropDownWidth = 130;
            dataBitsCombo.FormattingEnabled = true;
            dataBitsCombo.Location = new Point(35, 180);
            dataBitsCombo.Name = "dataBitsCombo";
            dataBitsCombo.Size = new Size(130, 23);
            dataBitsCombo.TabIndex = 31;
            // 
            // seriPortForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(545, 555);
            Controls.Add(dataBits);
            Controls.Add(dataBitsCombo);
            Controls.Add(projectNameBox);
            Controls.Add(label6);
            Controls.Add(cancelButton);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(stopBitsCombo);
            Controls.Add(parityCombo);
            Controls.Add(stateLabel);
            Controls.Add(connectionButton);
            Controls.Add(connectionLabel);
            Controls.Add(baudCombo);
            Controls.Add(portCombo);
            Name = "seriPortForm";
            Text = "Connection Setup";
            Load += seriPortForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label stateLabel;
        private Button connectionButton;
        private Label connectionLabel;
        private ComboBox baudCombo;
        private ComboBox portCombo;
        private Label label1;
        private ComboBox stopBitsCombo;
        private ComboBox parityCombo;
        private TextBox projectNameBox;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button cancelButton;
        private Label label6;
        private Label dataBits;
        private ComboBox dataBitsCombo;
    }
}