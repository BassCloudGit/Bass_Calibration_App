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

        // Mevcut FTMF constructor'ı
        public connectionSettings(ftmfCalibrasyon owner)
        {
            InitializeComponent();
            _ftmfCalibrasyon = owner;
            _onConnectionChanged = owner.SetConnectionState;
            _serial.ConnectionChanged += Serial_ConnectionChanged;
        }

        // WGAAKCalibrasyon ve diğer formlar için genel callback constructor'ı
        public connectionSettings(Action<bool> onConnectionChanged)
        {
            InitializeComponent();
            _onConnectionChanged = onConnectionChanged;
            _serial.ConnectionChanged += Serial_ConnectionChanged;
        }

        private void connectionSettings_Load(object sender, EventArgs e)
        {
            comboBaudrate.Items.AddRange(new object[] { "9600", "19200", "38400", "115200" });
            comboBaudrate.SelectedIndex = 0;

            comboPort.Items.AddRange(SerialPort.GetPortNames());
            if (comboPort.Items.Count > 0) comboPort.SelectedIndex = 0;

            comboParity.Items.AddRange(Enum.GetNames(typeof(Parity)));
            comboParity.SelectedItem = "None";

            comboStopBits.Items.AddRange(Enum.GetNames(typeof(StopBits)));
            comboStopBits.SelectedItem = "One";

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
                        connectionButton.Text = "Disconnected";
                        connectionButton.BackColor = Color.Red;
                        _onConnectionChanged?.Invoke(false);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Disconnect error:\n" + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    return;
                }

                // Seçimler
                var portName = comboPort.Text?.Trim();
                if (string.IsNullOrWhiteSpace(portName) ||
                    !SerialPort.GetPortNames().Contains(portName))
                {
                    MessageBox.Show("Please select a valid port.");
                    return;
                }

                int baud = int.Parse(comboBaudrate.Text);
                var parity = (Parity)Enum.Parse(typeof(Parity), comboParity.Text);
                int dataBits = int.Parse(comboDataBits.Text);
                var stopBits = (StopBits)Enum.Parse(typeof(StopBits), comboStopBits.Text);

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
                    MessageBox.Show("Open port timed out (3s).");
                    connectionButton.Text = "Disconnected";
                    connectionButton.BackColor = Color.Red;
                    _onConnectionChanged?.Invoke(false);
                    return;
                }

                // openTask exception fırlattıysa burada yakalanır
                await openTask;

                // Başarılı
                connectionButton.Text = "Connected";
                connectionButton.BackColor = Color.Green;
                _onConnectionChanged?.Invoke(true);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Port baka bir uygulamada kullanılıyor.\n" + ex.Message);
                try { _serial?.Close(); } catch { }
                connectionButton.Text = "Disconnected";
                connectionButton.BackColor = Color.Red;
                _onConnectionChanged?.Invoke(false);
            }
            catch (System.IO.IOException ex)
            {
                MessageBox.Show("Porta ulaşılamıyor. Bağlantıyı kontrol edin .\n" + ex.Message);
                try { _serial?.Close(); } catch { }
                connectionButton.Text = "Disconnected";
                connectionButton.BackColor = Color.Red;
                _onConnectionChanged?.Invoke(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilinmeyen bir hata oluştu :\n" + ex.Message);
                try { _serial?.Close(); } catch { }
                connectionButton.Text = "Disconnected";
                connectionButton.BackColor = Color.Red;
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
                        connectionButton.Text = "Connected";
                        connectionButton.BackColor = Color.Green;
                    }
                    else
                    {
                        connectionButton.Text = "Disconnected";
                        connectionButton.BackColor = Color.Red;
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
