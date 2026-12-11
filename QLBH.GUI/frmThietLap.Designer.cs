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
            lblCanhBaoTon = new Label();
            nudCanhBaoTon = new NumericUpDown();
            btnLuu = new Button();
            lblLogo = new Label();
            layoutLogo = new TableLayoutPanel();
            btnChonLogo = new Button();
            lblTenTepLogo = new Label();
            layout.SuspendLayout();
            layoutLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudCanhBaoTon).BeginInit();
            SuspendLayout();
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
            layout.SetColumnSpan(lblTieuDe, 2);
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(31, 41, 55);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Text = "THIẾT LẬP CỬA HÀNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            lblTenCuaHang.Dock = DockStyle.Fill;
            lblTenCuaHang.Name = "lblTenCuaHang";
            lblTenCuaHang.TabIndex = 0;
            lblTenCuaHang.Text = "Tên cửa hàng";
            lblTenCuaHang.TextAlign = ContentAlignment.MiddleLeft;
            txtTenCuaHang.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtTenCuaHang.MaxLength = 100;
            txtTenCuaHang.Name = "txtTenCuaHang";
            txtTenCuaHang.TabIndex = 1;
            lblDiaChi.Dock = DockStyle.Fill;
            lblDiaChi.Name = "lblDiaChi";
            lblDiaChi.TabIndex = 2;
            lblDiaChi.Text = "Địa chỉ";
            lblDiaChi.TextAlign = ContentAlignment.MiddleLeft;
            txtDiaChi.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDiaChi.MaxLength = 150;
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.TabIndex = 3;
            lblDienThoai.Dock = DockStyle.Fill;
            lblDienThoai.Name = "lblDienThoai";
            lblDienThoai.TabIndex = 4;
            lblDienThoai.Text = "Điện thoại";
            lblDienThoai.TextAlign = ContentAlignment.MiddleLeft;
            txtDienThoai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDienThoai.MaxLength = 20;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.TabIndex = 5;
            lblCanhBaoTon.Dock = DockStyle.Fill;
            lblCanhBaoTon.Name = "lblCanhBaoTon";
            lblCanhBaoTon.TabIndex = 8;
            lblCanhBaoTon.Text = "Ngưỡng cảnh báo tồn";
            lblCanhBaoTon.TextAlign = ContentAlignment.MiddleLeft;
            nudCanhBaoTon.Anchor = AnchorStyles.Left;
            nudCanhBaoTon.Maximum = int.MaxValue;
            nudCanhBaoTon.Name = "nudCanhBaoTon";
            nudCanhBaoTon.Size = new Size(140, 25);
            nudCanhBaoTon.TabIndex = 9;
            nudCanhBaoTon.ThousandsSeparator = true;
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Name = "lblLogo";
            lblLogo.TabIndex = 6;
            lblLogo.Text = "Logo";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;

            layoutLogo.ColumnCount = 2;
            layoutLogo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
            layoutLogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layoutLogo.Controls.Add(btnChonLogo, 0, 0);
            layoutLogo.Controls.Add(lblTenTepLogo, 1, 0);
            layoutLogo.Dock = DockStyle.Fill;
            layoutLogo.Margin = new Padding(0);
            layoutLogo.Name = "layoutLogo";
            layoutLogo.RowCount = 1;
            layoutLogo.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layoutLogo.TabIndex = 7;

            btnChonLogo.Anchor = AnchorStyles.Left;
            btnChonLogo.Enabled = false;
            btnChonLogo.Name = "btnChonLogo";
            btnChonLogo.Size = new Size(112, 32);
            btnChonLogo.TabIndex = 0;
            btnChonLogo.Text = "Chọn logo";
            btnChonLogo.UseVisualStyleBackColor = true;
            btnChonLogo.Click += btnChonLogo_Click;

            lblTenTepLogo.AutoEllipsis = true;
            lblTenTepLogo.Dock = DockStyle.Fill;
            lblTenTepLogo.Name = "lblTenTepLogo";
            lblTenTepLogo.Text = "Logo mặc định";
            lblTenTepLogo.TextAlign = ContentAlignment.MiddleLeft;

            btnLuu.Anchor = AnchorStyles.Left;
            btnLuu.BackColor = Color.FromArgb(31, 41, 55);
            btnLuu.Enabled = false;
            btnLuu.ForeColor = Color.White;
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(112, 32);
            btnLuu.TabIndex = 10;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;

            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(850, 550);
            Controls.Add(layout);
            Font = new Font("Segoe UI", 10F);
            Name = "frmThietLap";
            Text = "Thiết lập";
            Load += frmThietLap_Load;
            ((System.ComponentModel.ISupportInitialize)nudCanhBaoTon).EndInit();
            layoutLogo.ResumeLayout(false);
            layout.ResumeLayout(false);
            layout.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel layout, layoutLogo;
        private Label lblTieuDe, lblTenCuaHang, lblDiaChi, lblDienThoai, lblCanhBaoTon, lblLogo, lblTenTepLogo;
        private TextBox txtTenCuaHang, txtDiaChi, txtDienThoai;
        private NumericUpDown nudCanhBaoTon;
        private Button btnLuu, btnChonLogo;
    }
}
