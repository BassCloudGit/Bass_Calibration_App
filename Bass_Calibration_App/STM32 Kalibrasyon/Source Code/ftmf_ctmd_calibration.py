import sys, os, time, datetime, re
from datetime import date
import numpy as np
import serial
from scipy.optimize import curve_fit
import matplotlib
matplotlib.use('Qt5Agg')
import matplotlib.pyplot as plt
import xlsxwriter

from PyQt5 import QtWidgets
from PyQt5.QtWidgets import QApplication, QMainWindow
from PyQt5.QtCore import Qt, QTimer
from PyQt5.QtGui import QPainter, QPen
from PyQt5.QtSerialPort import QSerialPortInfo as s

# =============== Debug ===============
VERBOSE = True
def log(*a):
    if VERBOSE:
        print(*a)

# =============== Global ===============
velocity, voltage = [], []
velocity2, voltage2 = [], []
excelList, k, k2 = [], [], []     # k: poly4 [x^4..x^0], k2: exp [a,b]
checkThat = []
features = []  # [baudrate, comport]

# =============== Utils ===============
def ensure_dir(p): os.makedirs(p, exist_ok=True)

def create_excel():
    date_object = datetime.date.today()
    res = {float(velocity[i]): float(voltage[i]) for i in range(len(velocity))}
    base = os.path.expanduser("~/Desktop/Arsiv"); ensure_dir(base)
    firmadir = os.path.join(base, str(excelList[0] or "Firma")); ensure_dir(firmadir)
    xlsx_path = os.path.join(firmadir, f"{date_object}+{excelList[0] or 'Firma'}+{excelList[1] or 'SeriNo'}.xlsx")
    wb = xlsxwriter.Workbook(xlsx_path); ws = wb.add_worksheet("IlkSayfa")
    ws.write(0,0,"#"); ws.write(0,1,"Hız"); ws.write(0,2,"Voltaj")
    ws.write(0,4,"x4"); ws.write(0,5,"x3"); ws.write(0,6,"x2"); ws.write(0,7,"x1"); ws.write(0,8,"x")
    ws.write(0,10,"a"); ws.write(0,11,"b")
    for idx, spd in enumerate(sorted(res.keys())):
        ws.write(idx+1,0,str(idx+1)); ws.write(idx+1,1,spd); ws.write(idx+1,2,res[spd])
    if len(k)>=5:
        ws.write(1,4,str(k[0])); ws.write(1,5,str(k[1])); ws.write(1,6,str(k[2])); ws.write(1,7,str(k[3])); ws.write(1,8,str(k[4]))
    if len(k2)>=2:
        ws.write(1,10,str(k2[0])); ws.write(1,11,str(k2[1]))
    wb.close(); return xlsx_path

