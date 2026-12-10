using System.ComponentModel;
using System.Data;
using System.Globalization;
using QLBH.BLL;
using QLBH.DTO;

namespace QLBH.GUI
{
    public partial class frmChiTietHoaDon : Form
    {
        private readonly BLLHoaDon bllHoaDon = new();
        private readonly BindingList<DTOChiTietHoaDon> chiTiet = new();
        private readonly string? maHDKhoiTao;
        private readonly bool chiXem;
        private string maHDDangChon = string.Empty;
        private bool duLieuDaSanSang;
        private bool dangNapDuLieu = true;
        private bool coThayDoi;

        public bool DaThayDoiDuLieu { get; private set; }
        public string? MaHoaDonHienTai => maHDDangChon.Length == 0 ? null : maHDDangChon;

        public frmChiTietHoaDon() : this(null, false)
        {
        }

        public frmChiTietHoaDon(string? maHD, bool chiXem)
        {
            maHDKhoiTao = maHD;
            this.chiXem = chiXem;
            InitializeComponent();
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.DataSource = chiTiet;

            txtMaHD.TextChanged += DanhDauThayDoi;
            cboKhachHang.SelectedValueChanged += DanhDauThayDoi;
            cboNhanVien.SelectedValueChanged += DanhDauThayDoi;
            dtpNgayHD.ValueChanged += DanhDauThayDoi;
        }

