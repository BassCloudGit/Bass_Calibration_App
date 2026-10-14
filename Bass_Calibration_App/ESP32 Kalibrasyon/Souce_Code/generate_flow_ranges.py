"""
flowRangeCalculator.cs ve gases.json'daki verileri kullanarak
tum gaz x DN kombinasyonlari icin akis araliklarini hesaplayip
Excel dosyasi olusturur.
"""
import json
import math
from pathlib import Path
from openpyxl import Workbook
from openpyxl.styles import Font, PatternFill, Alignment, Border, Side
from openpyxl.utils import get_column_letter
from openpyxl.chart import LineChart, Reference
from openpyxl.chart.label import DataLabelList
from openpyxl.chart.marker import Marker

BASE = Path(__file__).resolve().parent

# flowRangeCalculator.cs icindeki AirRanges (Nm3/h)
AIR_RANGES = {
    15:  (0.7,      60.0),
    20:  (1.2,     110.0),
    25:  (1.9,     170.0),
    32:  (3.2,     280.0),
    40:  (4.9,     450.0),
    50:  (7.7,     700.0),
    65:  (13.0,   1190.0),
    80:  (19.7,   1800.0),
    100: (30.8,   2820.0),
    125: (48.2,   4410.0),
    150: (69.4,   6360.0),
    200: (123.3, 11300.0),
    250: (192.6, 17670.0),
    300: (277.4, 25440.0),
    350: (377.5, 34630.0),
    400: (493.1, 45230.0),
    450: (624.1, 57250.0),
    500: (770.5, 70680.0),
}

with open(BASE / "gases.json", "r", encoding="utf-8-sig") as f:
    gases = json.load(f)

# Id'ye gore sirala (form da boyle gosteriyor)
gases.sort(key=lambda g: g["Id"])
dn_list = sorted(AIR_RANGES.keys())

wb = Workbook()

# ---- Stiller ----
header_font = Font(bold=True, color="FFFFFF", size=11)
header_fill = PatternFill("solid", fgColor="1F4E78")
subheader_font = Font(bold=True, size=10)
subheader_fill = PatternFill("solid", fgColor="D9E1F2")
center = Alignment(horizontal="center", vertical="center")
thin = Side(border_style="thin", color="BFBFBF")
border = Border(left=thin, right=thin, top=thin, bottom=thin)

def style_header(cell):
    cell.font = header_font
    cell.fill = header_fill
    cell.alignment = center
    cell.border = border

def style_subheader(cell):
    cell.font = subheader_font
    cell.fill = subheader_fill
    cell.alignment = center
    cell.border = border

# ===================================================================
# Sayfa 1: Detay - her gaz x DN kombinasyonu icin bir satir
# ===================================================================
ws = wb.active
ws.title = "Detay"

headers = [
    "Id", "Gaz", "K-Faktor", "DN",
    "qMin (Nm3/h)", "qMax (Nm3/h)",
    "vMin (m/s)", "vMax (m/s)",
]
for col, h in enumerate(headers, 1):
    c = ws.cell(row=1, column=col, value=h)
    style_header(c)

row = 2
for g in gases:
    k = g["SpecificGravity"]
    for dn in dn_list:
        qmin_air, qmax_air = AIR_RANGES[dn]
        qmin = qmin_air * k
        qmax = qmax_air * k
        area = math.pi * (dn / 2000.0) ** 2
        vmin = (qmin / 3600.0) / area
        vmax = (qmax / 3600.0) / area

        ws.cell(row=row, column=1, value=g["Id"])
        ws.cell(row=row, column=2, value=g["Name"])
        ws.cell(row=row, column=3, value=round(k, 4))
        ws.cell(row=row, column=4, value=dn)
        ws.cell(row=row, column=5, value=round(qmin, 4))
        ws.cell(row=row, column=6, value=round(qmax, 4))
        ws.cell(row=row, column=7, value=round(vmin, 2))
        ws.cell(row=row, column=8, value=round(vmax, 2))
        for col in range(1, len(headers) + 1):
            ws.cell(row=row, column=col).border = border
            ws.cell(row=row, column=col).alignment = center
        row += 1

ws.freeze_panes = "A2"
widths = [6, 24, 10, 8, 14, 14, 12, 12]
for i, w in enumerate(widths, 1):
    ws.column_dimensions[get_column_letter(i)].width = w

