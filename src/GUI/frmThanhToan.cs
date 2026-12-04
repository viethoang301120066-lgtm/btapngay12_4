using System.Data;
using System.Globalization;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmThanhToan : Form
    {
        private readonly HoaDonBUS _bus = new();
        private readonly HoaDonDTO _invoice;
        private readonly DataTable _orderItems;
        private readonly DateTime _checkoutTime;

        private decimal _tienGio;
        private decimal _tienDichVu;
        private decimal _giamGia;

        public frmThanhToan(HoaDonDTO invoice, DataTable orderItems)
        {
            _invoice = invoice;
            _orderItems = orderItems.Copy();
            _checkoutTime = DateTime.Now;
            InitializeComponent();
        }

        private void FrmThanhToan_Load(object? sender, EventArgs e)
        {
            ConfigureGrid();
            dgvItems.DataSource = _orderItems;

            lblInvoiceId.Text = $"#HD{_invoice.MaHD:000}";
            lblTableName.Text = $"{_invoice.TenBan} ({_invoice.GiaTheoGio:N0} đ/giờ)";
            lblTimeRange.Text = $"{_invoice.GioBatDau:HH:mm} → {_checkoutTime:HH:mm dd/MM/yyyy}";

            _tienDichVu = 0;
            foreach (DataRow row in _orderItems.Rows)
            {
                _tienDichVu += Convert.ToDecimal(row["ThanhTien"]);
            }

            Recalculate();
        }

        private void ConfigureGrid()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.Columns.Clear();
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ", FillWeight = 36 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Loại DV", FillWeight = 18 });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "SL",
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá",
                FillWeight = 17,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                FillWeight = 19,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        private void BillingOption_Changed(object? sender, EventArgs e)
        {
            Recalculate();
        }

        private void Recalculate()
        {
            bool round15 = rdoBlock15.Checked;
            var calc = _bus.CalculatePlayTimeCharge(_invoice.GioBatDau, _checkoutTime, _invoice.GiaTheoGio, round15);

            _tienGio = calc.TienGioChoi;
            decimal gross = _tienGio + _tienDichVu;
            decimal discPercent = numDiscountPercent.Value;
            _giamGia = Math.Round(gross * discPercent / 100m, 0);
            decimal finalTotal = Math.Max(0, gross - _giamGia);

            lblDuration.Text = $"{Math.Ceiling(calc.TotalMinutes):0} phút thực tế → Tính {calc.BilledHours:0.##} giờ";
            lblHourCharge.Text = $"{_tienGio:N0} VNĐ";
            lblServiceCharge.Text = $"{_tienDichVu:N0} VNĐ";
            lblDiscountAmount.Text = _giamGia > 0 ? $"-{_giamGia:N0} VNĐ ({discPercent:0}%)" : "0 VNĐ";
            lblFinalTotal.Text = $"{finalTotal:N0} VNĐ";
        }

        private void BtnConfirm_Click(object? sender, EventArgs e)
        {
            var res = _bus.Checkout(_invoice, _checkoutTime, _tienGio, _tienDichVu, _giamGia);
            MessageBox.Show(res.Message,
                res.Success ? "Thanh toán thành công (Commit)" : "Lỗi thanh toán (Rollback)",
                MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (res.Success)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
