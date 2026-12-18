using System;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Windows.Forms;
using Bass_Calibration_App.classes;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json;
using Bass_Calibration_App;

namespace Bass_Senses_Monitora
{
    public partial class connectionSettings : Form
    {
        public readonly SerialSettings _serial = new SerialSettings();
        private readonly ftmfCalibrasyon? _ftmfCalibrasyon;
        private readonly Action<bool>? _onConnectionChanged;
        public string projectName => projectNameBox.Text.Trim();
        public string serialNumber => serialNumberBox.Text.Trim();

        /// <summary>Kayıtlı bir proje açıldığında proje adı ve seri numarasını doldurur.</summary>
        public void SetProjectInfo(string? project, string? serial)
        {
            if (!string.IsNullOrWhiteSpace(project)) projectNameBox.Text = project;
            if (!string.IsNullOrWhiteSpace(serial)) serialNumberBox.Text = serial;
        }

        private bool _uiStyled;

        /// <summary>Metin kutularını modern (yuvarlak) kutulara çevirir; kayıt önizlemesini başlatır.</summary>
        private void StyleUi()
        {
            if (_uiStyled) return;
            _uiStyled = true;

            var font = new Font("Segoe UI", 10.5F);
            foreach (var tb in new[] { projectNameBox, serialNumberBox })
            {
                var host = RoundedInputHost.Wrap(tb, font);
                host.Inner.TextAlign = HorizontalAlignment.Left;
                host.Height = comboPort.Height;   // açılır kutularla aynı yükseklik
            }
            projectNameBox.PlaceholderText = "Örn. ABSOGER";
            serialNumberBox.PlaceholderText = "Örn. 240117";

            SetConnectedUi(_serial.IsOpen);
            UpdateSavePreview();
        }

        private void ProjectInfo_TextChanged(object? sender, EventArgs e) => UpdateSavePreview();

        /// <summary>Girilen proje adı/seri numarasına göre kayıt adını canlı gösterir.</summary>
        private void UpdateSavePreview()
        {
            if (SaveNaming.IsValid(projectName, serialNumber))
            {
                string folder = Path.Combine(SaveNaming.Safe(projectName), "SN" + SaveNaming.SerialCore(serialNumber));
                savePreviewLabel.Text = $"Kayıt: …\\{folder}\\{SaveNaming.BaseName(projectName, serialNumber)}.xlsx / .calib.json / .png";
                savePreviewLabel.ForeColor = Color.FromArgb(110, 125, 140);
            }
            else
            {
                savePreviewLabel.Text = "Kaydetmek için firma/proje adı ve seri numarası gereklidir.";
                savePreviewLabel.ForeColor = Color.FromArgb(180, 120, 40);
            }
        }

        /// <summary>Bağlantı durumuna göre durum satırını ve butonu günceller.</summary>
        private void SetConnectedUi(bool connected)
        {
            if (connected)
            {
                statusLabel.Text = $"● Bağlı — {comboPort.Text} · {comboBaudrate.Text} baud";
                statusLabel.ForeColor = Color.FromArgb(46, 160, 90);
                connectionButton.Text = "Bağlantıyı Kes";
                connectionButton.Glyph = '\uE711';
                connectionButton.FillColor = Color.FromArgb(198, 52, 52);
                connectionButton.HoverColor = Color.FromArgb(220, 70, 70);
                connectionButton.PressedColor = Color.FromArgb(160, 40, 40);
            }
            else
            {
                statusLabel.Text = "● Bağlı değil";
                statusLabel.ForeColor = Color.FromArgb(211, 47, 47);
                connectionButton.Text = "Bağlan";
                connectionButton.Glyph = '\uE71B';
                connectionButton.FillColor = Color.FromArgb(29, 77, 109);
                connectionButton.HoverColor = Color.FromArgb(48, 111, 152);
                connectionButton.PressedColor = Color.FromArgb(22, 60, 86);
            }

            // seri port ayarları bağlıyken değiştirilemesin
            foreach (Control c in new Control[] { comboPort, refreshPortsButton, comboBaudrate, comboDataBits, comboStopBits, comboParity })
                c.Enabled = !connected;

            connectionButton.Invalidate();
        }

        private void refreshPortsButton_Click(object? sender, EventArgs e) => FillPorts();

        /// <summary>COM port listesini yeniler; mümkünse önceki seçimi korur.</summary>
        private void FillPorts()
        {
            string? current = comboPort.SelectedItem?.ToString();
            comboPort.Items.Clear();
            comboPort.Items.AddRange(SerialPort.GetPortNames());
            if (current != null && comboPort.Items.Contains(current))
                comboPort.SelectedItem = current;
            else if (comboPort.Items.Count > 0)
                comboPort.SelectedIndex = 0;
        }

