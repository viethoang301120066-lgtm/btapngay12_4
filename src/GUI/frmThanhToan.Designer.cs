namespace BilliardsClub.GUI
{
    partial class frmThanhToan
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private Label lblHeader = null!;
        private Label lblSubHeader = null!;

        private GroupBox grpSession = null!;
        private TableLayoutPanel tlpSession = null!;
        private Label lblInvoiceId = null!;
        private Label lblTableName = null!;
        private Label lblTimeRange = null!;
        private Label lblDuration = null!;
        private FlowLayoutPanel flpRule = null!;
        private RadioButton rdoBlock15 = null!;
        private RadioButton rdoExactMinute = null!;

        private GroupBox grpItems = null!;
        private DataGridView dgvItems = null!;

        private GroupBox grpTotals = null!;
        private TableLayoutPanel tlpTotals = null!;
        private Label lblHourCharge = null!;
        private Label lblServiceCharge = null!;
        private NumericUpDown numDiscountPercent = null!;
        private Label lblDiscountAmount = null!;
        private Label lblFinalTotal = null!;
        private Label lblTxNote = null!;

        private FlowLayoutPanel flpButtons = null!;
        private Button btnConfirm = null!;
        private Button btnCancel = null!;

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
            lblHeader = new Label();
            lblSubHeader = new Label();

            grpSession = new GroupBox();
            tlpSession = new TableLayoutPanel();
            lblInvoiceId = new Label();
            lblTableName = new Label();
            lblTimeRange = new Label();
            lblDuration = new Label();
            flpRule = new FlowLayoutPanel();
            rdoBlock15 = new RadioButton();
            rdoExactMinute = new RadioButton();

            grpItems = new GroupBox();
            dgvItems = new DataGridView();

            grpTotals = new GroupBox();
            tlpTotals = new TableLayoutPanel();
            lblHourCharge = new Label();
            lblServiceCharge = new Label();
            numDiscountPercent = new NumericUpDown();
            lblDiscountAmount = new Label();
            lblFinalTotal = new Label();
            lblTxNote = new Label();

            flpButtons = new FlowLayoutPanel();
            btnConfirm = new Button();
            btnCancel = new Button();

            tlpRoot.SuspendLayout();
            grpSession.SuspendLayout();
            tlpSession.SuspendLayout();
            flpRule.SuspendLayout();
            grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            grpTotals.SuspendLayout();
            tlpTotals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).BeginInit();
            flpButtons.SuspendLayout();
            SuspendLayout();

            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(14, 10, 14, 12);
            tlpRoot.RowCount = 6;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHeader.Text = "XÁC NHẬN THANH TOÁN HÓA ĐƠN BIDA (SQLTRANSACTION)";
            lblHeader.UseMnemonic = false;
            tlpRoot.Controls.Add(lblHeader, 0, 0);

            lblSubHeader.AutoSize = true;
            lblSubHeader.Font = new Font("Segoe UI", 8.8F);
            lblSubHeader.Margin = new Padding(0, 0, 0, 8);
            lblSubHeader.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Tự động trừ kho Đồ ăn/Đồ uống, giữ nguyên kho Phụ kiện & trả bàn Trống";
            lblSubHeader.UseMnemonic = false;
            tlpRoot.Controls.Add(lblSubHeader, 0, 1);

            // grpSession
            grpSession.AutoSize = true;
            grpSession.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpSession.Dock = DockStyle.Fill;
            grpSession.Margin = new Padding(0, 0, 0, 8);
            grpSession.MinimumSize = new Size(0, 136);
            grpSession.Padding = new Padding(10, 6, 10, 10);
            grpSession.Text = "Thông tin giờ chơi && Quy tắc tính tiền giờ";

            tlpSession.AutoSize = true;
            tlpSession.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSession.ColumnCount = 4;
            tlpSession.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSession.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpSession.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpSession.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpSession.Dock = DockStyle.Fill;
            tlpSession.RowCount = 3;
            for (int i = 0; i < 3; i++) tlpSession.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            AddCell(tlpSession, "Mã hóa đơn:", lblInvoiceId, 0, 0, true);
            AddCell(tlpSession, "Bàn chơi:", lblTableName, 2, 0, true);
            AddCell(tlpSession, "Khung giờ:", lblTimeRange, 0, 1, false);
            AddCell(tlpSession, "Thời lượng tính tiền:", lblDuration, 2, 1, true);

            var lblRuleCap = new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Quy tắc tính giờ:", Margin = new Padding(0, 6, 8, 2) };
            tlpSession.Controls.Add(lblRuleCap, 0, 2);

            flpRule.AutoSize = true;
            flpRule.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpRule.Dock = DockStyle.Fill;
            flpRule.Margin = new Padding(0, 4, 0, 2);
            flpRule.WrapContents = false;

            rdoBlock15.AutoSize = true;
            rdoBlock15.Checked = true;
            rdoBlock15.Margin = new Padding(0, 2, 16, 2);
            rdoBlock15.Text = "Làm tròn block 15 phút (tối thiểu 15p = 0.25h)";
            rdoBlock15.CheckedChanged += BillingOption_Changed;
            flpRule.Controls.Add(rdoBlock15);

            rdoExactMinute.AutoSize = true;
            rdoExactMinute.Margin = new Padding(0, 2, 0, 2);
            rdoExactMinute.Text = "Tính chính xác từng phút";
            rdoExactMinute.CheckedChanged += BillingOption_Changed;
            flpRule.Controls.Add(rdoExactMinute);

            tlpSession.Controls.Add(flpRule, 1, 2);
            tlpSession.SetColumnSpan(flpRule, 3);
            grpSession.Controls.Add(tlpSession);
            tlpRoot.Controls.Add(grpSession, 0, 2);

            // grpItems
            grpItems.Dock = DockStyle.Fill;
            grpItems.Margin = new Padding(0, 0, 0, 8);
            grpItems.Padding = new Padding(8);
            grpItems.Text = "Chi tiết dịch vụ gọi thêm (Tự động bỏ qua trừ tồn kho đối với nhóm Phụ kiện)";

            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoGenerateColumns = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = SystemColors.Window;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grpItems.Controls.Add(dgvItems);
            tlpRoot.Controls.Add(grpItems, 0, 3);

            // grpTotals
            grpTotals.AutoSize = true;
            grpTotals.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpTotals.Dock = DockStyle.Fill;
            grpTotals.Margin = new Padding(0, 0, 0, 10);
            grpTotals.Padding = new Padding(10, 6, 10, 8);
            grpTotals.Text = "Chi tiết tổng kết thanh toán";

            tlpTotals.AutoSize = true;
            tlpTotals.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpTotals.ColumnCount = 4;
            tlpTotals.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpTotals.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpTotals.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tlpTotals.Dock = DockStyle.Fill;
            tlpTotals.RowCount = 4;
            for (int i = 0; i < 4; i++) tlpTotals.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            AddCell(tlpTotals, "Tiền giờ chơi:", lblHourCharge, 0, 0, true);
            AddCell(tlpTotals, "Tiền dịch vụ:", lblServiceCharge, 2, 0, true);

            var lblDiscCap = new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Giảm giá VIP / Giờ vàng (%):", Margin = new Padding(0, 5, 8, 4) };
            tlpTotals.Controls.Add(lblDiscCap, 0, 1);

            numDiscountPercent.Anchor = AnchorStyles.Left;
            numDiscountPercent.Margin = new Padding(0, 3, 12, 3);
            numDiscountPercent.Maximum = 50;
            numDiscountPercent.Minimum = 0;
            numDiscountPercent.Value = 0;
            numDiscountPercent.Width = 85;
            numDiscountPercent.ValueChanged += BillingOption_Changed;
            tlpTotals.Controls.Add(numDiscountPercent, 1, 1);

            AddCell(tlpTotals, "Số tiền giảm:", lblDiscountAmount, 2, 1, false);

            var lblTotalCap = new Label
            {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Margin = new Padding(0, 6, 8, 4),
                Text = "TỔNG TIỀN KHÁCH CẦN TRẢ:"
            };
            tlpTotals.Controls.Add(lblTotalCap, 0, 2);

            lblFinalTotal.Anchor = AnchorStyles.Left;
            lblFinalTotal.AutoSize = true;
            lblFinalTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFinalTotal.ForeColor = Color.FromArgb(200, 35, 51);
            lblFinalTotal.Margin = new Padding(0, 4, 0, 4);
            lblFinalTotal.Text = "0 VNĐ";
            tlpTotals.Controls.Add(lblFinalTotal, 1, 2);
            tlpTotals.SetColumnSpan(lblFinalTotal, 3);

            lblTxNote.AutoSize = true;
            lblTxNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblTxNote.ForeColor = Color.DimGray;
            lblTxNote.Margin = new Padding(0, 2, 0, 0);
            lblTxNote.Text = "Giao dịch đảm bảo ACID (SqlTransaction): Cập nhật HoaDon + Trừ tồn kho Đồ ăn/Đồ uống + Trả BanBida về Trống (Commit/Rollback).";
            tlpTotals.Controls.Add(lblTxNote, 0, 3);
            tlpTotals.SetColumnSpan(lblTxNote, 4);

            grpTotals.Controls.Add(tlpTotals);
            tlpRoot.Controls.Add(grpTotals, 0, 4);

            // Buttons
            flpButtons.AutoSize = true;
            flpButtons.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpButtons.Dock = DockStyle.Fill;
            flpButtons.FlowDirection = FlowDirection.RightToLeft;

            btnCancel.AutoSize = true;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Margin = new Padding(8, 0, 0, 0);
            btnCancel.MinimumSize = new Size(110, 36);
            btnCancel.Text = "Hủy bỏ";
            flpButtons.Controls.Add(btnCancel);

            btnConfirm.AutoSize = true;
            btnConfirm.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnConfirm.Margin = new Padding(0);
            btnConfirm.MinimumSize = new Size(195, 36);
            btnConfirm.Text = "Xác nhận Thanh Toán";
            btnConfirm.Click += BtnConfirm_Click;
            flpButtons.Controls.Add(btnConfirm);

            tlpRoot.Controls.Add(flpButtons, 0, 5);

            // frmThanhToan
            AcceptButton = btnConfirm;
            CancelButton = btnCancel;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 620);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.2F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "frmThanhToan";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Thanh toán Hóa đơn Bida - Đỗ Việt Hoàng (24810310199)";
            Load += FrmThanhToan_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            grpSession.ResumeLayout(false);
            grpSession.PerformLayout();
            tlpSession.ResumeLayout(false);
            tlpSession.PerformLayout();
            flpRule.ResumeLayout(false);
            flpRule.PerformLayout();
            grpItems.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            grpTotals.ResumeLayout(false);
            grpTotals.PerformLayout();
            tlpTotals.ResumeLayout(false);
            tlpTotals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).EndInit();
            flpButtons.ResumeLayout(false);
            flpButtons.PerformLayout();
            ResumeLayout(false);
        }

        private static void AddCell(TableLayoutPanel tlp, string caption, Label valLabel, int col, int row, bool bold)
        {
            var lblCap = new Label
            {
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Margin = new Padding(col > 0 ? 14 : 0, 4, 8, 4),
                Text = caption
            };
            valLabel.Anchor = AnchorStyles.Left;
            valLabel.AutoSize = true;
            valLabel.Margin = new Padding(0, 4, 6, 4);
            valLabel.Text = "--";
            if (bold) valLabel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            tlp.Controls.Add(lblCap, col, row);
            tlp.Controls.Add(valLabel, col + 1, row);
        }
    }
}
