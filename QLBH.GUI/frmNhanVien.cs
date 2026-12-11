using System;
using QLBH.BLL;
using QLBH.DTO;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QLBH.GUI
{
    public partial class frmNhanVien : Form
    {
        private BLLNhanVien bllNhanVien = new BLLNhanVien();
        private string maNVDangChon = "";
        private bool daLoad;
        private bool dangCapNhat;

        public frmNhanVien()
        {
            InitializeComponent();
            LamMoiForm();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                DataTable dt = bllNhanVien.loadNhanVien();
                txtTimKiem.Clear();
                HienThiDanhSach(dt);
            }
            catch (Exception)
            {
                daLoad = false;
                HienThiDanhSach(null);
                MessageBox.Show("Không thể tải danh sách nhân viên. Vui lòng kiểm tra SQL Server và bấm Tải lại.");
            }
        }

        private void HienThiDanhSach(DataTable? dt)
        {
            dangCapNhat = true;
            daLoad = dt != null;
            dgvNhanVien.DataSource = dt;
            LamMoiForm();
            dangCapNhat = false;
        }

        private void LamMoiForm()
        {
            maNVDangChon = "";
            txtMaNV.ReadOnly = false;
            txtMaNV.Clear();
            txtTenNV.Clear();
            txtDiaChi.Clear();
            txtDienThoai.Clear();
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            txtTimKiem.Enabled = true;
            bool trangThaiCu = dangCapNhat;
            dangCapNhat = true;
            dgvNhanVien.CurrentCell = null;
            dgvNhanVien.ClearSelection();
            dangCapNhat = trangThaiCu;
            txtMaNV.Focus();
        }

        private DTONhanVien LayThongTin()
        {
            return new DTONhanVien
            {
                MaNV = txtMaNV.Text,
                TenNV = txtTenNV.Text,
                DiaChi = txtDiaChi.Text,
                DienThoai = txtDienThoai.Text,
                GioiTinh = rdoNam.Checked ? true : rdoNu.Checked ? false : (bool?)null
            };
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (maNVDangChon != "")
            {
                MessageBox.Show("Bấm Làm mới trước khi thêm nhân viên.");
                return;
            }
            if (!daLoad)
            {
                MessageBox.Show("Vui lòng bấm Tải lại để tải dữ liệu trước.");
                return;
            }
            try
            {
                if (bllNhanVien.InsertNhanVien(LayThongTin()))
                {
                    MessageBox.Show("Thêm nhân viên thành công.");
                    TaiDanhSach();
                }
                else MessageBox.Show("Không thêm được nhân viên.");
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (maNVDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.");
                return;
            }
            try
            {
                if (bllNhanVien.UpdateNhanVien(LayThongTin()))
                {
                    MessageBox.Show("Sửa nhân viên thành công.");
                    TaiDanhSach();
                }
                else MessageBox.Show("Không sửa được nhân viên.");
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (maNVDangChon == "")
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.");
                return;
            }
            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                if (bllNhanVien.DeleteNhanVien(maNVDangChon))
                {
                    MessageBox.Show("Xóa nhân viên thành công.");
                    TaiDanhSach();
                }
                else MessageBox.Show("Không xóa được nhân viên.");
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            TaiDanhSach();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!daLoad)
            {
                MessageBox.Show("Vui lòng bấm Tải lại để tải dữ liệu trước.");
                return;
            }
            try
            {
                HienThiDanhSach(bllNhanVien.SearchNhanVien(txtTimKiem.Text));
            }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (Exception)
            {
                daLoad = false;
                dangCapNhat = true;
                dgvNhanVien.DataSource = null;
                LamMoiForm();
                dangCapNhat = false;
                MessageBox.Show("Không thực hiện được thao tác. Vui lòng kiểm tra kết nối và bấm Tải lại.");
            }
        }

        private void dgvNhanVien_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (maNVDangChon == "")
            {
                dgvNhanVien.ClearSelection();
            }
        }

        private void dgvNhanVien_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string tenCot = dgvNhanVien.Columns[e.ColumnIndex].Name;
            if (tenCot == "GioiTinh")
            {
                e.Value = e.Value is bool giaTriGioiTinh ? (giaTriGioiTinh ? "Nam" : "Nữ") : "Chưa xác định";
                e.FormattingApplied = true;
            }
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!daLoad || dangCapNhat || e.RowIndex < 0) return;
            DataGridViewRow row = dgvNhanVien.Rows[e.RowIndex];
            maNVDangChon = Convert.ToString(row.Cells["MaNV"].Value) ?? "";
            txtMaNV.Text = maNVDangChon;
            txtTenNV.Text = Convert.ToString(row.Cells["TenNV"].Value);
            txtDiaChi.Text = Convert.ToString(row.Cells["DiaChi"].Value);
            txtDienThoai.Text = Convert.ToString(row.Cells["DienThoai"].Value);
            object gt = row.Cells["GioiTinh"].Value;
            rdoNam.Checked = gt is bool nam && nam;
            rdoNu.Checked = gt is bool nu && !nu;
            txtMaNV.ReadOnly = true;
        }

        private void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            using (frmTaiKhoan form = new frmTaiKhoan())
            {
                form.ShowDialog(TopLevelControl ?? this);
            }
        }
    }
}
