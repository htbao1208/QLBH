namespace QLBH.GUI
{
    partial class frmPhieuKho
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
            lblDanhSachPhieu = new Label();
            cboDanhSachPhieu = new ComboBox();
            timKiem = new FlowLayoutPanel();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            lblLocLoai = new Label();
            cboLocLoai = new ComboBox();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnTimKiem = new Button();
            lblTieuDe = new Label();
            grpThongTin = new GroupBox();
            thongTin = new TableLayoutPanel();
            lblLoaiPhieu = new Label();
            pnlLoaiPhieu = new FlowLayoutPanel();
            rbNhapKho = new RadioButton();
            rbXuatKho = new RadioButton();
            lblMaPhieu = new Label();
            txtMaPhieu = new TextBox();
            lblNgay = new Label();
            dtpNgay = new DateTimePicker();
            lblNhanVien = new Label();
            cboNhanVien = new ComboBox();
            lblHoaDon = new Label();
            cboHoaDon = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            grpSanPham = new GroupBox();
            sanPham = new TableLayoutPanel();
            lblSanPham = new Label();
            cboSanPham = new ComboBox();
            lblTonKho = new Label();
            lblTonKhoGiaTri = new Label();
            lblSoLuong = new Label();
            nudSoLuong = new NumericUpDown();
            lblDonGia = new Label();
            txtDonGia = new TextBox();
            btnThemDong = new Button();
            btnXoaDong = new Button();
            dgvChiTiet = new DataGridView();
            colMaSP = new DataGridViewTextBoxColumn();
            colTenSP = new DataGridViewTextBoxColumn();
            colDVTinh = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            footer = new TableLayoutPanel();
            lblTongTien = new Label();
            btnLuu = new Button();
            btnCapNhat = new Button();
            btnXoaPhieu = new Button();
            btnLamTrong = new Button();
            btnInPhieu = new Button();
            layout.SuspendLayout();
            danhSach.SuspendLayout();
            timKiem.SuspendLayout();
            grpThongTin.SuspendLayout();
            thongTin.SuspendLayout();
            pnlLoaiPhieu.SuspendLayout();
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
            layout.Controls.Add(timKiem, 0, 1);
            layout.Controls.Add(lblTieuDe, 0, 2);
            layout.Controls.Add(grpThongTin, 0, 3);
            layout.Controls.Add(grpSanPham, 0, 4);
            layout.Controls.Add(dgvChiTiet, 0, 5);
            layout.Controls.Add(footer, 0, 6);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(12);
            layout.RowCount = 7;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 140F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.Size = new Size(1003, 643);
            layout.TabIndex = 0;
            // 
            // danhSach
            // 
            danhSach.ColumnCount = 2;
            danhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
            danhSach.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            danhSach.Controls.Add(lblDanhSachPhieu, 0, 0);
            danhSach.Controls.Add(cboDanhSachPhieu, 1, 0);
            danhSach.Dock = DockStyle.Fill;
            danhSach.Location = new Point(12, 12);
            danhSach.Margin = new Padding(0);
            danhSach.Name = "danhSach";
            danhSach.RowCount = 1;
            danhSach.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            danhSach.Size = new Size(979, 34);
            danhSach.TabIndex = 0;
            // 
            // lblDanhSachPhieu
            // 
            lblDanhSachPhieu.Dock = DockStyle.Fill;
            lblDanhSachPhieu.Location = new Point(3, 0);
            lblDanhSachPhieu.Name = "lblDanhSachPhieu";
            lblDanhSachPhieu.Size = new Size(149, 34);
            lblDanhSachPhieu.TabIndex = 0;
            lblDanhSachPhieu.Text = "Danh sách phiếu kho";
            lblDanhSachPhieu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboDanhSachPhieu
            // 
            cboDanhSachPhieu.Dock = DockStyle.Fill;
            cboDanhSachPhieu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDanhSachPhieu.Location = new Point(158, 3);
            cboDanhSachPhieu.Name = "cboDanhSachPhieu";
            cboDanhSachPhieu.Size = new Size(818, 31);
            cboDanhSachPhieu.TabIndex = 1;
            cboDanhSachPhieu.SelectionChangeCommitted += cboDanhSachPhieu_SelectionChangeCommitted;
            // 
            // timKiem
            // 
            timKiem.AutoScroll = true;
            timKiem.Controls.Add(lblTimKiem);
            timKiem.Controls.Add(txtTimKiem);
            timKiem.Controls.Add(lblLocLoai);
            timKiem.Controls.Add(cboLocLoai);
            timKiem.Controls.Add(lblTuNgay);
            timKiem.Controls.Add(dtpTuNgay);
            timKiem.Controls.Add(lblDenNgay);
            timKiem.Controls.Add(dtpDenNgay);
            timKiem.Controls.Add(btnTimKiem);
            timKiem.Dock = DockStyle.Fill;
            timKiem.Location = new Point(12, 46);
            timKiem.Margin = new Padding(0);
            timKiem.Name = "timKiem";
            timKiem.Size = new Size(979, 40);
            timKiem.TabIndex = 1;
            timKiem.WrapContents = false;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(3, 10);
            lblTimKiem.Margin = new Padding(3, 10, 3, 3);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(79, 23);
            lblTimKiem.TabIndex = 0;
            lblTimKiem.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(88, 3);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Mã hóa đơn hoặc ghi chú...";
            txtTimKiem.Size = new Size(158, 30);
            txtTimKiem.TabIndex = 0;
            // 
            // lblLocLoai
            // 
            lblLocLoai.AutoSize = true;
            lblLocLoai.Location = new Point(255, 10);
            lblLocLoai.Margin = new Padding(6, 10, 3, 3);
            lblLocLoai.Name = "lblLocLoai";
            lblLocLoai.Size = new Size(41, 23);
            lblLocLoai.TabIndex = 1;
            lblLocLoai.Text = "Loại";
            // 
            // cboLocLoai
            // 
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.Location = new Point(302, 3);
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.Size = new Size(112, 31);
            cboLocLoai.TabIndex = 1;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(423, 10);
            lblTuNgay.Margin = new Padding(6, 10, 3, 3);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(71, 23);
            lblTuNgay.TabIndex = 2;
            lblTuNgay.Text = "Từ ngày";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Checked = false;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(500, 3);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.ShowCheckBox = true;
            dtpTuNgay.Size = new Size(138, 30);
            dtpTuNgay.TabIndex = 2;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(647, 10);
            lblDenNgay.Margin = new Padding(6, 10, 3, 3);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(83, 23);
            lblDenNgay.TabIndex = 3;
            lblDenNgay.Text = "Đến ngày";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Checked = false;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(736, 3);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.ShowCheckBox = true;
            dtpDenNgay.Size = new Size(138, 30);
            dtpDenNgay.TabIndex = 3;
            // 
            // btnTimKiem
            // 
            btnTimKiem.Location = new Point(880, 3);
            btnTimKiem.Name = "btnTimKiem";
            btnTimKiem.Size = new Size(90, 33);
            btnTimKiem.TabIndex = 4;
            btnTimKiem.Text = "Tìm kiếm";
            btnTimKiem.Click += btnTimKiem_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Location = new Point(15, 86);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(973, 36);
            lblTieuDe.TabIndex = 2;
            lblTieuDe.Text = "QUẢN LÝ NHẬP / XUẤT HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpThongTin
            // 
            grpThongTin.Controls.Add(thongTin);
            grpThongTin.Dock = DockStyle.Fill;
            grpThongTin.Location = new Point(15, 125);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(973, 144);
            grpThongTin.TabIndex = 3;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin phiếu kho";
            // 
            // thongTin
            // 
            thongTin.ColumnCount = 4;
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            thongTin.Controls.Add(lblLoaiPhieu, 0, 0);
            thongTin.Controls.Add(pnlLoaiPhieu, 1, 0);
            thongTin.Controls.Add(lblMaPhieu, 2, 0);
            thongTin.Controls.Add(txtMaPhieu, 3, 0);
            thongTin.Controls.Add(lblNgay, 0, 1);
            thongTin.Controls.Add(dtpNgay, 1, 1);
            thongTin.Controls.Add(lblNhanVien, 2, 1);
            thongTin.Controls.Add(cboNhanVien, 3, 1);
            thongTin.Controls.Add(lblHoaDon, 0, 2);
            thongTin.Controls.Add(cboHoaDon, 1, 2);
            thongTin.Controls.Add(lblGhiChu, 2, 2);
            thongTin.Controls.Add(txtGhiChu, 3, 2);
            thongTin.Dock = DockStyle.Fill;
            thongTin.Location = new Point(3, 26);
            thongTin.Name = "thongTin";
            thongTin.Padding = new Padding(6);
            thongTin.RowCount = 3;
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            thongTin.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            thongTin.Size = new Size(967, 115);
            thongTin.TabIndex = 0;
            // 
            // lblLoaiPhieu
            // 
            lblLoaiPhieu.Dock = DockStyle.Fill;
            lblLoaiPhieu.Location = new Point(9, 6);
            lblLoaiPhieu.Name = "lblLoaiPhieu";
            lblLoaiPhieu.Size = new Size(109, 34);
            lblLoaiPhieu.TabIndex = 0;
            lblLoaiPhieu.Text = "Loại phiếu";
            lblLoaiPhieu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlLoaiPhieu
            // 
            pnlLoaiPhieu.Controls.Add(rbNhapKho);
            pnlLoaiPhieu.Controls.Add(rbXuatKho);
            pnlLoaiPhieu.Dock = DockStyle.Fill;
            pnlLoaiPhieu.Enabled = false;
            pnlLoaiPhieu.Location = new Point(124, 9);
            pnlLoaiPhieu.Name = "pnlLoaiPhieu";
            pnlLoaiPhieu.Size = new Size(356, 28);
            pnlLoaiPhieu.TabIndex = 1;
            pnlLoaiPhieu.WrapContents = false;
            // 
            // rbNhapKho
            // 
            rbNhapKho.AutoSize = true;
            rbNhapKho.Checked = true;
            rbNhapKho.Location = new Point(3, 3);
            rbNhapKho.Name = "rbNhapKho";
            rbNhapKho.Size = new Size(106, 27);
            rbNhapKho.TabIndex = 0;
            rbNhapKho.TabStop = true;
            rbNhapKho.Text = "Nhập kho";
            // 
            // rbXuatKho
            // 
            rbXuatKho.AutoSize = true;
            rbXuatKho.Location = new Point(115, 3);
            rbXuatKho.Name = "rbXuatKho";
            rbXuatKho.Size = new Size(99, 27);
            rbXuatKho.TabIndex = 1;
            rbXuatKho.Text = "Xuất kho";
            // 
            // lblMaPhieu
            // 
            lblMaPhieu.Dock = DockStyle.Fill;
            lblMaPhieu.Location = new Point(486, 6);
            lblMaPhieu.Name = "lblMaPhieu";
            lblMaPhieu.Size = new Size(109, 34);
            lblMaPhieu.TabIndex = 2;
            lblMaPhieu.Text = "Mã phiếu";
            lblMaPhieu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtMaPhieu
            // 
            txtMaPhieu.Dock = DockStyle.Fill;
            txtMaPhieu.Location = new Point(601, 9);
            txtMaPhieu.Name = "txtMaPhieu";
            txtMaPhieu.ReadOnly = true;
            txtMaPhieu.Size = new Size(357, 30);
            txtMaPhieu.TabIndex = 3;
            txtMaPhieu.TabStop = false;
            // 
            // lblNgay
            // 
            lblNgay.Dock = DockStyle.Fill;
            lblNgay.Location = new Point(9, 40);
            lblNgay.Name = "lblNgay";
            lblNgay.Size = new Size(109, 34);
            lblNgay.TabIndex = 4;
            lblNgay.Text = "Ngày lập";
            lblNgay.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dtpNgay
            // 
            dtpNgay.CustomFormat = "dd/MM/yyyy";
            dtpNgay.Dock = DockStyle.Fill;
            dtpNgay.Format = DateTimePickerFormat.Custom;
            dtpNgay.Location = new Point(124, 43);
            dtpNgay.Name = "dtpNgay";
            dtpNgay.Size = new Size(356, 30);
            dtpNgay.TabIndex = 5;
            // 
            // lblNhanVien
            // 
            lblNhanVien.Dock = DockStyle.Fill;
            lblNhanVien.Location = new Point(486, 40);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(109, 34);
            lblNhanVien.TabIndex = 6;
            lblNhanVien.Text = "Nhân viên";
            lblNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboNhanVien
            // 
            cboNhanVien.Dock = DockStyle.Fill;
            cboNhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNhanVien.DropDownWidth = 300;
            cboNhanVien.Location = new Point(601, 43);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(357, 31);
            cboNhanVien.TabIndex = 7;
            // 
            // lblHoaDon
            // 
            lblHoaDon.Dock = DockStyle.Fill;
            lblHoaDon.Location = new Point(9, 74);
            lblHoaDon.Name = "lblHoaDon";
            lblHoaDon.Size = new Size(109, 35);
            lblHoaDon.TabIndex = 8;
            lblHoaDon.Text = "Hóa đơn";
            lblHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboHoaDon
            // 
            cboHoaDon.Dock = DockStyle.Fill;
            cboHoaDon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHoaDon.DropDownWidth = 350;
            cboHoaDon.Enabled = false;
            cboHoaDon.Location = new Point(124, 77);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(356, 31);
            cboHoaDon.TabIndex = 9;
            // 
            // lblGhiChu
            // 
            lblGhiChu.Dock = DockStyle.Fill;
            lblGhiChu.Location = new Point(486, 74);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(109, 35);
            lblGhiChu.TabIndex = 10;
            lblGhiChu.Text = "Ghi chú";
            lblGhiChu.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Dock = DockStyle.Fill;
            txtGhiChu.Location = new Point(601, 77);
            txtGhiChu.MaxLength = 200;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(357, 30);
            txtGhiChu.TabIndex = 11;
            // 
            // grpSanPham
            // 
            grpSanPham.Controls.Add(sanPham);
            grpSanPham.Dock = DockStyle.Fill;
            grpSanPham.Location = new Point(15, 275);
            grpSanPham.Name = "grpSanPham";
            grpSanPham.Size = new Size(973, 134);
            grpSanPham.TabIndex = 4;
            grpSanPham.TabStop = false;
            grpSanPham.Text = "Thêm sản phẩm vào phiếu";
            // 
            // sanPham
            // 
            sanPham.ColumnCount = 4;
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 115F));
            sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            sanPham.Controls.Add(lblSanPham, 0, 0);
            sanPham.Controls.Add(cboSanPham, 1, 0);
            sanPham.Controls.Add(lblTonKho, 0, 1);
            sanPham.Controls.Add(lblTonKhoGiaTri, 1, 1);
            sanPham.Controls.Add(lblSoLuong, 2, 1);
            sanPham.Controls.Add(nudSoLuong, 3, 1);
            sanPham.Controls.Add(lblDonGia, 0, 2);
            sanPham.Controls.Add(txtDonGia, 1, 2);
            sanPham.Controls.Add(btnThemDong, 2, 2);
            sanPham.Controls.Add(btnXoaDong, 3, 2);
            sanPham.Dock = DockStyle.Fill;
            sanPham.Location = new Point(3, 26);
            sanPham.Name = "sanPham";
            sanPham.Padding = new Padding(6);
            sanPham.RowCount = 3;
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            sanPham.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            sanPham.Size = new Size(967, 105);
            sanPham.TabIndex = 0;
            // 
            // lblSanPham
            // 
            lblSanPham.Dock = DockStyle.Fill;
            lblSanPham.Location = new Point(9, 6);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(109, 30);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản phẩm";
            lblSanPham.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cboSanPham
            // 
            sanPham.SetColumnSpan(cboSanPham, 3);
            cboSanPham.Dock = DockStyle.Fill;
            cboSanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSanPham.Location = new Point(124, 9);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(834, 31);
            cboSanPham.TabIndex = 0;
            cboSanPham.SelectedIndexChanged += cboSanPham_SelectedIndexChanged;
            // 
            // lblTonKho
            // 
            lblTonKho.Dock = DockStyle.Fill;
            lblTonKho.Location = new Point(9, 36);
            lblTonKho.Name = "lblTonKho";
            lblTonKho.Size = new Size(109, 30);
            lblTonKho.TabIndex = 1;
            lblTonKho.Text = "Tồn kho";
            lblTonKho.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTonKhoGiaTri
            // 
            lblTonKhoGiaTri.Dock = DockStyle.Fill;
            lblTonKhoGiaTri.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTonKhoGiaTri.Location = new Point(124, 36);
            lblTonKhoGiaTri.Name = "lblTonKhoGiaTri";
            lblTonKhoGiaTri.Size = new Size(356, 30);
            lblTonKhoGiaTri.TabIndex = 2;
            lblTonKhoGiaTri.Text = "--";
            lblTonKhoGiaTri.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSoLuong
            // 
            lblSoLuong.Dock = DockStyle.Fill;
            lblSoLuong.Location = new Point(486, 36);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(109, 30);
            lblSoLuong.TabIndex = 3;
            lblSoLuong.Text = "Số lượng";
            lblSoLuong.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudSoLuong
            // 
            nudSoLuong.Dock = DockStyle.Fill;
            nudSoLuong.Location = new Point(601, 39);
            nudSoLuong.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudSoLuong.Name = "nudSoLuong";
            nudSoLuong.Size = new Size(357, 30);
            nudSoLuong.TabIndex = 4;
            nudSoLuong.ThousandsSeparator = true;
            nudSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // lblDonGia
            // 
            lblDonGia.Dock = DockStyle.Fill;
            lblDonGia.Location = new Point(9, 66);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(109, 33);
            lblDonGia.TabIndex = 5;
            lblDonGia.Text = "Đơn giá (đ)";
            lblDonGia.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDonGia
            // 
            txtDonGia.Dock = DockStyle.Fill;
            txtDonGia.Location = new Point(124, 69);
            txtDonGia.Name = "txtDonGia";
            txtDonGia.Size = new Size(356, 30);
            txtDonGia.TabIndex = 6;
            txtDonGia.TextAlign = HorizontalAlignment.Right;
            // 
            // btnThemDong
            // 
            btnThemDong.Dock = DockStyle.Fill;
            btnThemDong.Location = new Point(486, 69);
            btnThemDong.Name = "btnThemDong";
            btnThemDong.Size = new Size(109, 27);
            btnThemDong.TabIndex = 7;
            btnThemDong.Text = "Thêm dòng";
            btnThemDong.Click += btnThemDong_Click;
            // 
            // btnXoaDong
            // 
            btnXoaDong.Dock = DockStyle.Fill;
            btnXoaDong.Location = new Point(601, 69);
            btnXoaDong.Name = "btnXoaDong";
            btnXoaDong.Size = new Size(357, 27);
            btnXoaDong.TabIndex = 8;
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
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colMaSP, colTenSP, colDVTinh, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Location = new Point(15, 415);
            dgvChiTiet.MultiSelect = false;
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RowHeadersVisible = false;
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChiTiet.Size = new Size(973, 161);
            dgvChiTiet.TabIndex = 5;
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
            // colDonGia
            // 
            colDonGia.DataPropertyName = "DonGia";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.Format = "N0";
            colDonGia.DefaultCellStyle = dataGridViewCellStyle2;
            colDonGia.HeaderText = "Đơn giá";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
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
            footer.ColumnCount = 6;
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            footer.Controls.Add(lblTongTien, 0, 0);
            footer.Controls.Add(btnLuu, 1, 0);
            footer.Controls.Add(btnCapNhat, 2, 0);
            footer.Controls.Add(btnXoaPhieu, 3, 0);
            footer.Controls.Add(btnLamTrong, 4, 0);
            footer.Controls.Add(btnInPhieu, 5, 0);
            footer.Dock = DockStyle.Fill;
            footer.Location = new Point(15, 582);
            footer.Name = "footer";
            footer.RowCount = 1;
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footer.Size = new Size(973, 46);
            footer.TabIndex = 6;
            // 
            // lblTongTien
            // 
            lblTongTien.Dock = DockStyle.Fill;
            lblTongTien.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongTien.Location = new Point(3, 0);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(417, 46);
            lblTongTien.TabIndex = 0;
            lblTongTien.Text = "Tổng tiền: 0 đồng";
            lblTongTien.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnLuu
            // 
            btnLuu.BackColor = Color.FromArgb(31, 41, 55);
            btnLuu.Dock = DockStyle.Fill;
            btnLuu.Enabled = false;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(426, 3);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(104, 40);
            btnLuu.TabIndex = 1;
            btnLuu.Text = "Lưu phiếu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.Dock = DockStyle.Fill;
            btnCapNhat.Enabled = false;
            btnCapNhat.Location = new Point(536, 3);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(104, 40);
            btnCapNhat.TabIndex = 2;
            btnCapNhat.Text = "Cập nhật";
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnXoaPhieu
            // 
            btnXoaPhieu.CausesValidation = false;
            btnXoaPhieu.Dock = DockStyle.Fill;
            btnXoaPhieu.Enabled = false;
            btnXoaPhieu.Location = new Point(646, 3);
            btnXoaPhieu.Name = "btnXoaPhieu";
            btnXoaPhieu.Size = new Size(104, 40);
            btnXoaPhieu.TabIndex = 3;
            btnXoaPhieu.Text = "Xóa phiếu";
            btnXoaPhieu.Click += btnXoaPhieu_Click;
            // 
            // btnLamTrong
            // 
            btnLamTrong.CausesValidation = false;
            btnLamTrong.Dock = DockStyle.Fill;
            btnLamTrong.Location = new Point(756, 3);
            btnLamTrong.Name = "btnLamTrong";
            btnLamTrong.Size = new Size(104, 40);
            btnLamTrong.TabIndex = 4;
            btnLamTrong.Text = "Làm trống";
            btnLamTrong.Click += btnLamTrong_Click;
            // 
            // btnInPhieu
            // 
            btnInPhieu.CausesValidation = false;
            btnInPhieu.Dock = DockStyle.Fill;
            btnInPhieu.Enabled = false;
            btnInPhieu.Location = new Point(866, 3);
            btnInPhieu.Name = "btnInPhieu";
            btnInPhieu.Size = new Size(104, 40);
            btnInPhieu.TabIndex = 5;
            btnInPhieu.Text = "In phiếu";
            btnInPhieu.Click += btnInPhieu_Click;
            // 
            // frmPhieuKho
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1003, 643);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            Name = "frmPhieuKho";
            Text = "Quản lý nhập / xuất hàng";
            Load += frmPhieuKho_Load;
            layout.ResumeLayout(false);
            danhSach.ResumeLayout(false);
            timKiem.ResumeLayout(false);
            timKiem.PerformLayout();
            grpThongTin.ResumeLayout(false);
            thongTin.ResumeLayout(false);
            thongTin.PerformLayout();
            pnlLoaiPhieu.ResumeLayout(false);
            pnlLoaiPhieu.PerformLayout();
            grpSanPham.ResumeLayout(false);
            sanPham.ResumeLayout(false);
            sanPham.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudSoLuong).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            footer.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel layout, danhSach, thongTin, sanPham, footer;
        private FlowLayoutPanel timKiem, pnlLoaiPhieu;
        private Label lblDanhSachPhieu;
        private ComboBox cboDanhSachPhieu;
        private Label lblTimKiem, lblLocLoai, lblTuNgay, lblDenNgay;
        private TextBox txtTimKiem;
        private ComboBox cboLocLoai;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Button btnTimKiem;
        private GroupBox grpThongTin, grpSanPham;
        private Label lblTieuDe, lblLoaiPhieu, lblMaPhieu, lblNgay, lblNhanVien, lblHoaDon, lblGhiChu;
        private RadioButton rbNhapKho, rbXuatKho;
        private TextBox txtMaPhieu, txtGhiChu;
        private DateTimePicker dtpNgay;
        private ComboBox cboNhanVien, cboHoaDon;
        private Label lblSanPham, lblTonKho, lblTonKhoGiaTri, lblSoLuong, lblDonGia, lblTongTien;
        private ComboBox cboSanPham;
        private NumericUpDown nudSoLuong;
        private TextBox txtDonGia;
        private Button btnThemDong, btnXoaDong, btnLuu, btnCapNhat, btnXoaPhieu, btnLamTrong, btnInPhieu;
        private DataGridView dgvChiTiet;
        private DataGridViewTextBoxColumn colMaSP, colTenSP, colDVTinh, colSoLuong, colDonGia, colThanhTien;

        #region Mã gốc của Huy đã ngừng sử dụng
        // Nhánh Thoa tạo phiếu xuất khi lưu hóa đơn. Giữ lại các đoạn cũ để đối chiếu.
        //     layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
        //     layout.Size = new Size(827, 760);

        //     txtTimKiem.Size = new Size(190, 30);

        //     cboLocLoai.Size = new Size(120, 31);

        //     dtpTuNgay.Size = new Size(125, 30);

        //     dtpDenNgay.Size = new Size(125, 30);

        //     thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));

        //     thongTin.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));

        //     rbNhapKho.Text = "Phiếu nhập kho";
        //     rbNhapKho.CheckedChanged += rbLoaiPhieu_CheckedChanged;

        //     rbXuatKho.Text = "Phiếu xuất kho";
        //     rbXuatKho.CheckedChanged += rbLoaiPhieu_CheckedChanged;

        //     lblNgay.Text = "Ngày lập phiếu";

        //     dtpNgay.ValueChanged += dtpNgay_ValueChanged;

        //     lblHoaDon.Text = "Hóa đơn liên quan";

        //     sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));

        //     sanPham.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105F));

        //     footer.ColumnCount = 2;

        //     footer.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));

        //     footer.Controls.Add(btnCapNhat, 1, 1);
        //     footer.Controls.Add(btnXoaPhieu, 1, 2);
        //     footer.Controls.Add(btnLamTrong, 1, 3);
        //     footer.Controls.Add(btnInPhieu, 1, 4);

        //     footer.RowCount = 5;
        //     footer.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        //     footer.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        //     footer.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        //     footer.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        //     footer.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));

        //     lblTongTien.Padding = new Padding(0, 10, 0, 0);
        //     footer.SetRowSpan(lblTongTien, 5);

        //     ClientSize = new Size(827, 760);
        #endregion
    }
}
