namespace QLBH.GUI
{
    partial class frmDashboard
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            lblTieuDe = new Label();
            cboLoaiBaoCao = new ComboBox();
            reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            btnLoc = new Button();
            pnlKpiDoanhThu = new Panel();
            pnlNhanDoanhThu = new Panel();
            lblTieuDeDoanhThu = new Label();
            lblGiaTriDoanhThu = new Label();
            lblGhiChuDoanhThu = new Label();
            pnlKpiHoaDon = new Panel();
            pnlNhanHoaDon = new Panel();
            lblTieuDeHoaDon = new Label();
            lblGiaTriHoaDon = new Label();
            lblGhiChuHoaDon = new Label();
            pnlKpiSanPham = new Panel();
            pnlNhanSanPham = new Panel();
            lblTieuDeSanPham = new Label();
            lblGiaTriSanPham = new Label();
            lblGhiChuSanPham = new Label();
            pnlKpiKhachHang = new Panel();
            pnlNhanKhachHang = new Panel();
            lblTieuDeKhachHang = new Label();
            lblGiaTriKhachHang = new Label();
            lblGhiChuKhachHang = new Label();
            pnlBieuDoDoanhThu = new Panel();
            lblTieuDeBieuDoDoanhThu = new Label();
            lblPhuDeBieuDoDoanhThu = new Label();
            picBieuDoDoanhThu = new PictureBox();
            pnlBieuDoTopSP = new Panel();
            lblTieuDeBieuDoTopSP = new Label();
            lblPhuDeBieuDoTopSP = new Label();
            picBieuDoTopSP = new PictureBox();
            pnlHoaDonGanDay = new Panel();
            lblTieuDeHoaDonGanDay = new Label();
            dgvHoaDonGanDay = new DataGridView();
            colMaHD = new DataGridViewTextBoxColumn();
            colNgayHD = new DataGridViewTextBoxColumn();
            colKhachHang = new DataGridViewTextBoxColumn();
            colTongTien = new DataGridViewTextBoxColumn();
            pnlKhachHangTiemNang = new Panel();
            lblTieuDeKhachHangTiemNang = new Label();
            dgvKhachHangTiemNang = new DataGridView();
            colHang = new DataGridViewTextBoxColumn();
            colTenKH = new DataGridViewTextBoxColumn();
            colSoDon = new DataGridViewTextBoxColumn();
            colTongChiTieu = new DataGridViewTextBoxColumn();
            pnlKpiDoanhThu.SuspendLayout();
            pnlKpiHoaDon.SuspendLayout();
            pnlKpiSanPham.SuspendLayout();
            pnlKpiKhachHang.SuspendLayout();
            pnlBieuDoDoanhThu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBieuDoDoanhThu).BeginInit();
            pnlBieuDoTopSP.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBieuDoTopSP).BeginInit();
            pnlHoaDonGanDay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonGanDay).BeginInit();
            pnlKhachHangTiemNang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHangTiemNang).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Location = new Point(12, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(227, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TỔNG QUAN BÁN HÀNG";
            //
            // cboLoaiBaoCao
            //
            cboLoaiBaoCao.AccessibleName = "Loại báo cáo";
            cboLoaiBaoCao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiBaoCao.Font = new Font("Segoe UI", 9F);
            cboLoaiBaoCao.Items.AddRange(new object[] { "Tổng quan", "Doanh thu theo ngày", "Nhập xuất tồn", "Doanh thu theo nhân viên", "Thống kê khách hàng" });
            cboLoaiBaoCao.Location = new Point(216, 16);
            cboLoaiBaoCao.Name = "cboLoaiBaoCao";
            cboLoaiBaoCao.Size = new Size(184, 23);
            cboLoaiBaoCao.TabIndex = 0;
            //
            // reportViewer1
            //
            reportViewer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            reportViewer1.Location = new Point(12, 54);
            reportViewer1.Name = "reportViewer1";
            reportViewer1.ShowToolBar = true;
            reportViewer1.ShowFindControls = true;
            reportViewer1.ShowExportButton = true;
            reportViewer1.ShowPrintButton = true;
            reportViewer1.Size = new Size(803, 570);
            reportViewer1.TabIndex = 14;
            reportViewer1.Visible = false;
            // 
            // lblTuNgay
            // 
            lblTuNgay.AutoSize = true;
            lblTuNgay.Font = new Font("Segoe UI", 9.5F);
            lblTuNgay.ForeColor = Color.FromArgb(75, 85, 99);
            lblTuNgay.Location = new Point(408, 20);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Size = new Size(57, 17);
            lblTuNgay.TabIndex = 1;
            lblTuNgay.Text = "Từ ngày:";
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Font = new Font("Segoe UI", 9.5F);
            dtpTuNgay.Format = DateTimePickerFormat.Short;
            dtpTuNgay.Location = new Point(468, 16);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(100, 24);
            dtpTuNgay.TabIndex = 2;
            // 
            // lblDenNgay
            // 
            lblDenNgay.AutoSize = true;
            lblDenNgay.Font = new Font("Segoe UI", 9.5F);
            lblDenNgay.ForeColor = Color.FromArgb(75, 85, 99);
            lblDenNgay.Location = new Point(578, 20);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Size = new Size(65, 17);
            lblDenNgay.TabIndex = 3;
            lblDenNgay.Text = "Đến ngày:";
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Font = new Font("Segoe UI", 9.5F);
            dtpDenNgay.Format = DateTimePickerFormat.Short;
            dtpDenNgay.Location = new Point(646, 16);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(100, 24);
            dtpDenNgay.TabIndex = 4;
            // 
            // btnLoc
            // 
            btnLoc.BackColor = Color.FromArgb(31, 41, 55);
            btnLoc.Cursor = Cursors.Hand;
            btnLoc.FlatAppearance.BorderSize = 0;
            btnLoc.FlatStyle = FlatStyle.Flat;
            btnLoc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoc.ForeColor = Color.White;
            btnLoc.Location = new Point(752, 15);
            btnLoc.Name = "btnLoc";
            btnLoc.Size = new Size(56, 27);
            btnLoc.TabIndex = 5;
            btnLoc.Text = "Lọc";
            btnLoc.UseVisualStyleBackColor = false;
            btnLoc.Click += btnLoc_Click;
            // 
            // pnlKpiDoanhThu
            // 
            pnlKpiDoanhThu.BackColor = Color.White;
            pnlKpiDoanhThu.Controls.Add(pnlNhanDoanhThu);
            pnlKpiDoanhThu.Controls.Add(lblTieuDeDoanhThu);
            pnlKpiDoanhThu.Controls.Add(lblGiaTriDoanhThu);
            pnlKpiDoanhThu.Controls.Add(lblGhiChuDoanhThu);
            pnlKpiDoanhThu.Location = new Point(12, 54);
            pnlKpiDoanhThu.Name = "pnlKpiDoanhThu";
            pnlKpiDoanhThu.Size = new Size(189, 86);
            pnlKpiDoanhThu.TabIndex = 6;
            pnlKpiDoanhThu.Paint += PanelThe_Paint;
            // 
            // pnlNhanDoanhThu
            // 
            pnlNhanDoanhThu.BackColor = Color.FromArgb(37, 99, 235);
            pnlNhanDoanhThu.Dock = DockStyle.Top;
            pnlNhanDoanhThu.Location = new Point(0, 0);
            pnlNhanDoanhThu.Name = "pnlNhanDoanhThu";
            pnlNhanDoanhThu.Size = new Size(189, 4);
            pnlNhanDoanhThu.TabIndex = 0;
            // 
            // lblTieuDeDoanhThu
            // 
            lblTieuDeDoanhThu.AutoSize = true;
            lblTieuDeDoanhThu.Font = new Font("Segoe UI", 9F);
            lblTieuDeDoanhThu.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeDoanhThu.Location = new Point(12, 12);
            lblTieuDeDoanhThu.Name = "lblTieuDeDoanhThu";
            lblTieuDeDoanhThu.Size = new Size(92, 15);
            lblTieuDeDoanhThu.TabIndex = 1;
            lblTieuDeDoanhThu.Text = "Tổng doanh thu";
            // 
            // lblGiaTriDoanhThu
            // 
            lblGiaTriDoanhThu.AutoSize = true;
            lblGiaTriDoanhThu.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblGiaTriDoanhThu.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaTriDoanhThu.Location = new Point(11, 32);
            lblGiaTriDoanhThu.Name = "lblGiaTriDoanhThu";
            lblGiaTriDoanhThu.Size = new Size(36, 25);
            lblGiaTriDoanhThu.TabIndex = 2;
            lblGiaTriDoanhThu.Text = "0 đ";
            // 
            // lblGhiChuDoanhThu
            // 
            lblGhiChuDoanhThu.AutoSize = true;
            lblGhiChuDoanhThu.Font = new Font("Segoe UI", 8F);
            lblGhiChuDoanhThu.ForeColor = Color.FromArgb(37, 99, 235);
            lblGhiChuDoanhThu.Location = new Point(12, 62);
            lblGhiChuDoanhThu.Name = "lblGhiChuDoanhThu";
            lblGhiChuDoanhThu.Size = new Size(65, 13);
            lblGhiChuDoanhThu.TabIndex = 3;
            lblGhiChuDoanhThu.Text = "TB 0 đ/đơn";
            // 
            // pnlKpiHoaDon
            // 
            pnlKpiHoaDon.BackColor = Color.White;
            pnlKpiHoaDon.Controls.Add(pnlNhanHoaDon);
            pnlKpiHoaDon.Controls.Add(lblTieuDeHoaDon);
            pnlKpiHoaDon.Controls.Add(lblGiaTriHoaDon);
            pnlKpiHoaDon.Controls.Add(lblGhiChuHoaDon);
            pnlKpiHoaDon.Location = new Point(211, 54);
            pnlKpiHoaDon.Name = "pnlKpiHoaDon";
            pnlKpiHoaDon.Size = new Size(189, 86);
            pnlKpiHoaDon.TabIndex = 7;
            pnlKpiHoaDon.Paint += PanelThe_Paint;
            // 
            // pnlNhanHoaDon
            // 
            pnlNhanHoaDon.BackColor = Color.FromArgb(16, 185, 129);
            pnlNhanHoaDon.Dock = DockStyle.Top;
            pnlNhanHoaDon.Location = new Point(0, 0);
            pnlNhanHoaDon.Name = "pnlNhanHoaDon";
            pnlNhanHoaDon.Size = new Size(189, 4);
            pnlNhanHoaDon.TabIndex = 0;
            // 
            // lblTieuDeHoaDon
            // 
            lblTieuDeHoaDon.AutoSize = true;
            lblTieuDeHoaDon.Font = new Font("Segoe UI", 9F);
            lblTieuDeHoaDon.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeHoaDon.Location = new Point(12, 12);
            lblTieuDeHoaDon.Name = "lblTieuDeHoaDon";
            lblTieuDeHoaDon.Size = new Size(71, 15);
            lblTieuDeHoaDon.TabIndex = 1;
            lblTieuDeHoaDon.Text = "Số hóa đơn";
            // 
            // lblGiaTriHoaDon
            // 
            lblGiaTriHoaDon.AutoSize = true;
            lblGiaTriHoaDon.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblGiaTriHoaDon.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaTriHoaDon.Location = new Point(11, 32);
            lblGiaTriHoaDon.Name = "lblGiaTriHoaDon";
            lblGiaTriHoaDon.Size = new Size(21, 25);
            lblGiaTriHoaDon.TabIndex = 2;
            lblGiaTriHoaDon.Text = "0";
            // 
            // lblGhiChuHoaDon
            // 
            lblGhiChuHoaDon.AutoSize = true;
            lblGhiChuHoaDon.Font = new Font("Segoe UI", 8F);
            lblGhiChuHoaDon.ForeColor = Color.FromArgb(5, 150, 105);
            lblGhiChuHoaDon.Location = new Point(12, 62);
            lblGhiChuHoaDon.Name = "lblGhiChuHoaDon";
            lblGhiChuHoaDon.Size = new Size(106, 13);
            lblGhiChuHoaDon.TabIndex = 3;
            lblGhiChuHoaDon.Text = "Tổng hệ thống: 0 đơn";
            // 
            // pnlKpiSanPham
            // 
            pnlKpiSanPham.BackColor = Color.White;
            pnlKpiSanPham.Controls.Add(pnlNhanSanPham);
            pnlKpiSanPham.Controls.Add(lblTieuDeSanPham);
            pnlKpiSanPham.Controls.Add(lblGiaTriSanPham);
            pnlKpiSanPham.Controls.Add(lblGhiChuSanPham);
            pnlKpiSanPham.Location = new Point(410, 54);
            pnlKpiSanPham.Name = "pnlKpiSanPham";
            pnlKpiSanPham.Size = new Size(189, 86);
            pnlKpiSanPham.TabIndex = 8;
            pnlKpiSanPham.Paint += PanelThe_Paint;
            // 
            // pnlNhanSanPham
            // 
            pnlNhanSanPham.BackColor = Color.FromArgb(245, 158, 11);
            pnlNhanSanPham.Dock = DockStyle.Top;
            pnlNhanSanPham.Location = new Point(0, 0);
            pnlNhanSanPham.Name = "pnlNhanSanPham";
            pnlNhanSanPham.Size = new Size(189, 4);
            pnlNhanSanPham.TabIndex = 0;
            // 
            // lblTieuDeSanPham
            // 
            lblTieuDeSanPham.AutoSize = true;
            lblTieuDeSanPham.Font = new Font("Segoe UI", 9F);
            lblTieuDeSanPham.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeSanPham.Location = new Point(12, 12);
            lblTieuDeSanPham.Name = "lblTieuDeSanPham";
            lblTieuDeSanPham.Size = new Size(101, 15);
            lblTieuDeSanPham.TabIndex = 1;
            lblTieuDeSanPham.Text = "Sản phẩm đã bán";
            // 
            // lblGiaTriSanPham
            // 
            lblGiaTriSanPham.AutoSize = true;
            lblGiaTriSanPham.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblGiaTriSanPham.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaTriSanPham.Location = new Point(11, 32);
            lblGiaTriSanPham.Name = "lblGiaTriSanPham";
            lblGiaTriSanPham.Size = new Size(21, 25);
            lblGiaTriSanPham.TabIndex = 2;
            lblGiaTriSanPham.Text = "0";
            // 
            // lblGhiChuSanPham
            // 
            lblGhiChuSanPham.AutoSize = true;
            lblGhiChuSanPham.Font = new Font("Segoe UI", 8F);
            lblGhiChuSanPham.ForeColor = Color.FromArgb(217, 119, 6);
            lblGhiChuSanPham.Location = new Point(12, 62);
            lblGhiChuSanPham.Name = "lblGhiChuSanPham";
            lblGhiChuSanPham.Size = new Size(148, 13);
            lblGhiChuSanPham.TabIndex = 3;
            lblGhiChuSanPham.Text = "Tổng số lượng sản phẩm bán ra";
            // 
            // pnlKpiKhachHang
            // 
            pnlKpiKhachHang.BackColor = Color.White;
            pnlKpiKhachHang.Controls.Add(pnlNhanKhachHang);
            pnlKpiKhachHang.Controls.Add(lblTieuDeKhachHang);
            pnlKpiKhachHang.Controls.Add(lblGiaTriKhachHang);
            pnlKpiKhachHang.Controls.Add(lblGhiChuKhachHang);
            pnlKpiKhachHang.Location = new Point(609, 54);
            pnlKpiKhachHang.Name = "pnlKpiKhachHang";
            pnlKpiKhachHang.Size = new Size(189, 86);
            pnlKpiKhachHang.TabIndex = 9;
            pnlKpiKhachHang.Paint += PanelThe_Paint;
            // 
            // pnlNhanKhachHang
            // 
            pnlNhanKhachHang.BackColor = Color.FromArgb(139, 92, 246);
            pnlNhanKhachHang.Dock = DockStyle.Top;
            pnlNhanKhachHang.Location = new Point(0, 0);
            pnlNhanKhachHang.Name = "pnlNhanKhachHang";
            pnlNhanKhachHang.Size = new Size(189, 4);
            pnlNhanKhachHang.TabIndex = 0;
            // 
            // lblTieuDeKhachHang
            // 
            lblTieuDeKhachHang.AutoSize = true;
            lblTieuDeKhachHang.Font = new Font("Segoe UI", 9F);
            lblTieuDeKhachHang.ForeColor = Color.FromArgb(100, 116, 139);
            lblTieuDeKhachHang.Location = new Point(12, 12);
            lblTieuDeKhachHang.Name = "lblTieuDeKhachHang";
            lblTieuDeKhachHang.Size = new Size(71, 15);
            lblTieuDeKhachHang.TabIndex = 1;
            lblTieuDeKhachHang.Text = "Khách hàng";
            // 
            // lblGiaTriKhachHang
            // 
            lblGiaTriKhachHang.AutoSize = true;
            lblGiaTriKhachHang.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblGiaTriKhachHang.ForeColor = Color.FromArgb(30, 41, 59);
            lblGiaTriKhachHang.Location = new Point(11, 32);
            lblGiaTriKhachHang.Name = "lblGiaTriKhachHang";
            lblGiaTriKhachHang.Size = new Size(21, 25);
            lblGiaTriKhachHang.TabIndex = 2;
            lblGiaTriKhachHang.Text = "0";
            // 
            // lblGhiChuKhachHang
            // 
            lblGhiChuKhachHang.AutoSize = true;
            lblGhiChuKhachHang.Font = new Font("Segoe UI", 8F);
            lblGhiChuKhachHang.ForeColor = Color.FromArgb(124, 58, 237);
            lblGhiChuKhachHang.Location = new Point(12, 62);
            lblGhiChuKhachHang.Name = "lblGhiChuKhachHang";
            lblGhiChuKhachHang.Size = new Size(116, 13);
            lblGhiChuKhachHang.TabIndex = 3;
            lblGhiChuKhachHang.Text = "0 khách phát sinh đơn";
            // 
            // pnlBieuDoDoanhThu
            // 
            pnlBieuDoDoanhThu.BackColor = Color.White;
            pnlBieuDoDoanhThu.Controls.Add(lblTieuDeBieuDoDoanhThu);
            pnlBieuDoDoanhThu.Controls.Add(lblPhuDeBieuDoDoanhThu);
            pnlBieuDoDoanhThu.Controls.Add(picBieuDoDoanhThu);
            pnlBieuDoDoanhThu.Location = new Point(12, 150);
            pnlBieuDoDoanhThu.Name = "pnlBieuDoDoanhThu";
            pnlBieuDoDoanhThu.Size = new Size(466, 238);
            pnlBieuDoDoanhThu.TabIndex = 10;
            pnlBieuDoDoanhThu.Paint += PanelThe_Paint;
            // 
            // lblTieuDeBieuDoDoanhThu
            // 
            lblTieuDeBieuDoDoanhThu.AutoSize = true;
            lblTieuDeBieuDoDoanhThu.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTieuDeBieuDoDoanhThu.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDeBieuDoDoanhThu.Location = new Point(14, 10);
            lblTieuDeBieuDoDoanhThu.Name = "lblTieuDeBieuDoDoanhThu";
            lblTieuDeBieuDoDoanhThu.Size = new Size(141, 19);
            lblTieuDeBieuDoDoanhThu.TabIndex = 0;
            lblTieuDeBieuDoDoanhThu.Text = "Doanh thu theo ngày";
            // 
            // lblPhuDeBieuDoDoanhThu
            // 
            lblPhuDeBieuDoDoanhThu.AutoSize = true;
            lblPhuDeBieuDoDoanhThu.Font = new Font("Segoe UI", 8F);
            lblPhuDeBieuDoDoanhThu.ForeColor = Color.FromArgb(100, 116, 139);
            lblPhuDeBieuDoDoanhThu.Location = new Point(14, 30);
            lblPhuDeBieuDoDoanhThu.Name = "lblPhuDeBieuDoDoanhThu";
            lblPhuDeBieuDoDoanhThu.Size = new Size(218, 13);
            lblPhuDeBieuDoDoanhThu.TabIndex = 1;
            lblPhuDeBieuDoDoanhThu.Text = "Rê chuột vào từng cột để xem chi tiết doanh thu";
            // 
            // picBieuDoDoanhThu
            // 
            picBieuDoDoanhThu.BackColor = Color.White;
            picBieuDoDoanhThu.Location = new Point(10, 48);
            picBieuDoDoanhThu.Name = "picBieuDoDoanhThu";
            picBieuDoDoanhThu.Size = new Size(446, 180);
            picBieuDoDoanhThu.TabIndex = 2;
            picBieuDoDoanhThu.TabStop = false;
            picBieuDoDoanhThu.Paint += picBieuDoDoanhThu_Paint;
            picBieuDoDoanhThu.MouseLeave += picBieuDoDoanhThu_MouseLeave;
            picBieuDoDoanhThu.MouseMove += picBieuDoDoanhThu_MouseMove;
            // 
            // pnlBieuDoTopSP
            // 
            pnlBieuDoTopSP.BackColor = Color.White;
            pnlBieuDoTopSP.Controls.Add(lblTieuDeBieuDoTopSP);
            pnlBieuDoTopSP.Controls.Add(lblPhuDeBieuDoTopSP);
            pnlBieuDoTopSP.Controls.Add(picBieuDoTopSP);
            pnlBieuDoTopSP.Location = new Point(488, 150);
            pnlBieuDoTopSP.Name = "pnlBieuDoTopSP";
            pnlBieuDoTopSP.Size = new Size(310, 238);
            pnlBieuDoTopSP.TabIndex = 11;
            pnlBieuDoTopSP.Paint += PanelThe_Paint;
            // 
            // lblTieuDeBieuDoTopSP
            // 
            lblTieuDeBieuDoTopSP.AutoSize = true;
            lblTieuDeBieuDoTopSP.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTieuDeBieuDoTopSP.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDeBieuDoTopSP.Location = new Point(14, 10);
            lblTieuDeBieuDoTopSP.Name = "lblTieuDeBieuDoTopSP";
            lblTieuDeBieuDoTopSP.Size = new Size(165, 19);
            lblTieuDeBieuDoTopSP.TabIndex = 0;
            lblTieuDeBieuDoTopSP.Text = "Top 5 sản phẩm bán chạy";
            // 
            // lblPhuDeBieuDoTopSP
            // 
            lblPhuDeBieuDoTopSP.AutoSize = true;
            lblPhuDeBieuDoTopSP.Font = new Font("Segoe UI", 8F);
            lblPhuDeBieuDoTopSP.ForeColor = Color.FromArgb(100, 116, 139);
            lblPhuDeBieuDoTopSP.Location = new Point(14, 30);
            lblPhuDeBieuDoTopSP.Name = "lblPhuDeBieuDoTopSP";
            lblPhuDeBieuDoTopSP.Size = new Size(127, 13);
            lblPhuDeBieuDoTopSP.TabIndex = 1;
            lblPhuDeBieuDoTopSP.Text = "Xếp hạng theo số lượng bán";
            // 
            // picBieuDoTopSP
            // 
            picBieuDoTopSP.BackColor = Color.White;
            picBieuDoTopSP.Location = new Point(10, 48);
            picBieuDoTopSP.Name = "picBieuDoTopSP";
            picBieuDoTopSP.Size = new Size(290, 180);
            picBieuDoTopSP.TabIndex = 2;
            picBieuDoTopSP.TabStop = false;
            picBieuDoTopSP.Paint += picBieuDoTopSP_Paint;
            // 
            // pnlHoaDonGanDay
            // 
            pnlHoaDonGanDay.BackColor = Color.White;
            pnlHoaDonGanDay.Controls.Add(lblTieuDeHoaDonGanDay);
            pnlHoaDonGanDay.Controls.Add(dgvHoaDonGanDay);
            pnlHoaDonGanDay.Location = new Point(12, 398);
            pnlHoaDonGanDay.Name = "pnlHoaDonGanDay";
            pnlHoaDonGanDay.Size = new Size(430, 226);
            pnlHoaDonGanDay.TabIndex = 12;
            pnlHoaDonGanDay.Paint += PanelThe_Paint;
            // 
            // lblTieuDeHoaDonGanDay
            // 
            lblTieuDeHoaDonGanDay.AutoSize = true;
            lblTieuDeHoaDonGanDay.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTieuDeHoaDonGanDay.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDeHoaDonGanDay.Location = new Point(14, 10);
            lblTieuDeHoaDonGanDay.Name = "lblTieuDeHoaDonGanDay";
            lblTieuDeHoaDonGanDay.Size = new Size(116, 19);
            lblTieuDeHoaDonGanDay.TabIndex = 0;
            lblTieuDeHoaDonGanDay.Text = "Hóa đơn gần đây";
            // 
            // dgvHoaDonGanDay
            // 
            dgvHoaDonGanDay.AllowUserToAddRows = false;
            dgvHoaDonGanDay.AllowUserToDeleteRows = false;
            dgvHoaDonGanDay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonGanDay.BackgroundColor = Color.White;
            dgvHoaDonGanDay.BorderStyle = BorderStyle.None;
            dgvHoaDonGanDay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonGanDay.Columns.AddRange(new DataGridViewColumn[] { colMaHD, colNgayHD, colKhachHang, colTongTien });
            dgvHoaDonGanDay.Location = new Point(12, 36);
            dgvHoaDonGanDay.Name = "dgvHoaDonGanDay";
            dgvHoaDonGanDay.ReadOnly = true;
            dgvHoaDonGanDay.RowHeadersVisible = false;
            dgvHoaDonGanDay.Size = new Size(406, 178);
            dgvHoaDonGanDay.TabIndex = 1;
            // 
            // colMaHD
            // 
            colMaHD.DataPropertyName = "MaHD";
            colMaHD.FillWeight = 75F;
            colMaHD.HeaderText = "Mã HĐ";
            colMaHD.Name = "colMaHD";
            colMaHD.ReadOnly = true;
            // 
            // colNgayHD
            // 
            colNgayHD.DataPropertyName = "NgayLap";
            colNgayHD.FillWeight = 90F;
            colNgayHD.HeaderText = "Ngày lập";
            colNgayHD.Name = "colNgayHD";
            colNgayHD.ReadOnly = true;
            // 
            // colKhachHang
            // 
            colKhachHang.DataPropertyName = "KhachHang";
            colKhachHang.FillWeight = 140F;
            colKhachHang.HeaderText = "Khách hàng";
            colKhachHang.Name = "colKhachHang";
            colKhachHang.ReadOnly = true;
            // 
            // colTongTien
            // 
            colTongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTongTien.DefaultCellStyle = dataGridViewCellStyle1;
            colTongTien.FillWeight = 100F;
            colTongTien.HeaderText = "Tổng tiền";
            colTongTien.Name = "colTongTien";
            colTongTien.ReadOnly = true;
            // 
            // pnlKhachHangTiemNang
            // 
            pnlKhachHangTiemNang.BackColor = Color.White;
            pnlKhachHangTiemNang.Controls.Add(lblTieuDeKhachHangTiemNang);
            pnlKhachHangTiemNang.Controls.Add(dgvKhachHangTiemNang);
            pnlKhachHangTiemNang.Location = new Point(452, 398);
            pnlKhachHangTiemNang.Name = "pnlKhachHangTiemNang";
            pnlKhachHangTiemNang.Size = new Size(346, 226);
            pnlKhachHangTiemNang.TabIndex = 13;
            pnlKhachHangTiemNang.Paint += PanelThe_Paint;
            // 
            // lblTieuDeKhachHangTiemNang
            // 
            lblTieuDeKhachHangTiemNang.AutoSize = true;
            lblTieuDeKhachHangTiemNang.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTieuDeKhachHangTiemNang.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDeKhachHangTiemNang.Location = new Point(14, 10);
            lblTieuDeKhachHangTiemNang.Name = "lblTieuDeKhachHangTiemNang";
            lblTieuDeKhachHangTiemNang.Size = new Size(181, 19);
            lblTieuDeKhachHangTiemNang.TabIndex = 0;
            lblTieuDeKhachHangTiemNang.Text = "Top 5 khách hàng tiềm năng";
            // 
            // dgvKhachHangTiemNang
            // 
            dgvKhachHangTiemNang.AllowUserToAddRows = false;
            dgvKhachHangTiemNang.AllowUserToDeleteRows = false;
            dgvKhachHangTiemNang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhachHangTiemNang.BackgroundColor = Color.White;
            dgvKhachHangTiemNang.BorderStyle = BorderStyle.None;
            dgvKhachHangTiemNang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKhachHangTiemNang.Columns.AddRange(new DataGridViewColumn[] { colHang, colTenKH, colSoDon, colTongChiTieu });
            dgvKhachHangTiemNang.Location = new Point(12, 36);
            dgvKhachHangTiemNang.Name = "dgvKhachHangTiemNang";
            dgvKhachHangTiemNang.ReadOnly = true;
            dgvKhachHangTiemNang.RowHeadersVisible = false;
            dgvKhachHangTiemNang.Size = new Size(322, 178);
            dgvKhachHangTiemNang.TabIndex = 1;
            // 
            // colHang
            // 
            colHang.DataPropertyName = "Hang";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colHang.DefaultCellStyle = dataGridViewCellStyle2;
            colHang.FillWeight = 35F;
            colHang.HeaderText = "#";
            colHang.Name = "colHang";
            colHang.ReadOnly = true;
            // 
            // colTenKH
            // 
            colTenKH.DataPropertyName = "TenKH";
            colTenKH.FillWeight = 145F;
            colTenKH.HeaderText = "Khách hàng";
            colTenKH.Name = "colTenKH";
            colTenKH.ReadOnly = true;
            // 
            // colSoDon
            // 
            colSoDon.DataPropertyName = "SoDon";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colSoDon.DefaultCellStyle = dataGridViewCellStyle3;
            colSoDon.FillWeight = 58F;
            colSoDon.HeaderText = "Số đơn";
            colSoDon.Name = "colSoDon";
            colSoDon.ReadOnly = true;
            // 
            // colTongChiTieu
            // 
            colTongChiTieu.DataPropertyName = "TongChiTieu";
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTongChiTieu.DefaultCellStyle = dataGridViewCellStyle4;
            colTongChiTieu.FillWeight = 102F;
            colTongChiTieu.HeaderText = "Tổng chi tiêu";
            colTongChiTieu.Name = "colTongChiTieu";
            colTongChiTieu.ReadOnly = true;
            // 
            // frmDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(827, 636);
            Controls.Add(pnlKhachHangTiemNang);
            Controls.Add(pnlHoaDonGanDay);
            Controls.Add(pnlBieuDoTopSP);
            Controls.Add(pnlBieuDoDoanhThu);
            Controls.Add(pnlKpiKhachHang);
            Controls.Add(pnlKpiSanPham);
            Controls.Add(pnlKpiHoaDon);
            Controls.Add(pnlKpiDoanhThu);
            Controls.Add(cboLoaiBaoCao);
            Controls.Add(btnLoc);
            Controls.Add(dtpDenNgay);
            Controls.Add(lblDenNgay);
            Controls.Add(dtpTuNgay);
            Controls.Add(lblTuNgay);
            Controls.Add(lblTieuDe);
            Controls.Add(reportViewer1);
            Font = new Font("Segoe UI", 9.5F);
            Name = "frmDashboard";
            Text = "Tổng quan bán hàng";
            Load += frmDashboard_Load;
            pnlKpiDoanhThu.ResumeLayout(false);
            pnlKpiDoanhThu.PerformLayout();
            pnlKpiHoaDon.ResumeLayout(false);
            pnlKpiHoaDon.PerformLayout();
            pnlKpiSanPham.ResumeLayout(false);
            pnlKpiSanPham.PerformLayout();
            pnlKpiKhachHang.ResumeLayout(false);
            pnlKpiKhachHang.PerformLayout();
            pnlBieuDoDoanhThu.ResumeLayout(false);
            pnlBieuDoDoanhThu.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBieuDoDoanhThu).EndInit();
            pnlBieuDoTopSP.ResumeLayout(false);
            pnlBieuDoTopSP.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBieuDoTopSP).EndInit();
            pnlHoaDonGanDay.ResumeLayout(false);
            pnlHoaDonGanDay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonGanDay).EndInit();
            pnlKhachHangTiemNang.ResumeLayout(false);
            pnlKhachHangTiemNang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHangTiemNang).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private ComboBox cboLoaiBaoCao;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Button btnLoc;
        private Panel pnlKpiDoanhThu;
        private Panel pnlNhanDoanhThu;
        private Label lblTieuDeDoanhThu;
        private Label lblGiaTriDoanhThu;
        private Label lblGhiChuDoanhThu;
        private Panel pnlKpiHoaDon;
        private Panel pnlNhanHoaDon;
        private Label lblTieuDeHoaDon;
        private Label lblGiaTriHoaDon;
        private Label lblGhiChuHoaDon;
        private Panel pnlKpiSanPham;
        private Panel pnlNhanSanPham;
        private Label lblTieuDeSanPham;
        private Label lblGiaTriSanPham;
        private Label lblGhiChuSanPham;
        private Panel pnlKpiKhachHang;
        private Panel pnlNhanKhachHang;
        private Label lblTieuDeKhachHang;
        private Label lblGiaTriKhachHang;
        private Label lblGhiChuKhachHang;
        private Panel pnlBieuDoDoanhThu;
        private Label lblTieuDeBieuDoDoanhThu;
        private Label lblPhuDeBieuDoDoanhThu;
        private PictureBox picBieuDoDoanhThu;
        private Panel pnlBieuDoTopSP;
        private Label lblTieuDeBieuDoTopSP;
        private Label lblPhuDeBieuDoTopSP;
        private PictureBox picBieuDoTopSP;
        private Panel pnlHoaDonGanDay;
        private Label lblTieuDeHoaDonGanDay;
        private DataGridView dgvHoaDonGanDay;
        private DataGridViewTextBoxColumn colMaHD;
        private DataGridViewTextBoxColumn colNgayHD;
        private DataGridViewTextBoxColumn colKhachHang;
        private DataGridViewTextBoxColumn colTongTien;
        private Panel pnlKhachHangTiemNang;
        private Label lblTieuDeKhachHangTiemNang;
        private DataGridView dgvKhachHangTiemNang;
        private DataGridViewTextBoxColumn colHang;
        private DataGridViewTextBoxColumn colTenKH;
        private DataGridViewTextBoxColumn colSoDon;
        private DataGridViewTextBoxColumn colTongChiTieu;
    }
}
