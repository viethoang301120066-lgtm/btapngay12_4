namespace BilliardsClub.GUI
{
    partial class frmQuanLyMenu
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private Label lblTitle = null!;
        private GroupBox grpInput = null!;
        private TableLayoutPanel tlpInput = null!;
        private TextBox txtMaDV = null!;
        private TextBox txtTenDV = null!;
        private ComboBox cboLoaiDV = null!;
        private TextBox txtDonGia = null!;
        private NumericUpDown numTonKho = null!;
        private FlowLayoutPanel flpActions = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnRestock = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private GroupBox grpGrid = null!;
        private DataGridView dgvMenu = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpRoot = new TableLayoutPanel();
            lblTitle = new Label();
            grpInput = new GroupBox();
            tlpInput = new TableLayoutPanel();
            txtMaDV = new TextBox();
            txtTenDV = new TextBox();
            cboLoaiDV = new ComboBox();
            txtDonGia = new TextBox();
            numTonKho = new NumericUpDown();
            flpActions = new FlowLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnRestock = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            grpGrid = new GroupBox();
            dgvMenu = new DataGridView();

            tlpRoot.SuspendLayout();
            grpInput.SuspendLayout();
            tlpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTonKho).BeginInit();
            flpActions.SuspendLayout();
            grpGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMenu).BeginInit();
            SuspendLayout();

            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(12, 10, 12, 12);
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTitle.Margin = new Padding(0, 0, 0, 8);
            lblTitle.Text = "QUẢN LÝ DANH MỤC MENU DỊCH VỤ & TỒN KHO — Đỗ Việt Hoàng (24810310199)";
            lblTitle.UseMnemonic = false;
            tlpRoot.Controls.Add(lblTitle, 0, 0);

            grpInput.AutoSize = true;
            grpInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpInput.Dock = DockStyle.Fill;
            grpInput.Margin = new Padding(0, 0, 0, 8);
            grpInput.Padding = new Padding(10, 6, 10, 8);
            grpInput.Text = "Thông tin dịch vụ / Mặt hàng";

            tlpInput.AutoSize = true;
            tlpInput.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpInput.ColumnCount = 6;
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpInput.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpInput.Dock = DockStyle.Fill;
            tlpInput.RowCount = 2;
            tlpInput.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpInput.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            tlpInput.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Mã DV:", Margin = new Padding(0, 5, 6, 4) }, 0, 0);
            txtMaDV.Dock = DockStyle.Fill;
            txtMaDV.ReadOnly = true;
            txtMaDV.Margin = new Padding(0, 2, 12, 4);
            tlpInput.Controls.Add(txtMaDV, 1, 0);

            tlpInput.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Tên dịch vụ:", Margin = new Padding(0, 5, 6, 4) }, 2, 0);
            txtTenDV.Dock = DockStyle.Fill;
            txtTenDV.Margin = new Padding(0, 2, 12, 4);
            tlpInput.Controls.Add(txtTenDV, 3, 0);

            tlpInput.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Loại DV:", Margin = new Padding(0, 5, 6, 4) }, 4, 0);
            cboLoaiDV.Dock = DockStyle.Fill;
            cboLoaiDV.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDV.Items.AddRange(new object[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLoaiDV.Margin = new Padding(0, 2, 0, 4);
            tlpInput.Controls.Add(cboLoaiDV, 5, 0);

            tlpInput.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Đơn giá:", Margin = new Padding(0, 5, 6, 4) }, 0, 1);
            txtDonGia.Dock = DockStyle.Fill;
            txtDonGia.Margin = new Padding(0, 2, 12, 2);
            tlpInput.Controls.Add(txtDonGia, 1, 1);

            tlpInput.Controls.Add(new Label { Anchor = AnchorStyles.Left, AutoSize = true, Text = "Tồn kho:", Margin = new Padding(0, 5, 6, 4) }, 2, 1);
            numTonKho.Anchor = AnchorStyles.Left;
            numTonKho.Maximum = 10000;
            numTonKho.Minimum = 0;
            numTonKho.Width = 110;
            numTonKho.Margin = new Padding(0, 2, 12, 2);
            tlpInput.Controls.Add(numTonKho, 3, 1);

            grpInput.Controls.Add(tlpInput);
            tlpRoot.Controls.Add(grpInput, 0, 1);

            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpActions.Dock = DockStyle.Fill;
            flpActions.Margin = new Padding(0, 0, 0, 8);

            btnAdd.MinimumSize = new Size(92, 32);
            btnAdd.Text = "Thêm mới";
            btnAdd.Margin = new Padding(0, 0, 8, 0);
            btnAdd.Click += BtnAdd_Click;
            flpActions.Controls.Add(btnAdd);

            btnUpdate.MinimumSize = new Size(92, 32);
            btnUpdate.Text = "Cập nhật";
            btnUpdate.Margin = new Padding(0, 0, 8, 0);
            btnUpdate.Click += BtnUpdate_Click;
            flpActions.Controls.Add(btnUpdate);

            btnRestock.MinimumSize = new Size(125, 32);
            btnRestock.Text = "Nhập kho (+20)";
            btnRestock.Margin = new Padding(0, 0, 8, 0);
            btnRestock.Click += BtnRestock_Click;
            flpActions.Controls.Add(btnRestock);

            btnDelete.MinimumSize = new Size(88, 32);
            btnDelete.Text = "Xóa";
            btnDelete.Margin = new Padding(0, 0, 8, 0);
            btnDelete.Click += BtnDelete_Click;
            flpActions.Controls.Add(btnDelete);

            btnClear.MinimumSize = new Size(92, 32);
            btnClear.Text = "Làm mới";
            btnClear.Margin = new Padding(0);
            btnClear.Click += BtnClear_Click;
            flpActions.Controls.Add(btnClear);

            tlpRoot.Controls.Add(flpActions, 0, 2);

            grpGrid.Dock = DockStyle.Fill;
            grpGrid.Padding = new Padding(8);
            grpGrid.Text = "Danh sách dịch vụ & tồn kho hiện tại";

            dgvMenu.AllowUserToAddRows = false;
            dgvMenu.AllowUserToDeleteRows = false;
            dgvMenu.AutoGenerateColumns = false;
            dgvMenu.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMenu.BackgroundColor = SystemColors.Window;
            dgvMenu.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMenu.Dock = DockStyle.Fill;
            dgvMenu.MultiSelect = false;
            dgvMenu.ReadOnly = true;
            dgvMenu.RowHeadersVisible = false;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMenu.SelectionChanged += DgvMenu_SelectionChanged;
            grpGrid.Controls.Add(dgvMenu);
            tlpRoot.Controls.Add(grpGrid, 0, 3);

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(860, 560);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.2F);
            Name = "frmQuanLyMenu";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý Menu Dịch vụ & Tồn kho - Đỗ Việt Hoàng (24810310199)";
            Load += FrmQuanLyMenu_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            tlpInput.ResumeLayout(false);
            tlpInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTonKho).EndInit();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            grpGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMenu).EndInit();
            ResumeLayout(false);
        }
    }
}
