using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO.Ports;
using Bass_Calibration_App.classes;

namespace Bass_Calibration_App
{
    public partial class seriPortForm : Form
    {
        private Button targetButton;
        public static SerialPort Serial = new SerialPort();

        public seriPortForm(Button passedButton)
        {
            InitializeComponent();

            portCombo.Items.AddRange(SerialPort.GetPortNames());
            if (portCombo.Items.Count > 0)
                portCombo.SelectedIndex = 0;

            baudCombo.Items.AddRange(new object[] { "9600", "19200", "38400", "115200" });
            baudCombo.SelectedIndex = 0;

            parityCombo.Items.AddRange(SerialLabels.ParityNames);
            parityCombo.SelectedItem = SerialLabels.ParityText(Parity.None);

            stopBitsCombo.Items.AddRange(SerialLabels.StopBitsNames);
            stopBitsCombo.SelectedItem = SerialLabels.StopBitsText(StopBits.One);

            dataBitsCombo.Items.AddRange(new object[] { "7", "8" });
            dataBitsCombo.SelectedItem = "8";

            this.targetButton = passedButton;
        }

        private void seriPortForm_Load(object sender, EventArgs e)
        {
            if (Serial == null || !Serial.IsOpen)
            {
                connectionButton.BackColor = Color.Red;
                connectionButton.Text = "Bağlı Değil";
            }
            else
            {
                connectionButton.BackColor = Color.Green;
                connectionButton.Text = "Bağlı";
            }
        }

        // >>> SADECE BU YÖNTEM BASİTLEŞTİRİLEREK DONMA ÖNLENDİ <<<
        private async void connectionButton_Click(object sender, EventArgs e)
        {
            // Bağlıysa kapat
            if (Serial != null && Serial.IsOpen)
            {
                try
                {
                    Serial.Close();
                    connectionButton.Text = "Bağlı Değil";
                    connectionButton.BackColor = Color.Red;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Bağlantı kesme hatası:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                return;
            }

            // Bağlı değilse aç
            var portName = portCombo.Text?.Trim();
            if (string.IsNullOrWhiteSpace(portName) ||
                !SerialPort.GetPortNames().Contains(portName))
            {
                MessageBox.Show("Geçerli bir port seçin.");
                return;
            }

            connectionButton.Enabled = false; // çift tıklama/yineleme önle
            try
            {
                // Yeni SerialPort oluştur
                Serial = new SerialPort(
                    portName,
                    int.Parse(baudCombo.Text),
                    SerialLabels.ParseParity(parityCombo.Text),
                    int.Parse(dataBitsCombo.Text),
                    SerialLabels.ParseStopBits(stopBitsCombo.Text)
                )
                {
                    ReadTimeout = 1000,
                    WriteTimeout = 1000
                };

                // Open() UI dışında dene + 3 sn timeout
                var openTask = Task.Run(() => Serial.Open());
                var completed = await Task.WhenAny(openTask, Task.Delay(3000)) == openTask;

                if (!completed)
                {
                    // Timeout
                    try { Serial.Close(); } catch { }
                    Serial = new SerialPort(); // temizle
                    MessageBox.Show("Port açma zaman aşımına uğradı (3 sn).");
                    connectionButton.Text = "Bağlı Değil";
                    connectionButton.BackColor = Color.Red;
                    return;
                }

                // Open() sırasında exception olduysa burada fırlar
                await openTask;

                // Başarılıysa event ve UI güncelle
                var form = this.Owner as ftmfCalibrasyon;
                if (form != null)
                {
                //    Serial.DataReceived += form.SerialPort_DataReceived;
                    form.projectName = projectNameBox.Text.Trim();
                }

                connectionButton.Text = "Bağlı";
                connectionButton.BackColor = Color.Green;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Port başka bir uygulama tarafından kullanılıyor.\n" + ex.Message);
                try { Serial.Close(); } catch { }
            }
            catch (IOException ex)
            {
                MessageBox.Show("Porta erişilemedi. Donanım bağlantısını kontrol edin.\n" + ex.Message);
                try { Serial.Close(); } catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilinmeyen bir hata oluştu:\n" + ex.Message);
                try { Serial.Close(); } catch { }
            }
            finally
            {
                connectionButton.Enabled = true;
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();

            if (Serial == null || !Serial.IsOpen)
            {
                targetButton.BackColor = Color.Red;
                targetButton.Text = "Bağlı Değil";
            }
            else
            {
                targetButton.BackColor = Color.Green;
                targetButton.Text = "Bağlı";
            }
        }

    }
}
