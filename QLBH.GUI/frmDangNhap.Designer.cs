namespace QLBH.GUI
{
    partial class frmDangNhap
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDangNhap));
            lbTaikhoan = new Label();
            lbMatkhau = new Label();
            txtTaikhoan = new TextBox();
            txtMatkhau = new TextBox();
            btnDangnhap = new Button();
            btnThoat = new Button();
            ckbHienThiMatKhau = new CheckBox();
            lblTitlleMain = new Label();
            SuspendLayout();
            // 
            // lbTaikhoan
            // 
            lbTaikhoan.AutoSize = true;
            lbTaikhoan.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTaikhoan.Location = new Point(27, 86);
            lbTaikhoan.Margin = new Padding(4, 0, 4, 0);
            lbTaikhoan.Name = "lbTaikhoan";
            lbTaikhoan.Size = new Size(92, 21);
            lbTaikhoan.TabIndex = 0;
            lbTaikhoan.Text = "Tài khoản";
            lbTaikhoan.Click += label1_Click;
            // 
            // lbMatkhau
            // 
            lbMatkhau.AutoSize = true;
            lbMatkhau.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMatkhau.Location = new Point(26, 134);
            lbMatkhau.Margin = new Padding(4, 0, 4, 0);
            lbMatkhau.Name = "lbMatkhau";
            lbMatkhau.Size = new Size(90, 21);
            lbMatkhau.TabIndex = 1;
            lbMatkhau.Text = "Mật khẩu";
            lbMatkhau.Click += lbMatkhau_Click;
            // 
            // txtTaikhoan
            // 
            txtTaikhoan.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTaikhoan.Location = new Point(144, 79);
            txtTaikhoan.Margin = new Padding(4, 3, 4, 3);
            txtTaikhoan.Name = "txtTaikhoan";
            txtTaikhoan.Size = new Size(403, 29);
            txtTaikhoan.TabIndex = 2;
            // 
            // txtMatkhau
            // 
            txtMatkhau.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatkhau.Location = new Point(144, 130);
            txtMatkhau.Margin = new Padding(4, 3, 4, 3);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.PasswordChar = '*';
            txtMatkhau.Size = new Size(402, 29);
            txtMatkhau.TabIndex = 3;
            txtMatkhau.TextChanged += txtMatkhau_TextChanged;
            // 
            // btnDangnhap
            // 
            btnDangnhap.BackColor = Color.FromArgb(31, 41, 55);
            btnDangnhap.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangnhap.ForeColor = SystemColors.ButtonHighlight;
            btnDangnhap.Location = new Point(27, 226);
            btnDangnhap.Margin = new Padding(4, 3, 4, 3);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(252, 50);
            btnDangnhap.TabIndex = 4;
            btnDangnhap.Text = "Đăng nhập";
            btnDangnhap.UseVisualStyleBackColor = false;
            btnDangnhap.Click += btnDangnhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(283, 226);
            btnThoat.Margin = new Padding(4, 3, 4, 3);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(264, 47);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // ckbHienThiMatKhau
            // 
            ckbHienThiMatKhau.AutoSize = true;
            ckbHienThiMatKhau.Font = new Font("SF Pro Text", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ckbHienThiMatKhau.Location = new Point(144, 178);
            ckbHienThiMatKhau.Margin = new Padding(4, 3, 4, 3);
            ckbHienThiMatKhau.Name = "ckbHienThiMatKhau";
            ckbHienThiMatKhau.Size = new Size(188, 25);
            ckbHienThiMatKhau.TabIndex = 6;
            ckbHienThiMatKhau.Text = "Hiển Thị Mật Khẩu";
            ckbHienThiMatKhau.UseVisualStyleBackColor = true;
            ckbHienThiMatKhau.CheckedChanged += ckbHienThiMatKhau_CheckedChanged;
            // 
            // lblTitlleMain
            // 
            lblTitlleMain.AutoSize = true;
            lblTitlleMain.Font = new Font("SF Pro Display", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitlleMain.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitlleMain.Location = new Point(196, 23);
            lblTitlleMain.Name = "lblTitlleMain";
            lblTitlleMain.Size = new Size(189, 36);
            lblTitlleMain.TabIndex = 7;
            lblTitlleMain.Text = "ĐĂNG NHẬP";
            lblTitlleMain.Click += lblTitlleMain_Click;
            // 
            // frmDangNhap
            // 
            AcceptButton = btnDangnhap;
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(573, 294);
            Controls.Add(lblTitlleMain);
            Controls.Add(ckbHienThiMatKhau);
            Controls.Add(btnThoat);
            Controls.Add(btnDangnhap);
            Controls.Add(txtMatkhau);
            Controls.Add(txtTaikhoan);
            Controls.Add(lbMatkhau);
            Controls.Add(lbTaikhoan);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 3, 4, 3);
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmDangNhap";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbTaikhoan;
        private Label lbMatkhau;
        private TextBox txtTaikhoan;
        private TextBox txtMatkhau;
        private Button btnDangnhap;
        private Button btnThoat;
        private CheckBox ckbHienThiMatKhau;
        private Label lblTitlleMain;
    }
}