# ===================================================================
# Sayfa 2: qMax Matrisi - satirlar=gaz, kolonlar=DN
# ===================================================================
def make_matrix_sheet(title, value_fn, unit_label):
    s = wb.create_sheet(title)
    s.cell(row=1, column=1, value=f"{title}  [{unit_label}]")
    s.cell(row=1, column=1).font = Font(bold=True, size=12)
    s.merge_cells(start_row=1, start_column=1, end_row=1, end_column=3 + len(dn_list))

    s.cell(row=2, column=1, value="Id"); style_header(s.cell(row=2, column=1))
    s.cell(row=2, column=2, value="Gaz"); style_header(s.cell(row=2, column=2))
    s.cell(row=2, column=3, value="K"); style_header(s.cell(row=2, column=3))
    for j, dn in enumerate(dn_list, 4):
        c = s.cell(row=2, column=j, value=f"DN {dn}")
        style_header(c)

    r = 3
    for g in gases:
        k = g["SpecificGravity"]
        s.cell(row=r, column=1, value=g["Id"])
        s.cell(row=r, column=2, value=g["Name"])
        s.cell(row=r, column=3, value=round(k, 4))
        for j, dn in enumerate(dn_list, 4):
            qmin_air, qmax_air = AIR_RANGES[dn]
            s.cell(row=r, column=j, value=round(value_fn(qmin_air, qmax_air, k, dn), 4))
        for col in range(1, 4 + len(dn_list)):
            s.cell(row=r, column=col).border = border
            s.cell(row=r, column=col).alignment = center
        r += 1

    s.freeze_panes = "D3"
    s.column_dimensions["A"].width = 6
    s.column_dimensions["B"].width = 24
    s.column_dimensions["C"].width = 10
    for j in range(4, 4 + len(dn_list)):
        s.column_dimensions[get_column_letter(j)].width = 12

make_matrix_sheet(
    "qMax Matrisi",
    lambda qmin_air, qmax_air, k, dn: qmax_air * k,
    "Nm3/h",
)
make_matrix_sheet(
    "qMin Matrisi",
    lambda qmin_air, qmax_air, k, dn: qmin_air * k,
    "Nm3/h",
)
make_matrix_sheet(
    "vMax Matrisi",
    lambda qmin_air, qmax_air, k, dn:
        (qmax_air * k / 3600.0) / (math.pi * (dn / 2000.0) ** 2),
    "m/s",
)
make_matrix_sheet(
    "vMin Matrisi",
    lambda qmin_air, qmax_air, k, dn:
        (qmin_air * k / 3600.0) / (math.pi * (dn / 2000.0) ** 2),
    "m/s",
)

# ===================================================================
# Sayfa: Hava Referans Araliklari
# ===================================================================
ref = wb.create_sheet("Hava Referansi")
ref.cell(row=1, column=1, value="Hava icin kalibrasyon araliklari (0 C, 1.013 bar)")
ref.cell(row=1, column=1).font = Font(bold=True, size=12)
ref.merge_cells(start_row=1, start_column=1, end_row=1, end_column=5)

ref_headers = ["DN", "qMin Air (Nm3/h)", "qMax Air (Nm3/h)", "vMin Air (m/s)", "vMax Air (m/s)"]
for col, h in enumerate(ref_headers, 1):
    style_header(ref.cell(row=2, column=col, value=h))

for i, dn in enumerate(dn_list, 3):
    qmin_air, qmax_air = AIR_RANGES[dn]
    area = math.pi * (dn / 2000.0) ** 2
    vmin = (qmin_air / 3600.0) / area
    vmax = (qmax_air / 3600.0) / area
    ref.cell(row=i, column=1, value=dn)
    ref.cell(row=i, column=2, value=qmin_air)
    ref.cell(row=i, column=3, value=qmax_air)
    ref.cell(row=i, column=4, value=round(vmin, 2))
    ref.cell(row=i, column=5, value=round(vmax, 2))
    for col in range(1, 6):
        ref.cell(row=i, column=col).border = border
        ref.cell(row=i, column=col).alignment = center

ref.freeze_panes = "A3"
for col, w in enumerate([8, 18, 18, 16, 16], 1):
    ref.column_dimensions[get_column_letter(col)].width = w

# ===================================================================
# Sayfa: Hava Grafik (DN <= 50)
# ===================================================================
chart_dns = [dn for dn in dn_list if dn <= 50]

gsheet = wb.create_sheet("Hava Grafik")
gsheet.cell(row=1, column=1, value="Hava - DN 15..50 Akis Araliklari")
gsheet.cell(row=1, column=1).font = Font(bold=True, size=12)
gsheet.merge_cells(start_row=1, start_column=1, end_row=1, end_column=5)

g_headers = ["DN", "qMin Air (Nm3/h)", "qMax Air (Nm3/h)", "vMin Air (m/s)", "vMax Air (m/s)"]
for col, h in enumerate(g_headers, 1):
    style_header(gsheet.cell(row=2, column=col, value=h))

for i, dn in enumerate(chart_dns, 3):
    qmin_air, qmax_air = AIR_RANGES[dn]
    area = math.pi * (dn / 2000.0) ** 2
    vmin = (qmin_air / 3600.0) / area
    vmax = (qmax_air / 3600.0) / area
    gsheet.cell(row=i, column=1, value=dn)
    gsheet.cell(row=i, column=2, value=qmin_air)
    gsheet.cell(row=i, column=3, value=qmax_air)
    gsheet.cell(row=i, column=4, value=round(vmin, 2))
    gsheet.cell(row=i, column=5, value=round(vmax, 2))
    for col in range(1, 6):
        gsheet.cell(row=i, column=col).border = border
        gsheet.cell(row=i, column=col).alignment = center

