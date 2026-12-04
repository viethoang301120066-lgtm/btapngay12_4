using System.Globalization;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmStatistics : Form
    {
        private readonly ThongKeBUS _bus = new();
        private List<TablePerformanceDTO> _lastPerformances = new();
        private List<LowStockItemDTO> _lastLowStock = new();

        public frmStatistics()
        {
            InitializeComponent();
        }

        private void FrmStatistics_Load(object? sender, EventArgs e)
        {
            dtpTo.Value = DateTime.Today;
            dtpFrom.Value = DateTime.Today.AddDays(-6);
            cboLoaiBan.SelectedIndex = 0;

            ConfigureGrids();
            LoadAllStatistics();
        }

        public void SelectTab(int tabIndex)
        {
            if (tabIndex >= 0 && tabIndex < tabStats.TabCount)
                tabStats.SelectedIndex = tabIndex;
        }

        private void ConfigureGrids()
        {
            // Grid 1: Hiệu suất từng bàn
            dgvHieuSuatBan.AutoGenerateColumns = false;
            dgvHieuSuatBan.Columns.Clear();
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaBan",
                HeaderText = "Mã Bàn",
                FillWeight = 7,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenBan", HeaderText = "Tên Bàn", FillWeight = 16 });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiBan", HeaderText = "Loại Bàn", FillWeight = 14 });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuotMo",
                HeaderText = "Lượt Mở",
                FillWeight = 9,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TongGioChoi",
                HeaderText = "Tổng Giờ Chơi",
                FillWeight = 12,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "0.0 'giờ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DoanhThuGio",
                HeaderText = "Doanh Thu Giờ",
                FillWeight = 14,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DoanhThuDichVu",
                HeaderText = "Doanh Thu Dịch Vụ",
                FillWeight = 15,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvHieuSuatBan.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TongCong",
                HeaderText = "Tổng Cộng",
                FillWeight = 13,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight,
                    Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
                }
            });

            // Grid 2: Cảnh báo tồn kho <= 10
            dgvCanhBaoTonKho.AutoGenerateColumns = false;
            dgvCanhBaoTonKho.Columns.Clear();
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaDV",
                HeaderText = "Mã DV",
                FillWeight = 7,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "'DV'00", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên Dịch Vụ / Mặt Hàng", FillWeight = 23 });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Nhóm Hàng", FillWeight = 10 });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn Giá Bán",
                FillWeight = 11,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TonKho",
                HeaderText = "Tồn Kho",
                FillWeight = 8,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DinhMucToiThieu",
                HeaderText = "Định Mức",
                FillWeight = 9,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuongDeXuatNhap",
                HeaderText = "Đề Xuất Nhập",
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvCanhBaoTonKho.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TrangThaiCanhBao",
                HeaderText = "Trạng Thái Cảnh Báo",
                FillWeight = 22,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void LoadAllStatistics()
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;
            if (from > to)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.", "Khoảng thời gian", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string loaiBan = cboLoaiBan.SelectedItem?.ToString() ?? "Tất cả bàn";

            var report = _bus.GetRevenueReport(from, to, loaiBan);
            _lastPerformances = report.TablePerformances;

            // KPI Cards
            lblKpiTotalVal.Text = $"{report.Kpi.TongDoanhThu:N0} đ";
            lblKpiTotalSub.Text = $"Giảm giá đã áp dụng: {report.Kpi.TongGiamGia:N0} đ";

            lblKpiHourVal.Text = $"{report.Kpi.TongTienGio:N0} đ";
            lblKpiHourSub.Text = $"Chiếm {report.Kpi.TyTrongTienGio:0.0}% cơ cấu thu";

            lblKpiServVal.Text = $"{report.Kpi.TongTienDichVu:N0} đ";
            lblKpiServSub.Text = $"Chiếm {report.Kpi.TyTrongDichVu:0.0}% cơ cấu thu";

            lblKpiGuestVal.Text = $"{report.Kpi.TongLuotKhach} Hóa đơn";
            lblKpiGuestSub.Text = $"Trung bình {report.Kpi.TrungBinhHoaDon:N0} đ/hóa đơn";

            // Charts Tab 1
            chartDailyRevenue.SetData(report.DailyRevenues);
            chartTableType.SetData(report.TableTypeRevenues);
            dgvHieuSuatBan.DataSource = null;
            dgvHieuSuatBan.DataSource = _lastPerformances;

            // Charts & Grid Tab 2
            var topServices = _bus.GetTopSellingServices(from, to, 5);
            chartTopServices.SetData(topServices);
            chartTimeSlots.SetData(report.TimeSlots);

            _lastLowStock = _bus.GetLowStockItems(10);
            dgvCanhBaoTonKho.DataSource = null;
            dgvCanhBaoTonKho.DataSource = _lastLowStock;
            lblLowStockSummary.Text = _lastLowStock.Count > 0
                ? $"Cảnh báo tồn kho: Có {_lastLowStock.Count} mặt hàng Đồ ăn/Đồ uống có TonKho <= 10 cần nhập hàng ngay!"
                : "Tồn kho an toàn: Không có mặt hàng Đồ ăn/Đồ uống nào dưới định mức 10.";
        }

        /// <summary>
        /// Tô màu đỏ nổi bật các dòng mặt hàng tồn kho <= 10 bằng sự kiện CellFormatting theo yêu cầu đề bài.
        /// </summary>
        private void DgvCanhBaoTonKho_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBaoTonKho.Rows.Count) return;
            if (dgvCanhBaoTonKho.Rows[e.RowIndex].DataBoundItem is not LowStockItemDTO item) return;

            if (item.TonKho <= 5)
            {
                e.CellStyle!.BackColor = Color.FromArgb(253, 226, 226);
                e.CellStyle.ForeColor = Color.FromArgb(165, 28, 36);
                e.CellStyle.SelectionBackColor = Color.FromArgb(220, 53, 69);
                e.CellStyle.SelectionForeColor = Color.White;
                if (e.ColumnIndex == 4 || e.ColumnIndex == 7)
                    e.CellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            }
            else if (item.TonKho <= 10)
            {
                e.CellStyle!.BackColor = Color.FromArgb(255, 240, 240);
                e.CellStyle.ForeColor = Color.FromArgb(190, 42, 52);
                e.CellStyle.SelectionBackColor = Color.FromArgb(220, 53, 69);
                e.CellStyle.SelectionForeColor = Color.White;
                if (e.ColumnIndex == 4 || e.ColumnIndex == 7)
                    e.CellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            }
        }

        private void BtnFilter_Click(object? sender, EventArgs e)
        {
            LoadAllStatistics();
        }

        private void BtnExportRevenue_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"BaoCaoDoanhThu_{dtpFrom.Value:yyyyMMdd}_{dtpTo.Value:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            _bus.ExportRevenueCsv(sfd.FileName, _lastPerformances);
            MessageBox.Show($"Đã xuất báo cáo doanh thu thành công:\n{sfd.FileName}", "Xuất CSV", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnExportLowStock_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "CSV File (*.csv)|*.csv",
                FileName = $"PhieuNhapKho_CanhBaoTonKho_{DateTime.Today:yyyyMMdd}.csv"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            _bus.ExportLowStockCsv(sfd.FileName, _lastLowStock);
            MessageBox.Show($"Đã xuất phiếu nhập kho ({_lastLowStock.Count} mặt hàng) thành công:\n{sfd.FileName}",
                "Xuất Phiếu Nhập Kho (CSV)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
