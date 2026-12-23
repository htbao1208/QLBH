using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using QLBH.BLL;

namespace QLBH.GUI
{
    public partial class frmDangNhap : Form
    {
        private readonly BLLTaiKhoan bllTaiKhoan = new BLLTaiKhoan();

        public frmDangNhap()
        {
            InitializeComponent();
            btnThoat.Click += (_, _) => Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDangnhap_Click(object? sender, EventArgs e)
        {
            (string TenDangNhap, bool QuanTri)? ketQua;
            try
            {
                ketQua = bllTaiKhoan.DangNhap(txtTaikhoan.Text, txtMatkhau.Text);
            }
            catch (SqlException)
            {
                MessageBox.Show(this, "Không thể kiểm tra tài khoản. Vui lòng kiểm tra kết nối SQL Server và thử lại.",
                    "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtMatkhau.Clear();
            if (ketQua is not { } taiKhoan)
            {
                MessageBox.Show(this, "Tên đăng nhập hoặc mật khẩu không đúng, hoặc tài khoản chưa thể đăng nhập.",
                    "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatkhau.Focus();
                return;
            }

            using var mainForm = new frmMain(taiKhoan.TenDangNhap, taiKhoan.QuanTri);
            Hide();
            if (mainForm.ShowDialog() != DialogResult.OK)
            {
                Close();
                return;
            }

            txtTaikhoan.Clear();
            txtMatkhau.Clear();
            ckbHienThiMatKhau.Checked = false;
            Show();
            Activate();
            txtTaikhoan.Focus();
        }

        private void ckbHienThiMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbHienThiMatKhau.Checked)
            {
                // Nếu tích chọn -> Hiện rõ mật khẩu
                txtMatkhau.PasswordChar = '\0';
            }
            else
            {
                // Nếu bỏ tích -> Che mật khẩu bằng dấu *
                txtMatkhau.PasswordChar = '*';
            }
        }

        private void lbMatkhau_Click(object sender, EventArgs e)
        {

        }

        private void lblTitlleMain_Click(object sender, EventArgs e)
        {

        }

        private void txtMatkhau_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
