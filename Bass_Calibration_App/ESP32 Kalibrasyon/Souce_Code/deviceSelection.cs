namespace Bass_Calibration_App
{
    public partial class deviceSelection : Form
    {
        private int borderSize = 2;





        private Rectangle enterancePanelOriginalBounds;
        private Rectangle buttonOriginalBounds;
        private Size originalFormSize;

        Dictionary<Control, Rectangle> originalControlBounds = new Dictionary<Control, Rectangle>();

        public deviceSelection()
        {
            InitializeComponent();

            enterancePanelOriginalBounds = enterencePanel.Bounds;
        }

        private void enterenceForm_Load(object sender, EventArgs e)
        {



            // İlk boyutu burada al
            originalFormSize = this.ClientSize;



        }

        private void enterenceForm_Resize(object sender, EventArgs e)
        {
            float xRatio = (float)this.ClientSize.Width / originalFormSize.Width;
            float yRatio = (float)this.ClientSize.Height / originalFormSize.Height;


        }




        private void ftmfButton_Click(object sender, EventArgs e)
        {
            ftmfCalibrasyon ftmfCalibrasyonForm = new ftmfCalibrasyon();
            ftmfCalibrasyonForm.Show();
            this.Hide();
        }

        private void enterenceForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // tüm uygulamayı kapat
        }

        private void picoButton_Click(object sender, EventArgs e)
        {
          /*  var form = new WGAAKCalibrasyon();
            form.FormClosed += (s, args) => this.Show();
            form.Show();
            this.Hide();*/
        }

    }
}


