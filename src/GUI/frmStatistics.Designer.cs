using BilliardsClub.GUI.Controls;

namespace BilliardsClub.GUI
{
    partial class frmStatistics
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;

        private TableLayoutPanel tlpFilter = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private ComboBox cboLoaiBan = null!;
        private Button btnFilter = null!;
        private Button btnExportRevenue = null!;

        private TabControl tabStats = null!;
        private TabPage tabRevenue = null!;
        private TabPage tabServiceStock = null!;

        // Tab 1 controls
        private TableLayoutPanel tlpTab1 = null!;
        private TableLayoutPanel tlpKpis = null!;
        private Label lblKpiTotalVal = null!;
        private Label lblKpiTotalSub = null!;
        private Label lblKpiHourVal = null!;
        private Label lblKpiHourSub = null!;
        private Label lblKpiServVal = null!;
        private Label lblKpiServSub = null!;
        private Label lblKpiGuestVal = null!;
        private Label lblKpiGuestSub = null!;
        private TableLayoutPanel tlpCharts1 = null!;
        private DailyStackedRevenueChart chartDailyRevenue = null!;
        private TableTypePieChart chartTableType = null!;
        private GroupBox grpTablePerf = null!;
        private DataGridView dgvHieuSuatBan = null!;

        // Tab 2 controls
        private TableLayoutPanel tlpTab2 = null!;
        private TableLayoutPanel tlpCharts2 = null!;
        private TopServicesHorizontalBarChart chartTopServices = null!;
        private TimeSlotColumnChart chartTimeSlots = null!;
        private GroupBox grpLowStock = null!;
        private TableLayoutPanel tlpLowStock = null!;
        private TableLayoutPanel tlpLowStockBar = null!;
        private Label lblLowStockSummary = null!;
        private Button btnExportLowStock = null!;
        private DataGridView dgvCanhBaoTonKho = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpRoot = new TableLayoutPanel();
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            lblStudent = new Label();

            tlpFilter = new TableLayoutPanel();
            dtpFrom = new DateTimePicker();
            dtpTo = new DateTimePicker();
            cboLoaiBan = new ComboBox();
            btnFilter = new Button();
            btnExportRevenue = new Button();

            tabStats = new TabControl();
            tabRevenue = new TabPage();
            tabServiceStock = new TabPage();

            tlpTab1 = new TableLayoutPanel();
            tlpKpis = new TableLayoutPanel();
            lblKpiTotalVal = new Label();
            lblKpiTotalSub = new Label();
            lblKpiHourVal = new Label();
            lblKpiHourSub = new Label();
            lblKpiServVal = new Label();
            lblKpiServSub = new Label();
            lblKpiGuestVal = new Label();
            lblKpiGuestSub = new Label();
            tlpCharts1 = new TableLayoutPanel();
            chartDailyRevenue = new DailyStackedRevenueChart();
            chartTableType = new TableTypePieChart();
            grpTablePerf = new GroupBox();
            dgvHieuSuatBan = new DataGridView();

