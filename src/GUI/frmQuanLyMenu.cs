using System.Globalization;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmQuanLyMenu : Form
    {
        private readonly MenuDichVuBUS _bus = new();
        private bool _isBinding;

        public frmQuanLyMenu()
        {
            InitializeComponent();
        }

        private void FrmQuanLyMenu_Load(object? sender, EventArgs e)
        {
            cboLoaiDV.SelectedIndex = 0;
            ConfigureGrid();
            RefreshGrid();
        }

        private void ConfigureGrid()
        {
            dgvMenu.AutoGenerateColumns = false;
            dgvMenu.Columns.Clear();
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "MaDV",
                HeaderText = "Mã DV",
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "'DV'00", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TenDV", HeaderText = "Tên dịch vụ", FillWeight = 38 });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "LoaiDV", HeaderText = "Loại DV", FillWeight = 18 });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá",
                FillWeight = 18,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0 'đ'",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvMenu.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TonKho",
                HeaderText = "Tồn kho",
                FillWeight = 16,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
        }

        private void RefreshGrid()
        {
            _isBinding = true;
            try
            {
                var list = _bus.GetAllServices();
                dgvMenu.DataSource = null;
                dgvMenu.DataSource = list;
                if (list.Count > 0) Populate(list[0]);
            }
            finally
            {
                _isBinding = false;
            }
        }

        private void DgvMenu_SelectionChanged(object? sender, EventArgs e)
        {
            if (_isBinding) return;
            var item = dgvMenu.SelectedRows.Count > 0
                ? dgvMenu.SelectedRows[0].DataBoundItem as MenuDichVuDTO
                : dgvMenu.CurrentRow?.DataBoundItem as MenuDichVuDTO;
            if (item != null) Populate(item);
        }

        private void Populate(MenuDichVuDTO item)
        {
            txtMaDV.Text = item.MaDV.ToString();
            txtTenDV.Text = item.TenDV;
            int idx = cboLoaiDV.FindStringExact(item.LoaiDV);
            cboLoaiDV.SelectedIndex = idx >= 0 ? idx : 0;
            txtDonGia.Text = item.DonGia.ToString("0", CultureInfo.InvariantCulture);
            numTonKho.Value = Math.Clamp(item.TonKho, (int)numTonKho.Minimum, (int)numTonKho.Maximum);
        }

        private bool TryRead(out MenuDichVuDTO item)
        {
            item = new MenuDichVuDTO();
            if (!decimal.TryParse(txtDonGia.Text.Trim().Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal price) || price < 0)
            {
                MessageBox.Show("Đơn giá phải là số hợp lệ >= 0.", "Dữ liệu không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            int.TryParse(txtMaDV.Text.Trim(), out int maDV);
            item = new MenuDichVuDTO
            {
                MaDV = maDV,
                TenDV = txtTenDV.Text.Trim(),
                LoaiDV = cboLoaiDV.SelectedItem?.ToString() ?? "Đồ uống",
                DonGia = price,
                TonKho = (int)numTonKho.Value
            };
            return true;
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            if (!TryRead(out var item)) return;
            var res = _bus.AddService(item);
            MessageBox.Show(res.Message, "Thêm dịch vụ", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) RefreshGrid();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!TryRead(out var item)) return;
            var res = _bus.UpdateService(item);
            MessageBox.Show(res.Message, "Cập nhật dịch vụ", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) RefreshGrid();
        }

        private void BtnRestock_Click(object? sender, EventArgs e)
        {
            if (!TryRead(out var item) || item.MaDV <= 0) return;
            item.TonKho += 20;
            var res = _bus.UpdateService(item);
            MessageBox.Show(res.Success ? $"Đã nhập thêm +20 cho '{item.TenDV}' (Tồn mới: {item.TonKho})." : res.Message,
                "Nhập kho", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) RefreshGrid();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtMaDV.Text.Trim(), out int maDV) || maDV <= 0) return;
            if (MessageBox.Show($"Bạn có chắc muốn xóa dịch vụ '{txtTenDV.Text}'?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            var res = _bus.DeleteService(maDV);
            MessageBox.Show(res.Message, "Xóa dịch vụ", MessageBoxButtons.OK, res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            if (res.Success) RefreshGrid();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            txtMaDV.Clear();
            txtTenDV.Clear();
            txtDonGia.Clear();
            numTonKho.Value = 20;
            cboLoaiDV.SelectedIndex = 0;
            txtTenDV.Focus();
        }
    }
}
