namespace BilliardsClub.GUI
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private TableLayoutPanel tlpTitleText = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;
        private FlowLayoutPanel flpTopActions = null!;
        private Button btnMenuManage = null!;
        private Button btnStatistics = null!;
        private Button btnRefresh = null!;

        private SplitContainer splitMain = null!;

        // Left: Visual Table Grid
        private GroupBox grpTables = null!;
        private TableLayoutPanel tlpLeft = null!;
        private FlowLayoutPanel flpLegend = null!;
        private Label lblLegendEmpty = null!;
        private Label lblLegendPlaying = null!;
        private Label lblLegendMaint = null!;
        private FlowLayoutPanel flpTables = null!;

        // Right: Table Info + Order + Summary
        private TableLayoutPanel tlpRight = null!;

        private GroupBox grpTableInfo = null!;
        private TableLayoutPanel tlpTableInfo = null!;
        private Label lblSelTableVal = null!;
        private Label lblSelTypeVal = null!;
        private Label lblSelRateVal = null!;
        private Label lblSelStatusVal = null!;
        private Label lblSelStartVal = null!;
        private Label lblSelElapsedVal = null!;
        private FlowLayoutPanel flpTableActions = null!;
        private Button btnOpenTable = null!;
        private Button btnToggleMaint = null!;
        private Label lblTransferTo = null!;
        private ComboBox cboTargetTable = null!;
        private Button btnTransferTable = null!;

        private GroupBox grpOrder = null!;
        private TableLayoutPanel tlpOrder = null!;
        private TableLayoutPanel tlpAddService = null!;
        private ComboBox cboService = null!;
        private NumericUpDown numQty = null!;
        private Button btnAddService = null!;
        private DataGridView dgvOrderItems = null!;
        private FlowLayoutPanel flpOrderActions = null!;
        private Button btnDecQty = null!;
        private Button btnRemoveItem = null!;

        private GroupBox grpSummary = null!;
        private TableLayoutPanel tlpSummary = null!;
        private Label lblHourEstimate = null!;
        private Label lblServiceTotal = null!;
        private Label lblGrandEstimate = null!;
        private Button btnCheckout = null!;

        private System.Windows.Forms.Timer tmrClock = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblDbStatus = null!;
        private ToolStripStatusLabel lblFooterInfo = null!;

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
            tlpTitleText = new TableLayoutPanel();
            lblTitle = new Label();
            lblStudent = new Label();
            flpTopActions = new FlowLayoutPanel();
            btnMenuManage = new Button();
            btnStatistics = new Button();
            btnRefresh = new Button();

            splitMain = new SplitContainer();
            grpTables = new GroupBox();
            tlpLeft = new TableLayoutPanel();
            flpLegend = new FlowLayoutPanel();
            lblLegendEmpty = new Label();
            lblLegendPlaying = new Label();
            lblLegendMaint = new Label();
            flpTables = new FlowLayoutPanel();

            tlpRight = new TableLayoutPanel();
            grpTableInfo = new GroupBox();
            tlpTableInfo = new TableLayoutPanel();
            lblSelTableVal = new Label();
            lblSelTypeVal = new Label();
            lblSelRateVal = new Label();
            lblSelStatusVal = new Label();
            lblSelStartVal = new Label();
            lblSelElapsedVal = new Label();
            flpTableActions = new FlowLayoutPanel();
            btnOpenTable = new Button();
            btnToggleMaint = new Button();
            lblTransferTo = new Label();
            cboTargetTable = new ComboBox();
            btnTransferTable = new Button();

            grpOrder = new GroupBox();
            tlpOrder = new TableLayoutPanel();
            tlpAddService = new TableLayoutPanel();
            cboService = new ComboBox();
            numQty = new NumericUpDown();
            btnAddService = new Button();
            dgvOrderItems = new DataGridView();
            flpOrderActions = new FlowLayoutPanel();
            btnDecQty = new Button();
            btnRemoveItem = new Button();

            grpSummary = new GroupBox();
            tlpSummary = new TableLayoutPanel();
            lblHourEstimate = new Label();
            lblServiceTotal = new Label();
            lblGrandEstimate = new Label();
            btnCheckout = new Button();

            tmrClock = new System.Windows.Forms.Timer(components);
            statusStrip = new StatusStrip();
            lblDbStatus = new ToolStripStatusLabel();
            lblFooterInfo = new ToolStripStatusLabel();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            tlpTitleText.SuspendLayout();
            flpTopActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            grpTables.SuspendLayout();
            tlpLeft.SuspendLayout();
            flpLegend.SuspendLayout();
            tlpRight.SuspendLayout();
            grpTableInfo.SuspendLayout();
            tlpTableInfo.SuspendLayout();
            flpTableActions.SuspendLayout();
            grpOrder.SuspendLayout();
            tlpOrder.SuspendLayout();
            tlpAddService.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            flpOrderActions.SuspendLayout();
            grpSummary.SuspendLayout();
            tlpSummary.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(10, 8, 10, 8);
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.ColumnCount = 2;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0, 0, 0, 8);
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlpTitleText.AutoSize = true;
            tlpTitleText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTitleText.ColumnCount = 1;
            tlpTitleText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTitleText.RowCount = 2;
            tlpTitleText.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTitleText.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB)";
            lblTitle.UseMnemonic = false;
            tlpTitleText.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Bài 6.8 (3-Tier WinForms + SqlTransaction)";
            tlpTitleText.Controls.Add(lblStudent, 0, 1);
            tlpHeader.Controls.Add(tlpTitleText, 0, 0);

            flpTopActions.Anchor = AnchorStyles.Right;
            flpTopActions.AutoSize = true;
            flpTopActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTopActions.WrapContents = false;

            btnMenuManage.AutoSize = true;
            btnMenuManage.Margin = new Padding(0, 2, 8, 2);
            btnMenuManage.MinimumSize = new Size(125, 34);
            btnMenuManage.Padding = new Padding(8, 2, 8, 2);
            btnMenuManage.Text = "Quản lý Menu";
            btnMenuManage.Click += BtnMenuManage_Click;
            flpTopActions.Controls.Add(btnMenuManage);

            btnStatistics.AutoSize = true;
            btnStatistics.Margin = new Padding(0, 2, 8, 2);
            btnStatistics.MinimumSize = new Size(165, 34);
            btnStatistics.Padding = new Padding(8, 2, 8, 2);
            btnStatistics.Text = "Báo cáo && Thống kê";
            btnStatistics.Click += BtnStatistics_Click;
            flpTopActions.Controls.Add(btnStatistics);

            btnRefresh.AutoSize = true;
            btnRefresh.Margin = new Padding(0, 2, 0, 2);
            btnRefresh.MinimumSize = new Size(92, 34);
            btnRefresh.Padding = new Padding(8, 2, 8, 2);
            btnRefresh.Text = "Làm mới";
            btnRefresh.Click += BtnRefresh_Click;
            flpTopActions.Controls.Add(btnRefresh);

            tlpHeader.Controls.Add(flpTopActions, 1, 0);
            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.Margin = new Padding(0);
            splitMain.Name = "splitMain";

            // Left: Visual Table Grid
            grpTables.Dock = DockStyle.Fill;
            grpTables.Padding = new Padding(8);
            grpTables.Text = "Sơ đồ Bàn Bida trực quan (Đếm giờ thời gian thực)";

            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.RowCount = 2;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            flpLegend.AutoSize = true;
            flpLegend.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpLegend.Dock = DockStyle.Fill;
            flpLegend.Margin = new Padding(0, 0, 0, 8);
            flpLegend.WrapContents = false;

            lblLegendEmpty.AutoSize = true;
            lblLegendEmpty.BackColor = Color.FromArgb(40, 167, 69);
            lblLegendEmpty.ForeColor = Color.White;
            lblLegendEmpty.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendEmpty.Margin = new Padding(0, 0, 10, 0);
            lblLegendEmpty.Padding = new Padding(8, 3, 8, 3);
            lblLegendEmpty.Text = "Trống (#28A745)";
            flpLegend.Controls.Add(lblLegendEmpty);

            lblLegendPlaying.AutoSize = true;
            lblLegendPlaying.BackColor = Color.FromArgb(220, 53, 69);
            lblLegendPlaying.ForeColor = Color.White;
            lblLegendPlaying.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendPlaying.Margin = new Padding(0, 0, 10, 0);
            lblLegendPlaying.Padding = new Padding(8, 3, 8, 3);
            lblLegendPlaying.Text = "Đang chơi (#DC3545)";
            flpLegend.Controls.Add(lblLegendPlaying);

            lblLegendMaint.AutoSize = true;
            lblLegendMaint.BackColor = Color.FromArgb(108, 117, 125);
            lblLegendMaint.ForeColor = Color.White;
            lblLegendMaint.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLegendMaint.Margin = new Padding(0);
            lblLegendMaint.Padding = new Padding(8, 3, 8, 3);
            lblLegendMaint.Text = "Bảo trì (#6C757D)";
            flpLegend.Controls.Add(lblLegendMaint);

            tlpLeft.Controls.Add(flpLegend, 0, 0);

            flpTables.AutoScroll = true;
            flpTables.Dock = DockStyle.Fill;
            flpTables.Margin = new Padding(0);
            flpTables.Padding = new Padding(2);
            tlpLeft.Controls.Add(flpTables, 0, 1);

            grpTables.Controls.Add(tlpLeft);
            splitMain.Panel1.Padding = new Padding(0, 0, 5, 0);
            splitMain.Panel1.Controls.Add(grpTables);

            // Right Panel
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.RowCount = 3;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // grpTableInfo
            grpTableInfo.AutoSize = true;
            grpTableInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpTableInfo.Dock = DockStyle.Fill;
            grpTableInfo.Margin = new Padding(0, 0, 0, 8);
            grpTableInfo.Padding = new Padding(10, 6, 10, 8);
            grpTableInfo.Text = "Thông tin bàn đang chọn && Điều khiển";

            tlpTableInfo.AutoSize = true;
            tlpTableInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTableInfo.ColumnCount = 4;
            tlpTableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTableInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTableInfo.Dock = DockStyle.Fill;
            tlpTableInfo.RowCount = 4;
            for (int i = 0; i < 4; i++) tlpTableInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            AddInfoCell(tlpTableInfo, "Bàn:", lblSelTableVal, 0, 0, true);
            AddInfoCell(tlpTableInfo, "Loại bàn:", lblSelTypeVal, 2, 0, false);
            AddInfoCell(tlpTableInfo, "Đơn giá giờ:", lblSelRateVal, 0, 1, false);
            AddInfoCell(tlpTableInfo, "Trạng thái:", lblSelStatusVal, 2, 1, true);
            AddInfoCell(tlpTableInfo, "Giờ bắt đầu:", lblSelStartVal, 0, 2, false);
            AddInfoCell(tlpTableInfo, "Đã chơi:", lblSelElapsedVal, 2, 2, true);

            flpTableActions.AutoSize = true;
            flpTableActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpTableActions.Dock = DockStyle.Fill;
            flpTableActions.Margin = new Padding(0, 6, 0, 0);
            flpTableActions.WrapContents = false;

            btnOpenTable.AutoSize = true;
            btnOpenTable.Margin = new Padding(0, 2, 6, 2);
            btnOpenTable.MinimumSize = new Size(80, 28);
            btnOpenTable.Text = "Mở bàn";
            btnOpenTable.Click += BtnOpenTable_Click;
            flpTableActions.Controls.Add(btnOpenTable);

            btnToggleMaint.AutoSize = true;
            btnToggleMaint.Margin = new Padding(0, 2, 10, 2);
            btnToggleMaint.MinimumSize = new Size(82, 28);
            btnToggleMaint.Text = "Bảo trì";
            btnToggleMaint.Click += BtnToggleMaint_Click;
            flpTableActions.Controls.Add(btnToggleMaint);

            lblTransferTo.Anchor = AnchorStyles.Left;
            lblTransferTo.AutoSize = true;
            lblTransferTo.Margin = new Padding(0, 6, 4, 2);
            lblTransferTo.Text = "Chuyển tới:";
            flpTableActions.Controls.Add(lblTransferTo);

            cboTargetTable.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTargetTable.Margin = new Padding(0, 3, 6, 2);
            cboTargetTable.Width = 112;
            flpTableActions.Controls.Add(cboTargetTable);

            btnTransferTable.AutoSize = true;
            btnTransferTable.Margin = new Padding(0, 2, 0, 2);
            btnTransferTable.MinimumSize = new Size(92, 28);
            btnTransferTable.Text = "Chuyển bàn";
            btnTransferTable.Click += BtnTransferTable_Click;
            flpTableActions.Controls.Add(btnTransferTable);

            tlpTableInfo.Controls.Add(flpTableActions, 0, 3);
            tlpTableInfo.SetColumnSpan(flpTableActions, 4);

            grpTableInfo.Controls.Add(tlpTableInfo);
            tlpRight.Controls.Add(grpTableInfo, 0, 0);

            // grpOrder
            grpOrder.Dock = DockStyle.Fill;
            grpOrder.Margin = new Padding(0, 0, 0, 8);
            grpOrder.Padding = new Padding(10, 6, 10, 8);
            grpOrder.Text = "Gọi Đồ uống / Đồ ăn / Thuê Phụ kiện (Disconnected DataTable)";

            tlpOrder.ColumnCount = 1;
            tlpOrder.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOrder.Dock = DockStyle.Fill;
            tlpOrder.RowCount = 3;
            tlpOrder.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpOrder.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpOrder.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlpAddService.AutoSize = true;
            tlpAddService.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpAddService.ColumnCount = 4;
            tlpAddService.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAddService.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpAddService.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 68F));
            tlpAddService.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpAddService.Dock = DockStyle.Fill;
            tlpAddService.Margin = new Padding(0, 0, 0, 6);
            tlpAddService.RowCount = 1;
            tlpAddService.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            cboService.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboService.DropDownStyle = ComboBoxStyle.DropDownList;
            cboService.Margin = new Padding(0, 3, 8, 3);
            tlpAddService.Controls.Add(cboService, 0, 0);

            var lblQty = new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "SL:", Margin = new Padding(0, 3, 4, 3) };
            tlpAddService.Controls.Add(lblQty, 1, 0);

            numQty.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numQty.Margin = new Padding(0, 3, 8, 3);
            numQty.Maximum = 50;
            numQty.Minimum = 1;
            numQty.Value = 1;
            tlpAddService.Controls.Add(numQty, 2, 0);

            btnAddService.Anchor = AnchorStyles.Right;
            btnAddService.AutoSize = true;
            btnAddService.Margin = new Padding(0, 1, 0, 1);
            btnAddService.MinimumSize = new Size(94, 28);
            btnAddService.Text = "Thêm món";
            btnAddService.Click += BtnAddService_Click;
            tlpAddService.Controls.Add(btnAddService, 3, 0);

            tlpOrder.Controls.Add(tlpAddService, 0, 0);

            dgvOrderItems.AllowUserToAddRows = false;
            dgvOrderItems.AllowUserToDeleteRows = false;
            dgvOrderItems.AutoGenerateColumns = false;
            dgvOrderItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrderItems.BackgroundColor = SystemColors.Window;
            dgvOrderItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderItems.Dock = DockStyle.Fill;
            dgvOrderItems.Margin = new Padding(0, 0, 0, 6);
            dgvOrderItems.MultiSelect = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.RowHeadersVisible = false;
            dgvOrderItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tlpOrder.Controls.Add(dgvOrderItems, 0, 1);

            flpOrderActions.AutoSize = true;
            flpOrderActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpOrderActions.Dock = DockStyle.Fill;
            flpOrderActions.FlowDirection = FlowDirection.LeftToRight;

            btnDecQty.AutoSize = true;
            btnDecQty.Margin = new Padding(0, 0, 8, 0);
            btnDecQty.MinimumSize = new Size(102, 29);
            btnDecQty.Text = "Giảm SL (-1)";
            btnDecQty.Click += BtnDecQty_Click;
            flpOrderActions.Controls.Add(btnDecQty);

            btnRemoveItem.AutoSize = true;
            btnRemoveItem.Margin = new Padding(0);
            btnRemoveItem.MinimumSize = new Size(88, 29);
            btnRemoveItem.Text = "Xóa món";
            btnRemoveItem.Click += BtnRemoveItem_Click;
            flpOrderActions.Controls.Add(btnRemoveItem);

            tlpOrder.Controls.Add(flpOrderActions, 0, 2);
            grpOrder.Controls.Add(tlpOrder);
            tlpRight.Controls.Add(grpOrder, 0, 1);

            // grpSummary
            grpSummary.AutoSize = true;
            grpSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpSummary.Dock = DockStyle.Fill;
            grpSummary.Margin = new Padding(0);
            grpSummary.Padding = new Padding(10, 6, 10, 8);
            grpSummary.Text = "Tạm tính && Thanh toán hóa đơn";

            tlpSummary.AutoSize = true;
            tlpSummary.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSummary.ColumnCount = 3;
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSummary.Dock = DockStyle.Fill;
            tlpSummary.RowCount = 3;
            for (int i = 0; i < 3; i++) tlpSummary.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            AddSummaryRow(tlpSummary, "Tiền giờ tạm tính (block 15p):", lblHourEstimate, 0, false);
            AddSummaryRow(tlpSummary, "Tổng tiền dịch vụ:", lblServiceTotal, 1, false);
            AddSummaryRow(tlpSummary, "TẠM TÍNH TỔNG CỘNG:", lblGrandEstimate, 2, true);

            btnCheckout.Anchor = AnchorStyles.Right | AnchorStyles.Top | AnchorStyles.Bottom;
            btnCheckout.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCheckout.Margin = new Padding(12, 4, 0, 4);
            btnCheckout.MinimumSize = new Size(150, 56);
            btnCheckout.Text = "Thanh toán";
            btnCheckout.Click += BtnCheckout_Click;
            tlpSummary.Controls.Add(btnCheckout, 2, 0);
            tlpSummary.SetRowSpan(btnCheckout, 3);

            grpSummary.Controls.Add(tlpSummary);
            tlpRight.Controls.Add(grpSummary, 0, 2);

            splitMain.Panel2.Padding = new Padding(5, 0, 0, 0);
            splitMain.Panel2.Controls.Add(tlpRight);
            tlpRoot.Controls.Add(splitMain, 0, 1);

            // Timer 1s
            tmrClock.Interval = 1000;
            tmrClock.Tick += TmrClock_Tick;

            // StatusStrip
            statusStrip.Font = new Font("Segoe UI", 8.8F);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblDbStatus, lblFooterInfo });
            lblDbStatus.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblDbStatus.Text = "Nguồn dữ liệu: Đang khởi tạo...";
            lblFooterInfo.Spring = true;
            lblFooterInfo.TextAlign = ContentAlignment.MiddleRight;
            lblFooterInfo.Text = "Bài 6.8 - Đỗ Việt Hoàng (24810310199)";

            // frmMain
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1260, 720);
            Controls.Add(tlpRoot);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.2F);
            MinimumSize = new Size(1060, 640);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 6.8: Hệ thống Quản lý Bàn Bida & Dịch vụ Giải trí - Đỗ Việt Hoàng (24810310199)";
            Load += FrmMain_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpTitleText.ResumeLayout(false);
            tlpTitleText.PerformLayout();
            flpTopActions.ResumeLayout(false);
            flpTopActions.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            grpTables.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            tlpLeft.PerformLayout();
            flpLegend.ResumeLayout(false);
            flpLegend.PerformLayout();
            tlpRight.ResumeLayout(false);
            tlpRight.PerformLayout();
            grpTableInfo.ResumeLayout(false);
            grpTableInfo.PerformLayout();
            tlpTableInfo.ResumeLayout(false);
            tlpTableInfo.PerformLayout();
            flpTableActions.ResumeLayout(false);
            flpTableActions.PerformLayout();
            grpOrder.ResumeLayout(false);
            tlpOrder.ResumeLayout(false);
            tlpOrder.PerformLayout();
            tlpAddService.ResumeLayout(false);
            tlpAddService.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            flpOrderActions.ResumeLayout(false);
            flpOrderActions.PerformLayout();
            grpSummary.ResumeLayout(false);
            grpSummary.PerformLayout();
            tlpSummary.ResumeLayout(false);
            tlpSummary.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private static void AddInfoCell(TableLayoutPanel tlp, string caption, Label valLabel, int col, int row, bool bold)
        {
            var lblCap = new Label
            {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Margin = new Padding(col > 0 ? 12 : 0, 3, 6, 3),
                Text = caption
            };
            valLabel.Anchor = AnchorStyles.Left;
            valLabel.AutoSize = true;
            valLabel.Margin = new Padding(0, 3, 6, 3);
            valLabel.Text = "--";
            if (bold) valLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            tlp.Controls.Add(lblCap, col, row);
            tlp.Controls.Add(valLabel, col + 1, row);
        }

        private static void AddSummaryRow(TableLayoutPanel tlp, string caption, Label valLabel, int row, bool prominent)
        {
            var lblCap = new Label
            {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Margin = new Padding(0, 3, 10, 3),
                Text = caption,
                Font = prominent ? new Font("Segoe UI", 10F, FontStyle.Bold) : new Font("Segoe UI", 9.2F)
            };
            valLabel.Anchor = AnchorStyles.Left;
            valLabel.AutoSize = true;
            valLabel.Margin = new Padding(0, 3, 8, 3);
            valLabel.Text = "0 VNĐ";
            valLabel.Font = prominent ? new Font("Segoe UI", 12F, FontStyle.Bold) : new Font("Segoe UI", 9.5F, FontStyle.Bold);

            tlp.Controls.Add(lblCap, 0, row);
            tlp.Controls.Add(valLabel, 1, row);
        }
    }
}
