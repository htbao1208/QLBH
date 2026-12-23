using System;
using QLBH.BLL;
using QLBH.DTO;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBH.GUI
{
    public partial class frmTaiKhoan : Form
    {
        private BLLTaiKhoan bllTaiKhoan = new BLLTaiKhoan();
        private string taiKhoanDangChon = "";
        private bool hoatDongDangChon;
        private bool daLoad;
        private bool dangCapNhat;

        private readonly string ghiChuGoc;

        public frmTaiKhoan()
        {
            InitializeComponent();
            CauHinhBangTaiKhoan();
            ghiChuGoc = lblGhiChu.Text;
            chkQuanTri.CheckedChanged += chkQuanTri_CheckedChanged;
            LamMoiForm();
            HienThiQuyen();
        }

        private void CauHinhBangTaiKhoan()
        {
            // CellFormatting hiển thị Quyền và Trạng thái bằng chữ, dù dữ liệu gốc là bool.
            dgvTaiKhoan.AutoGenerateColumns = false;
            ThemCot("TenDangNhap", "Tên đăng nhập", 23, 120);
            ThemCot("MaNV", "Mã NV", 13, 80);
            ThemCot("TenNV", "Tên nhân viên", 24, 110);
            ThemCot("QuanTri", "Quyền", 15, 85);
            ThemCot("HoatDong", "Trạng thái", 25, 145);
        }

        private void ThemCot(string tenCot, string tieuDe, int tyLe, int doRongToiThieu)
        {
            dgvTaiKhoan.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = tenCot,
                DataPropertyName = tenCot,
                HeaderText = tieuDe,
                FillWeight = tyLe,
                MinimumWidth = doRongToiThieu
            });
        }

        private void chkQuanTri_CheckedChanged(object? sender, EventArgs e)
        {
            HienThiQuyen();
        }

        private void HienThiQuyen()
        {
            string moTa = chkQuanTri.Checked
                ? "Quản trị viên có toàn quyền trên tất cả phân hệ."
                : "Nhân viên có toàn quyền trên 6 phân hệ gồm Tổng quan (Dashboard), "
                  + "Sản phẩm, Loại sản phẩm, Khách hàng, Hóa đơn và Nhập/Xuất SP.";

            lblGhiChu.Text = ghiChuGoc + Environment.NewLine + moTa;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                DataTable nhanVien = bllTaiKhoan.loadNhanVien();
                DataTable taiKhoan = bllTaiKhoan.loadTaiKhoan();
                nhanVien.Columns.Add("ThongTinNhanVien", typeof(string), "MaNV + ' - ' + TenNV");
                dangCapNhat = true;
                cboNhanVien.DisplayMember = "ThongTinNhanVien";
                cboNhanVien.ValueMember = "MaNV";
                cboNhanVien.DataSource = nhanVien;
                dgvTaiKhoan.DataSource = taiKhoan;
                daLoad = true;
                LamMoiForm();
            }
            catch (Exception ex)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvTaiKhoan.DataSource = null;
                cboNhanVien.DataSource = null;
                LamMoiForm();
                string thongBao = ex is InvalidOperationException ? ex.Message : "Không thể tải danh sách tài khoản. Vui lòng kiểm tra SQL Server và bấm Tải lại.";
                MessageBox.Show(thongBao);
            }
            finally { dangCapNhat = false; }
        }

        private void LamMoiForm()
        {
            taiKhoanDangChon = "";
            txtTenDangNhap.Clear();
            txtTenDangNhap.ReadOnly = false;
            cboNhanVien.Enabled = daLoad;
            cboNhanVien.SelectedIndex = -1;
            txtMatKhau.Clear();
            txtKhoiPhuc.Clear();
            txtMatKhau.Enabled = daLoad;
            txtKhoiPhuc.Enabled = daLoad;
            chkQuanTri.Enabled = daLoad;
            chkQuanTri.Checked = false;
            cboTrangThai.SelectedIndex = 0;
            hoatDongDangChon = true;
            bool trangThaiCu = dangCapNhat;
            dangCapNhat = true;
            dgvTaiKhoan.CurrentCell = null;
            dgvTaiKhoan.ClearSelection();
            dangCapNhat = trangThaiCu;
            txtTenDangNhap.Focus();
        }

        private DTOTaiKhoan LayThongTin()
        {
            return new DTOTaiKhoan
            {
                TenDangNhap = txtTenDangNhap.Text,
                MaNV = Convert.ToString(cboNhanVien.SelectedValue) ?? "",
                QuanTri = chkQuanTri.Checked,
                HoatDong = cboTrangThai.SelectedIndex == 0
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangChon != "")
            {
                MessageBox.Show("Bấm Làm mới trước khi thêm tài khoản.");
                return;
            }
            if (!daLoad)
            {
                MessageBox.Show("Vui lòng bấm Tải lại để tải dữ liệu trước.");
                return;
            }
            try
            {
                if (bllTaiKhoan.InsertTaiKhoan(LayThongTin(), txtMatKhau.Text, txtKhoiPhuc.Text))
                {
                    MessageBox.Show("Thêm tài khoản thành công.");
                    TaiDanhSach();
                }
                else MessageBox.Show("Không thêm được tài khoản.");
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvTaiKhoan.DataSource = null;
                cboNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần sửa.");
                return;
            }
            if ((cboTrangThai.SelectedIndex == 0) != hoatDongDangChon)
            {
                MessageBox.Show("Vui lòng bấm Đổi trạng thái để lưu trạng thái mới trước khi sửa thông tin khác.");
                return;
            }
            try
            {
                if (bllTaiKhoan.UpdateTaiKhoan(LayThongTin(), txtMatKhau.Text, txtKhoiPhuc.Text))
                {
                    MessageBox.Show("Sửa tài khoản thành công.");
                    TaiDanhSach();
                }
                else MessageBox.Show("Không sửa được tài khoản.");
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvTaiKhoan.DataSource = null;
                cboNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void btnTrangThai_Click(object sender, EventArgs e)
        {
            if (taiKhoanDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần đổi trạng thái.");
                return;
            }
            bool hoatDongMoi = cboTrangThai.SelectedIndex == 0;
            if (hoatDongMoi == hoatDongDangChon)
            {
                MessageBox.Show("Vui lòng chọn trạng thái khác với trạng thái hiện tại.");
                return;
            }
            string trangThaiMoi = hoatDongMoi ? "Đang hoạt động" : "Ngừng hoạt động";
            if (MessageBox.Show("Chuyển tài khoản sang trạng thái " + trangThaiMoi + "?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (bllTaiKhoan.UpdateTrangThai(taiKhoanDangChon, hoatDongDangChon))
                    MessageBox.Show("Cập nhật trạng thái thành công.");
                else MessageBox.Show("Trạng thái đã thay đổi hoặc tài khoản không còn tồn tại.");
                TaiDanhSach();
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvTaiKhoan.DataSource = null;
                cboNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvTaiKhoan_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (taiKhoanDangChon == "")
            {
                dgvTaiKhoan.ClearSelection();
            }
        }

        private void dgvTaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string tenCot = dgvTaiKhoan.Columns[e.ColumnIndex].Name;
            if (tenCot == "QuanTri" && e.Value is bool giaTriQuanTri)
            {
                e.Value = giaTriQuanTri ? "Quản trị" : "Nhân viên";
                e.FormattingApplied = true;
            }
            if (tenCot == "HoatDong" && e.Value is bool giaTriHoatDong)
            {
                e.Value = giaTriHoatDong ? "Đang hoạt động" : "Ngừng hoạt động";
                e.FormattingApplied = true;
            }
        }

        private void dgvTaiKhoan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!daLoad || dangCapNhat || e.RowIndex < 0) return;
            DataGridViewRow row = dgvTaiKhoan.Rows[e.RowIndex];
            taiKhoanDangChon = Convert.ToString(row.Cells["TenDangNhap"].Value) ?? "";
            txtTenDangNhap.Text = taiKhoanDangChon;
            cboNhanVien.SelectedValue = Convert.ToString(row.Cells["MaNV"].Value) ?? "";
            chkQuanTri.Checked = Convert.ToBoolean(row.Cells["QuanTri"].Value);
            hoatDongDangChon = Convert.ToBoolean(row.Cells["HoatDong"].Value);
            cboTrangThai.SelectedIndex = hoatDongDangChon ? 0 : 1;
            txtMatKhau.Clear();
            txtKhoiPhuc.Clear();
            txtTenDangNhap.ReadOnly = true;
            cboNhanVien.Enabled = false;
        }

        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
