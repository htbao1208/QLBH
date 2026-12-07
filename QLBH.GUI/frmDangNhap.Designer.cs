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
            lbTaikhoan.Location = new Point(35, 78);
            lbTaikhoan.Margin = new Padding(4, 0, 4, 0);
            lbTaikhoan.Name = "lbTaikhoan";
            lbTaikhoan.Size = new Size(81, 19);
            lbTaikhoan.TabIndex = 0;
            lbTaikhoan.Text = "Tài khoản";
            lbTaikhoan.Click += label1_Click;
            // 
            // lbMatkhau
            // 
            lbMatkhau.AutoSize = true;
            lbMatkhau.Location = new Point(35, 126);
            lbMatkhau.Margin = new Padding(4, 0, 4, 0);
            lbMatkhau.Name = "lbMatkhau";
            lbMatkhau.Size = new Size(79, 19);
            lbMatkhau.TabIndex = 1;
            lbMatkhau.Text = "Mật khẩu";
            lbMatkhau.Click += lbMatkhau_Click;
            // 
            // txtTaikhoan
            // 
            txtTaikhoan.Location = new Point(124, 70);
            txtTaikhoan.Margin = new Padding(4, 3, 4, 3);
            txtTaikhoan.Name = "txtTaikhoan";
            txtTaikhoan.Size = new Size(256, 27);
            txtTaikhoan.TabIndex = 2;
            // 
            // txtMatkhau
            // 
            txtMatkhau.Location = new Point(122, 118);
            txtMatkhau.Margin = new Padding(4, 3, 4, 3);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.PasswordChar = '*';
            txtMatkhau.Size = new Size(258, 27);
            txtMatkhau.TabIndex = 3;
            // 
            // btnDangnhap
            // 
            btnDangnhap.Location = new Point(35, 207);
            btnDangnhap.Margin = new Padding(4, 3, 4, 3);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(178, 40);
            btnDangnhap.TabIndex = 4;
            btnDangnhap.Text = "Đăng nhập";
            btnDangnhap.UseVisualStyleBackColor = true;
            btnDangnhap.Click += btnDangnhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(213, 207);
            btnThoat.Margin = new Padding(4, 3, 4, 3);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(167, 40);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // ckbHienThiMatKhau
            // 
            ckbHienThiMatKhau.AutoSize = true;
            ckbHienThiMatKhau.Location = new Point(35, 168);
            ckbHienThiMatKhau.Margin = new Padding(4, 3, 4, 3);
            ckbHienThiMatKhau.Name = "ckbHienThiMatKhau";
            ckbHienThiMatKhau.Size = new Size(170, 23);
            ckbHienThiMatKhau.TabIndex = 6;
            ckbHienThiMatKhau.Text = "Hiển Thị Mật Khẩu";
            ckbHienThiMatKhau.UseVisualStyleBackColor = true;
            ckbHienThiMatKhau.CheckedChanged += ckbHienThiMatKhau_CheckedChanged;
            // 
            // lblTitlleMain
            // 
            lblTitlleMain.AutoSize = true;
            lblTitlleMain.Font = new Font("SF Pro Display Medium", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitlleMain.Location = new Point(35, 21);
            lblTitlleMain.Name = "lblTitlleMain";
            lblTitlleMain.Size = new Size(355, 33);
            lblTitlleMain.TabIndex = 7;
            lblTitlleMain.Text = "TOYSTORE MANAGEMENT";
            lblTitlleMain.Click += lblTitlleMain_Click;
            // 
            // frmDangNhap
            // 
            AutoScaleDimensions = new SizeF(10F, 19F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(418, 294);
            Controls.Add(lblTitlleMain);
            Controls.Add(ckbHienThiMatKhau);
            Controls.Add(btnThoat);
            Controls.Add(btnDangnhap);
            Controls.Add(txtMatkhau);
            Controls.Add(txtTaikhoan);
            Controls.Add(lbMatkhau);
            Controls.Add(lbTaikhoan);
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