        private void frmChiTietHoaDon_Load(object? sender, EventArgs e)
        {
            CapNhatTrangThaiNut();
            if (chiXem)
            {
                grpSanPham.Visible = false;
                layout.RowStyles[2].Height = 0;
            }

            try
            {
                NapCombo(cboKhachHang, bllHoaDon.LoadKhachHang(), "MaKH");
                NapCombo(cboNhanVien, bllHoaDon.LoadNhanVien(), "MaNV");
                if (!chiXem)
                    NapCombo(cboSanPham, bllHoaDon.LoadSanPham(), "MaSP");

                if (maHDKhoiTao == null)
                    LamTrongForm();
                else
                    HienThiHoaDon(bllHoaDon.LayHoaDon(maHDKhoiTao));

                duLieuDaSanSang = true;
                dangNapDuLieu = false;
                coThayDoi = false;
                CapNhatTrangThaiNut();
            }
            catch (Exception ex)
            {
                duLieuDaSanSang = false;
                MessageBox.Show("Không thể tải chi tiết hóa đơn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private static void NapCombo(ComboBox combo, DataTable table, string ma)
        {
            combo.DisplayMember = "HienThi";
            combo.ValueMember = ma;
            combo.DataSource = table;
            combo.SelectedIndex = -1;
        }

        private void DanhDauThayDoi(object? sender, EventArgs e)
        {
            if (dangNapDuLieu || chiXem || !duLieuDaSanSang)
                return;

            coThayDoi = true;
            CapNhatTrangThaiNut();
        }

        private void cboSanPham_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is DataRowView row && row["DonGia"] != DBNull.Value)
                txtGiaBan.Text = Convert.ToInt32(row["DonGia"]).ToString("N0");
            else
                txtGiaBan.Clear();
        }

        private void btnThemDong_Click(object? sender, EventArgs e)
        {
            if (chiXem || !duLieuDaSanSang || !dgvChiTiet.EndEdit())
                return;

            if (cboSanPham.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo");
                cboSanPham.Focus();
                return;
            }
            if (!int.TryParse(nudSoLuong.Text, NumberStyles.Integer | NumberStyles.AllowThousands,
                CultureInfo.CurrentCulture, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.", "Thông báo");
                nudSoLuong.Focus();
                return;
            }
            if (row["DonGia"] == DBNull.Value)
            {
                MessageBox.Show("Sản phẩm chưa có đơn giá, không thể thêm vào hóa đơn.", "Thông báo");
                return;
            }

            try
            {
                var dong = new DTOChiTietHoaDon
                {
                    MaSP = Convert.ToString(row["MaSP"]) ?? string.Empty,
                    TenSP = Convert.ToString(row["TenSP"]) ?? string.Empty,
                    DVTinh = Convert.ToString(row["DVTinh"]) ?? string.Empty,
                    SoLuong = soLuong,
                    GiaBan = Convert.ToInt32(row["DonGia"])
                };

                int tongTien = BLLHoaDon.TinhTongTien(chiTiet.Append(dong));
                chiTiet.Add(dong);
                HienThiTongTien(tongTien);
                nudSoLuong.Value = 1;
                DanhDauThayDoi(sender, e);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaDong_Click(object? sender, EventArgs e)
        {
            if (chiXem || !duLieuDaSanSang)
                return;

            dgvChiTiet.CancelEdit();
            if (dgvChiTiet.CurrentRow?.DataBoundItem is not DTOChiTietHoaDon dong)
            {
                MessageBox.Show("Vui lòng chọn dòng sản phẩm cần xóa.", "Thông báo");
                return;
            }
            chiTiet.Remove(dong);
            HienThiTongTien(BLLHoaDon.TinhTongTien(chiTiet));
            DanhDauThayDoi(sender, e);
        }

        private void HienThiTongTien(int tongTien)
        {
            lblTongTien.Text = $"Tổng tiền: {tongTien:N0} đồng";
        }

        private void HienThiHoaDon(DTOHoaDon hoaDon)
        {
            dangNapDuLieu = true;
            dgvChiTiet.CancelEdit();
            maHDDangChon = hoaDon.MaHD;
            txtMaHD.Text = hoaDon.MaHD;
            cboKhachHang.SelectedValue = hoaDon.MaKH;
            cboNhanVien.SelectedValue = hoaDon.MaNV;
            dtpNgayHD.Value = hoaDon.NgayHD?.Date ?? DateTime.Today;
            dtpNgayHD.Checked = hoaDon.NgayHD.HasValue;
            cboSanPham.SelectedIndex = -1;
            txtGiaBan.Clear();
            nudSoLuong.Value = 1;
            chiTiet.Clear();
            foreach (var dong in hoaDon.ChiTiet)
                chiTiet.Add(dong);

            HienThiTongTien(hoaDon.ThanhTien);
            dangNapDuLieu = false;
            coThayDoi = false;
            CapNhatTrangThaiNut();
        }

        private void CapNhatTrangThaiNut()
        {
            bool dangSua = maHDDangChon.Length > 0;
            bool duocSua = duLieuDaSanSang && !chiXem;

            lblTieuDe.Text = chiXem ? "CHI TIẾT HÓA ĐƠN" :
                dangSua ? "CẬP NHẬT HÓA ĐƠN" : "LẬP HÓA ĐƠN";
            txtMaHD.ReadOnly = dangSua || chiXem;
            cboKhachHang.Enabled = duocSua;
            cboNhanVien.Enabled = duocSua;
            dtpNgayHD.Enabled = duocSua;
            grpSanPham.Enabled = duocSua;
            dgvChiTiet.ReadOnly = !duocSua;

            btnLuu.Visible = !chiXem && !dangSua;
            btnLuu.Enabled = duocSua && !dangSua;
            btnLamTrong.Visible = !chiXem && !dangSua;
            btnLamTrong.Enabled = duocSua;
            btnCapNhat.Visible = !chiXem && dangSua;
            btnCapNhat.Enabled = duocSua && dangSua;
            btnIn.Visible = dangSua;
            btnIn.Enabled = duLieuDaSanSang && dangSua && !coThayDoi;
            btnThemDong.Enabled = duocSua;
            btnXoaDong.Enabled = duocSua;
        }

        private void LamTrongForm()
        {
            dangNapDuLieu = true;
            dgvChiTiet.CancelEdit();
            maHDDangChon = string.Empty;
            chiTiet.Clear();
            txtMaHD.Clear();
            cboKhachHang.SelectedIndex = -1;
            cboNhanVien.SelectedIndex = -1;
            cboSanPham.SelectedIndex = -1;
            txtGiaBan.Clear();
            nudSoLuong.Value = 1;
            dtpNgayHD.Value = DateTime.Today;
            dtpNgayHD.Checked = true;
            HienThiTongTien(0);
            dangNapDuLieu = false;
            coThayDoi = false;
            CapNhatTrangThaiNut();
            txtMaHD.Focus();
        }

        private void btnLamTrong_Click(object? sender, EventArgs e)
        {
            if (coThayDoi && MessageBox.Show("Bạn có muốn làm trống thông tin đang nhập?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            LamTrongForm();
        }

        private DTOHoaDon LayDuLieuTuForm() => new()
        {
            MaHD = txtMaHD.Text.Trim(),
            MaKH = cboKhachHang.SelectedValue?.ToString() ?? string.Empty,
            MaNV = cboNhanVien.SelectedValue?.ToString() ?? string.Empty,
            NgayHD = dtpNgayHD.Checked ? dtpNgayHD.Value.Date : null,
            ChiTiet = chiTiet.ToList()
        };

        private void LuuThayDoi(bool capNhat)
        {
            if (chiXem || !duLieuDaSanSang || capNhat != (maHDDangChon.Length > 0) ||
                !ValidateChildren() || !dgvChiTiet.EndEdit())
                return;

            DTOHoaDon hoaDon = LayDuLieuTuForm();
            if (capNhat)
                hoaDon.MaHD = maHDDangChon;

            btnLuu.Enabled = false;
            btnCapNhat.Enabled = false;
            try
            {
                if (capNhat)
                    bllHoaDon.CapNhatHoaDon(hoaDon);
                else
                    bllHoaDon.LuuHoaDon(hoaDon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu hóa đơn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CapNhatTrangThaiNut();
                return;
            }

            // Đánh dấu đã lưu ngay sau khi giao dịch thành công, để có thể in
            // và để form danh sách tự tải lại dữ liệu khi đóng cửa sổ này.
            DaThayDoiDuLieu = true;
            dangNapDuLieu = true;
            maHDDangChon = hoaDon.MaHD;
            txtMaHD.Text = hoaDon.MaHD;
            dangNapDuLieu = false;
            coThayDoi = false;
            HienThiTongTien(hoaDon.ThanhTien);
            CapNhatTrangThaiNut();

            MessageBox.Show(capNhat
                ? $"Đã cập nhật hóa đơn {hoaDon.MaHD} và phiếu xuất tương ứng."
                : $"Đã lưu hóa đơn {hoaDon.MaHD} và phiếu xuất kho.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnLuu_Click(object? sender, EventArgs e) => LuuThayDoi(false);
        private void btnCapNhat_Click(object? sender, EventArgs e) => LuuThayDoi(true);

        private void btnIn_Click(object? sender, EventArgs e)
        {
            if (maHDDangChon.Length == 0 || !duLieuDaSanSang || !dgvChiTiet.EndEdit())
                return;

            if (coThayDoi)
            {
                MessageBox.Show("Vui lòng lưu các thay đổi của hóa đơn trước khi in.", "Thông báo");
                return;
            }

            try
            {
                // In dữ liệu đã lưu trong cơ sở dữ liệu, kể cả giá bán tại thời điểm lập hóa đơn.
                InHoaDon.XemTruocVaIn(bllHoaDon.LayHoaDon(maHDDangChon), this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể in hóa đơn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDong_Click(object? sender, EventArgs e) => Close();

        private void frmChiTietHoaDon_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (duLieuDaSanSang && !chiXem && (coThayDoi || dgvChiTiet.IsCurrentCellDirty) &&
                MessageBox.Show("Hóa đơn có thay đổi chưa lưu. Bạn có muốn đóng cửa sổ?",
                    "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                e.Cancel = true;
        }

        private void dgvChiTiet_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (dangNapDuLieu || chiXem || e.RowIndex < 0 || e.ColumnIndex != colSoLuong.Index)
                return;

            try
            {
                if (!int.TryParse(Convert.ToString(e.FormattedValue),
                    NumberStyles.Integer | NumberStyles.AllowThousands,
                    CultureInfo.CurrentCulture, out int soLuong) || soLuong <= 0)
                    throw new ArgumentException("Số lượng phải là số nguyên lớn hơn 0.");

                if (dgvChiTiet.Rows[e.RowIndex].DataBoundItem is not DTOChiTietHoaDon dongDangSua)
                    return;

                BLLHoaDon.TinhTongTien(chiTiet.Select(dong => new DTOChiTietHoaDon
                {
                    MaSP = dong.MaSP,
                    SoLuong = ReferenceEquals(dong, dongDangSua) ? soLuong : dong.SoLuong,
                    GiaBan = dong.GiaBan
                }));
                dgvChiTiet.Rows[e.RowIndex].ErrorText = string.Empty;
            }
            catch (ArgumentException ex)
            {
                e.Cancel = true;
                dgvChiTiet.Rows[e.RowIndex].ErrorText = ex.Message;
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvChiTiet_CellParsing(object? sender, DataGridViewCellParsingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colSoLuong.Index &&
                int.TryParse(Convert.ToString(e.Value),
                    NumberStyles.Integer | NumberStyles.AllowThousands,
                    CultureInfo.CurrentCulture, out int soLuong))
            {
                e.Value = soLuong;
                e.ParsingApplied = true;
            }
        }

        private void dgvChiTiet_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (dangNapDuLieu || chiXem || e.RowIndex < 0)
                return;

            dgvChiTiet.Rows[e.RowIndex].ErrorText = string.Empty;
            dgvChiTiet.InvalidateRow(e.RowIndex);
            HienThiTongTien(BLLHoaDon.TinhTongTien(chiTiet));
            DanhDauThayDoi(sender, e);
        }

        private void dgvChiTiet_DataError(object? sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
            e.Cancel = true;
            MessageBox.Show("Số lượng hoặc dữ liệu chi tiết hóa đơn không hợp lệ.",
                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
