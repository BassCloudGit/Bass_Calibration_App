namespace Bass_Calibration_App
{
    partial class deviceSelection
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(deviceSelection));
            headerPanel = new Panel();
            headerLine = new Panel();
            pictureBox1 = new PictureBox();
            appNameLabel = new Label();
            contentPanel = new Panel();
            label1 = new Label();
            subtitleLabel = new Label();
            ftmfCard = new DeviceCard();
            picoCard = new DeviceCard();
            wgaaCard = new DeviceCard();
            footerLabel = new Label();
            headerPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            contentPanel.SuspendLayout();
            SuspendLayout();
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.White;
            headerPanel.Controls.Add(headerLine);
            headerPanel.Controls.Add(pictureBox1);
            headerPanel.Controls.Add(appNameLabel);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(1234, 76);
            headerPanel.TabIndex = 0;
            // 
            // headerLine
            // 
            headerLine.BackColor = Color.FromArgb(226, 231, 236);
            headerLine.Dock = DockStyle.Bottom;
            headerLine.Location = new Point(0, 75);
            headerLine.Name = "headerLine";
            headerLine.Size = new Size(1234, 1);
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(28, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(256, 44);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // appNameLabel
            // 
            appNameLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            appNameLabel.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            appNameLabel.ForeColor = Color.FromArgb(110, 125, 140);
            appNameLabel.Location = new Point(906, 24);
            appNameLabel.Name = "appNameLabel";
            appNameLabel.Size = new Size(300, 28);
            appNameLabel.Text = "Kalibrasyon Yazılımı";
            appNameLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // contentPanel
            // 
            contentPanel.Controls.Add(label1);
            contentPanel.Controls.Add(subtitleLabel);
            contentPanel.Controls.Add(ftmfCard);
            contentPanel.Controls.Add(wgaaCard);
            contentPanel.Controls.Add(picoCard);
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.Location = new Point(0, 76);
            contentPanel.Name = "contentPanel";
            contentPanel.Size = new Size(1234, 675);
            contentPanel.TabIndex = 1;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI Semibold", 22F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(29, 77, 109);
            label1.Location = new Point(197, 30);
            label1.Name = "label1";
            label1.Size = new Size(840, 48);
            label1.Text = "Cihaz Seçimi";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // subtitleLabel
            // 
            subtitleLabel.Font = new Font("Segoe UI", 11F);
            subtitleLabel.ForeColor = Color.FromArgb(110, 125, 140);
            subtitleLabel.Location = new Point(197, 80);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(840, 28);
            subtitleLabel.Text = "Çalışmak istediğiniz cihaz ailesini seçin";
            subtitleLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ftmfCard
            // 
            ftmfCard.ActionText = "Kalibrasyona Başla";
            ftmfCard.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            ftmfCard.Location = new Point(77, 134);
            ftmfCard.Name = "ftmfCard";
            ftmfCard.Picture = (Image)resources.GetObject("ftmfPicture.Image");
            ftmfCard.Size = new Size(340, 500);
            ftmfCard.Subtitle = "Termal kütlesel debimetreler";
            ftmfCard.TabIndex = 0;
            ftmfCard.Text = "CTMD · FTMF · FATS";
            ftmfCard.Click += ftmfButton_Click;
            // 
            // wgaaCard
            // 
            wgaaCard.ActionText = "ΔP Hesapla";
            wgaaCard.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            wgaaCard.Location = new Point(447, 134);
            wgaaCard.Name = "wgaaCard";
            wgaaCard.Size = new Size(340, 500);
            wgaaCard.Subtitle = "Pitot tipi debimetreler · fark basınç hesabı";
            wgaaCard.TabIndex = 1;
            wgaaCard.Text = "WGAA";
            wgaaCard.Click += wgaaCard_Click;
            // 
            // picoCard
            // 
            picoCard.Available = false;
            picoCard.Font = new Font("Segoe UI Semibold", 15F, FontStyle.Bold);
            picoCard.Location = new Point(817, 134);
            picoCard.Name = "picoCard";
            picoCard.Picture = (Image)resources.GetObject("picoPicture.Image");
            picoCard.Size = new Size(340, 500);
            picoCard.Subtitle = "Oval dişli debimetreler";
            picoCard.TabIndex = 2;
            picoCard.Text = "PICO";
            picoCard.UnavailableText = "Yakında";
            picoCard.Click += picoButton_Click;
            // 
            // footerLabel
            // 
            footerLabel.Dock = DockStyle.Bottom;
            footerLabel.Font = new Font("Segoe UI", 9F);
            footerLabel.ForeColor = Color.FromArgb(150, 160, 172);
            footerLabel.Location = new Point(0, 751);
            footerLabel.Name = "footerLabel";
            footerLabel.Size = new Size(1234, 32);
            footerLabel.Text = "© Bass Instruments";
            footerLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // deviceSelection
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 250);
            ClientSize = new Size(1234, 783);
            Controls.Add(contentPanel);
            Controls.Add(footerLabel);
            Controls.Add(headerPanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(1100, 780);
            Name = "deviceSelection";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bass Calibration";
            FormClosed += enterenceForm_FormClosed;
            Load += enterenceForm_Load;
            headerPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            contentPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel headerPanel;
        private Panel headerLine;
        private PictureBox pictureBox1;
        private Label appNameLabel;
        private Panel contentPanel;
        private Label label1;
        private Label subtitleLabel;
        private DeviceCard ftmfCard;
        private DeviceCard picoCard;
        private DeviceCard wgaaCard;
        private Label footerLabel;
    }
}
