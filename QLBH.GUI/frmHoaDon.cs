using System.Data;
using QLBH.BLL;

namespace QLBH.GUI
{
    public partial class frmHoaDon : Form
    {
        private readonly BLLHoaDon bllHoaDon = new();
        private bool duLieuDaSanSang;

        public frmHoaDon()
        {
            InitializeComponent();
        }

        private void frmHoaDon_Load(object? sender, EventArgs e)
        {
            TaiLaiDuLieu();
        }

        private void TaiLaiDuLieu()
        {
            try
            {
                NapBoLoc(cboKhachHang, bllHoaDon.LoadKhachHang(), "MaKH");
                NapBoLoc(cboNhanVien, bllHoaDon.LoadNhanVien(), "MaNV");
                txtTimMaHD.Clear();
                dtpTuNgay.Value = DateTime.Today;
                dtpDenNgay.Value = DateTime.Today;
                dtpTuNgay.Checked = false;
                dtpDenNgay.Checked = false;
                NapDanhSach();
            }
            catch (Exception ex)
            {
                duLieuDaSanSang = false;
                dgvHoaDon.DataSource = null;
                lblSoHoaDon.Text = "Chưa tải được hóa đơn";
                CapNhatTrangThaiNut();
                MessageBox.Show("Không thể tải dữ liệu hóa đơn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void NapBoLoc(ComboBox combo, DataTable duLieu, string cotMa)
        {
            DataRow tatCa = duLieu.NewRow();
            tatCa[cotMa] = string.Empty;
            tatCa["HienThi"] = "Tất cả";
            duLieu.Rows.InsertAt(tatCa, 0);
            combo.DisplayMember = "HienThi";
            combo.ValueMember = cotMa;
            combo.DataSource = duLieu;
            combo.SelectedIndex = 0;
        }

        private string? MaHoaDonDangChon =>
            dgvHoaDon.SelectedRows.Count > 0 &&
            dgvHoaDon.SelectedRows[0].DataBoundItem is DataRowView row
                ? Convert.ToString(row["MaHD"])
                : null;

        private void NapDanhSach(string? maHDCanChon = null)
        {
            DataTable duLieu = bllHoaDon.LoadDanhSachHoaDon(
                txtTimMaHD.Text,
                dtpTuNgay.Checked ? dtpTuNgay.Value.Date : null,
                dtpDenNgay.Checked ? dtpDenNgay.Value.Date : null,
                cboKhachHang.SelectedValue?.ToString(),
                cboNhanVien.SelectedValue?.ToString());

            dgvHoaDon.DataSource = duLieu;
            dgvHoaDon.ClearSelection();
            if (!string.IsNullOrEmpty(maHDCanChon))
            {
                foreach (DataGridViewRow row in dgvHoaDon.Rows)
                {
                    if (row.DataBoundItem is DataRowView data &&
                        string.Equals(Convert.ToString(data["MaHD"]), maHDCanChon,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        dgvHoaDon.CurrentCell = row.Cells[colMaHD.Index];
                        row.Selected = true;
                        break;
                    }
                }
            }

            lblSoHoaDon.Text = $"Tổng số: {duLieu.Rows.Count:N0} hóa đơn";
            duLieuDaSanSang = true;
            CapNhatTrangThaiNut();
        }

        private void CapNhatTrangThaiNut()
        {
            bool daChon = duLieuDaSanSang && MaHoaDonDangChon != null;
            btnThem.Enabled = duLieuDaSanSang;
            btnChiTiet.Enabled = daChon;
            btnSua.Enabled = daChon;
            btnXoa.Enabled = daChon;
        }

        private void dgvHoaDon_SelectionChanged(object? sender, EventArgs e)
        {
            CapNhatTrangThaiNut();
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            try
            {
                NapDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tra cứu hóa đơn: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtTimMaHD_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnTimKiem_Click(sender, e);
            }
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            TaiLaiDuLieu();
        }

        private void MoChiTiet(string? maHD, bool chiXem)
        {
            using var form = new frmChiTietHoaDon(maHD, chiXem);
            form.ShowDialog(TopLevelControl ?? this);
            if (form.DaThayDoiDuLieu)
            {
                try
                {
                    NapDanhSach(form.MaHoaDonHienTai);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Đã lưu hóa đơn, nhưng chưa tải lại được danh sách: " + ex.Message,
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            MoChiTiet(null, false);
        }

        private void btnChiTiet_Click(object? sender, EventArgs e)
        {
            if (MaHoaDonDangChon is string maHD)
                MoChiTiet(maHD, true);
        }

        private void btnSua_Click(object? sender, EventArgs e)
        {
            if (MaHoaDonDangChon is string maHD)
                MoChiTiet(maHD, false);
        }

        private void dgvHoaDon_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvHoaDon.Rows[e.RowIndex].DataBoundItem is DataRowView row)
                MoChiTiet(Convert.ToString(row["MaHD"]), true);
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            string? maHD = MaHoaDonDangChon;
            if (maHD == null)
                return;

            if (MessageBox.Show($"Bạn có chắc muốn xóa hóa đơn {maHD} và phiếu xuất tương ứng?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            btnXoa.Enabled = false;
            try
            {
                bllHoaDon.XoaHoaDon(maHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa hóa đơn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CapNhatTrangThaiNut();
                return;
            }

            MessageBox.Show("Đã xóa hóa đơn và hoàn trả tồn kho.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            try
            {
                NapDanhSach();
            }
            catch (Exception ex)
            {
                duLieuDaSanSang = false;
                CapNhatTrangThaiNut();
                MessageBox.Show("Đã xóa hóa đơn, nhưng chưa tải lại được danh sách: " + ex.Message,
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