        // Mevcut FTMF constructor'ı
        public connectionSettings(ftmfCalibrasyon owner)
        {
            InitializeComponent();
            StyleUi();
            _ftmfCalibrasyon = owner;
            _onConnectionChanged = owner.SetConnectionState;
            _serial.ConnectionChanged += Serial_ConnectionChanged;
        }

        // WGAAKCalibrasyon ve diğer formlar için genel callback constructor'ı
        public connectionSettings(Action<bool> onConnectionChanged)
        {
            InitializeComponent();
            StyleUi();
            _onConnectionChanged = onConnectionChanged;
            _serial.ConnectionChanged += Serial_ConnectionChanged;
        }

        private void connectionSettings_Load(object sender, EventArgs e)
        {
            comboBaudrate.Items.AddRange(new object[] { "9600", "19200", "38400", "115200" });
            comboBaudrate.SelectedIndex = 0;

            FillPorts();

            comboParity.Items.AddRange(SerialLabels.ParityNames);
            comboParity.SelectedItem = SerialLabels.ParityText(Parity.None);

            comboStopBits.Items.AddRange(SerialLabels.StopBitsNames);
            comboStopBits.SelectedItem = SerialLabels.StopBitsText(StopBits.One);

            comboDataBits.Items.AddRange(new object[] { "8" });
            comboDataBits.SelectedItem = "8";
        }
        private async void connectionButton_Click(object sender, EventArgs e)
        {
            // çift tıklama/yineleme koruması
            if (!connectionButton.Enabled) return;
            connectionButton.Enabled = false;

            try
            {
                // Bağlıysa kapat
                if (_serial != null && _serial.IsOpen)
                {
                    try
                    {
                        _serial.Close();
                        SetConnectedUi(false);
                        _onConnectionChanged?.Invoke(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Bağlantı kesme hatası:\n" + ex.Message, "Hata",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }

                // Seçimler
                var portName = comboPort.Text?.Trim();
                if (string.IsNullOrWhiteSpace(portName) ||
                    !SerialPort.GetPortNames().Contains(portName))
                {
                    MessageBox.Show("Lütfen geçerli bir port seçin.");
                    return;
                }

                int baud = int.Parse(comboBaudrate.Text);
                var parity = SerialLabels.ParseParity(comboParity.Text);
                int dataBits = int.Parse(comboDataBits.Text);
                var stopBits = SerialLabels.ParseStopBits(comboStopBits.Text);

                // UI donmasını önlemek için Open()’ı arka planda dene
                var openTask = Task.Run(() =>
                {
                    // Open içinde exception fırlarsa Task hata alır
                    _serial.Open(portName, baud, parity, dataBits, stopBits);
                });

                // 3 sn timeout
                var completed = await Task.WhenAny(openTask, Task.Delay(3000)) == openTask;
                if (!completed)
                {
                    // zaman aşımı: kapatmayı dene, durum bildir
                    try { _serial.Close(); } catch { }
                    MessageBox.Show("Port açma zaman aşımına uğradı (3 sn).");
                    SetConnectedUi(false);
                    _onConnectionChanged?.Invoke(false);
                    return;
                }

                // openTask exception fırlattıysa burada yakalanır
                await openTask;

                // Başarılı
                SetConnectedUi(true);
                _onConnectionChanged?.Invoke(true);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Port başka bir uygulamada kullanılıyor.\n" + ex.Message);
                try { _serial?.Close(); } catch { }
                SetConnectedUi(false);
                _onConnectionChanged?.Invoke(false);
            }
            catch (System.IO.IOException ex)
            {
                MessageBox.Show("Porta ulaşılamıyor. Bağlantıyı kontrol edin.\n" + ex.Message);
                try { _serial?.Close(); } catch { }
                SetConnectedUi(false);
                _onConnectionChanged?.Invoke(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilinmeyen bir hata oluştu:\n" + ex.Message);
                try { _serial?.Close(); } catch { }
                SetConnectedUi(false);
                _onConnectionChanged?.Invoke(false);
            }
            finally
            {
                connectionButton.Enabled = true;
            }
        }



        private void Serial_ConnectionChanged(object sender, bool connected)
        {
            if (IsHandleCreated)
            {
                BeginInvoke(new Action(() =>
                {
                    if (connected)
                    {
                        SetConnectedUi(true);
                    }
                    else
                    {
                        SetConnectedUi(false);
                    }

                    _onConnectionChanged?.Invoke(connected);
                }));
            }
        }



        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                Hide();
                return;
            }
            base.OnFormClosing(e);
        }

        private void connectionSettings_FormClosed(object sender, FormClosedEventArgs e)
        {
            //  Application.Exit();
        }
    }
}
