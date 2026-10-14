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
            enterencePanel = new Panel();
            picoButton = new Button();
            picoPicture = new PictureBox();
            label1 = new Label();
            ftmfButton = new Button();
            ftmfPicture = new PictureBox();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            enterencePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picoPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)ftmfPicture).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // enterencePanel
            // 
            enterencePanel.AutoSize = true;
            enterencePanel.BackgroundImageLayout = ImageLayout.None;
            enterencePanel.Controls.Add(picoButton);
            enterencePanel.Controls.Add(picoPicture);
            enterencePanel.Controls.Add(label1);
            enterencePanel.Controls.Add(ftmfButton);
            enterencePanel.Controls.Add(ftmfPicture);
            enterencePanel.Location = new Point(182, 77);
            enterencePanel.Name = "enterencePanel";
            enterencePanel.Size = new Size(810, 672);
            enterencePanel.TabIndex = 0;
            // 
            // picoButton
            // 
            picoButton.Anchor = AnchorStyles.Top;
            picoButton.Cursor = Cursors.Hand;
            picoButton.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            picoButton.ForeColor = Color.FromArgb(37, 57, 111);
            picoButton.Image = (Image)resources.GetObject("picoButton.Image");
            picoButton.ImageAlign = ContentAlignment.MiddleRight;
            picoButton.Location = new Point(467, 485);
            picoButton.Name = "picoButton";
            picoButton.Padding = new Padding(0, 15, 15, 15);
            picoButton.Size = new Size(279, 112);
            picoButton.TabIndex = 10;
            picoButton.Text = "PICO";
            picoButton.UseVisualStyleBackColor = true;
            picoButton.Click += picoButton_Click;
            // 
            // picoPicture
            // 
            picoPicture.Anchor = AnchorStyles.Top;
            picoPicture.Image = (Image)resources.GetObject("picoPicture.Image");
            picoPicture.Location = new Point(467, 149);
            picoPicture.Name = "picoPicture";
            picoPicture.Size = new Size(279, 330);
            picoPicture.TabIndex = 9;
            picoPicture.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.Font = new Font("Microsoft Sans Serif", 18F);
            label1.ForeColor = Color.FromArgb(29, 77, 109);
            label1.Location = new Point(0, 77);
            label1.Name = "label1";
            label1.Size = new Size(808, 51);
            label1.TabIndex = 8;
            label1.Text = "Lütfen Cihaz Seçiniz";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ftmfButton
            // 
            ftmfButton.Anchor = AnchorStyles.Top;
            ftmfButton.Cursor = Cursors.Hand;
            ftmfButton.Font = new Font("Segoe UI Semibold", 11.25F, FontStyle.Bold);
            ftmfButton.ForeColor = Color.FromArgb(37, 57, 111);
            ftmfButton.Image = (Image)resources.GetObject("ftmfButton.Image");
            ftmfButton.ImageAlign = ContentAlignment.MiddleRight;
            ftmfButton.Location = new Point(74, 485);
            ftmfButton.Name = "ftmfButton";
            ftmfButton.Padding = new Padding(15);
            ftmfButton.Size = new Size(279, 112);
            ftmfButton.TabIndex = 7;
            ftmfButton.Text = "CTMD,FTMF,FATS";
            ftmfButton.TextAlign = ContentAlignment.MiddleLeft;
            ftmfButton.UseVisualStyleBackColor = true;
            ftmfButton.Click += ftmfButton_Click;
            // 
            // ftmfPicture
            // 
            ftmfPicture.Anchor = AnchorStyles.Top;
            ftmfPicture.Image = (Image)resources.GetObject("ftmfPicture.Image");
            ftmfPicture.Location = new Point(74, 149);
            ftmfPicture.Name = "ftmfPicture";
            ftmfPicture.Size = new Size(279, 330);
            ftmfPicture.TabIndex = 6;
            ftmfPicture.TabStop = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1234, 80);
            panel1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(447, 64);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // deviceSelection
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.FromArgb(249, 249, 249);
            ClientSize = new Size(1234, 783);
            Controls.Add(panel1);
            Controls.Add(enterencePanel);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1250, 822);
            MinimumSize = new Size(1250, 822);
            Name = "deviceSelection";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bass Calibration";
            FormClosed += enterenceForm_FormClosed;
            Load += enterenceForm_Load;
            Resize += enterenceForm_Resize;
            enterencePanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picoPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)ftmfPicture).EndInit();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Panel enterencePanel;
        private Button picoButton;
        private Label label1;
        private Button ftmfButton;
        private PictureBox ftmfPicture;
        private PictureBox picoPicture;
        private Panel panel1;
        private PictureBox pictureBox1;
    }
}
