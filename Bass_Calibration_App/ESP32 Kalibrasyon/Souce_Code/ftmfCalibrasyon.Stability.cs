using System.Globalization;
using System.Media;

namespace Bass_Calibration_App
{
    /// <summary>
    /// Canlı ölçüm / kararlılık göstergesi (isteğe bağlı).
    /// Kapalıyken eski akış aynen çalışır: hız + Enter → tek "query" → gelen değer kutuya yazılır.
    /// Açıkken cihaz sürekli sorgulanır; Enter'dan sonra voltaj seçilen süre boyunca tolerans
    /// içinde kalınca o aralığın ortalaması kutuya yazılır ve sonraki satıra geçilir.
    /// </summary>
    public partial class ftmfCalibrasyon
    {
        private StabilityCard? _stabCard;
        private readonly System.Windows.Forms.Timer _pollTimer = new() { Interval = 200 };
        private readonly List<(double t, double v)> _samples = new();
        private readonly System.Diagnostics.Stopwatch _clock = System.Diagnostics.Stopwatch.StartNew();
        private bool _awaitingReply;
        private double _lastQueryAt = -10;
        private double _pollPauseUntil = -1;
        private string _lastQueryCmd = "";
        private int _captureIndex = -1;
        private double _captureStart;

        private double Now => _clock.Elapsed.TotalSeconds;

        private void SetupStabilityCard()
        {
            if (_stabCard != null) return;

            // sol menüde mod butonlarının altına
            int top = threeSensor.Bottom + 24;
            _stabCard = new StabilityCard
            {
                Location = new Point(threeSensor.Left, top),
                Size = new Size(threeSensor.Width, Math.Min(330, imageButtonConnection.Top - 20 - top)),
                Anchor = AnchorStyles.Top | AnchorStyles.Left,
            };
            panel2.Controls.Add(_stabCard);

            _stabCard.OnChanged += (s, e) =>
            {
                CancelStabilityCapture();
                _samples.Clear();
                _awaitingReply = false;
                if (_stabCard.On) _pollTimer.Start(); else _pollTimer.Stop();
                RefreshStabilityCard();
            };
            _stabCard.SettingsChanged += (s, e) => RefreshStabilityCard();
            _pollTimer.Tick += PollTimer_Tick;
            FormClosed += (s, e) => _pollTimer.Stop();
        }

        private string QueryCommand() =>
            IsThreeSensorMode() ? $"query{GetSelectedSensorIndex() + 1}" : "query";

        private void PollTimer_Tick(object? sender, EventArgs e)
        {
            if (_stabCard is not { On: true }) return;

            if (_serial == null || !_serial.IsOpen) { RefreshStabilityCard(); return; }
            if (Now < _pollPauseUntil) return;                                   // parametre gönderimi vb. sırasında karışmasın
            if (_awaitingReply && Now - _lastQueryAt < 1.5) return;             // cevap beklenirken yeni sorgu yok

            string cmd = QueryCommand();
            if (cmd != _lastQueryCmd)                                             // sensör/mod değişti → eski örnekler geçersiz
            {
                _samples.Clear();
                _lastQueryCmd = cmd;
            }

            try
            {
                _serial.WriteLine(cmd);
                _awaitingReply = true;
                _lastQueryAt = Now;
            }
            catch { /* port kapanmış olabilir; bir sonraki tikte tekrar denenir */ }

            RefreshStabilityCard();
        }

        /// <summary>Serial_LineReceived'den (UI iş parçacığında) çağrılır. true dönerse değer burada tüketilmiştir.</summary>
        private bool TryHandleStabilitySample(double v)
        {
            if (_stabCard is not { On: true }) return false;
            if (Now < _pollPauseUntil) return true;                               // gönderim sırasında gelen satırları yok say

            _awaitingReply = false;
            double t = Now;
            _samples.Add((t, v));
            _samples.RemoveAll(p => p.t < t - 25);

            var st = Analyze(out double mean, out _, out _);
            if (_captureIndex >= 0 && st == StabilityCard.State.Stable)
                CommitCapture(mean, forced: false);

            RefreshStabilityCard();
            return true;
        }

