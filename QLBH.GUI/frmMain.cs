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
    public partial class frmMain : Form
    {
        private readonly BLLThietLap bllThietLap;
        private readonly Image? logoMacDinh;
        private Image? logoRieng;
        private byte[]? duLieuLogo;
        private int phienBanLogo;
        private bool dangDocLogo;
        private readonly System.Windows.Forms.Timer dongHoLogo = new System.Windows.Forms.Timer { Interval = 15000 };

        private readonly bool laQuanTri;

        public frmMain(string taiKhoan, bool quanTri)
            : this(taiKhoan, new BLLThietLap(), quanTri)
        {
        }

        internal frmMain(string taiKhoan, BLLThietLap bllThietLap, bool quanTri = false)
        {
            InitializeComponent();
            this.bllThietLap = bllThietLap;
            logoMacDinh = picLogo.Image;
            dongHoLogo.Tick += DongHoLogo_Tick;
            Shown += frmMain_TaiLogo;
            Disposed += (_, _) =>
            {
                dongHoLogo.Dispose();
                logoRieng?.Dispose();
            };
            lblNguoiDung.Text = "Xin chào: " + taiKhoan;

            laQuanTri = quanTri;
            PhanQuyenMenu();
            Shown += btnDashboard_Click;
        }

        private Form? formDangMo;

        private void PhanQuyenMenu()
        {
            if (laQuanTri) return;

            btnNhanVien.Enabled = false;
            btnTaiKhoan.Enabled = false;
            btnThietLap.Enabled = false;

            // Nút bị khóa không nhận Click nên kiểm tra vị trí chuột trên bảng menu.
            tblMenu.MouseClick += tblMenu_MouseClick;
        }

        private bool KiemTraQuyenQuanTri(string phanHe)
        {
            if (laQuanTri) return true;

            MessageBox.Show(this, $"Bạn không có quyền truy cập phân hệ {phanHe}.",
                "Phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void tblMenu_MouseClick(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            foreach (Button nut in new[] { btnNhanVien, btnTaiKhoan, btnThietLap })
            {
                if (!nut.Enabled && nut.Bounds.Contains(e.Location))
                {
                    KiemTraQuyenQuanTri(nut.Text);
                    return;
                }
            }
        }

        private bool ChoPhepRoiThietLap()
        {
            return formDangMo is not frmThietLap { IsDisposed: false } thietLap
                || thietLap.XacNhanRoiKhoi();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            bool dangXuat = DialogResult == DialogResult.OK;
            if (!e.Cancel && (dangXuat || e.CloseReason == CloseReason.UserClosing)
                && !ChoPhepRoiThietLap())
            {
                e.Cancel = true;
            }

            base.OnFormClosing(e);
        }

        private void MoFormCon(Func<Form> taoForm)
        {
            if (!ChoPhepRoiThietLap())
                return;

            Form formCon = taoForm();
            if (formDangMo != null)
            {
                formDangMo.Close();
                formDangMo.Dispose();
            }
            formDangMo = formCon;

            formCon.TopLevel = false;
            formCon.FormBorderStyle = FormBorderStyle.None;
            formCon.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(formCon);

            formCon.Show();
        }

        // 
        // private void btnPhieuKho_Click(object sender, EventArgs e)
        // {
        //     MoFormCon(new frmPhieuKho());
        // }
        private void btnNhapXuat_Click(object? sender, EventArgs e)
        {
            if (formDangMo is frmPhieuKho { IsDisposed: false })
                return;

            MoFormCon(() => new frmPhieuKho());
        }

        private void btnNhanVien_Click(object? sender, EventArgs e)
        {
            if (!KiemTraQuyenQuanTri(btnNhanVien.Text)) return;
            MoFormCon(() => new frmNhanVien());
        }

        private void btnTaiKhoan_Click(object? sender, EventArgs e)
        {
            if (!KiemTraQuyenQuanTri(btnTaiKhoan.Text)) return;
            MoFormCon(() => new frmTaiKhoan());
        }

        private void btnThietLap_Click(object? sender, EventArgs e)
        {
            if (!KiemTraQuyenQuanTri(btnThietLap.Text)) return;
            if (formDangMo is frmThietLap { IsDisposed: false })
                return;

            MoFormCon(() =>
            {
                var form = new frmThietLap(bllThietLap);
                form.LogoDaLuu += logo =>
                {
                    phienBanLogo++;
                    HienThiLogo(logo);
                };
                return form;
            });
        }

        private async void frmMain_TaiLogo(object? sender, EventArgs e)
        {
            dongHoLogo.Start();
            await TaiLogoChungAsync();
        }

        private async void DongHoLogo_Tick(object? sender, EventArgs e)
        {
            await TaiLogoChungAsync();
        }

        private async Task TaiLogoChungAsync()
        {
            if (dangDocLogo || IsDisposed || Disposing)
                return;

            dangDocLogo = true;
            int phienBanKhiDoc = phienBanLogo;
            try
            {
                byte[]? logoMoi = await bllThietLap.LayLogoAsync();
                if (!IsDisposed && !Disposing && phienBanKhiDoc == phienBanLogo)
                    HienThiLogo(logoMoi);
            }
            catch (SqlException)
            {
                // Giữ logo đang hiển thị nếu mất kết nối hoặc máy chủ chưa được cập nhật.
            }
            finally
            {
                dangDocLogo = false;
            }
        }

        private void HienThiLogo(byte[]? logoMoi)
        {
            if (IsDisposed || Disposing)
                return;
            if (duLieuLogo == null ? logoMoi == null : logoMoi != null && duLieuLogo.AsSpan().SequenceEqual(logoMoi))
                return;

            Image? anhMoi = LogoCuaHang.TaoAnh(logoMoi);
            picLogo.Image = anhMoi ?? logoMacDinh;
            logoRieng?.Dispose();
            logoRieng = anhMoi;
            duLieuLogo = logoMoi;
        }

        private void btnDashboard_Click(object? sender, EventArgs e)
        {
            MoFormCon(() => new frmDashboard());
        }
        private void btnSanPham_Click(object sender, EventArgs e)
        {
            MoFormCon(() => new frmSanPham());
        }

        private void btnLoaiSanPham_Click(object sender, EventArgs e)
        {
            MoFormCon(() => new frmLoaiSanPham());
        }
        private void btnKhachHang_Click(object sender, EventArgs e)
        {

            MoFormCon(() => new frmKhachHang());
        }
        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            MoFormCon(() => new frmHoaDon());
        }

        private void btnHoaDon_Click_1(object sender, EventArgs e)
        {
            btnHoaDon_Click(sender, e);
        }

        private void pnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult ketQua = MessageBox.Show(this,
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question);

            if (ketQua == DialogResult.OK)
                DialogResult = DialogResult.OK;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

   
    }
}

