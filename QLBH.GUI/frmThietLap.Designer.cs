namespace QLBH.GUI
{
    partial class frmThietLap
    {
        private System.ComponentModel.IContainer components = null;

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
            lblTenCuaHang = new Label();
            txtTenCuaHang = new TextBox();
            lblDiaChi = new Label();
            txtDiaChi = new TextBox();
            lblDienThoai = new Label();
            txtDienThoai = new TextBox();
            lblLogo = new Label();
            layoutLogo = new TableLayoutPanel();
            btnChonLogo = new Button();
            lblTenTepLogo = new Label();
            lblCanhBaoTon = new Label();
            nudCanhBaoTon = new NumericUpDown();
            btnLuu = new Button();
            layout.SuspendLayout();
            layoutLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCanhBaoTon).BeginInit();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(lblTieuDe, 0, 0);
            layout.Controls.Add(lblTenCuaHang, 0, 1);
            layout.Controls.Add(txtTenCuaHang, 1, 1);
            layout.Controls.Add(lblDiaChi, 0, 2);
            layout.Controls.Add(txtDiaChi, 1, 2);
            layout.Controls.Add(lblDienThoai, 0, 3);
            layout.Controls.Add(txtDienThoai, 1, 3);
            layout.Controls.Add(lblLogo, 0, 4);
            layout.Controls.Add(layoutLogo, 1, 4);
            layout.Controls.Add(lblCanhBaoTon, 0, 5);
            layout.Controls.Add(nudCanhBaoTon, 1, 5);
            layout.Controls.Add(btnLuu, 1, 6);
            layout.Dock = DockStyle.Top;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(24, 18, 24, 12);
            layout.RowCount = 7;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            layout.Size = new Size(850, 336);
            layout.TabIndex = 0;
            // 
            // lblTieuDe
            // 
            layout.SetColumnSpan(lblTieuDe, 2);
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Location = new Point(27, 18);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(796, 50);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "THIẾT LẬP CỬA HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTenCuaHang
            // 
            lblTenCuaHang.Dock = DockStyle.Fill;
            lblTenCuaHang.Location = new Point(27, 68);
            lblTenCuaHang.Name = "lblTenCuaHang";
            lblTenCuaHang.Size = new Size(164, 42);
            lblTenCuaHang.TabIndex = 0;
            lblTenCuaHang.Text = "Tên cửa hàng";
            lblTenCuaHang.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTenCuaHang
            // 
            txtTenCuaHang.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenCuaHang.Location = new Point(197, 74);
            txtTenCuaHang.MaxLength = 100;
            txtTenCuaHang.Name = "txtTenCuaHang";
            txtTenCuaHang.Size = new Size(626, 30);
            txtTenCuaHang.TabIndex = 1;
            // 
            // lblDiaChi
            // 
            lblDiaChi.Dock = DockStyle.Fill;
            lblDiaChi.Location = new Point(27, 110);
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.Size = new Size(164, 42);
            lblDiaChi.TabIndex = 2;
            lblDiaChi.Text = "Địa chỉ";
            lblDiaChi.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDiaChi.Location = new Point(197, 116);
            txtDiaChi.MaxLength = 150;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(626, 30);
            txtDiaChi.TabIndex = 3;
            // 
            // lblDienThoai
            // 
            lblDienThoai.Dock = DockStyle.Fill;
            lblDienThoai.Location = new Point(27, 152);
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.Size = new Size(164, 42);
            lblDienThoai.TabIndex = 4;
            lblDienThoai.Text = "Điện thoại";
            lblDienThoai.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDienThoai.Location = new Point(197, 158);
            txtDienThoai.MaxLength = 20;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(626, 30);
            txtDienThoai.TabIndex = 5;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Location = new Point(27, 194);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(164, 42);
            lblLogo.TabIndex = 6;
            lblLogo.Text = "Logo";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // layoutLogo
            // 
            layoutLogo.ColumnCount = 2;
            layoutLogo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
            layoutLogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutLogo.Controls.Add(btnChonLogo, 0, 0);
            layoutLogo.Controls.Add(lblTenTepLogo, 1, 0);
            layoutLogo.Dock = DockStyle.Fill;
            layoutLogo.Location = new Point(194, 194);
            layoutLogo.Margin = new Padding(0);
            layoutLogo.Name = "layoutLogo";
            layoutLogo.RowCount = 1;
            layoutLogo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutLogo.Size = new Size(632, 42);
            layoutLogo.TabIndex = 7;
            // 
            // btnChonLogo
            // 
            btnChonLogo.Anchor = AnchorStyles.Left;
            btnChonLogo.Enabled = false;
            btnChonLogo.Location = new Point(3, 5);
            btnChonLogo.Name = "btnChonLogo";
            btnChonLogo.Size = new Size(112, 32);
            btnChonLogo.TabIndex = 0;
            btnChonLogo.Text = "Chọn logo";
            btnChonLogo.UseVisualStyleBackColor = true;
            btnChonLogo.Click += btnChonLogo_Click;
            // 
            // lblTenTepLogo
            // 
            lblTenTepLogo.AutoEllipsis = true;
            lblTenTepLogo.Dock = DockStyle.Fill;
            lblTenTepLogo.Location = new Point(127, 0);
            lblTenTepLogo.Name = "lblTenTepLogo";
            lblTenTepLogo.Size = new Size(502, 42);
            lblTenTepLogo.TabIndex = 1;
            lblTenTepLogo.Text = "Logo mặc định";
            lblTenTepLogo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblCanhBaoTon
            // 
            lblCanhBaoTon.Dock = DockStyle.Fill;
            lblCanhBaoTon.Location = new Point(27, 236);
            lblCanhBaoTon.Name = "lblCanhBaoTon";
            lblCanhBaoTon.Size = new Size(164, 42);
            lblCanhBaoTon.TabIndex = 8;
            lblCanhBaoTon.Text = "Ngưỡng cảnh báo tồn";
            lblCanhBaoTon.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // nudCanhBaoTon
            // 
            nudCanhBaoTon.Anchor = AnchorStyles.Left;
            nudCanhBaoTon.Location = new Point(197, 242);
            nudCanhBaoTon.Maximum = new decimal(new int[] { int.MaxValue, 0, 0, 0 });
            nudCanhBaoTon.Name = "nudCanhBaoTon";
            nudCanhBaoTon.Size = new Size(140, 30);
            nudCanhBaoTon.TabIndex = 9;
            nudCanhBaoTon.ThousandsSeparator = true;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Left;
            btnLuu.BackColor = Color.FromArgb(31, 41, 55);
            btnLuu.Enabled = false;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(197, 285);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 32);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // frmThietLap
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(850, 550);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            Name = "frmThietLap";
            Text = "Thiết lập";
            Load += frmThietLap_Load;
            layout.ResumeLayout(false);
            layout.PerformLayout();
            layoutLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)nudCanhBaoTon).EndInit();
            ResumeLayout(false);
        }

        private TableLayoutPanel layout, layoutLogo;
        private Label lblTieuDe, lblTenCuaHang, lblDiaChi, lblDienThoai, lblCanhBaoTon, lblLogo, lblTenTepLogo;
        private TextBox txtTenCuaHang, txtDiaChi, txtDienThoai;
        private NumericUpDown nudCanhBaoTon;
        private Button btnLuu, btnChonLogo;
    }
}