# =============== Fit / Plot ===============
class Matlab:
    def plot(self):
        if len(voltage) < 5 or len(velocity) < 5:
            print("Yetersiz veri: >=5 nokta gerekir.")
            return

        u = np.array(voltage, dtype=float)   # Voltage (x)
        v = np.array(velocity, dtype=float)  # Velocity (y)

        # <4V: exp, ≥4V: poly
        mask_exp  = u < 4.0
        mask_poly = u >= 4.0
        u_exp, v_exp = u[mask_exp],  v[mask_exp]
        u_pol, v_pol = u[mask_poly], v[mask_poly]

        # Poly4 (≥4V varsa onunla, yoksa tüm veriyle)
        use_all = u_pol.size < 5
        u_fit   = u if use_all else u_pol
        v_fit   = v if use_all else v_pol
        if u_fit.size < 5:
            print("Polinom için yeterli nokta yok.")
            return

        pol = np.polyfit(u_fit, v_fit, 4)          # [x^4,x^3,x^2,x,1]
        k[:] = [float(c) for c in pol]             # yuvarlama yok
        log("[FIT] poly4 k:", k)

        # Üssel (<4V) — varsa
        if u_exp.size >= 2:
            def f(x, a, b): return a*np.exp(b*x)
            vmax = np.nanmax(v_exp) if v_exp.size else 1.0
            a0 = float(vmax if np.isfinite(vmax) and vmax > 0 else 1.0)
            popt, _ = curve_fit(f, u_exp, v_exp, p0=[a0, -0.1], maxfev=5000)
            k2[:] = [float(popt[0]), float(popt[1])]   # yuvarlama yok
        else:
            k2[:] = [0.0, 0.0]
        log("[FIT] exp k2:", k2)

        # Grafik
        fig, ax = plt.subplots()
        ax.plot(u, v, 'o', label='Veri')

        # Poly eğri (fit aralığı)
        x_pol_fit = np.linspace(u_fit.min(), u_fit.max(), 400)
        y_pol_fit = np.polyval(pol, x_pol_fit)
        ax.plot(x_pol_fit, y_pol_fit, 'r', lw=2, label='Poly4 (veri aralığı)')

        # Lineer ekstrapolasyon: son ölçümden 10 V’a
        u_last = float(u.max())
        y_last = float(np.polyval(pol, u_last))
        ord_idx = np.argsort(u)
        tail_idx = ord_idx[-3:] if u.size >= 3 else ord_idx
        m_lin, _ = np.polyfit(u[tail_idx], v[tail_idx], 1)
        log(f"[EXTRA] u_last={u_last:.4f}, y_last={y_last:.4f}, m={m_lin:.6f}")
        if 10.0 > u_last:
            x_lin = np.linspace(u_last, 10.0, 200)
            y_lin = y_last + m_lin * (x_lin - u_last)
            ax.plot(x_lin, y_lin, 'r', lw=2, ls=':', label='Lineer ekstrapolasyon (son noktadan)')

        # Üssel eğri: sadece <4V aralığında çiz
        if u_exp.size >= 2:
            x_exp = np.linspace(u_exp.min(), min(4.0, u_fit.min()) if u_fit.size else 4.0, 300)
            y_exp = k2[0] * np.exp(k2[1] * x_exp)
            ax.plot(x_exp, y_exp, 'r', lw=2, label='Exp (<4 V)')

        ax.set_xlabel('Voltage')
        ax.set_ylabel('Velocity')
        ax.legend()

        # Katsayı kutusu (ekranda 4 ondalıkla göster)
        eq = (f"({k[0]:.4f} *x4)({k[1]:.4f} *x3)({k[2]:.4f} *x2)"
              f"({k[3]:.4f} *x)({k[4]:.4f})")
        ax.text(0.02, 0.98, eq + "\n" + eq, transform=ax.transAxes,
                va='top', ha='left',
                bbox=dict(facecolor='white', edgecolor='black', boxstyle='square,pad=0.3'))

        plt.tight_layout()
        plt.show()

        # Kayıt
        try:
            base = os.path.expanduser(f"~/Desktop/Arsiv/{excelList[0] or 'Firma'}")
            os.makedirs(base, exist_ok=True)
            create_excel()
            date_object = datetime.date.today()
            fig.savefig(os.path.join(
                base, f"{date_object}+{excelList[0] or 'Firma'}+{excelList[1] or 'SeriNo'}.png"))
        except Exception as e:
            print("Kayıt hatası:", e)

