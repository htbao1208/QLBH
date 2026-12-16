namespace QLBH.GUI
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel();
            lblTieuDe = new Label();
            grpBoLoc = new GroupBox();
            boLoc = new TableLayoutPanel();
            lblMaHD = new Label();
            txtTimMaHD = new TextBox();
            lblKhachHang = new Label();
            cboKhachHang = new ComboBox();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            nutBoLoc = new FlowLayoutPanel();
            btnTimKiem = new Button();
            btnLamMoi = new Button();
            dgvHoaDon = new DataGridView();
            colMaHD = new DataGridViewTextBoxColumn();
            colNgayHD = new DataGridViewTextBoxColumn();
            colKhachHang = new DataGridViewTextBoxColumn();
            colNhanVien = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            footer = new TableLayoutPanel();
            lblSoHoaDon = new Label();
            nutThaoTac = new FlowLayoutPanel();
            btnThem = new Button();
            btnChiTiet = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            layout.SuspendLayout();
            grpBoLoc.SuspendLayout();
            boLoc.SuspendLayout();
            nutBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).BeginInit();
            footer.SuspendLayout();
            nutThaoTac.SuspendLayout();
            SuspendLayout();

            // layout
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 156F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
            layout.Controls.Add(lblTieuDe, 0, 0);
            layout.Controls.Add(grpBoLoc, 0, 1);
            layout.Controls.Add(dgvHoaDon, 0, 2);
            layout.Controls.Add(footer, 0, 3);
            layout.Dock = DockStyle.Fill;
            layout.Padding = new Padding(12);
            layout.Name = "layout";

            // lblTieuDe
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            lblTieuDe.Text = "QUẢN LÝ HÓA ĐƠN";
            lblTieuDe.Name = "lblTieuDe";

            // grpBoLoc
            grpBoLoc.Dock = DockStyle.Fill;
            grpBoLoc.Text = "Tìm kiếm và lọc hóa đơn";
            grpBoLoc.Controls.Add(boLoc);
            grpBoLoc.Name = "grpBoLoc";

            // boLoc
            boLoc.Dock = DockStyle.Fill;
            boLoc.Padding = new Padding(6);
            boLoc.ColumnCount = 4;
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            boLoc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            boLoc.RowCount = 3;
            boLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            boLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            boLoc.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            boLoc.Controls.Add(lblMaHD, 0, 0);
            boLoc.Controls.Add(txtTimMaHD, 1, 0);
            boLoc.Controls.Add(lblKhachHang, 2, 0);
            boLoc.Controls.Add(cboKhachHang, 3, 0);
            boLoc.Controls.Add(lblNhanVien, 0, 1);
            boLoc.Controls.Add(cboNhanVien, 1, 1);
            boLoc.Controls.Add(lblTuNgay, 2, 1);
            boLoc.Controls.Add(dtpTuNgay, 3, 1);
            boLoc.Controls.Add(lblDenNgay, 0, 2);
            boLoc.Controls.Add(dtpDenNgay, 1, 2);
            boLoc.Controls.Add(nutBoLoc, 2, 2);
            boLoc.SetColumnSpan(nutBoLoc, 2);
            boLoc.Name = "boLoc";

            lblMaHD.Text = "Mã hóa đơn";
            lblMaHD.Dock = DockStyle.Fill;
            lblMaHD.TextAlign = ContentAlignment.MiddleLeft;
            lblMaHD.Name = "lblMaHD";

            txtTimMaHD.Dock = DockStyle.Fill;
            txtTimMaHD.MaxLength = 10;
            txtTimMaHD.PlaceholderText = "Nhập mã hóa đơn";
            txtTimMaHD.Name = "txtTimMaHD";
            txtTimMaHD.TabIndex = 0;
            txtTimMaHD.KeyDown += txtTimMaHD_KeyDown;

            lblKhachHang.Text = "Khách hàng";
            lblKhachHang.Dock = DockStyle.Fill;
            lblKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            lblKhachHang.Name = "lblKhachHang";

            cboKhachHang.Dock = DockStyle.Fill;
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.DropDownWidth = 350;
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.TabIndex = 1;

            lblNhanVien.Text = "Nhân viên";
            lblNhanVien.Dock = DockStyle.Fill;
            lblNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            lblNhanVien.Name = "lblNhanVien";

            cboNhanVien.Dock = DockStyle.Fill;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.DropDownWidth = 300;
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.TabIndex = 2;

            lblTuNgay.Text = "Từ ngày";
            lblTuNgay.Dock = DockStyle.Fill;
            lblTuNgay.TextAlign = ContentAlignment.MiddleLeft;
            lblTuNgay.Name = "lblTuNgay";

            dtpTuNgay.Dock = DockStyle.Fill;
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Checked = false;
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.TabIndex = 3;

            lblDenNgay.Text = "Đến ngày";
            lblDenNgay.Dock = DockStyle.Fill;
            lblDenNgay.TextAlign = ContentAlignment.MiddleLeft;
            lblDenNgay.Name = "lblDenNgay";

            dtpDenNgay.Dock = DockStyle.Fill;
            dtpDenNgay.ShowCheckBox = true;
            dtpDenNgay.Checked = false;
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.TabIndex = 4;

            nutBoLoc.Dock = DockStyle.Fill;
            nutBoLoc.FlowDirection = FlowDirection.RightToLeft;
            nutBoLoc.WrapContents = false;
            nutBoLoc.Margin = new Padding(0);
            nutBoLoc.Controls.Add(btnLamMoi);
            nutBoLoc.Controls.Add(btnTimKiem);
            nutBoLoc.Name = "nutBoLoc";

            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.BackColor = Color.FromArgb(31, 41, 55);
            btnTimKiem.ForeColor = Color.White;
            btnTimKiem.UseVisualStyleBackColor = false;
            btnTimKiem.Size = new Size(110, 30);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.TabIndex = 5;
            btnTimKiem.Click += btnTimKiem_Click;

            btnLamMoi.Text = "Làm mới";
            btnLamMoi.Size = new Size(110, 30);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Click += btnLamMoi_Click;

            // dgvHoaDon
            dgvHoaDon.AllowUserToAddRows = false;
            dgvHoaDon.AllowUserToDeleteRows = false;
            dgvHoaDon.AutoGenerateColumns = false;
            dgvHoaDon.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDon.BackgroundColor = Color.White;
            dgvHoaDon.BorderStyle = BorderStyle.FixedSingle;
            dgvHoaDon.ColumnHeadersHeight = 36;
            dgvHoaDon.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                WrapMode = DataGridViewTriState.True
            };
            dgvHoaDon.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(249, 250, 251)
            };
            dgvHoaDon.Columns.AddRange(new DataGridViewColumn[]
            {
                colMaHD, colNgayHD, colKhachHang, colNhanVien, colThanhTien
            });
            dgvHoaDon.Dock = DockStyle.Fill;
            dgvHoaDon.ReadOnly = true;
            dgvHoaDon.MultiSelect = false;
            dgvHoaDon.RowHeadersVisible = false;
            dgvHoaDon.RowTemplate.Height = 30;
            dgvHoaDon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDon.Name = "dgvHoaDon";
            dgvHoaDon.SelectionChanged += dgvHoaDon_SelectionChanged;
            dgvHoaDon.CellDoubleClick += dgvHoaDon_CellDoubleClick;

            colMaHD.Name = "colMaHD";
            colMaHD.DataPropertyName = "MaHD";
            colMaHD.HeaderText = "Mã hóa đơn";
            colMaHD.FillWeight = 80F;

            colNgayHD.Name = "colNgayHD";
            colNgayHD.DataPropertyName = "NgayHD";
            colNgayHD.HeaderText = "Ngày lập";
            colNgayHD.FillWeight = 80F;
            colNgayHD.DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "dd/MM/yyyy", NullValue = "",
                Alignment = DataGridViewContentAlignment.MiddleCenter
            };

            colKhachHang.Name = "colKhachHang";
            colKhachHang.DataPropertyName = "KhachHang";
            colKhachHang.HeaderText = "Khách hàng";
            colKhachHang.FillWeight = 165F;

            colNhanVien.Name = "colNhanVien";
            colNhanVien.DataPropertyName = "NhanVien";
            colNhanVien.HeaderText = "Nhân viên";
            colNhanVien.FillWeight = 135F;

            colThanhTien.Name = "colThanhTien";
            colThanhTien.DataPropertyName = "ThanhTien";
            colThanhTien.HeaderText = "Tổng tiền (đ)";
            colThanhTien.FillWeight = 100F;
            colThanhTien.DefaultCellStyle = new DataGridViewCellStyle
            {
                Format = "N0",
                Alignment = DataGridViewContentAlignment.MiddleRight
            };

            // footer
            footer.Dock = DockStyle.Fill;
            footer.ColumnCount = 2;
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 470F));
            footer.RowCount = 1;
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footer.Controls.Add(lblSoHoaDon, 0, 0);
            footer.Controls.Add(nutThaoTac, 1, 0);
            footer.Name = "footer";

            lblSoHoaDon.Dock = DockStyle.Fill;
            lblSoHoaDon.Text = "Tổng số: 0 hóa đơn";
            lblSoHoaDon.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSoHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            lblSoHoaDon.Name = "lblSoHoaDon";

            nutThaoTac.Dock = DockStyle.Fill;
            nutThaoTac.FlowDirection = FlowDirection.RightToLeft;
            nutThaoTac.WrapContents = false;
            nutThaoTac.Padding = new Padding(0, 4, 0, 0);
            nutThaoTac.Controls.Add(btnXoa);
            nutThaoTac.Controls.Add(btnSua);
            nutThaoTac.Controls.Add(btnChiTiet);
            nutThaoTac.Controls.Add(btnThem);
            nutThaoTac.Name = "nutThaoTac";

            btnThem.Text = "Thêm hóa đơn";
            btnThem.BackColor = Color.FromArgb(31, 41, 55);
            btnThem.ForeColor = Color.White;
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Size = new Size(130, 34);
            btnThem.Enabled = false;
            btnThem.Name = "btnThem";
            btnThem.Click += btnThem_Click;

            btnChiTiet.Text = "Xem chi tiết";
            btnChiTiet.Size = new Size(110, 34);
            btnChiTiet.Enabled = false;
            btnChiTiet.Name = "btnChiTiet";
            btnChiTiet.Click += btnChiTiet_Click;

            btnSua.Text = "Cập nhật";
            btnSua.Size = new Size(100, 34);
            btnSua.Enabled = false;
            btnSua.Name = "btnSua";
            btnSua.Click += btnSua_Click;

            btnXoa.Text = "Xóa";
            btnXoa.Size = new Size(90, 34);
            btnXoa.Enabled = false;
            btnXoa.Name = "btnXoa";
            btnXoa.Click += btnXoa_Click;

            // frmHoaDon
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(827, 636);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            Name = "frmHoaDon";
            Text = "Quản lý hóa đơn";
            WindowState = FormWindowState.Maximized;
            Load += frmHoaDon_Load;
            layout.ResumeLayout(false);
            grpBoLoc.ResumeLayout(false);
            boLoc.ResumeLayout(false);
            boLoc.PerformLayout();
            nutBoLoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHoaDon).EndInit();
            footer.ResumeLayout(false);
            nutThaoTac.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layout, boLoc, footer;
        private GroupBox grpBoLoc;
        private Label lblTieuDe, lblMaHD, lblKhachHang, lblNhanVien, lblTuNgay, lblDenNgay, lblSoHoaDon;
        private TextBox txtTimMaHD;
        private ComboBox cboKhachHang, cboNhanVien;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private FlowLayoutPanel nutBoLoc, nutThaoTac;
        private Button btnTimKiem, btnLamMoi, btnThem, btnChiTiet, btnSua, btnXoa;
        private DataGridView dgvHoaDon;
        private DataGridViewTextBoxColumn colMaHD, colNgayHD, colKhachHang, colNhanVien, colThanhTien;
    }
}
