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
            lbTaikhoan.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbTaikhoan.Location = new Point(22, 91);
            lbTaikhoan.Name = "lbTaikhoan";
            lbTaikhoan.Size = new Size(90, 22);
            lbTaikhoan.TabIndex = 0;
            lbTaikhoan.Text = "Tài khoản";
            lbTaikhoan.Click += label1_Click;
            // 
            // lbMatkhau
            // 
            lbMatkhau.AutoSize = true;
            lbMatkhau.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbMatkhau.Location = new Point(21, 141);
            lbMatkhau.Name = "lbMatkhau";
            lbMatkhau.Size = new Size(83, 22);
            lbMatkhau.TabIndex = 1;
            lbMatkhau.Text = "Mật khẩu";
            lbMatkhau.Click += lbMatkhau_Click;
            // 
            // txtTaikhoan
            // 
            txtTaikhoan.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtTaikhoan.Location = new Point(115, 83);
            txtTaikhoan.Name = "txtTaikhoan";
            txtTaikhoan.Size = new Size(323, 28);
            txtTaikhoan.TabIndex = 2;
            // 
            // txtMatkhau
            // 
            txtMatkhau.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMatkhau.Location = new Point(115, 137);
            txtMatkhau.Name = "txtMatkhau";
            txtMatkhau.PasswordChar = '*';
            txtMatkhau.Size = new Size(322, 28);
            txtMatkhau.TabIndex = 3;
            txtMatkhau.TextChanged += txtMatkhau_TextChanged;
            // 
            // btnDangnhap
            // 
            btnDangnhap.BackColor = Color.FromArgb(31, 41, 55);
            btnDangnhap.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDangnhap.ForeColor = SystemColors.ButtonHighlight;
            btnDangnhap.Location = new Point(22, 238);
            btnDangnhap.Name = "btnDangnhap";
            btnDangnhap.Size = new Size(202, 53);
            btnDangnhap.TabIndex = 4;
            btnDangnhap.Text = "Đăng nhập";
            btnDangnhap.UseVisualStyleBackColor = false;
            btnDangnhap.Click += btnDangnhap_Click;
            // 
            // btnThoat
            // 
            btnThoat.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThoat.Location = new Point(226, 238);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(211, 49);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            // 
            // ckbHienThiMatKhau
            // 
            ckbHienThiMatKhau.AutoSize = true;
            ckbHienThiMatKhau.Font = new Font("Microsoft Sans Serif", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ckbHienThiMatKhau.Location = new Point(115, 187);
            ckbHienThiMatKhau.Name = "ckbHienThiMatKhau";
            ckbHienThiMatKhau.Size = new Size(181, 26);
            ckbHienThiMatKhau.TabIndex = 6;
            ckbHienThiMatKhau.Text = "Hiển Thị Mật Khẩu";
            ckbHienThiMatKhau.UseVisualStyleBackColor = true;
            ckbHienThiMatKhau.CheckedChanged += ckbHienThiMatKhau_CheckedChanged;
            // 
            // lblTitlleMain
            // 
            lblTitlleMain.AutoSize = true;
            lblTitlleMain.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitlleMain.ForeColor = Color.FromArgb(31, 41, 55);
            lblTitlleMain.Location = new Point(157, 24);
            lblTitlleMain.Margin = new Padding(2, 0, 2, 0);
            lblTitlleMain.Name = "lblTitlleMain";
            lblTitlleMain.Size = new Size(203, 36);
            lblTitlleMain.TabIndex = 7;
            lblTitlleMain.Text = "ĐĂNG NHẬP";
            lblTitlleMain.Click += lblTitlleMain_Click;
            // 
            // frmDangNhap
            // 
            AcceptButton = btnDangnhap;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 309);
            Controls.Add(lblTitlleMain);
            Controls.Add(ckbHienThiMatKhau);
            Controls.Add(btnThoat);
            Controls.Add(btnDangnhap);
            Controls.Add(txtMatkhau);
            Controls.Add(txtTaikhoan);
            Controls.Add(lbMatkhau);
            Controls.Add(lbTaikhoan);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmDangNhap";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập";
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