# =============== Serial ===============
class Uart:
    def __init__(self, comport=None, baudrate=None, mySerialPort=None):
        self._comport = comport
        self._baudrate = baudrate
        self._mySerialPort = mySerialPort

    def _is_open(self):
        return (self._mySerialPort is not None) and self._mySerialPort.is_open

    def _ensure_open(self):
        if self._is_open():
            return True
        if not features:
            print("Baud/port seçilmedi."); return False
        try:
            self._mySerialPort = serial.Serial(
                features[1], features[0], timeout=0.5, write_timeout=1.0
            )
            log(f"[UART] Yeniden açıldı: {features[1]} @{features[0]}")
            return True
        except Exception as e:
            print("Port açılamadı:", e); return False

    def disconnectUart(self):
        try:
            if self._is_open():
                self._mySerialPort.close()
                log("[UART] Port kapatıldı")
        except Exception:
            pass

    def connectUart(self, comport, baudrate):
        if self._is_open():
            log("[UART] Zaten açık"); return
        try:
            self._mySerialPort = serial.Serial(
                comport, baudrate, timeout=0.5, write_timeout=1.0
            )
            log(f"[UART] Açıldı: {comport} @{baudrate}")
        except Exception as e:
            print("Port açılamadı:", e); return

        try:
            self._mySerialPort.reset_input_buffer()
            self._mySerialPort.write(b"ug2dv")
            log("[UART] -> ug2dv (ölçü isteği)")
            time.sleep(0.2)

            raw = self.read_bulk_until(term=b'?', max_time=5.0)
            log(f"[UART] ham len={len(raw)}")
            if VERBOSE and len(raw) < 300:
                log("[UART] ham veri:", repr(raw))

            arr = self.parse_array(raw)
            log(f"[UART] frame={len(arr)}")
            if not arr:
                print("Cihazdan veri gelmedi."); return

            self.fill_arrays(arr)
            log("[DATA] first5:", list(zip(velocity[:5], voltage[:5])))

            Matlab().plot()
            log("[CHECK] k:", k, "k2:", k2)
        except Exception as e:
            print("Okuma hatası:", e)

    def read_bulk_until(self, term: bytes, max_time=5.0):
        buf = []
        t0 = time.time()
        while time.time() - t0 < max_time:
            chunk = self._mySerialPort.read(512)
            if chunk:
                part = chunk.decode('utf-8', errors='ignore')
                buf.append(part)
                if term.decode() in part:
                    break
            else:
                time.sleep(0.01)
        return "".join(buf)

    # STM ölçü formatı: @*vel*volt*@ ... @*vel*volt*@?
    def parse_array(self, raw: str):
        if not raw: return []
        pairs = []
        for m in re.finditer(r'@(?:\*([+-]?\d+(?:\.\d+)?))\*(?:([+-]?\d+(?:\.\d+)?))\*@', raw):
            pairs.append([m.group(1), m.group(2)])
        log("[UART] örnek çerçeve sayısı:", len(pairs))
        return pairs

    def fill_arrays(self, arr):
        velocity.clear(); voltage.clear(); voltage2.clear(); velocity2.clear()
        for pair in arr[:26]:
            try:
                v = float(pair[0]); u = float(pair[1])
                velocity.append(v); voltage.append(u)
                if u < 4.0: voltage2.append(u); velocity2.append(v)
            except:
                continue
        log(f"[DATA] toplam örnek: {len(velocity)}  (<4V: {len(voltage2)})")

    # Coef gönderimi: ug0*...dv (exp’li) veya ug1*...dv (exp’siz)
    def send_serialInfo(self):
        if not self._ensure_open(): return
        has_exp = (len(k2) >= 2 and any(abs(x) > 1e-9 for x in k2))
        if has_exp:
            payload = "ug0*" + "*".join([
                str(int(round(k[0]*1000))),
                str(int(round(k[1]*1000))),
                str(int(round(k[2]*1000))),
                str(int(round(k[3]*1000))),
                str(int(round(k[4]*1000))),
                str(int(round(k2[0]*100000))),  # a x100000
                str(int(round(k2[1]*1000)))     # b x1000
            ]) + "dv"
        else:
            payload = "ug1*" + "*".join([
                str(int(round(k[0]*1000))), str(int(round(k[1]*1000))),
                str(int(round(k[2]*1000))), str(int(round(k[3]*1000))),
                str(int(round(k[4]*1000)))
            ]) + "dv"
        for i in range(1):
            self._mySerialPort.write(payload.encode("utf-8"))
            self._mySerialPort.flush()
            log(f"[UART] -> ({i+1}/3) {payload}")
            time.sleep(0.05)
        print("Gönderilen:", payload)

    # Doğrulama: ug3dv  -> STM sendData2PyQT2() (% ile biter)
    def check(self):
        if not self._ensure_open(): return
        self._mySerialPort.reset_input_buffer()
        self._mySerialPort.write(b"ug3dv")
        log("[UART] -> ug3dv (doğrulama)")
        time.sleep(0.1)
        pkt = self._mySerialPort.read_until(b'%').decode('utf-8', errors='ignore')
        log(f"[UART] <- doğrulama ham: {repr(pkt)}")

        parts = [p for p in pkt.strip().strip('%').split('*') if p]
        vals = []
        for p in parts:
            try: vals.append(float(p))
            except: pass

        if not vals:
            print("Geçersiz paket:", pkt); return

        local = [round(x,2) for x in (k + k2)]
        ok = all(round(v,2) in local for v in vals)
        checkThat[:] = [1 if ok else 0]
        print("Durum:", "Kalibre Edildi" if ok else "Kalibre Edilmedi")
        log("[CHECK] gelen:", vals, "lokal:", local, "sonuç:", ok)

    def set_comport(self, x): self._comport = x
    def set_baudrate(self, x): self._baudrate = x
    def get_comport(self): return self._comport
    def get_baudrate(self): return self._baudrate

