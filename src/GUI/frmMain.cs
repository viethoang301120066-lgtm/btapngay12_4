using System.Data;
using System.Globalization;
using BilliardsClub.BUS;
using BilliardsClub.DTO;

namespace BilliardsClub.GUI
{
    public partial class frmMain : Form
    {
        private static readonly Color ColorEmpty = Color.FromArgb(40, 167, 69);      // #28A745
        private static readonly Color ColorPlaying = Color.FromArgb(220, 53, 69);   // #DC3545
        private static readonly Color ColorMaint = Color.FromArgb(108, 117, 125);   // #6C757D

        private readonly BanBidaBUS _banBus = new();
        private readonly MenuDichVuBUS _menuBus = new();
        private readonly HoaDonBUS _hoaDonBus = new();

        private List<BanBidaDTO> _tables = new();
        private readonly Dictionary<int, Button> _tableButtons = new();
        private int _selectedMaBan = 1;
        private HoaDonDTO? _currentInvoice;
        private DataTable _currentOrderTable = new();

        public frmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object? sender, EventArgs e)
        {
            ConfigureOrderGrid();
            splitMain.Panel1MinSize = 440;
            splitMain.Panel2MinSize = 460;
            int targetSplit = Math.Clamp((int)(splitMain.Width * 0.51), splitMain.Panel1MinSize, splitMain.Width - splitMain.Panel2MinSize);
            splitMain.SplitterDistance = targetSplit;

            lblDbStatus.Text = $"Nguồn dữ liệu: {_banBus.GetDataSourceStatus()}";

            LoadMenuServices();
            LoadTablesAndSelect(_selectedMaBan);
            tmrClock.Start();
        }

