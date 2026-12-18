namespace Bass_Calibration_App
{
    public partial class deviceSelection : Form
    {
        private FormScaler? _scaler;

        public deviceSelection()
        {
            InitializeComponent();
        }

        private void enterenceForm_Load(object sender, EventArgs e)
        {
            // Pencere büyüdükçe her şey (kartlar, yazılar, logo) orantılı büyür; içerik ortada kalır.
            _scaler = new FormScaler(this, contentPanel);
            _scaler.Limit(pictureBox1, 1.4f);
            _scaler.Apply();
            ftmfCard.Focus();
        }

        private void ftmfButton_Click(object? sender, EventArgs e)
        {
            ftmfCalibrasyon ftmfCalibrasyonForm = new ftmfCalibrasyon();
            ftmfCalibrasyonForm.Show();
            this.Hide();
        }

        private void enterenceForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit(); // tüm uygulamayı kapat
        }

        private void picoButton_Click(object? sender, EventArgs e)
        {
            // PICO kalibrasyonu henüz hazır değil (kart "Yakında" olarak gösteriliyor).
            /*  var form = new WGAAKCalibrasyon();
              form.FormClosed += (s, args) => this.Show();
              form.Show();
              this.Hide();*/
        }
    }
}