# =============== UI ===============
class Window(QMainWindow):
    def __init__(self):
        super().__init__()
        self.uart = Uart()
        self.initUI()
        self.timer = QTimer(self); self.timer.timeout.connect(self.updateData); self.timer.start(800)

    def paintEvent(self, event):
        p = QPainter(self)
        p.setPen(QPen(Qt.black, 5, Qt.SolidLine))
        p.drawLine(989,0,989,750); p.drawLine(670,65,1285,65)
        p.drawLine(670,0,670,750); p.drawLine(0,450,670,450); p.drawLine(350,0,350,450)
        p.end()

    @staticmethod
    def get_available_ports_systemLocations_and_manufacturers():
        return [port.portName() for port in s.availablePorts()]

    def get_serialInfo(self):
        excelList[:] = [
            self.pnlabel.toPlainText().strip() or "Firma",
            self.snlabel.toPlainText().strip() or "SeriNo"
        ]
        self.uart.set_baudrate(int(self.baudrate.currentText()))
        self.uart.set_comport(self.comports.currentText())
        features[:] = [self.uart.get_baudrate(), self.uart.get_comport()]
        log(f"[UI] Bağlan -> {features[1]} @{features[0]}")
        self.uart.connectUart(self.uart.get_comport(), self.uart.get_baudrate())

    def initUI(self):
        self.setGeometry(270,150,1400,750); self.setWindowTitle("FTMF Kalibrasyon")
        QtWidgets.QLabel("COM PORT",self).move(100,50);  QtWidgets.QLabel("BAUD RATE",self).move(100,100)
        QtWidgets.QLabel("STOP BIT",self).move(100,150); QtWidgets.QLabel("DATA BIT",self).move(100,200)
        QtWidgets.QLabel("PARITY",self).move(100,250);   QtWidgets.QLabel("Firma Ismi",self).move(100,300)
        QtWidgets.QLabel("Seri No",self).move(100,350)

        self.pnlabel = QtWidgets.QTextEdit(self); self.pnlabel.move(200,300)
        self.snlabel = QtWidgets.QTextEdit(self); self.snlabel.move(200,350)

        self.comports = QtWidgets.QComboBox(self)
        for p in self.get_available_ports_systemLocations_and_manufacturers(): self.comports.addItem(p)
        self.comports.move(200,50)

        self.baudrate = QtWidgets.QComboBox(self)
        for b in ["1200","2400","4800","9600","38400","115200"]: self.baudrate.addItem(b)
        self.baudrate.setCurrentIndex(3); self.baudrate.move(200,100)

        self.databit = QtWidgets.QComboBox(self); self.databit.addItem("7"); self.databit.addItem("8")
        self.databit.setCurrentIndex(1); self.databit.move(200,150)

        self.stopbit = QtWidgets.QComboBox(self); self.stopbit.addItem("One"); self.stopbit.addItem("Two")
        self.stopbit.setCurrentIndex(0); self.stopbit.move(200,200)

        self.parity = QtWidgets.QComboBox(self); self.parity.addItem("Odd"); self.parity.addItem("Even"); self.parity.addItem("None")
        self.parity.setCurrentIndex(2); self.parity.move(200,250)

        self.btnSendToDev = QtWidgets.QPushButton("Veri Gonder", self); self.btnSendToDev.clicked.connect(self.uart.send_serialInfo); self.btnSendToDev.move(100,400)
        self.btnConnect   = QtWidgets.QPushButton("Bağlan", self);      self.btnConnect.clicked.connect(self.get_serialInfo);      self.btnConnect.move(200,400)
        self.btnCheck     = QtWidgets.QPushButton("Kontrol Et", self);  self.btnCheck.clicked.connect(self.uart.check);            self.btnCheck.move(100,600)
        self.btnClose     = QtWidgets.QPushButton("Kapat", self);       self.btnClose.clicked.connect(self.uart.disconnectUart);   self.btnClose.move(300,400)

        self.checkSituation = QtWidgets.QLabel("Durum : HATA", self)
        self.checkSituation.setStyleSheet("background-color: yellow; border: 1px solid black;"); self.checkSituation.move(100,650)

        QtWidgets.QLabel("Sıra", self).move(700, 0);  QtWidgets.QLabel("Hız",  self).move(800, 0);  QtWidgets.QLabel("Voltaj",self).move(900, 0)
        QtWidgets.QLabel("Sıra", self).move(1050, 0); QtWidgets.QLabel("Hız",  self).move(1150, 0); QtWidgets.QLabel("Voltaj",self).move(1250, 0)

        self.vel_labels, self.volt_labels = [], []
        left_x  = (700, 800, 900); right_x = (1050,1150,1250)
        for i in range(26):
            row = i % 13; col2 = i // 13; basey = 100 + row*50; xs = left_x if col2==0 else right_x
            QtWidgets.QLabel(str(i+1), self).move(xs[0], basey)
            vlab = QtWidgets.QLabel(f"vel{i+1}", self); vlab.move(xs[1], basey)
            ulab = QtWidgets.QLabel(f"vol{i+1}", self); ulab.move(xs[2], basey)
            self.vel_labels.append(vlab); self.volt_labels.append(ulab)

        QtWidgets.QLabel("k1",self).move(125,450); QtWidgets.QLabel("k2",self).move(200,450); QtWidgets.QLabel("k3",self).move(275,450)
        QtWidgets.QLabel("k4",self).move(350,450); QtWidgets.QLabel("k5",self).move(425,450); QtWidgets.QLabel("k6",self).move(500,450); QtWidgets.QLabel("k7",self).move(575,450)
        self.k11=QtWidgets.QLabel("k1",self); self.k11.move(125,500)
        self.k22=QtWidgets.QLabel("k2",self); self.k22.move(200,500)
        self.k33=QtWidgets.QLabel("k3",self); self.k33.move(275,500)
        self.k44=QtWidgets.QLabel("k4",self); self.k44.move(350,500)
        self.k55=QtWidgets.QLabel("k5",self); self.k55.move(425,500)
        self.k66=QtWidgets.QLabel("k6",self); self.k66.move(500,500)
        self.k77=QtWidgets.QLabel("k7",self); self.k77.move(575,500)

    def updateData(self):
        try:
            n = min(len(velocity), len(voltage), 26)
            for i in range(n):
                self.vel_labels[i].setText(str(velocity[i]))
                self.volt_labels[i].setText(str(voltage[i]))
            if len(k)>=5:
                self.k11.setText(f"{k[0]:.4f}")
                self.k22.setText(f"{k[1]:.4f}")
                self.k33.setText(f"{k[2]:.4f}")
                self.k44.setText(f"{k[3]:.4f}")
                self.k55.setText(f"{k[4]:.4f}")
            if len(k2)>=2:
                self.k66.setText(f"{k2[0]:.6f}")  # k6 a: 6 ondalık
                self.k77.setText(f"{k2[1]:.4f}")  # k7 b: 4 ondalık
            if checkThat and checkThat[0]==1:
                self.checkSituation.setStyleSheet("background-color: green; border: 1px solid black;"); self.checkSituation.setText("Durum: OK")
            else:
                self.checkSituation.setStyleSheet("background-color: red; border: 1px solid black;"); self.checkSituation.setText("Durum: HATA")
        except Exception as e:
            print("UI güncelleme hatası:", e)

# =============== main ===============
def main():
    app = QApplication(sys.argv); w = Window(); w.show(); sys.exit(app.exec())

if __name__ == "__main__":
    main()