        private void ConfigureOrderGrid()
        {
            dgvOrderItems.AutoGenerateColumns = false;
            dgvOrderItems.Columns.Clear();

            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "TenDV",
                HeaderText = "Tên dịch vụ / Món",
                FillWeight = 38,
                MinimumWidth = 140
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "LoaiDV",
                HeaderText = "Nhóm",
                FillWeight = 16,
                MinimumWidth = 72
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "SoLuong",
                HeaderText = "SL",
                FillWeight = 10,
                MinimumWidth = 42,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "DonGia",
                HeaderText = "Đơn giá",
                FillWeight = 17,
                MinimumWidth = 80,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
            dgvOrderItems.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ThanhTien",
                HeaderText = "Thành tiền",
                FillWeight = 19,
                MinimumWidth = 90,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "#,##0",
                    FormatProvider = CultureInfo.InvariantCulture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });
        }

        public void LoadMenuServices()
        {
            var services = _menuBus.GetAllServices();
            cboService.DataSource = null;
            cboService.DataSource = services;
            cboService.DisplayMember = "DisplayText";
            cboService.ValueMember = "MaDV";
        }

        public void LoadTablesAndSelect(int preferMaBan)
        {
            _tables = _banBus.GetAllTables();
            RenderVisualTableGrid();

            var target = _tables.FirstOrDefault(t => t.MaBan == preferMaBan) ?? _tables.FirstOrDefault();
            if (target != null)
            {
                SelectTable(target.MaBan);
            }
        }

        private void RenderVisualTableGrid()
        {
            flpTables.SuspendLayout();
            flpTables.Controls.Clear();
            _tableButtons.Clear();

            foreach (var ban in _tables)
            {
                var btn = new Button
                {
                    Size = new Size(192, 118),
                    Margin = new Padding(5),
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Tag = ban.MaBan,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.BorderColor = Color.FromArgb(60, 60, 60);
                btn.Click += TableCard_Click;

                UpdateTableCardAppearance(btn, ban);
                flpTables.Controls.Add(btn);
                _tableButtons[ban.MaBan] = btn;
            }

            flpTables.ResumeLayout(true);
        }

        private void UpdateTableCardAppearance(Button btn, BanBidaDTO ban)
        {
            btn.BackColor = ban.TrangThai switch
            {
                "Đang chơi" => ColorPlaying,
                "Bảo trì" => ColorMaint,
                _ => ColorEmpty
            };

            bool isSelected = ban.MaBan == _selectedMaBan;
            btn.FlatAppearance.BorderSize = isSelected ? 3 : 1;
            btn.FlatAppearance.BorderColor = isSelected ? Color.Black : Color.FromArgb(75, 75, 75);

            string statusLine;
            if (ban.TrangThai == "Đang chơi" && ban.GioBatDauHienTai.HasValue)
            {
                var elapsed = DateTime.Now - ban.GioBatDauHienTai.Value;
                if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
                statusLine = $"ĐANG CHƠI • {elapsed:hh\\:mm\\:ss}";
            }
            else if (ban.TrangThai == "Bảo trì")
            {
                statusLine = "BẢO TRÌ";
            }
            else
            {
                statusLine = "TRỐNG";
            }

            btn.Text = $"{ban.TenBan}\n{ban.LoaiBan}\n{ban.GiaTheoGio:N0} đ/giờ\n{statusLine}";
        }

        private void TableCard_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is int maBan)
            {
                SelectTable(maBan);
            }
        }

        public void SelectTable(int maBan)
        {
            _selectedMaBan = maBan;
            foreach (var ban in _tables)
            {
                if (_tableButtons.TryGetValue(ban.MaBan, out var btn))
                    UpdateTableCardAppearance(btn, ban);
            }

            var selected = _tables.FirstOrDefault(b => b.MaBan == maBan);
            if (selected == null) return;

            lblSelTableVal.Text = selected.TenBan;
            lblSelTypeVal.Text = selected.LoaiBan;
            lblSelRateVal.Text = $"{selected.GiaTheoGio:N0} VNĐ/giờ";
            lblSelStatusVal.Text = selected.TrangThai;

            // Nạp danh sách bàn trống cho chức năng Chuyển bàn
            var emptyTables = _tables.Where(t => t.TrangThai == "Trống" && t.MaBan != selected.MaBan).ToList();
            cboTargetTable.DataSource = null;
            cboTargetTable.DataSource = emptyTables;
            cboTargetTable.DisplayMember = "TenBan";
            cboTargetTable.ValueMember = "MaBan";

            bool isPlaying = selected.TrangThai == "Đang chơi";
            bool isEmpty = selected.TrangThai == "Trống";
            bool isMaint = selected.TrangThai == "Bảo trì";

            btnOpenTable.Enabled = isEmpty;
            btnToggleMaint.Enabled = !isPlaying;
            btnToggleMaint.Text = isMaint ? "Mở lại bàn" : "Bảo trì";
            cboTargetTable.Enabled = isPlaying && emptyTables.Count > 0;
            btnTransferTable.Enabled = isPlaying && emptyTables.Count > 0;

            cboService.Enabled = isPlaying;
            numQty.Enabled = isPlaying;
            btnAddService.Enabled = isPlaying;
            btnDecQty.Enabled = isPlaying;
            btnRemoveItem.Enabled = isPlaying;
            btnCheckout.Enabled = isPlaying;

            if (isPlaying)
            {
                _currentInvoice = _hoaDonBus.GetOpenInvoiceByTable(selected.MaBan);
                if (_currentInvoice != null)
                {
                    lblSelStartVal.Text = _currentInvoice.GioBatDau.ToString("HH:mm:ss dd/MM");
                    _currentOrderTable = _hoaDonBus.GetOrderDetailsDataTable(_currentInvoice.MaHD);
                    dgvOrderItems.DataSource = _currentOrderTable;
                    UpdateLiveAmounts();
                    return;
                }
            }

            _currentInvoice = null;
            lblSelStartVal.Text = "--";
            lblSelElapsedVal.Text = "--";
            _currentOrderTable = new DataTable();
            dgvOrderItems.DataSource = null;
            lblHourEstimate.Text = "0 VNĐ";
            lblServiceTotal.Text = "0 VNĐ";
            lblGrandEstimate.Text = "0 VNĐ";
        }

        private void UpdateLiveAmounts()
        {
            if (_currentInvoice == null) return;

            DateTime now = DateTime.Now;
            var elapsed = now - _currentInvoice.GioBatDau;
            if (elapsed < TimeSpan.Zero) elapsed = TimeSpan.Zero;
            lblSelElapsedVal.Text = $"{elapsed:hh\\:mm\\:ss} ({Math.Ceiling(elapsed.TotalMinutes)} phút)";

            var calc = _hoaDonBus.CalculatePlayTimeCharge(_currentInvoice.GioBatDau, now, _currentInvoice.GiaTheoGio, true);

            decimal tienDV = 0;
            foreach (DataRow row in _currentOrderTable.Rows)
            {
                tienDV += Convert.ToDecimal(row["ThanhTien"]);
            }
            _currentInvoice.TienDichVu = tienDV;

            lblHourEstimate.Text = $"{calc.TienGioChoi:N0} VNĐ ({calc.BilledHours:0.##} giờ)";
            lblServiceTotal.Text = $"{tienDV:N0} VNĐ";
            lblGrandEstimate.Text = $"{calc.TienGioChoi + tienDV:N0} VNĐ";
        }

        private void TmrClock_Tick(object? sender, EventArgs e)
        {
            foreach (var ban in _tables)
            {
                if (ban.TrangThai == "Đang chơi" && _tableButtons.TryGetValue(ban.MaBan, out var btn))
                {
                    UpdateTableCardAppearance(btn, ban);
                }
            }
            if (_currentInvoice != null)
            {
                UpdateLiveAmounts();
            }
        }

        private void BtnOpenTable_Click(object? sender, EventArgs e)
        {
            var selected = _tables.FirstOrDefault(b => b.MaBan == _selectedMaBan);
            if (selected == null) return;

            var res = _hoaDonBus.OpenTable(selected);
            MessageBox.Show(res.Message, "Mở bàn Bida", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success)
            {
                LoadTablesAndSelect(selected.MaBan);
            }
        }

        private void BtnToggleMaint_Click(object? sender, EventArgs e)
        {
            var selected = _tables.FirstOrDefault(b => b.MaBan == _selectedMaBan);
            if (selected == null) return;

            var res = _banBus.ToggleMaintenance(selected);
            MessageBox.Show(res.Message, "Trạng thái bàn", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success)
            {
                LoadTablesAndSelect(selected.MaBan);
            }
        }

        private void BtnTransferTable_Click(object? sender, EventArgs e)
        {
            if (_currentInvoice == null || cboTargetTable.SelectedItem is not BanBidaDTO target) return;

            var confirm = MessageBox.Show(
                $"Chuyển hóa đơn #{_currentInvoice.MaHD} từ '{_currentInvoice.TenBan}' sang '{target.TenBan}'?",
                "Xác nhận chuyển bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            var res = _hoaDonBus.TransferTable(_currentInvoice, target);
            MessageBox.Show(res.Message, "Chuyển bàn", MessageBoxButtons.OK,
                res.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (res.Success)
            {
                LoadTablesAndSelect(target.MaBan);
            }
        }

        private void BtnAddService_Click(object? sender, EventArgs e)
        {
            if (_currentInvoice == null || cboService.SelectedItem is not MenuDichVuDTO service) return;
            int qty = (int)numQty.Value;

            var res = _hoaDonBus.AddOrderItem(_currentInvoice.MaHD, service, qty, _currentOrderTable);
            if (!res.Success)
            {
                MessageBox.Show(res.Message, "Cảnh báo tồn kho / Gọi món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            numQty.Value = 1;
            _currentOrderTable = _hoaDonBus.GetOrderDetailsDataTable(_currentInvoice.MaHD);
            dgvOrderItems.DataSource = _currentOrderTable;
            UpdateLiveAmounts();
        }

        private void BtnDecQty_Click(object? sender, EventArgs e)
        {
            ModifySelectedOrderItem(false);
        }

        private void BtnRemoveItem_Click(object? sender, EventArgs e)
        {
            ModifySelectedOrderItem(true);
        }

        private void ModifySelectedOrderItem(bool removeAll)
        {
            if (_currentInvoice == null || dgvOrderItems.CurrentRow?.DataBoundItem is not DataRowView drv) return;
            int maDV = Convert.ToInt32(drv["MaDV"]);
            var res = _hoaDonBus.DecrementOrRemoveItem(_currentInvoice.MaHD, maDV, removeAll);
            if (!res.Success)
            {
                MessageBox.Show(res.Message, "Lỗi cập nhật món", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _currentOrderTable = _hoaDonBus.GetOrderDetailsDataTable(_currentInvoice.MaHD);
            dgvOrderItems.DataSource = _currentOrderTable;
            UpdateLiveAmounts();
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            if (_currentInvoice == null) return;

            using var dlg = new frmThanhToan(_currentInvoice, _currentOrderTable);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadMenuServices();
                LoadTablesAndSelect(_selectedMaBan);
            }
        }

        private void BtnMenuManage_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmQuanLyMenu();
            dlg.ShowDialog(this);
            LoadMenuServices();
        }

        private void BtnStatistics_Click(object? sender, EventArgs e)
        {
            using var dlg = new frmStatistics();
            dlg.ShowDialog(this);
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            LoadMenuServices();
            LoadTablesAndSelect(_selectedMaBan);
        }
    }
}