        /// <summary>
        /// Son örneklerden geriye doğru giderek (max−min) ≤ 2×tolerans kalan en uzun aralığı bulur.
        /// Bu aralık seçilen süreyi doldurduysa "kararlı". Yakalama sırasında yalnız Enter sonrası örnekler sayılır.
        /// </summary>
        private StabilityCard.State Analyze(out double mean, out double spreadMv, out double fraction)
        {
            mean = 0; spreadMv = 0; fraction = 0;
            if (_stabCard == null) return StabilityCard.State.Off;

            double from = _captureIndex >= 0 ? _captureStart : double.MinValue;
            var pts = _samples.Where(p => p.t >= from).ToList();
            if (pts.Count < 2) return StabilityCard.State.Waiting;

            double band = 2 * _stabCard.ToleranceMv / 1000.0;
            double lo = double.MaxValue, hi = double.MinValue, sum = 0;
            int n = 0;
            double since = pts[^1].t;
            for (int i = pts.Count - 1; i >= 0; i--)
            {
                double nlo = Math.Min(lo, pts[i].v), nhi = Math.Max(hi, pts[i].v);
                if (nhi - nlo > band) break;
                lo = nlo; hi = nhi; sum += pts[i].v; n++; since = pts[i].t;
            }

            double win = _stabCard.WindowSec;
            double stableFor = Now - since;
            // gösterilen dalgalanma: son pencere içindeki tüm örnekler
            var recent = pts.Where(p => p.t >= Now - win).Select(p => p.v).ToList();
            spreadMv = recent.Count > 0 ? (recent.Max() - recent.Min()) * 1000 : 0;
            fraction = Math.Clamp(stableFor / win, 0, 1);
            mean = n > 0 ? sum / n : pts[^1].v;

            bool enough = n >= 3 && stableFor >= win;
            return enough ? StabilityCard.State.Stable : StabilityCard.State.Settling;
        }

        private void RefreshStabilityCard()
        {
            if (_stabCard == null) return;
            if (!_stabCard.On) { _stabCard.SetState(StabilityCard.State.Off, null, 0, 0, Array.Empty<(double, double)>(), -1, 0); return; }

            var st = Analyze(out _, out double spread, out double frac);
            if (_serial == null || !_serial.IsOpen) st = StabilityCard.State.NoConnection;
            double? last = _samples.Count > 0 ? _samples[^1].v : null;
            _stabCard.SetState(st, last, spread, frac, _samples.ToArray(),
                _captureIndex, _captureIndex >= 0 ? Now - _captureStart : 0);
        }

        /// <summary>VelBox_KeyDown başında çağrılır; canlı ölçüm açıksa Enter/Esc burada işlenir.</summary>
        private bool TryHandleStabilityKey(TextBox box, KeyEventArgs e)
        {
            if (_stabCard is not { On: true }) return false;

            if (e.KeyCode == Keys.Escape && _captureIndex >= 0)
            {
                CancelStabilityCapture();
                _stabCard.SetLastCaptured("Bekleme iptal edildi.");
                e.SuppressKeyPress = true;
                return true;
            }
            if (e.KeyCode != Keys.Enter) return false;
            e.SuppressKeyPress = true;

            if (_serial == null || !_serial.IsOpen)
            {
                MessageBox.Show("Seri port açık değil.");
                return true;
            }

            int idx = (int)box.Tag;
            if (_captureIndex == idx)
            {
                // ikinci Enter: kararlı olmasa da o anki ortalamayı al
                Analyze(out double mean, out _, out _);
                if (_samples.Any(p => p.t >= _captureStart)) CommitCapture(mean, forced: true);
                return true;
            }

            _captureIndex = idx;
            _captureStart = Now;
            voltageBoxes[idx].Text = "";
            RefreshStabilityCard();
            return true;
        }

        private void CommitCapture(double mean, bool forced)
        {
            int idx = _captureIndex;
            if (idx < 0 || idx >= voltageBoxes.Length) return;

            voltageBoxes[idx].Text = mean.ToString("F4", CultureInfo.InvariantCulture);
            _captureIndex = -1;
            _stabCard?.SetLastCaptured(forced
                ? $"Nokta {idx + 1}: {mean:0.0000} V (beklemeden alındı)"
                : $"Nokta {idx + 1}: {mean:0.0000} V alındı ✓");
            (forced ? SystemSounds.Beep : SystemSounds.Asterisk).Play();

            // sonraki satırın hız kutusuna geç
            if (idx + 1 < velocityBoxes.Length)
            {
                velocityBoxes[idx + 1].Focus();
                velocityBoxes[idx + 1].SelectAll();
            }
            RefreshStabilityCard();
        }

        private void CancelStabilityCapture()
        {
            _captureIndex = -1;
            RefreshStabilityCard();
        }

        /// <summary>Sorgu dışı komutlar (parametre gönderimi vb.) sırasında sorgulamayı kısa süre durdurur.</summary>
        private void PauseStabilityPolling(double seconds = 3)
        {
            _pollPauseUntil = Now + seconds;
            _awaitingReply = false;
        }
    }
}
