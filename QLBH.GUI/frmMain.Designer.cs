namespace QLBH.GUI
{
    partial class frmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            pnlHeader = new Panel();
            lblNguoiDung = new Label();
            picLogo = new PictureBox();
            tblMenu = new TableLayoutPanel();
            button1 = new Button();
            btnSanPham = new Button();
            btnLoaiSanPham = new Button();
            btnKhachHang = new Button();
            btnHoaDon = new Button();
            btnNhanVien = new Button();
            btnTaiKhoan = new Button();
            btnNhapXuat = new Button();
            btnThietLap = new Button();
            btnDangXuat = new Button();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            tblMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.AllowDrop = true;
            pnlHeader.AutoScroll = true;
            pnlHeader.BackColor = Color.FromArgb(31, 41, 55);
            pnlHeader.Controls.Add(lblNguoiDung);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.ForeColor = SystemColors.ButtonHighlight;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Margin = new Padding(2, 3, 2, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1232, 53);
            pnlHeader.TabIndex = 0;
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNguoiDung.ForeColor = Color.White;
            lblNguoiDung.Location = new Point(1098, 15);
            lblNguoiDung.Margin = new Padding(2, 0, 2, 0);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(116, 23);
            lblNguoiDung.TabIndex = 4;
            lblNguoiDung.Text = "Xin chào: ----";
            // 
            // picLogo
            // 
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Margin = new Padding(0);
            picLogo.Name = "picLogo";
            picLogo.Padding = new Padding(6);
            picLogo.Size = new Size(149, 64);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 11;
            picLogo.TabStop = false;
            // 
            // tblMenu
            // 
            tblMenu.BackColor = Color.FromArgb(31, 41, 55);
            tblMenu.ColumnCount = 1;
            tblMenu.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tblMenu.Controls.Add(button1, 0, 1);
            tblMenu.Controls.Add(btnSanPham, 0, 2);
            tblMenu.Controls.Add(btnLoaiSanPham, 0, 3);
            tblMenu.Controls.Add(btnKhachHang, 0, 4);
            tblMenu.Controls.Add(btnHoaDon, 0, 5);
            tblMenu.Controls.Add(btnNhanVien, 0, 6);
            tblMenu.Controls.Add(btnTaiKhoan, 0, 7);
            tblMenu.Controls.Add(btnNhapXuat, 0, 8);
            tblMenu.Controls.Add(btnThietLap, 0, 9);
            tblMenu.Controls.Add(btnDangXuat, 0, 11);
            tblMenu.Controls.Add(picLogo, 0, 0);
            tblMenu.Dock = DockStyle.Left;
            tblMenu.GrowStyle = TableLayoutPanelGrowStyle.FixedSize;
            tblMenu.Location = new Point(0, 53);
            tblMenu.Margin = new Padding(2, 3, 2, 3);
            tblMenu.Name = "tblMenu";
            tblMenu.RowCount = 12;
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 63F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMenu.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tblMenu.Size = new Size(149, 860);
            tblMenu.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 41, 55);
            button1.Dock = DockStyle.Fill;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(0, 64);
            button1.Margin = new Padding(0);
            button1.Name = "button1";
            button1.Size = new Size(149, 63);
            button1.TabIndex = 0;
            button1.Text = "Tổng quan";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnDashboard_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.Dock = DockStyle.Fill;
            btnSanPham.FlatStyle = FlatStyle.Popup;
            btnSanPham.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSanPham.ForeColor = SystemColors.ControlLightLight;
            btnSanPham.Image = (Image)resources.GetObject("btnSanPham.Image");
            btnSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnSanPham.Location = new Point(0, 127);
            btnSanPham.Margin = new Padding(0);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(149, 63);
            btnSanPham.TabIndex = 1;
            btnSanPham.Text = "Sản Phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // btnLoaiSanPham
            // 
            btnLoaiSanPham.Dock = DockStyle.Fill;
            btnLoaiSanPham.FlatStyle = FlatStyle.Popup;
            btnLoaiSanPham.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoaiSanPham.ForeColor = Color.White;
            btnLoaiSanPham.Image = (Image)resources.GetObject("btnLoaiSanPham.Image");
            btnLoaiSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoaiSanPham.Location = new Point(0, 190);
            btnLoaiSanPham.Margin = new Padding(0);
            btnLoaiSanPham.Name = "btnLoaiSanPham";
            btnLoaiSanPham.Size = new Size(149, 63);
            btnLoaiSanPham.TabIndex = 2;
            btnLoaiSanPham.Text = "Loại Sản Phẩm";
            btnLoaiSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnLoaiSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLoaiSanPham.UseVisualStyleBackColor = true;
            btnLoaiSanPham.Click += btnLoaiSanPham_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.Dock = DockStyle.Fill;
            btnKhachHang.FlatStyle = FlatStyle.Popup;
            btnKhachHang.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Image = (Image)resources.GetObject("btnKhachHang.Image");
            btnKhachHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.Location = new Point(0, 253);
            btnKhachHang.Margin = new Padding(0);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(149, 63);
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "Khách Hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.Dock = DockStyle.Fill;
            btnHoaDon.FlatStyle = FlatStyle.Popup;
            btnHoaDon.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Image = (Image)resources.GetObject("btnHoaDon.Image");
            btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.Location = new Point(0, 316);
            btnHoaDon.Margin = new Padding(0);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(149, 63);
            btnHoaDon.TabIndex = 4;
            btnHoaDon.Text = "Hóa Đơn";
            btnHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += btnHoaDon_Click_1;
            // 
            // btnNhanVien
            // 
            btnNhanVien.Dock = DockStyle.Fill;
            btnNhanVien.FlatStyle = FlatStyle.Popup;
            btnNhanVien.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Image = (Image)resources.GetObject("btnNhanVien.Image");
            btnNhanVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.Location = new Point(0, 379);
            btnNhanVien.Margin = new Padding(0);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(149, 63);
            btnNhanVien.TabIndex = 5;
            btnNhanVien.Text = "Nhân Viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.Dock = DockStyle.Fill;
            btnTaiKhoan.FlatStyle = FlatStyle.Popup;
            btnTaiKhoan.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Image = (Image)resources.GetObject("btnTaiKhoan.Image");
            btnTaiKhoan.ImageAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.Location = new Point(0, 442);
            btnTaiKhoan.Margin = new Padding(0);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(149, 63);
            btnTaiKhoan.TabIndex = 6;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.TextAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTaiKhoan.UseVisualStyleBackColor = true;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // btnNhapXuat
            // 
            btnNhapXuat.Dock = DockStyle.Fill;
            btnNhapXuat.FlatStyle = FlatStyle.Popup;
            btnNhapXuat.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhapXuat.ForeColor = Color.White;
            btnNhapXuat.Image = (Image)resources.GetObject("btnNhapXuat.Image");
            btnNhapXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhapXuat.Location = new Point(0, 505);
            btnNhapXuat.Margin = new Padding(0);
            btnNhapXuat.Name = "btnNhapXuat";
            btnNhapXuat.Size = new Size(149, 63);
            btnNhapXuat.TabIndex = 7;
            btnNhapXuat.Text = "Nhập/Xuất SP";
            btnNhapXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhapXuat.UseVisualStyleBackColor = true;
            btnNhapXuat.Click += btnNhapXuat_Click;
            // 
            // btnThietLap
            // 
            btnThietLap.Dock = DockStyle.Fill;
            btnThietLap.FlatStyle = FlatStyle.Popup;
            btnThietLap.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThietLap.ForeColor = Color.White;
            btnThietLap.Image = (Image)resources.GetObject("btnThietLap.Image");
            btnThietLap.ImageAlign = ContentAlignment.MiddleLeft;
            btnThietLap.Location = new Point(0, 568);
            btnThietLap.Margin = new Padding(0);
            btnThietLap.Name = "btnThietLap";
            btnThietLap.Size = new Size(149, 63);
            btnThietLap.TabIndex = 8;
            btnThietLap.Text = "Thiết lập";
            btnThietLap.TextAlign = ContentAlignment.MiddleLeft;
            btnThietLap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThietLap.UseVisualStyleBackColor = true;
            btnThietLap.Click += btnThietLap_Click;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.Firebrick;
            btnDangXuat.Dock = DockStyle.Fill;
            btnDangXuat.FlatStyle = FlatStyle.Popup;
            btnDangXuat.ForeColor = SystemColors.ButtonHighlight;
            btnDangXuat.Location = new Point(0, 820);
            btnDangXuat.Margin = new Padding(0);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(149, 40);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // pnlContent
            // 
            pnlContent.AllowDrop = true;
            pnlContent.AutoSize = true;
            pnlContent.BackColor = Color.FromArgb(243, 244, 246);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.ForeColor = SystemColors.ControlText;
            pnlContent.Location = new Point(149, 53);
            pnlContent.Margin = new Padding(2, 3, 2, 3);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1083, 860);
            pnlContent.TabIndex = 2;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1232, 913);
            Controls.Add(pnlContent);
            Controls.Add(tblMenu);
            Controls.Add(pnlHeader);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 3, 2, 3);
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý bán hàng";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            tblMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private TableLayoutPanel tblMenu;
        private Label lblNguoiDung;
        private Button button1;
        private Button btnLoaiSanPham;
        private Button btnSanPham;
        private Button btnKhachHang;
        private Button btnDangXuat;
        private Button btnHoaDon;
        private Panel pnlContent;
        private Button btnNhanVien;
        private Button btnTaiKhoan;
        private Button btnThietLap;
        private Button btnNhapXuat;
        private PictureBox picLogo;
    }
}