for col, w in enumerate([8, 18, 18, 16, 16], 1):
    gsheet.column_dimensions[get_column_letter(col)].width = w

last_row = 2 + len(chart_dns)

# qMin/qMax (Nm3/h) grafigi
chart_q = LineChart()
chart_q.title = "Hava qMin / qMax  (DN 15..50)"
chart_q.y_axis.title = "Debi (Nm3/h)"
chart_q.x_axis.title = "DN"
chart_q.height = 12
chart_q.width = 22

data_q = Reference(gsheet, min_col=2, max_col=3, min_row=2, max_row=last_row)
cats = Reference(gsheet, min_col=1, min_row=3, max_row=last_row)
chart_q.add_data(data_q, titles_from_data=True)
chart_q.set_categories(cats)
for s in chart_q.series:
    s.marker = Marker(symbol="circle", size=7)
    s.smooth = False
chart_q.dataLabels = DataLabelList(showVal=True)
gsheet.add_chart(chart_q, "G2")

# vMin/vMax (m/s) grafigi
chart_v = LineChart()
chart_v.title = "Hava vMin / vMax  (DN 15..50)"
chart_v.y_axis.title = "Hiz (m/s)"
chart_v.x_axis.title = "DN"
chart_v.height = 12
chart_v.width = 22

data_v = Reference(gsheet, min_col=4, max_col=5, min_row=2, max_row=last_row)
chart_v.add_data(data_v, titles_from_data=True)
chart_v.set_categories(cats)
for s in chart_v.series:
    s.marker = Marker(symbol="circle", size=7)
    s.smooth = False
chart_v.dataLabels = DataLabelList(showVal=True)
gsheet.add_chart(chart_v, "G28")

# ===================================================================
# Sayfa: DN15-50 Ozet (K-faktor yok, gazlar satir, DN'ler yan yana)
# ===================================================================
small_dn = [dn for dn in dn_list if dn <= 50]
sm = wb.create_sheet("DN15-50 Ozet")
sm.cell(row=1, column=1, value="DN 15-50 - Tum gazlar (yan yana DN)")
sm.cell(row=1, column=1).font = Font(bold=True, size=12)
sm.merge_cells(
    start_row=1, start_column=1,
    end_row=1, end_column=2 + 4 * len(small_dn),
)

# Iki satirli baslik: ust satir DN, alt satir qMin/qMax/vMin/vMax
sm.cell(row=2, column=1, value="Id"); style_header(sm.cell(row=2, column=1))
sm.merge_cells(start_row=2, start_column=1, end_row=3, end_column=1)
sm.cell(row=2, column=2, value="Gaz"); style_header(sm.cell(row=2, column=2))
sm.merge_cells(start_row=2, start_column=2, end_row=3, end_column=2)

col = 3
for dn in small_dn:
    sm.cell(row=2, column=col, value=f"DN {dn}")
    style_header(sm.cell(row=2, column=col))
    sm.merge_cells(start_row=2, start_column=col, end_row=2, end_column=col + 3)
    for j, sub in enumerate(["qMin (Nm3/h)", "qMax (Nm3/h)", "vMin (m/s)", "vMax (m/s)"]):
        c = sm.cell(row=3, column=col + j, value=sub)
        style_subheader(c)
    col += 4

r = 4
for g in gases:
    k = g["SpecificGravity"]
    sm.cell(row=r, column=1, value=g["Id"])
    sm.cell(row=r, column=2, value=g["Name"])
    col = 3
    for dn in small_dn:
        qmin_air, qmax_air = AIR_RANGES[dn]
        area = math.pi * (dn / 2000.0) ** 2
        qmin = qmin_air * k
        qmax = qmax_air * k
        vmin = (qmin / 3600.0) / area
        vmax = (qmax / 3600.0) / area
        sm.cell(row=r, column=col,     value=round(qmin, 4))
        sm.cell(row=r, column=col + 1, value=round(qmax, 4))
        sm.cell(row=r, column=col + 2, value=round(vmin, 2))
        sm.cell(row=r, column=col + 3, value=round(vmax, 2))
        col += 4
    for c in range(1, 3 + 4 * len(small_dn)):
        sm.cell(row=r, column=c).border = border
        sm.cell(row=r, column=c).alignment = center
    r += 1

sm.freeze_panes = "C4"
sm.column_dimensions["A"].width = 6
sm.column_dimensions["B"].width = 24
for i in range(3, 3 + 4 * len(small_dn)):
    sm.column_dimensions[get_column_letter(i)].width = 13

# Sirayi yeniden duzenle
wb.move_sheet("Hava Referansi", offset=-5)
wb.move_sheet("Hava Grafik", offset=-5)
wb.move_sheet("DN15-50 Ozet", offset=-5)

out = BASE / "FlowRanges_TumGazlar.xlsx"
wb.save(out)
print(f"Olusturuldu: {out}")
print(f"Toplam gaz: {len(gases)}, Toplam DN: {len(dn_list)}, Satir: {len(gases) * len(dn_list)}")
