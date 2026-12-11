namespace QLBH.GUI
{
    partial class frmHoaDon
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            layout = new TableLayoutPanel();
            danhSach = new TableLayoutPanel();
            lblDanhSachHoaDon = new Label();
            cboDanhSachHoaDon = new ComboBox();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            thongTin = new TableLayoutPanel();
            lblMaHD = new Label();
            txtMaHD = new TextBox();
            lblNgayHD = new Label();
            dtpNgayHD = new DateTimePicker();
            lblKhachHang = new Label();
            cboKhachHang = new ComboBox();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            grpSanPham = new GroupBox();
            sanPham = new TableLayoutPanel();
            lblSanPham = new Label();
            cboSanPham = new ComboBox();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            lblGiaBan = new Label();
            txtGiaBan = new TextBox();
            btnThemDong = new Button();
            btnXoaDong = new Button();
            dgvChiTiet = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colDVTinh = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colGiaBan = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            footer = new TableLayoutPanel();
            lblTongTien = new Label();
            btnLuu = new Button();
            btnLamTrong = new Button();
            btnCapNhat = new Button();
            btnXoaHoaDon = new Button();
            layout.SuspendLayout();
            danhSach.SuspendLayout();
            grpThongTin.SuspendLayout();
            thongTin.SuspendLayout();
            grpSanPham.SuspendLayout();
            sanPham.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            footer.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(danhSach, 0, 0);
            layout.Controls.Add(lblTieuDe, 0, 1);
            layout.Controls.Add(grpThongTin, 0, 2);
            layout.Controls.Add(grpSanPham, 0, 3);
            layout.Controls.Add(dgvChiTiet, 0, 4);
            layout.Controls.Add(footer, 0, 5);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(18, 14, 18, 14);
            layout.RowCount = 6;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            layout.Size = new Size(992, 636);
            layout.TabIndex = 0;
            // 
            // danhSach
            // 
            danhSach.ColumnCount = 2;
            danhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 174F));
            danhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            danhSach.Controls.Add(lblDanhSachHoaDon, 0, 0);
            danhSach.Controls.Add(cboDanhSachHoaDon, 1, 0);
            danhSach.Dock = DockStyle.Fill;
            danhSach.Location = new Point(21, 14);
            danhSach.Margin = new Padding(3, 0, 3, 0);
            danhSach.Name = "danhSach";
            danhSach.Padding = new Padding(15, 0, 15, 0);
            danhSach.RowCount = 1;
            danhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            danhSach.Size = new Size(950, 40);
            danhSach.TabIndex = 0;
            // 
            // lblDanhSachHoaDon
            // 
            lblDanhSachHoaDon.Dock = DockStyle.Fill;
            lblDanhSachHoaDon.Location = new Point(15, 0);
            lblDanhSachHoaDon.Margin = new Padding(0, 0, 8, 0);
            lblDanhSachHoaDon.Name = "lblDanhSachHoaDon";
            lblDanhSachHoaDon.Size = new Size(166, 40);
            lblDanhSachHoaDon.TabIndex = 0;
            lblDanhSachHoaDon.Text = "Danh sách hóa đơn";
            lblDanhSachHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboDanhSachHoaDon
            // 
            cboDanhSachHoaDon.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboDanhSachHoaDon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhSachHoaDon.Location = new Point(189, 6);
            cboDanhSachHoaDon.Margin = new Padding(0);
            cboDanhSachHoaDon.Name = "cboDanhSachHoaDon";
            cboDanhSachHoaDon.Size = new Size(746, 31);
            cboDanhSachHoaDon.TabIndex = 1;
            cboDanhSachHoaDon.SelectionChangeCommitted += cboDanhSachHoaDon_SelectionChangeCommitted;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Location = new Point(21, 54);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(950, 38);
            lblTieuDe.TabIndex = 1;
            lblTieuDe.Text = "LẬP HÓA ĐƠN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(thongTin);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Location = new Point(21, 96);
            grpThongTin.Margin = new Padding(3, 4, 3, 6);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(950, 134);
            grpThongTin.TabIndex = 2;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin hóa đơn";
            // 
            // thongTin
            // 
            thongTin.ColumnCount = 5;
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            thongTin.Controls.Add(lblMaHD, 0, 0);
            thongTin.Controls.Add(txtMaHD, 1, 0);
            thongTin.Controls.Add(lblNgayHD, 3, 0);
            thongTin.Controls.Add(dtpNgayHD, 4, 0);
            thongTin.Controls.Add(lblKhachHang, 0, 1);
            thongTin.Controls.Add(cboKhachHang, 1, 1);
            thongTin.Controls.Add(lblNhanVien, 3, 1);
            thongTin.Controls.Add(cboNhanVien, 4, 1);
            thongTin.Dock = DockStyle.Fill;
            thongTin.Location = new Point(3, 26);
            thongTin.Name = "thongTin";
            thongTin.Padding = new Padding(12, 5, 12, 8);
            thongTin.RowCount = 2;
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            thongTin.Size = new Size(944, 105);
            thongTin.TabIndex = 0;
            // 
            // lblMaHD
            // 
            lblMaHD.Dock = DockStyle.Fill;
            lblMaHD.Location = new Point(12, 5);
            lblMaHD.Margin = new Padding(0, 0, 8, 0);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(124, 46);
            lblMaHD.TabIndex = 0;
            lblMaHD.Text = "Mã hóa đơn";
            lblMaHD.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMaHD
            // 
            txtMaHD.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtMaHD.Location = new Point(144, 13);
            txtMaHD.Margin = new Padding(0);
            txtMaHD.MaxLength = 10;
            txtMaHD.Name = "txtMaHD";
            txtMaHD.PlaceholderText = "Tự sinh khi lưu";
            txtMaHD.ReadOnly = true;
            txtMaHD.Size = new Size(316, 30);
            txtMaHD.TabIndex = 0;
            txtMaHD.TabStop = false;
            // 
            // lblNgayHD
            // 
            lblNgayHD.Dock = DockStyle.Fill;
            lblNgayHD.Location = new Point(484, 5);
            lblNgayHD.Margin = new Padding(0, 0, 8, 0);
            lblNgayHD.Name = "lblNgayHD";
            lblNgayHD.Size = new Size(124, 46);
            lblNgayHD.TabIndex = 1;
            lblNgayHD.Text = "Ngày hóa đơn";
            lblNgayHD.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpNgayHD
            // 
            dtpNgayHD.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpNgayHD.CustomFormat = "dd/MM/yyyy";
            dtpNgayHD.Format = DateTimePickerFormat.Custom;
            dtpNgayHD.Location = new Point(616, 13);
            dtpNgayHD.Margin = new Padding(0);
            dtpNgayHD.Name = "dtpNgayHD";
            dtpNgayHD.Size = new Size(316, 30);
            dtpNgayHD.TabIndex = 1;
            // 
            // lblKhachHang
            // 
            lblKhachHang.Dock = DockStyle.Fill;
            lblKhachHang.Location = new Point(12, 51);
            lblKhachHang.Margin = new Padding(0, 0, 8, 0);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(124, 46);
            lblKhachHang.TabIndex = 2;
            lblKhachHang.Text = "Khách hàng";
            lblKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboKhachHang
            // 
            cboKhachHang.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboKhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhachHang.DropDownWidth = 350;
            cboKhachHang.Location = new Point(144, 60);
            cboKhachHang.Margin = new Padding(0);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(316, 31);
            cboKhachHang.TabIndex = 2;
            // 
            // lblNhanVien
            // 
            lblNhanVien.Dock = DockStyle.Fill;
            lblNhanVien.Location = new Point(484, 51);
            lblNhanVien.Margin = new Padding(0, 0, 8, 0);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(124, 46);
            lblNhanVien.TabIndex = 3;
            lblNhanVien.Text = "Nhân viên";
            lblNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboNhanVien
            // 
            cboNhanVien.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.DropDownWidth = 300;
            cboNhanVien.Location = new Point(616, 60);
            cboNhanVien.Margin = new Padding(0);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(316, 31);
            cboNhanVien.TabIndex = 3;
            // 
            // grpSanPham
            // 
            grpSanPham.Controls.Add(sanPham);
            grpSanPham.Dock = DockStyle.Fill;
            grpSanPham.Location = new Point(21, 240);
            grpSanPham.Margin = new Padding(3, 4, 3, 6);
            grpSanPham.Name = "grpSanPham";
            grpSanPham.Size = new Size(950, 176);
            grpSanPham.TabIndex = 3;
            grpSanPham.TabStop = false;
            grpSanPham.Text = "Thêm sản phẩm vào hóa đơn";
            // 
            // sanPham
            // 
            sanPham.ColumnCount = 5;
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 24F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sanPham.Controls.Add(lblSanPham, 0, 0);
            sanPham.Controls.Add(cboSanPham, 1, 0);
            sanPham.Controls.Add(lblSoLuong, 0, 1);
            sanPham.Controls.Add(nudSoLuong, 1, 1);
            sanPham.Controls.Add(lblGiaBan, 3, 1);
            sanPham.Controls.Add(txtGiaBan, 4, 1);
            sanPham.Controls.Add(btnThemDong, 1, 2);
            sanPham.Controls.Add(btnXoaDong, 4, 2);
            sanPham.Dock = DockStyle.Fill;
            sanPham.Location = new Point(3, 26);
            sanPham.Name = "sanPham";
            sanPham.Padding = new Padding(12, 5, 12, 8);
            sanPham.RowCount = 3;
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            sanPham.Size = new Size(944, 147);
            sanPham.TabIndex = 0;
            // 
            // lblSanPham
            // 
            lblSanPham.Dock = DockStyle.Fill;
            lblSanPham.Location = new Point(12, 5);
            lblSanPham.Margin = new Padding(0, 0, 8, 0);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(124, 44);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản phẩm";
            lblSanPham.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSanPham
            // 
            cboSanPham.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            sanPham.SetColumnSpan(cboSanPham, 4);
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(144, 13);
            cboSanPham.Margin = new Padding(0);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(788, 31);
            cboSanPham.TabIndex = 0;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Dock = DockStyle.Fill;
            lblSoLuong.Location = new Point(12, 49);
            lblSoLuong.Margin = new Padding(0, 0, 8, 0);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(124, 44);
            lblSoLuong.TabIndex = 1;
            lblSoLuong.Text = "Số lượng";
            lblSoLuong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            nudSoLuong.Location = new Point(144, 56);
            nudSoLuong.Margin = new Padding(0);
            nudSoLuong.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(316, 30);
            nudSoLuong.TabIndex = 1;
            nudSoLuong.ThousandsSeparator = true;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblGiaBan
            // 
            lblGiaBan.Dock = DockStyle.Fill;
            lblGiaBan.Location = new Point(484, 49);
            lblGiaBan.Margin = new Padding(0, 0, 8, 0);
            lblGiaBan.Name = "lblGiaBan";
            lblGiaBan.Size = new Size(124, 44);
            lblGiaBan.TabIndex = 2;
            lblGiaBan.Text = "Giá bán (đ)";
            lblGiaBan.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtGiaBan
            // 
            txtGiaBan.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtGiaBan.Location = new Point(616, 56);
            txtGiaBan.Margin = new Padding(0);
            txtGiaBan.Name = "txtGiaBan";
            txtGiaBan.ReadOnly = true;
            txtGiaBan.Size = new Size(316, 30);
            txtGiaBan.TabIndex = 3;
            txtGiaBan.TabStop = false;
            txtGiaBan.TextAlign = HorizontalAlignment.Right;
            // 
            // btnThemDong
            // 
            btnThemDong.Dock = DockStyle.Fill;
            btnThemDong.Location = new Point(144, 97);
            btnThemDong.Margin = new Padding(0, 4, 0, 2);
            btnThemDong.Name = "btnThemDong";
            btnThemDong.Size = new Size(316, 40);
            btnThemDong.TabIndex = 2;
            btnThemDong.Text = "Thêm dòng";
            btnThemDong.Click += btnThemDong_Click;
            // 
            // btnXoaDong
            // 
            btnXoaDong.Dock = DockStyle.Fill;
            btnXoaDong.Location = new Point(616, 97);
            btnXoaDong.Margin = new Padding(0, 4, 0, 2);
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.Size = new Size(316, 40);
            btnXoaDong.TabIndex = 3;
            btnXoaDong.Text = "Xóa dòng";
            btnXoaDong.Click += btnXoaDong_Click;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.AllowUserToDeleteRows = false;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvChiTiet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvChiTiet.ColumnHeadersHeight = 29;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colDVTinh, colSoLuong, colGiaBan, colThanhTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Location = new Point(21, 425);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(950, 132);
            dgvChiTiet.TabIndex = 4;
            dgvChiTiet.CellEndEdit += dgvChiTiet_CellEndEdit;
            dgvChiTiet.CellValidating += dgvChiTiet_CellValidating;
            // 
            // colMaSP
            // 
            colMaSP.DataPropertyName = "MaSP";
            colMaSP.FillWeight = 65F;
            colMaSP.HeaderText = "Mã SP";
            colMaSP.MinimumWidth = 6;
            colMaSP.Name = "colMaSP";
            colMaSP.ReadOnly = true;
            // 
            // colTenSP
            // 
            colTenSP.DataPropertyName = "TenSP";
            colTenSP.FillWeight = 180F;
            colTenSP.HeaderText = "Tên sản phẩm";
            colTenSP.MinimumWidth = 6;
            colTenSP.Name = "colTenSP";
            colTenSP.ReadOnly = true;
            // 
            // colDVTinh
            // 
            colDVTinh.DataPropertyName = "DVTinh";
            colDVTinh.FillWeight = 70F;
            colDVTinh.HeaderText = "Đơn vị tính";
            colDVTinh.MinimumWidth = 6;
            colDVTinh.Name = "colDVTinh";
            colDVTinh.ReadOnly = true;
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "SoLuong";
            colSoLuong.FillWeight = 65F;
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            // 
            // colGiaBan
            // 
            colGiaBan.DataPropertyName = "GiaBan";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            colGiaBan.DefaultCellStyle = dataGridViewCellStyle2;
            colGiaBan.HeaderText = "Giá bán";
            colGiaBan.MinimumWidth = 6;
            colGiaBan.Name = "colGiaBan";
            colGiaBan.ReadOnly = true;
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "N0";
            colThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            colThanhTien.ReadOnly = true;
            // 
            // footer
            // 
            footer.ColumnCount = 5;
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            footer.Controls.Add(lblTongTien, 0, 0);
            footer.Controls.Add(btnLuu, 1, 0);
            footer.Controls.Add(btnLamTrong, 2, 0);
            footer.Controls.Add(btnCapNhat, 3, 0);
            footer.Controls.Add(btnXoaHoaDon, 4, 0);
            footer.Dock = DockStyle.Fill;
            footer.Location = new Point(21, 563);
            footer.Margin = new Padding(3, 3, 3, 0);
            footer.Name = "footer";
            footer.RowCount = 1;
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footer.Size = new Size(950, 59);
            footer.TabIndex = 5;
            // 
            // lblTongTien
            // 
            lblTongTien.Dock = DockStyle.Fill;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(0, 0);
            lblTongTien.Margin = new Padding(0, 0, 12, 0);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(474, 59);
            lblTongTien.TabIndex = 0;
            lblTongTien.Text = "Tổng tiền: 0 đồng";
            lblTongTien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(31, 41, 55);
            btnLuu.Dock = DockStyle.Fill;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(494, 7);
            btnLuu.Margin = new Padding(8, 7, 0, 7);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(124, 45);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu hóa đơn";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnLamTrong
            // 
            btnLamTrong.CausesValidation = false;
            btnLamTrong.Dock = DockStyle.Fill;
            btnLamTrong.Location = new Point(626, 7);
            btnLamTrong.Margin = new Padding(8, 7, 0, 7);
            btnLamTrong.Name = "btnLamTrong";
            btnLamTrong.Size = new Size(108, 45);
            btnLamTrong.TabIndex = 2;
            btnLamTrong.Text = "Làm trống";
            btnLamTrong.Click += btnLamTrong_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Enabled = false;
            btnCapNhat.Location = new Point(742, 7);
            btnCapNhat.Margin = new Padding(8, 7, 0, 7);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(108, 45);
            btnCapNhat.TabIndex = 3;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoaHoaDon
            // 
            btnXoaHoaDon.CausesValidation = false;
            btnXoaHoaDon.Dock = DockStyle.Fill;
            btnXoaHoaDon.Enabled = false;
            btnXoaHoaDon.Location = new Point(858, 7);
            btnXoaHoaDon.Margin = new Padding(8, 7, 0, 7);
            btnXoaHoaDon.Name = "btnXoaHoaDon";
            btnXoaHoaDon.Size = new Size(92, 45);
            btnXoaHoaDon.TabIndex = 4;
            btnXoaHoaDon.Text = "Xóa";
            btnXoaHoaDon.Click += btnXoaHoaDon_Click;
            // 
            // frmHoaDon
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(992, 636);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            Name = "frmHoaDon";
            Text = "Hóa đơn";
            WindowState = FormWindowState.Maximized;
            Load += frmHoaDon_Load;
            layout.ResumeLayout(false);
            danhSach.ResumeLayout(false);
            grpThongTin.ResumeLayout(false);
            thongTin.ResumeLayout(false);
            thongTin.PerformLayout();
            grpSanPham.ResumeLayout(false);
            sanPham.ResumeLayout(false);
            sanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            footer.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layout, thongTin, sanPham, footer, danhSach;
        private Label lblDanhSachHoaDon;
        private ComboBox cboDanhSachHoaDon;
        private GroupBox grpThongTin, grpSanPham;
        private Label lblTieuDe, lblMaHD, lblNgayHD, lblKhachHang, lblNhanVien;
        private Label lblSanPham, lblSoLuong, lblGiaBan, lblTongTien;
        private TextBox txtMaHD, txtGiaBan;
        private ComboBox cboKhachHang, cboNhanVien, cboSanPham;
        private DateTimePicker dtpNgayHD;
        private NumericUpDown nudSoLuong;
        private Button btnThemDong, btnXoaDong, btnLuu, btnLamTrong, btnCapNhat, btnXoaHoaDon;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colMaSP, colTenSP, colDVTinh, colSoLuong, colGiaBan, colThanhTien;
    }
}
