using System.Drawing.Drawing2D;
using System.Drawing.Text;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI.Controls
{
    public abstract class BaseChartPanel : Panel
    {
        public string ChartTitle { get; set; } = string.Empty;

        protected BaseChartPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
        }

        protected void PrepareGraphics(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);
        }

        protected void DrawTitle(Graphics g)
        {
            if (string.IsNullOrWhiteSpace(ChartTitle)) return;
            using var font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            using var brush = new SolidBrush(Color.FromArgb(40, 50, 65));
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };
            g.DrawString(ChartTitle, font, brush, new RectangleF(8, 8, Width - 16, 24), sf);
        }

        protected static string FormatShortMoney(decimal amount)
        {
            if (amount >= 1_000_000m) return $"{amount / 1_000_000m:0.##}tr";
            if (amount >= 1_000m) return $"{amount / 1_000m:0}k";
            return $"{amount:0}";
        }
    }

    /// <summary>
    /// Biểu đồ cột chồng Doanh thu theo ngày (Tiền giờ chơi vs Tiền dịch vụ & đồ uống).
    /// </summary>
    public class DailyStackedRevenueChart : BaseChartPanel
    {
        private List<DailyRevenueDTO> _data = new();

        public DailyStackedRevenueChart()
        {
            ChartTitle = "BIỂU ĐỒ DOANH THU THEO NGÀY (TIỀN GIỜ VS. DỊCH VỤ)";
        }

        public void SetData(List<DailyRevenueDTO> data)
        {
            _data = data ?? new List<DailyRevenueDTO>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            PrepareGraphics(g);
            DrawTitle(g);

            if (_data.Count == 0)
            {
                DrawEmpty(g);
                return;
            }

            // Legend row
            using var legendFont = new Font("Segoe UI", 8.2F);
            Color cHour = Color.FromArgb(59, 110, 194);
            Color cServ = Color.FromArgb(242, 140, 40);
            int legY = 30;
            using (var b1 = new SolidBrush(cHour)) g.FillRectangle(b1, 56, legY + 3, 14, 10);
            g.DrawString("Tiền giờ chơi", legendFont, Brushes.Black, 74, legY);
            using (var b2 = new SolidBrush(cServ)) g.FillRectangle(b2, 178, legY + 3, 14, 10);
            g.DrawString("Tiền dịch vụ & đồ uống", legendFont, Brushes.Black, 196, legY);

            int left = 58;
            int right = Width - 18;
            int top = 54;
            int bottom = Height - 34;
            int plotW = Math.Max(40, right - left);
            int plotH = Math.Max(40, bottom - top);

            decimal maxVal = _data.Max(d => d.TienGioChoi + d.TienDichVu);
            if (maxVal <= 0) maxVal = 1_000_000m;
            decimal step = GetNiceStep(maxVal / 4m);
            decimal yMax = Math.Ceiling(maxVal / step) * step;
            if (yMax <= 0) yMax = 1_000_000m;

            using var gridPen = new Pen(Color.FromArgb(232, 236, 240));
            using var axisPen = new Pen(Color.FromArgb(140, 150, 165));
            using var axisFont = new Font("Segoe UI", 8F);
            using var valFont = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

            int ticks = 4;
            for (int i = 0; i <= ticks; i++)
            {
                decimal val = yMax * i / ticks;
                float y = bottom - (float)(plotH * i / (double)ticks);
                g.DrawLine(gridPen, left, y, right, y);
                g.DrawString(FormatShortMoney(val), axisFont, Brushes.DimGray, new RectangleF(4, y - 8, left - 10, 16), sfRight);
            }

            g.DrawLine(axisPen, left, top, left, bottom);
            g.DrawLine(axisPen, left, bottom, right, bottom);

            float slotW = plotW / (float)_data.Count;
            float barW = Math.Clamp(slotW * 0.56f, 16f, 52f);

            using var bHour = new SolidBrush(cHour);
            using var bServ = new SolidBrush(cServ);

            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                float cx = left + slotW * i + slotW / 2f;
                float bx = cx - barW / 2f;

                float hHour = (float)((double)item.TienGioChoi / (double)yMax * plotH);
                float hServ = (float)((double)item.TienDichVu / (double)yMax * plotH);

                if (hHour > 0)
                    g.FillRectangle(bHour, bx, bottom - hHour, barW, hHour);
                if (hServ > 0)
                    g.FillRectangle(bServ, bx, bottom - hHour - hServ, barW, hServ);

                decimal total = item.TienGioChoi + item.TienDichVu;
                if (total > 0)
                {
                    float topY = bottom - hHour - hServ - 16;
                    g.DrawString(FormatShortMoney(total), valFont, Brushes.Black,
                        new RectangleF(cx - 32, Math.Max(top - 4, topY), 64, 15), sfCenter);
                }

                string xLbl = item.Ngay.ToString("dd/MM");
                g.DrawString(xLbl, axisFont, Brushes.Black, new RectangleF(cx - 28, bottom + 6, 56, 18), sfCenter);
            }
        }

        private static decimal GetNiceStep(decimal raw)
        {
            if (raw <= 100_000m) return 100_000m;
            if (raw <= 250_000m) return 250_000m;
            if (raw <= 500_000m) return 500_000m;
            if (raw <= 1_000_000m) return 1_000_000m;
            return Math.Ceiling(raw / 500_000m) * 500_000m;
        }

        private void DrawEmpty(Graphics g)
        {
            using var font = new Font("Segoe UI", 9F, FontStyle.Italic);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Chưa có dữ liệu doanh thu trong khoảng thời gian đã chọn.", font, Brushes.Gray, ClientRectangle, sf);
        }
    }

    /// <summary>
    /// Biểu đồ tròn Tỷ trọng Doanh thu theo Loại bàn (Pool, Carom, Snooker).
    /// </summary>
    public class TableTypePieChart : BaseChartPanel
    {
        private List<TableTypeRevenueDTO> _data = new();
        private static readonly Color[] Palette =
        {
            Color.FromArgb(59, 110, 194),
            Color.FromArgb(94, 168, 70),
            Color.FromArgb(244, 180, 0),
            Color.FromArgb(142, 68, 173)
        };

        public TableTypePieChart()
        {
            ChartTitle = "TỶ TRỌNG DOANH THU THEO LOẠI BÀN";
        }

        public void SetData(List<TableTypeRevenueDTO> data)
        {
            _data = data ?? new List<TableTypeRevenueDTO>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            PrepareGraphics(g);
            DrawTitle(g);

            decimal total = _data.Sum(d => d.DoanhThu);
            if (_data.Count == 0 || total <= 0)
            {
                using var f = new Font("Segoe UI", 9F, FontStyle.Italic);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Chưa có dữ liệu doanh thu.", f, Brushes.Gray, ClientRectangle, sf);
                return;
            }

            int legendHeight = Math.Max(52, _data.Count * 20 + 10);
            int availH = Math.Max(70, Height - 42 - legendHeight);
            int diameter = Math.Max(70, Math.Min(Width - 44, availH));
            int pieX = (Width - diameter) / 2;
            int pieY = 38 + (availH - diameter) / 2;
            var pieRect = new Rectangle(pieX, pieY, diameter, diameter);

            float startAngle = -90f;
            using var sepPen = new Pen(Color.White, 2f);
            using var pctFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                float sweep = (float)((double)item.DoanhThu / (double)total * 360.0);
                using var brush = new SolidBrush(Palette[i % Palette.Length]);
                g.FillPie(brush, pieRect, startAngle, sweep);
                g.DrawPie(sepPen, pieRect, startAngle, sweep);

                if (sweep >= 25f)
                {
                    double midRad = (startAngle + sweep / 2f) * Math.PI / 180.0;
                    float tx = pieX + diameter / 2f + (float)(Math.Cos(midRad) * diameter * 0.30);
                    float ty = pieY + diameter / 2f + (float)(Math.Sin(midRad) * diameter * 0.30);
                    g.DrawString($"{item.TyTrongPhanTram:0.0}%", pctFont, Brushes.White,
                        new RectangleF(tx - 26, ty - 10, 52, 20), sfCenter);
                }

                startAngle += sweep;
            }

            // Legend phía dưới (không bao giờ tràn mép)
            using var legFont = new Font("Segoe UI", 8.5F);
            int ly = Height - legendHeight + 4;
            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                using var brush = new SolidBrush(Palette[i % Palette.Length]);
                g.FillRectangle(brush, 16, ly + 3, 12, 12);
                string text = $"{item.LoaiBan} ({item.SoBan} bàn): {item.DoanhThu:N0} đ ({item.TyTrongPhanTram:0.0}%)";
                g.DrawString(text, legFont, Brushes.Black, 34, ly);
                ly += 20;
            }
        }
    }

    /// <summary>
    /// Biểu đồ thanh ngang Top 5 Dịch vụ & Đồ uống bán chạy nhất.
    /// </summary>
    public class TopServicesHorizontalBarChart : BaseChartPanel
    {
        private List<TopServiceDTO> _data = new();
        private static readonly Color[] Colors =
        {
            Color.FromArgb(220, 53, 69),
            Color.FromArgb(242, 140, 40),
            Color.FromArgb(59, 110, 194),
            Color.FromArgb(40, 167, 69),
            Color.FromArgb(108, 117, 125)
        };

        public TopServicesHorizontalBarChart()
        {
            ChartTitle = "TOP 5 DỊCH VỤ & ĐỒ UỐNG BÁN CHẠY NHẤT";
        }

        public void SetData(List<TopServiceDTO> data)
        {
            _data = data ?? new List<TopServiceDTO>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            PrepareGraphics(g);
            DrawTitle(g);

            if (_data.Count == 0)
            {
                using var f = new Font("Segoe UI", 9F, FontStyle.Italic);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString("Chưa có dữ liệu dịch vụ bán ra.", f, Brushes.Gray, ClientRectangle, sf);
                return;
            }

            int left = 210;
            int right = Width - 96;
            int top = 40;
            int bottom = Height - 22;
            int plotW = Math.Max(60, right - left);
            int plotH = Math.Max(60, bottom - top);

            int maxQty = Math.Max(1, _data.Max(d => d.TongSoLuongBan));
            float rowH = plotH / (float)_data.Count;
            float barH = Math.Clamp(rowH * 0.54f, 14f, 28f);

            using var axisPen = new Pen(Color.FromArgb(160, 170, 185));
            using var lblFont = new Font("Segoe UI", 8.5F);
            using var valFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var sfRight = new StringFormat
            {
                Alignment = StringAlignment.Far,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            };
            using var sfLeft = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };

            g.DrawLine(axisPen, left, top, left, bottom);

            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                float cy = top + rowH * i + rowH / 2f;
                float bw = (float)(item.TongSoLuongBan / (double)maxQty * plotW);

                g.DrawString(item.TenDV, lblFont, Brushes.Black, new RectangleF(8, cy - 12, left - 14, 24), sfRight);

                using var brush = new SolidBrush(Colors[i % Colors.Length]);
                g.FillRectangle(brush, left + 1, cy - barH / 2f, Math.Max(4, bw), barH);

                string valText = $"{item.TongSoLuongBan} ({FormatShortMoney(item.TongDoanhThu)})";
                g.DrawString(valText, valFont, Brushes.Black, new RectangleF(left + bw + 6, cy - 11, 90, 22), sfLeft);
            }
        }
    }

    /// <summary>
    /// Biểu đồ cột đứng Phân bố lượt khách theo khung giờ trong ngày (Sáng / Chiều / Tối).
    /// </summary>
    public class TimeSlotColumnChart : BaseChartPanel
    {
        private List<TimeSlotStatDTO> _data = new();
        private static readonly Color[] Colors =
        {
            Color.FromArgb(92, 164, 218),
            Color.FromArgb(242, 168, 40),
            Color.FromArgb(220, 53, 69)
        };

        public TimeSlotColumnChart()
        {
            ChartTitle = "PHÂN BỐ LƯỢT KHÁCH THEO KHUNG GIỜ TRONG NGÀY";
        }

        public void SetData(List<TimeSlotStatDTO> data)
        {
            _data = data ?? new List<TimeSlotStatDTO>();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            PrepareGraphics(g);
            DrawTitle(g);

            if (_data.Count == 0) return;

            int left = 46;
            int right = Width - 18;
            int top = 46;
            int bottom = Height - 36;
            int plotW = Math.Max(60, right - left);
            int plotH = Math.Max(50, bottom - top);

            int maxCount = Math.Max(4, _data.Max(d => d.SoLuotMo));
            int yMax = (int)Math.Ceiling((maxCount * 1.2) / 4.0) * 4;

            using var gridPen = new Pen(Color.FromArgb(232, 236, 240));
            using var axisPen = new Pen(Color.FromArgb(140, 150, 165));
            using var axisFont = new Font("Segoe UI", 8.2F);
            using var valFont = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            using var sfRight = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

            for (int i = 0; i <= 4; i++)
            {
                int v = yMax * i / 4;
                float y = bottom - (float)(plotH * i / 4.0);
                g.DrawLine(gridPen, left, y, right, y);
                g.DrawString(v.ToString(), axisFont, Brushes.DimGray, new RectangleF(4, y - 8, left - 10, 16), sfRight);
            }

            g.DrawLine(axisPen, left, top, left, bottom);
            g.DrawLine(axisPen, left, bottom, right, bottom);

            float slotW = plotW / (float)_data.Count;
            float barW = Math.Clamp(slotW * 0.45f, 34f, 76f);

            for (int i = 0; i < _data.Count; i++)
            {
                var item = _data[i];
                float cx = left + slotW * i + slotW / 2f;
                float h = (float)(item.SoLuotMo / (double)yMax * plotH);

                using var brush = new SolidBrush(Colors[i % Colors.Length]);
                if (h > 0)
                    g.FillRectangle(brush, cx - barW / 2f, bottom - h, barW, h);

                g.DrawString($"{item.SoLuotMo} lượt", valFont, Brushes.Black,
                    new RectangleF(cx - 40, Math.Max(top - 8, bottom - h - 18), 80, 16), sfCenter);

                g.DrawString(item.KhungGio, axisFont, Brushes.Black,
                    new RectangleF(cx - slotW / 2f + 2, bottom + 6, slotW - 4, 24), sfCenter);
            }
        }
    }
}
