using System;
using System.IO.Ports;
using System.Threading.Tasks;


namespace Bass_Calibration_App.classes
{
    // Protokol komutları tek yerde dursun (değişirse kolay)
    public static class BassProtocol
    {
        public const string Connected = "BassConnected";
        public const string Disconnected = "BassDisconnected";
    }

    public class SerialSettings : IDisposable
    {
        public bool IsOpen => _port.IsOpen;

        public event EventHandler<string> LineReceived;
        public event EventHandler<bool> ConnectionChanged;

        private readonly SerialPort _port = new SerialPort()
        {
            NewLine = "\n",
            ReadTimeout = 1000,
            WriteTimeout = 1000
        };

        public void Open(string port, int baud, Parity parity, int dataBits, StopBits stopBits)
        {
            if (IsOpen) return;

            _port.PortName = port;
            _port.BaudRate = baud;
            _port.Parity = parity;
            _port.DataBits = dataBits;
            _port.StopBits = stopBits;

            _port.DataReceived += OnDataReceived;
            _port.Open();

            SafeWriteLine(BassProtocol.Connected);
            ConnectionChanged?.Invoke(this, true);
        }

        public void Close()
        {
            if (!IsOpen) return;

            SafeWriteLine(BassProtocol.Disconnected);
            try { Task.Delay(50).Wait(); } catch { }

            _port.DataReceived -= OnDataReceived;
            _port.Close();
            ConnectionChanged?.Invoke(this, false);
        }

        public void WriteLine(string command)
        {
            if (!IsOpen) throw new InvalidOperationException("Seri port açık değil.");
            _port.WriteLine(command);
        }

        private void SafeWriteLine(string command)
        {
            try { if (IsOpen) _port.WriteLine(command); } catch { }
        }

        private void OnDataReceived(object _, SerialDataReceivedEventArgs __)
        {
            try
            {
                string line = _port.ReadLine();
                LineReceived?.Invoke(this, line);
            }
            catch { }
        }

        public void Dispose()
        {
            try { if (IsOpen) Close(); _port.Dispose(); } catch { }
        }
    }
}