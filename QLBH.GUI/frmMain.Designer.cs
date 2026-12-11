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
            lblTenCuaHang = new Label();
            pnlMenu = new Panel();
            btnNhanVien = new Button();
            btnTaiKhoan = new Button();
            btnThietLap = new Button();
            btnNhapXuat = new Button();
            btnDangXuat = new Button();
            btnHoaDon = new Button();
            btnKhachHang = new Button();
            btnLoaiSanPham = new Button();
            btnSanPham = new Button();
            button1 = new Button();
            pnlContent = new Panel();
            pnlHeader.SuspendLayout();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblNguoiDung);
            pnlHeader.Controls.Add(lblTenCuaHang);
            pnlHeader.ForeColor = SystemColors.ButtonHighlight;
            pnlHeader.Location = new Point(1, 2);
            pnlHeader.Margin = new Padding(2, 3, 2, 3);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1193, 58);
            pnlHeader.TabIndex = 0;
            // 
            // lblNguoiDung
            // 
            lblNguoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblNguoiDung.AutoSize = true;
            lblNguoiDung.ForeColor = Color.Black;
            lblNguoiDung.Location = new Point(1062, 22);
            lblNguoiDung.Margin = new Padding(2, 0, 2, 0);
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(116, 19);
            lblNguoiDung.TabIndex = 4;
            lblNguoiDung.Text = "Xin chào: ----";
            // 
            // lblTenCuaHang
            // 
            lblTenCuaHang.AutoSize = true;
            lblTenCuaHang.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTenCuaHang.ForeColor = Color.FromArgb(31, 41, 55);
            lblTenCuaHang.ImageAlign = ContentAlignment.MiddleLeft;
            lblTenCuaHang.Location = new Point(11, 14);
            lblTenCuaHang.Margin = new Padding(2, 0, 2, 0);
            lblTenCuaHang.Name = "lblTenCuaHang";
            lblTenCuaHang.Size = new Size(377, 29);
            lblTenCuaHang.TabIndex = 3;
            lblTenCuaHang.Text = "QUẢN LÝ CỬA HÀNG ĐỒ CHƠI";
            lblTenCuaHang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(31, 41, 55);
            pnlMenu.Controls.Add(btnNhanVien);
            pnlMenu.Controls.Add(btnTaiKhoan);
            pnlMenu.Controls.Add(btnThietLap);
            pnlMenu.Controls.Add(btnNhapXuat);
            pnlMenu.Controls.Add(btnDangXuat);
            pnlMenu.Controls.Add(btnHoaDon);
            pnlMenu.Controls.Add(btnKhachHang);
            pnlMenu.Controls.Add(btnLoaiSanPham);
            pnlMenu.Controls.Add(btnSanPham);
            pnlMenu.Controls.Add(button1);
            pnlMenu.Location = new Point(1, 61);
            pnlMenu.Margin = new Padding(2, 3, 2, 3);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(188, 636);
            pnlMenu.TabIndex = 1;
            // 
            // btnThietLap
            // 
            btnThietLap.FlatStyle = FlatStyle.Popup;
            btnThietLap.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThietLap.ForeColor = Color.White;
            btnThietLap.Image = (Image)resources.GetObject("btnThietLap.Image");
            btnThietLap.ImageAlign = ContentAlignment.MiddleLeft;
            btnThietLap.Location = new Point(0, 474);
            btnThietLap.Margin = new Padding(2, 3, 2, 3);
            btnThietLap.Name = "btnThietLap";
            btnThietLap.Size = new Size(188, 61);
            btnThietLap.TabIndex = 8;
            btnThietLap.Text = "Thiết lập";
            btnThietLap.TextAlign = ContentAlignment.MiddleLeft;
            btnThietLap.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnThietLap.UseVisualStyleBackColor = true;
            // 
            // btnNhapXuat
            // 
            btnNhapXuat.FlatStyle = FlatStyle.Popup;
            btnNhapXuat.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhapXuat.ForeColor = Color.White;
            btnNhapXuat.Image = (Image)resources.GetObject("btnNhapXuat.Image");
            btnNhapXuat.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhapXuat.Location = new Point(0, 413);
            btnNhapXuat.Margin = new Padding(2, 3, 2, 3);
            btnNhapXuat.Name = "btnNhapXuat";
            btnNhapXuat.Size = new Size(188, 61);
            btnNhapXuat.TabIndex = 7;
            btnNhapXuat.Text = "Nhập/Xuất SP";
            btnNhapXuat.TextAlign = ContentAlignment.MiddleLeft;
            btnNhapXuat.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhapXuat.UseVisualStyleBackColor = true;
            // 
            // btnDangXuat
            // 
            btnDangXuat.BackColor = Color.Firebrick;
            btnDangXuat.FlatStyle = FlatStyle.Popup;
            btnDangXuat.ForeColor = SystemColors.ButtonHighlight;
            btnDangXuat.Location = new Point(-2, 595);
            btnDangXuat.Margin = new Padding(2, 3, 2, 3);
            btnDangXuat.Name = "btnDangXuat";
            btnDangXuat.Size = new Size(191, 38);
            btnDangXuat.TabIndex = 9;
            btnDangXuat.Text = "Đăng xuất";
            btnDangXuat.UseVisualStyleBackColor = false;
            btnDangXuat.Click += btnDangXuat_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.FlatStyle = FlatStyle.Popup;
            btnHoaDon.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Image = (Image)resources.GetObject("btnHoaDon.Image");
            btnHoaDon.ImageAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.Location = new Point(1, 230);
            btnHoaDon.Margin = new Padding(2, 3, 2, 3);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(188, 61);
            btnHoaDon.TabIndex = 4;
            btnHoaDon.Text = "Hóa Đơn";
            btnHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += btnHoaDon_Click_1;
            // 
            // btnKhachHang
            // 
            btnKhachHang.FlatStyle = FlatStyle.Popup;
            btnKhachHang.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Image = (Image)resources.GetObject("btnKhachHang.Image");
            btnKhachHang.ImageAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.Location = new Point(-2, 172);
            btnKhachHang.Margin = new Padding(2, 3, 2, 3);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(191, 61);
            btnKhachHang.TabIndex = 3;
            btnKhachHang.Text = "Khách Hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnKhachHang.UseVisualStyleBackColor = true;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnLoaiSanPham
            // 
            btnLoaiSanPham.FlatStyle = FlatStyle.Popup;
            btnLoaiSanPham.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLoaiSanPham.ForeColor = Color.White;
            btnLoaiSanPham.Image = (Image)resources.GetObject("btnLoaiSanPham.Image");
            btnLoaiSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnLoaiSanPham.Location = new Point(0, 115);
            btnLoaiSanPham.Margin = new Padding(2, 3, 2, 3);
            btnLoaiSanPham.Name = "btnLoaiSanPham";
            btnLoaiSanPham.Size = new Size(188, 61);
            btnLoaiSanPham.TabIndex = 2;
            btnLoaiSanPham.Text = "Loại Sản Phẩm";
            btnLoaiSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnLoaiSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLoaiSanPham.UseVisualStyleBackColor = true;
            btnLoaiSanPham.Click += btnLoaiSanPham_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.FlatStyle = FlatStyle.Popup;
            btnSanPham.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSanPham.ForeColor = SystemColors.ControlLightLight;
            btnSanPham.Image = (Image)resources.GetObject("btnSanPham.Image");
            btnSanPham.ImageAlign = ContentAlignment.MiddleLeft;
            btnSanPham.Location = new Point(0, 57);
            btnSanPham.Margin = new Padding(2, 3, 2, 3);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(188, 61);
            btnSanPham.TabIndex = 1;
            btnSanPham.Text = "Sản Phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnSanPham.UseVisualStyleBackColor = true;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(31, 41, 55);
            button1.FlatStyle = FlatStyle.Popup;
            button1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Image = (Image)resources.GetObject("button1.Image");
            button1.ImageAlign = ContentAlignment.MiddleLeft;
            button1.Location = new Point(0, 0);
            button1.Margin = new Padding(2, 3, 2, 3);
            button1.Name = "button1";
            button1.Size = new Size(188, 59);
            button1.TabIndex = 0;
            button1.Text = "Tổng quan";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.TextImageRelation = TextImageRelation.ImageBeforeText;
            button1.UseVisualStyleBackColor = false;
            button1.Click += btnDashboard_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.FlatStyle = FlatStyle.Popup;
            btnNhanVien.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Image = (Image)resources.GetObject("btnKhachHang.Image");
            btnNhanVien.ImageAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.Location = new Point(0, 291);
            btnNhanVien.Margin = new Padding(2, 3, 2, 3);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(188, 61);
            btnNhanVien.TabIndex = 5;
            btnNhanVien.Text = "Nhân Viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnNhanVien.UseVisualStyleBackColor = true;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnTaiKhoan
            // 
            btnTaiKhoan.FlatStyle = FlatStyle.Popup;
            btnTaiKhoan.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTaiKhoan.ForeColor = Color.White;
            btnTaiKhoan.Image = (Image)resources.GetObject("btnKhachHang.Image");
            btnTaiKhoan.ImageAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.Location = new Point(0, 352);
            btnTaiKhoan.Margin = new Padding(2, 3, 2, 3);
            btnTaiKhoan.Name = "btnTaiKhoan";
            btnTaiKhoan.Size = new Size(188, 61);
            btnTaiKhoan.TabIndex = 6;
            btnTaiKhoan.Text = "Tài khoản";
            btnTaiKhoan.TextAlign = ContentAlignment.MiddleLeft;
            btnTaiKhoan.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnTaiKhoan.UseVisualStyleBackColor = true;
            btnTaiKhoan.Click += btnTaiKhoan_Click;
            // 
            // pnlContent
            // 
            pnlContent.AllowDrop = true;
            pnlContent.BackColor = Color.FromArgb(243, 244, 246);
            pnlContent.ForeColor = SystemColors.ControlText;
            pnlContent.Location = new Point(195, 61);
            pnlContent.Margin = new Padding(2, 3, 2, 3);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(999, 636);
            pnlContent.TabIndex = 2;
            pnlContent.Paint += pnlContent_Paint;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1192, 694);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Controls.Add(pnlHeader);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(2, 3, 2, 3);
            MaximizeBox = false;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Main";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlMenu;
        private Label lblNguoiDung;
        private Button button1;
        private Button btnLoaiSanPham;
        private Button btnSanPham;
        private Button btnKhachHang;
        private Button btnDangXuat;
        private Button btnHoaDon;
        private Label lblTenCuaHang;
        private Panel pnlContent;
        private Button btnNhanVien;
        private Button btnTaiKhoan;
        private Button btnThietLap;
        private Button btnNhapXuat;
    }
}