            tlpTab2 = new TableLayoutPanel();
            tlpCharts2 = new TableLayoutPanel();
            chartTopServices = new TopServicesHorizontalBarChart();
            chartTimeSlots = new TimeSlotColumnChart();
            grpLowStock = new GroupBox();
            tlpLowStock = new TableLayoutPanel();
            tlpLowStockBar = new TableLayoutPanel();
            lblLowStockSummary = new Label();
            btnExportLowStock = new Button();
            dgvCanhBaoTonKho = new DataGridView();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            tlpFilter.SuspendLayout();
            tabStats.SuspendLayout();
            tabRevenue.SuspendLayout();
            tabServiceStock.SuspendLayout();
            tlpTab1.SuspendLayout();
            tlpKpis.SuspendLayout();
            tlpCharts1.SuspendLayout();
            grpTablePerf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHieuSuatBan).BeginInit();
            tlpTab2.SuspendLayout();
            tlpCharts2.SuspendLayout();
            grpLowStock.SuspendLayout();
            tlpLowStock.SuspendLayout();
            tlpLowStockBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBaoTonKho).BeginInit();
            SuspendLayout();

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(10, 8, 10, 10);
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.ColumnCount = 1;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0, 0, 0, 6);
            tlpHeader.RowCount = 2;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Text = "BILLIARDS CLUB MANAGEMENT SYSTEM — BÁO CÁO & THỐNG KÊ KINH DOANH (FRMSTATISTICS)";
            lblTitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 8.8F);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Bài 6.8 (Cơ cấu Doanh thu, Hiệu suất Bàn, Top Dịch vụ & Cảnh báo Tồn kho)";
            lblStudent.UseMnemonic = false;
            tlpHeader.Controls.Add(lblStudent, 0, 1);
            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // tlpFilter
            tlpFilter.AutoSize = true;
            tlpFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFilter.ColumnCount = 9;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFilter.Dock = DockStyle.Fill;
            tlpFilter.Margin = new Padding(0, 0, 0, 8);
            tlpFilter.RowCount = 1;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlpFilter.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Từ ngày:", Margin = new Padding(0, 6, 6, 4) }, 0, 0);
            dtpFrom.CustomFormat = "dd/MM/yyyy";
            dtpFrom.Dock = DockStyle.Fill;
            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.Margin = new Padding(0, 3, 12, 3);
            tlpFilter.Controls.Add(dtpFrom, 1, 0);

            tlpFilter.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Đến ngày:", Margin = new Padding(0, 6, 6, 4) }, 2, 0);
            dtpTo.CustomFormat = "dd/MM/yyyy";
            dtpTo.Dock = DockStyle.Fill;
            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.Margin = new Padding(0, 3, 12, 3);
            tlpFilter.Controls.Add(dtpTo, 3, 0);

            tlpFilter.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Loại bàn:", Margin = new Padding(0, 6, 6, 4) }, 4, 0);
            cboLoaiBan.Dock = DockStyle.Fill;
            cboLoaiBan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiBan.Items.AddRange(new object[] { "Tất cả bàn", "Pool (Lỗ)", "Carom (Phăng)", "Snooker" });
            cboLoaiBan.Margin = new Padding(0, 3, 12, 3);
            tlpFilter.Controls.Add(cboLoaiBan, 5, 0);

            btnFilter.AutoSize = true;
            btnFilter.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFilter.Margin = new Padding(0, 1, 8, 1);
            btnFilter.MinimumSize = new Size(106, 30);
            btnFilter.Text = "Thống kê";
            btnFilter.Click += BtnFilter_Click;
            tlpFilter.Controls.Add(btnFilter, 7, 0);

            btnExportRevenue.AutoSize = true;
            btnExportRevenue.Margin = new Padding(0, 1, 0, 1);
            btnExportRevenue.MinimumSize = new Size(138, 30);
            btnExportRevenue.Text = "Xuất Excel/CSV";
            btnExportRevenue.Click += BtnExportRevenue_Click;
            tlpFilter.Controls.Add(btnExportRevenue, 8, 0);

            tlpRoot.Controls.Add(tlpFilter, 0, 1);

            // TabControl
            tabStats.Dock = DockStyle.Fill;
            tabStats.Name = "tabStats";

            // ================= TAB 1: DOANH THU & HIỆU SUẤT BÀN =================
            tabRevenue.Padding = new Padding(8);
            tabRevenue.Text = "1. Báo cáo Cơ cấu Doanh thu & Hiệu suất Bàn";

            tlpTab1.ColumnCount = 1;
            tlpTab1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTab1.Dock = DockStyle.Fill;
            tlpTab1.RowCount = 3;
            tlpTab1.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTab1.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            tlpTab1.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            // 4 KPI Cards
            tlpKpis.AutoSize = true;
            tlpKpis.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpKpis.ColumnCount = 4;
            for (int i = 0; i < 4; i++) tlpKpis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpKpis.Dock = DockStyle.Fill;
            tlpKpis.Margin = new Padding(0, 0, 0, 8);
            tlpKpis.RowCount = 1;
            tlpKpis.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlpKpis.Controls.Add(BuildKpiCard("TỔNG DOANH THU", lblKpiTotalVal, lblKpiTotalSub, Color.FromArgb(41, 98, 178)), 0, 0);
            tlpKpis.Controls.Add(BuildKpiCard("DOANH THU TIỀN GIỜ", lblKpiHourVal, lblKpiHourSub, Color.FromArgb(35, 134, 54)), 1, 0);
            tlpKpis.Controls.Add(BuildKpiCard("DOANH THU DỊCH VỤ", lblKpiServVal, lblKpiServSub, Color.FromArgb(196, 60, 53)), 2, 0);
            tlpKpis.Controls.Add(BuildKpiCard("TỔNG LƯỢT KHÁCH", lblKpiGuestVal, lblKpiGuestSub, Color.FromArgb(184, 122, 0)), 3, 0);
            tlpTab1.Controls.Add(tlpKpis, 0, 0);

            // 2 Charts side-by-side
            tlpCharts1.ColumnCount = 2;
            tlpCharts1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpCharts1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpCharts1.Dock = DockStyle.Fill;
            tlpCharts1.Margin = new Padding(0, 0, 0, 8);
            tlpCharts1.RowCount = 1;
            tlpCharts1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            chartDailyRevenue.Dock = DockStyle.Fill;
            chartDailyRevenue.Margin = new Padding(0, 0, 6, 0);
            tlpCharts1.Controls.Add(chartDailyRevenue, 0, 0);

            chartTableType.Dock = DockStyle.Fill;
            chartTableType.Margin = new Padding(6, 0, 0, 0);
            tlpCharts1.Controls.Add(chartTableType, 1, 0);
            tlpTab1.Controls.Add(tlpCharts1, 0, 1);

            // Grid Hiệu suất từng bàn
            grpTablePerf.Dock = DockStyle.Fill;
            grpTablePerf.Padding = new Padding(8);
            grpTablePerf.Text = "CHI TIẾT HIỆU SUẤT KHAI THÁC TỪNG BÀN BIDA (dgvHieuSuatBan)";

            dgvHieuSuatBan.AllowUserToAddRows = false;
            dgvHieuSuatBan.AllowUserToDeleteRows = false;
            dgvHieuSuatBan.AutoGenerateColumns = false;
            dgvHieuSuatBan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHieuSuatBan.BackgroundColor = SystemColors.Window;
            dgvHieuSuatBan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHieuSuatBan.Dock = DockStyle.Fill;
            dgvHieuSuatBan.ReadOnly = true;
            dgvHieuSuatBan.RowHeadersVisible = false;
            dgvHieuSuatBan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grpTablePerf.Controls.Add(dgvHieuSuatBan);
            tlpTab1.Controls.Add(grpTablePerf, 0, 2);

            tabRevenue.Controls.Add(tlpTab1);
            tabStats.TabPages.Add(tabRevenue);

            // ================= TAB 2: TOP DỊCH VỤ, KHUNG GIỜ & CẢNH BÁO TỒN KHO =================
            tabServiceStock.Padding = new Padding(8);
            tabServiceStock.Text = "2. Thống kê Dịch vụ Bán chạy, Khung giờ & Cảnh báo Tồn kho";

            tlpTab2.ColumnCount = 1;
            tlpTab2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTab2.Dock = DockStyle.Fill;
            tlpTab2.RowCount = 2;
            tlpTab2.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpTab2.RowStyles.Add(new RowStyle(SizeType.Percent, 46F));

            tlpCharts2.ColumnCount = 2;
            tlpCharts2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            tlpCharts2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpCharts2.Dock = DockStyle.Fill;
            tlpCharts2.Margin = new Padding(0, 0, 0, 8);
            tlpCharts2.RowCount = 1;
            tlpCharts2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            chartTopServices.Dock = DockStyle.Fill;
            chartTopServices.Margin = new Padding(0, 0, 6, 0);
            tlpCharts2.Controls.Add(chartTopServices, 0, 0);

            chartTimeSlots.Dock = DockStyle.Fill;
            chartTimeSlots.Margin = new Padding(6, 0, 0, 0);
            tlpCharts2.Controls.Add(chartTimeSlots, 1, 0);
            tlpTab2.Controls.Add(tlpCharts2, 0, 0);

            grpLowStock.Dock = DockStyle.Fill;
            grpLowStock.Padding = new Padding(8);
            grpLowStock.Text = "DANH SÁCH CẢNH BÁO TỒN KHO DƯỚI ĐỊNH MỨC (Đồ ăn / Đồ uống có TonKho <= 10) — dgvCanhBaoTonKho";

            tlpLowStock.ColumnCount = 1;
            tlpLowStock.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLowStock.Dock = DockStyle.Fill;
            tlpLowStock.RowCount = 2;
            tlpLowStock.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLowStock.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            tlpLowStockBar.AutoSize = true;
            tlpLowStockBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpLowStockBar.ColumnCount = 2;
            tlpLowStockBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLowStockBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpLowStockBar.Dock = DockStyle.Fill;
            tlpLowStockBar.Margin = new Padding(0, 0, 0, 6);
            tlpLowStockBar.RowCount = 1;
            tlpLowStockBar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblLowStockSummary.Anchor = AnchorStyles.Left;
            lblLowStockSummary.AutoSize = true;
            lblLowStockSummary.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblLowStockSummary.ForeColor = Color.FromArgb(180, 35, 45);
            lblLowStockSummary.Margin = new Padding(0, 5, 8, 2);
            lblLowStockSummary.Text = "Cảnh báo: Có 0 mặt hàng sắp hết tồn kho.";
            tlpLowStockBar.Controls.Add(lblLowStockSummary, 0, 0);

            btnExportLowStock.AutoSize = true;
            btnExportLowStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnExportLowStock.Margin = new Padding(0);
            btnExportLowStock.MinimumSize = new Size(195, 30);
            btnExportLowStock.Text = "Xuất Phiếu Nhập Kho (CSV)";
            btnExportLowStock.Click += BtnExportLowStock_Click;
            tlpLowStockBar.Controls.Add(btnExportLowStock, 1, 0);

            tlpLowStock.Controls.Add(tlpLowStockBar, 0, 0);

            dgvCanhBaoTonKho.AllowUserToAddRows = false;
            dgvCanhBaoTonKho.AllowUserToDeleteRows = false;
            dgvCanhBaoTonKho.AutoGenerateColumns = false;
            dgvCanhBaoTonKho.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCanhBaoTonKho.BackgroundColor = SystemColors.Window;
            dgvCanhBaoTonKho.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCanhBaoTonKho.Dock = DockStyle.Fill;
            dgvCanhBaoTonKho.ReadOnly = true;
            dgvCanhBaoTonKho.RowHeadersVisible = false;
            dgvCanhBaoTonKho.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCanhBaoTonKho.CellFormatting += DgvCanhBaoTonKho_CellFormatting;
            tlpLowStock.Controls.Add(dgvCanhBaoTonKho, 0, 1);

            grpLowStock.Controls.Add(tlpLowStock);
            tlpTab2.Controls.Add(grpLowStock, 0, 1);

            tabServiceStock.Controls.Add(tlpTab2);
            tabStats.TabPages.Add(tabServiceStock);

            tlpRoot.Controls.Add(tabStats, 0, 2);

            // frmStatistics
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1240, 720);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.2F);
            MinimumSize = new Size(1040, 640);
            Name = "frmStatistics";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Báo cáo & Thống kê Kinh doanh (frmStatistics) - Đỗ Việt Hoàng (24810310199)";
            Load += FrmStatistics_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpFilter.ResumeLayout(false);
            tlpFilter.PerformLayout();
            tabStats.ResumeLayout(false);
            tabRevenue.ResumeLayout(false);
            tabServiceStock.ResumeLayout(false);
            tlpTab1.ResumeLayout(false);
            tlpTab1.PerformLayout();
            tlpKpis.ResumeLayout(false);
            tlpKpis.PerformLayout();
            tlpCharts1.ResumeLayout(false);
            grpTablePerf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHieuSuatBan).EndInit();
            tlpTab2.ResumeLayout(false);
            tlpCharts2.ResumeLayout(false);
            grpLowStock.ResumeLayout(false);
            tlpLowStock.ResumeLayout(false);
            tlpLowStock.PerformLayout();
            tlpLowStockBar.ResumeLayout(false);
            tlpLowStockBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCanhBaoTonKho).EndInit();
            ResumeLayout(false);
        }

        private static Panel BuildKpiCard(string title, Label valLabel, Label subLabel, Color accentColor)
        {
            var card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 4, 0),
                Padding = new Padding(12, 8, 10, 8),
                MinimumSize = new Size(180, 78)
            };

            var tlp = new TableLayoutPanel
            {
                AutoSize = true,
                ColumnCount = 1,
                Dock = DockStyle.Fill,
                RowCount = 3
            };
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            var lblTitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = Color.FromArgb(90, 100, 115),
                Text = title
            };

            valLabel.AutoSize = true;
            valLabel.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            valLabel.ForeColor = accentColor;
            valLabel.Margin = new Padding(0, 2, 0, 2);
            valLabel.Text = "0 đ";

            subLabel.AutoSize = true;
            subLabel.Font = new Font("Segoe UI", 8.2F);
            subLabel.ForeColor = Color.DimGray;
            subLabel.Text = "--";

            tlp.Controls.Add(lblTitle, 0, 0);
            tlp.Controls.Add(valLabel, 0, 1);
            tlp.Controls.Add(subLabel, 0, 2);
            card.Controls.Add(tlp);
            return card;
        }
    }
}
