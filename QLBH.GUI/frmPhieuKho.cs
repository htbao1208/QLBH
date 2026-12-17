using System.ComponentModel;
using System.Data;
using System.Drawing.Printing;
using System.Globalization;
using QLBH.BLL;
using QLBH.DTO;

namespace QLBH.GUI
{
    public partial class frmPhieuKho : Form
    {
        private readonly BLLPhieuKho bllPhieuKho = new();
        private readonly BindingList<DTOChiTietPhieuKho> chiTiet = new();
        private int idDangChon;
        private bool duLieuDaSanSang;
        private bool ganHoaDon;
        private DTOPhieuKho? phieuDangIn;
        private (string TenCuaHang, string DiaChi, string DienThoai) thongTinCuaHangDangIn;

        public frmPhieuKho()
        {
            InitializeComponent();
            dgvChiTiet.AutoGenerateColumns = false;
            dgvChiTiet.DataSource = chiTiet;
        }

        private void frmPhieuKho_Load(object? sender, EventArgs e)
        {
            try
            {
                var nhanVien = bllPhieuKho.LoadNhanVien();
                cboNhanVien.DisplayMember = "HienThi";
                cboNhanVien.ValueMember = "MaNV";
                cboNhanVien.DataSource = nhanVien;
                cboNhanVien.SelectedIndex = -1;

                TaiSanPham();

                cboLocLoai.Items.AddRange(new object[] { "Tất cả", "Nhập kho", "Xuất kho" });
                cboLocLoai.SelectedIndex = 0;

                TaiDanhSachPhieu();
                duLieuDaSanSang = true;
                LamTrongForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải dữ liệu phiếu kho: " + ex.Message
                    + "\nVui lòng kiểm tra kết nối và mở lại form.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiSanPham()
        {
            cboSanPham.DisplayMember = "HienThi";
            cboSanPham.ValueMember = "MaSP";
            cboSanPham.DataSource = bllPhieuKho.LoadSanPhamTonKho();
            cboSanPham.SelectedIndex = -1;
        }

        private void TaiLaiSauKhiGhi(int id = 0)
        {
            LamTrongForm();
            cboLocLoai.SelectedIndex = 0;
            dtpTuNgay.Checked = dtpDenNgay.Checked = false;
            txtTimKiem.Clear();
            try
            {
                TaiSanPham();
                TaiDanhSachPhieu();
                if (id > 0)
                {
                    cboDanhSachPhieu.SelectedValue = id;
                    HienThiPhieu(id);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã ghi dữ liệu. Vui lòng mở lại màn hình để tải phiếu và tồn kho. " + ex.Message, "Thông báo");
            }
        }

        private void TaiDanhSachPhieu(string? loai = null, DateTime? tuNgay = null, DateTime? denNgay = null, string? tuKhoa = null)
        {
            var bang = bllPhieuKho.TimKiemPhieuKho(loai, tuNgay, denNgay, tuKhoa);
            cboDanhSachPhieu.DisplayMember = "HienThi";
            cboDanhSachPhieu.ValueMember = "Id";
            cboDanhSachPhieu.DataSource = bang;
            cboDanhSachPhieu.SelectedIndex = -1;
        }

        private void btnTimKiem_Click(object? sender, EventArgs e)
        {
            string? loai = cboLocLoai.SelectedIndex switch { 1 => "N", 2 => "X", _ => null };
            DateTime? tuNgay = dtpTuNgay.Checked ? dtpTuNgay.Value.Date : null;
            DateTime? denNgay = dtpDenNgay.Checked ? dtpDenNgay.Value.Date : null;
            string? tuKhoa = string.IsNullOrWhiteSpace(txtTimKiem.Text) ? null : txtTimKiem.Text.Trim();
            try
            {
                TaiDanhSachPhieu(loai, tuNgay, denNgay, tuKhoa);
                if (idDangChon > 0) LamTrongForm();
                cboDanhSachPhieu.DroppedDown = cboDanhSachPhieu.Items.Count > 0;
                if (cboDanhSachPhieu.Items.Count == 0)
                    MessageBox.Show("Không tìm thấy phiếu phù hợp.", "Tìm kiếm");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tìm kiếm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboDanhSachPhieu_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            if (cboDanhSachPhieu.SelectedValue is not int id) return;
            try
            {
                HienThiPhieu(id);
            }
            catch (Exception ex)
            {
                LamTrongForm();
                MessageBox.Show("Không thể tải phiếu kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiPhieu(int id)
        {
            var p = bllPhieuKho.LayPhieuKho(id);
            idDangChon = id;
            GanNoiDungPhieu(p);
        }

        private void GanNoiDungPhieu(DTOPhieuKho p)
        {
            ganHoaDon = p.MaHD != null;
            rbNhapKho.Checked = p.Loai == "N";
            rbXuatKho.Checked = p.Loai == "X";
            cboHoaDon.Items.Clear();
            if (p.MaHD != null)
            {
                cboHoaDon.Items.Add(p.MaHD);
                cboHoaDon.SelectedIndex = 0;
            }
            dtpNgay.Value = p.Ngay.Date;
            cboNhanVien.SelectedValue = p.MaNV;
            txtGhiChu.Text = p.GhiChu;
            cboSanPham.SelectedIndex = -1;
            lblTonKhoGiaTri.Text = "--";
            txtDonGia.Clear();
            nudSoLuong.Value = 1;
            chiTiet.Clear();
            foreach (var dong in p.ChiTiet) chiTiet.Add(dong);
            txtMaPhieu.Text = p.MaPhieuHienThi;
            CapNhatTongTien();
            CapNhatTrangThaiNut();
        }

        private void cboSanPham_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is DataRowView row)
            {
                txtDonGia.Text = row["DonGia"].ToString();
                lblTonKhoGiaTri.Text = Convert.ToInt64(row["TonKho"]).ToString("N0");
            }
            else
            {
                txtDonGia.Clear();
                lblTonKhoGiaTri.Text = "--";
            }
        }

        private void btnThemDong_Click(object? sender, EventArgs e)
        {
            if (cboSanPham.SelectedItem is not DataRowView row)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.", "Thông báo");
                cboSanPham.Focus();
                return;
            }
            if (!int.TryParse(txtDonGia.Text, NumberStyles.Integer | NumberStyles.AllowThousands,
                CultureInfo.CurrentCulture, out int donGia) || donGia < 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ.", "Thông báo");
                txtDonGia.Focus();
                return;
            }
            int soLuong = (int)nudSoLuong.Value;
            if (soLuong <= 0)
            {
                MessageBox.Show("Số lượng phải là số nguyên lớn hơn 0.", "Thông báo");
                nudSoLuong.Focus();
                return;
            }

            try
            {
                var dong = new DTOChiTietPhieuKho
                {
                    MaSP = Convert.ToString(row["MaSP"]) ?? string.Empty,
                    TenSP = Convert.ToString(row["TenSP"]) ?? string.Empty,
                    DVTinh = Convert.ToString(row["DVTinh"]) ?? string.Empty,
                    SoLuong = soLuong,
                    DonGia = donGia
                };
                // Kiểm tra trùng dòng và giới hạn tiền trước khi thay đổi bảng chi tiết.
                int tongTienNeuThem = BLLPhieuKho.TinhTongTien(chiTiet.Append(dong));
                chiTiet.Add(dong);
                lblTongTien.Text = $"Tổng tiền: {tongTienNeuThem:N0} đồng";
                nudSoLuong.Value = 1;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoaDong_Click(object? sender, EventArgs e)
        {
            if (dgvChiTiet.CurrentRow?.DataBoundItem is not DTOChiTietPhieuKho dong)
            {
                MessageBox.Show("Vui lòng chọn dòng sản phẩm cần xóa.", "Thông báo");
                return;
            }
            chiTiet.Remove(dong);
            CapNhatTongTien();
        }

        private void dgvChiTiet_CellValidating(object? sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvChiTiet.IsCurrentCellInEditMode) return;
            if (e.ColumnIndex != colSoLuong.Index && e.ColumnIndex != colDonGia.Index) return;
            try
            {
                bool laCotSoLuong = e.ColumnIndex == colSoLuong.Index;
                if (!int.TryParse(Convert.ToString(e.FormattedValue), NumberStyles.Integer | NumberStyles.AllowThousands,
                    CultureInfo.CurrentCulture, out int giaTri) || giaTri < 0 || (laCotSoLuong && giaTri == 0))
                    throw new ArgumentException(laCotSoLuong
                        ? "Số lượng phải là số nguyên lớn hơn 0."
                        : "Đơn giá không được âm.");
                if (dgvChiTiet.Rows[e.RowIndex].DataBoundItem is not DTOChiTietPhieuKho dongDangSua) return;
                BLLPhieuKho.TinhTongTien(chiTiet.Select(dong => new DTOChiTietPhieuKho
                {
                    MaSP = dong.MaSP,
                    SoLuong = ReferenceEquals(dong, dongDangSua) && laCotSoLuong ? giaTri : dong.SoLuong,
                    DonGia = ReferenceEquals(dong, dongDangSua) && !laCotSoLuong ? giaTri : dong.DonGia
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

        private void dgvChiTiet_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            dgvChiTiet.Rows[e.RowIndex].ErrorText = string.Empty;
            dgvChiTiet.InvalidateRow(e.RowIndex);
            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            try
            {
                lblTongTien.Text = $"Tổng tiền: {BLLPhieuKho.TinhTongTien(chiTiet):N0} đồng";
            }
            catch (ArgumentException)
            {
                lblTongTien.Text = "Tổng tiền: 0 đồng";
            }
        }

        private void LamTrongForm()
        {
            idDangChon = 0;
            cboDanhSachPhieu.SelectedIndex = -1;
            GanNoiDungPhieu(new DTOPhieuKho());
            cboNhanVien.Focus();
        }

        private void CapNhatTrangThaiNut()
        {
            bool daLuu = idDangChon > 0;
            bool chiXem = ganHoaDon || rbXuatKho.Checked;
            grpSanPham.Enabled = !chiXem;
            dgvChiTiet.ReadOnly = chiXem;
            if (!chiXem)
                colMaSP.ReadOnly = colTenSP.ReadOnly = colDVTinh.ReadOnly = colThanhTien.ReadOnly = true;
            dtpNgay.Enabled = cboNhanVien.Enabled = !chiXem;
            txtGhiChu.ReadOnly = chiXem;
            lblTieuDe.Text = ganHoaDon ? "Phiếu xuất theo hóa đơn • Chỉ xem và in"
                : daLuu ? "QUẢN LÝ NHẬP / XUẤT HÀNG" : "Phiếu nhập kho • Phiếu xuất tự tạo khi lưu hóa đơn";
            btnLuu.Enabled = duLieuDaSanSang && !daLuu && !chiXem;
            btnCapNhat.Enabled = duLieuDaSanSang && daLuu && !chiXem;
            btnXoaPhieu.Enabled = duLieuDaSanSang && daLuu && !ganHoaDon;
            btnInPhieu.Enabled = duLieuDaSanSang && daLuu;
        }

        private void btnLamTrong_Click(object? sender, EventArgs e) => LamTrongForm();

        private DTOPhieuKho LayDuLieuTuForm() => new()
        {
            Loai = "N",
            Ngay = dtpNgay.Value.Date,
            MaHD = null,
            MaNV = cboNhanVien.SelectedValue?.ToString() ?? string.Empty,
            GhiChu = txtGhiChu.Text.Trim(),
            ChiTiet = chiTiet.ToList()
        };

        private void btnLuu_Click(object? sender, EventArgs e)
        {
            if (idDangChon > 0 || ganHoaDon || rbXuatKho.Checked || !dgvChiTiet.EndEdit()) return;
            var phieu = LayDuLieuTuForm();
            btnLuu.Enabled = false;
            try
            {
                phieu.Id = bllPhieuKho.LuuPhieuKho(phieu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể lưu phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                CapNhatTrangThaiNut();
            }
            MessageBox.Show($"Đã lưu phiếu kho và {phieu.ChiTiet.Count} dòng chi tiết.",
                "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            TaiLaiSauKhiGhi(phieu.Id);
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (idDangChon == 0 || ganHoaDon || rbXuatKho.Checked || !dgvChiTiet.EndEdit()) return;
            var phieu = LayDuLieuTuForm();
            phieu.Id = idDangChon;
            btnCapNhat.Enabled = false;
            try
            {
                bllPhieuKho.CapNhatPhieuKho(phieu);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể cập nhật phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                CapNhatTrangThaiNut();
            }
            MessageBox.Show("Đã cập nhật phiếu kho.", "Thành công");
            TaiLaiSauKhiGhi(phieu.Id);
        }

        private void btnXoaPhieu_Click(object? sender, EventArgs e)
        {
            if (idDangChon == 0 || ganHoaDon) return;
            if (MessageBox.Show("Bạn có chắc muốn xóa phiếu kho này và toàn bộ chi tiết?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            btnXoaPhieu.Enabled = false;
            try
            {
                bllPhieuKho.XoaPhieuKho(idDangChon);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                CapNhatTrangThaiNut();
            }
            MessageBox.Show("Đã xóa phiếu kho.", "Thành công");
            TaiLaiSauKhiGhi();
        }

        private void btnInPhieu_Click(object? sender, EventArgs e)
        {
            if (idDangChon == 0) return;
            try
            {
                phieuDangIn = bllPhieuKho.LayPhieuKho(idDangChon);
                thongTinCuaHangDangIn = bllPhieuKho.LayThongTinCuaHang();
                using var inPhieu = new PrintDocument();
                inPhieu.PrintPage += InPhieu_PrintPage;
                using var xem = new PrintPreviewDialog { Document = inPhieu, Width = 900, Height = 700 };
                xem.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể in phiếu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Dùng PrintDocument có sẵn của .NET thay vì ReportViewer/RDLC vì chưa kiểm tra được
        // gói NuGet ReportViewer có tương thích bản .NET đang dùng hay không trong lúc viết bài này.
        // Cùng 1 hàm vẽ nhưng tiêu đề và dòng hóa đơn liên quan thay đổi theo Loai, nên 1 phiếu in
        // vẫn đóng vai trò là 2 mẫu (nhập/xuất) chuyển đổi linh động như yêu cầu.
        private void InPhieu_PrintPage(object? sender, PrintPageEventArgs e)
        {
            if (phieuDangIn == null || e.Graphics == null) return;
            var g = e.Graphics;
            using var fontTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fontThuong = new Font("Segoe UI", 10);
            using var fontDam = new Font("Segoe UI", 10, FontStyle.Bold);
            float x = 60, y = 60;
            string tenLoaiPhieu = phieuDangIn.Loai == "N" ? "PHIẾU NHẬP KHO" : "PHIẾU XUẤT KHO";

            g.DrawString(thongTinCuaHangDangIn.TenCuaHang, fontDam, Brushes.Black, x, y); y += 22;
            g.DrawString(thongTinCuaHangDangIn.DiaChi, fontThuong, Brushes.Black, x, y); y += 18;
            g.DrawString("ĐT: " + thongTinCuaHangDangIn.DienThoai, fontThuong, Brushes.Black, x, y); y += 36;

            g.DrawString(tenLoaiPhieu, fontTieuDe, Brushes.Black, x, y); y += 32;
            g.DrawString("Mã phiếu: " + phieuDangIn.MaPhieuHienThi, fontThuong, Brushes.Black, x, y); y += 20;
            g.DrawString("Ngày lập: " + phieuDangIn.Ngay.ToString("dd/MM/yyyy"), fontThuong, Brushes.Black, x, y); y += 20;
            g.DrawString("Nhân viên thực hiện: " + phieuDangIn.MaNV, fontThuong, Brushes.Black, x, y); y += 20;
            if (phieuDangIn.Loai == "X")
            {
                g.DrawString("Hóa đơn liên quan: " + phieuDangIn.MaHD, fontThuong, Brushes.Black, x, y); y += 20;
            }
            g.DrawString("Ghi chú: " + phieuDangIn.GhiChu, fontThuong, Brushes.Black, x, y); y += 30;

            float colMa = x, colTen = x + 90, colDvt = x + 300, colSl = x + 380, colDg = x + 450, colTt = x + 560;
            g.DrawString("Mã SP", fontDam, Brushes.Black, colMa, y);
            g.DrawString("Tên sản phẩm", fontDam, Brushes.Black, colTen, y);
            g.DrawString("ĐVT", fontDam, Brushes.Black, colDvt, y);
            g.DrawString("SL", fontDam, Brushes.Black, colSl, y);
            g.DrawString("Đơn giá", fontDam, Brushes.Black, colDg, y);
            g.DrawString("Thành tiền", fontDam, Brushes.Black, colTt, y);
            y += 22;

            foreach (var dong in phieuDangIn.ChiTiet)
            {
                g.DrawString(dong.MaSP, fontThuong, Brushes.Black, colMa, y);
                g.DrawString(dong.TenSP, fontThuong, Brushes.Black, colTen, y);
                g.DrawString(dong.DVTinh, fontThuong, Brushes.Black, colDvt, y);
                g.DrawString(dong.SoLuong.ToString("N0"), fontThuong, Brushes.Black, colSl, y);
                g.DrawString(dong.DonGia.ToString("N0"), fontThuong, Brushes.Black, colDg, y);
                g.DrawString(dong.ThanhTien.ToString("N0"), fontThuong, Brushes.Black, colTt, y);
                y += 20;
            }

            y += 10;
            g.DrawString("Tổng tiền: " + phieuDangIn.TongTien.ToString("N0") + " đồng", fontDam, Brushes.Black, colDg - 50, y);
            y += 60;
            g.DrawString("Người lập phiếu", fontDam, Brushes.Black, x + 40, y);
            g.DrawString("Người giao / nhận hàng", fontDam, Brushes.Black, x + 400, y);

            e.HasMorePages = false;
        }

        #region Mã gốc của Huy đã ngừng sử dụng
        // Nhánh Thoa tạo phiếu xuất khi lưu hóa đơn. Giữ lại các đoạn cũ để đối chiếu.
        // private string? maHDHienTaiDangSua;

        //         var sanPham = bllPhieuKho.LoadSanPhamTonKho();
        //         cboSanPham.DisplayMember = "HienThi";
        //         cboSanPham.ValueMember = "MaSP";
        //         cboSanPham.DataSource = sanPham;
        //         cboSanPham.SelectedIndex = -1;

        // private void HienThiPhieu(int id)
        // {
        //     var p = bllPhieuKho.LayPhieuKho(id);
        //     idDangChon = 0;
        //     maHDHienTaiDangSua = p.MaHD;
        //     rbNhapKho.Checked = p.Loai == "N";
        //     rbXuatKho.Checked = p.Loai == "X";
        //     dtpNgay.Value = p.Ngay.Date;
        //     cboNhanVien.SelectedValue = p.MaNV;
        //     if (p.Loai == "X")
        //         cboHoaDon.SelectedValue = p.MaHD;
        //     txtGhiChu.Text = p.GhiChu;
        //     cboSanPham.SelectedIndex = -1;
        //     lblTonKhoGiaTri.Text = "--";
        //     txtDonGia.Clear();
        //     nudSoLuong.Value = 1;
        //     chiTiet.Clear();
        //     foreach (var dong in p.ChiTiet) chiTiet.Add(dong);
        //     txtMaPhieu.Text = p.MaPhieuHienThi;
        //     idDangChon = id;
        //     CapNhatTongTien();
        //     CapNhatTrangThaiNut();
        // }
        //
        // private void rbLoaiPhieu_CheckedChanged(object? sender, EventArgs e)
        // {
        //     bool laXuat = rbXuatKho.Checked;
        //     lblHoaDon.Enabled = laXuat;
        //     cboHoaDon.Enabled = laXuat;
        //     if (laXuat)
        //         TaiDanhSachHoaDonKhaDung();
        //     else
        //         cboHoaDon.DataSource = null;
        // }
        //
        // private void TaiDanhSachHoaDonKhaDung()
        // {
        //     try
        //     {
        //         var bang = bllPhieuKho.LoadHoaDonKhaDung(maHDHienTaiDangSua);
        //         cboHoaDon.DisplayMember = "HienThi";
        //         cboHoaDon.ValueMember = "MaHD";
        //         cboHoaDon.DataSource = bang;
        //         cboHoaDon.SelectedIndex = -1;
        //     }
        //     catch (Exception ex)
        //     {
        //         MessageBox.Show("Không thể tải danh sách hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //     }
        // }
        //
        // private void dtpNgay_ValueChanged(object? sender, EventArgs e)
        // {
        // }

        //     if (cboSanPham.SelectedItem is DataRowView row && row["DonGia"] != DBNull.Value)
        //     {
        //         txtDonGia.Text = Convert.ToInt32(row["DonGia"]).ToString();
        //         lblTonKhoGiaTri.Text = Convert.ToInt32(row["TonKho"]).ToString("N0");

        //         if (rbXuatKho.Checked)
        //         {
        //             int tonHienTai = row["TonKho"] == DBNull.Value ? 0 : Convert.ToInt32(row["TonKho"]);
        //             if (soLuong > tonHienTai)
        //                 throw new ArgumentException($"Sản phẩm {dong.MaSP} chỉ còn tồn {tonHienTai}, không đủ để xuất {soLuong}.");
        //         }

        //     if (e.RowIndex < 0) return;

        //         if (rbXuatKho.Checked && laCotSoLuong)
        //         {
        //             int tonHienTai = bllPhieuKho.LayTonKho(dongDangSua.MaSP);
        //             if (giaTri > tonHienTai)
        //                 throw new ArgumentException($"Tồn kho hiện có {tonHienTai}, có thể không đủ để xuất {giaTri}. Vui lòng kiểm tra lại khi lưu.");
        //         }

        // private void LamTrongForm()
        // {
        //     idDangChon = 0;
        //     maHDHienTaiDangSua = null;
        //     cboDanhSachPhieu.SelectedIndex = -1;
        //     rbNhapKho.Checked = true;
        //     dtpNgay.Value = DateTime.Today;
        //     cboNhanVien.SelectedIndex = -1;
        //     txtGhiChu.Clear();
        //     cboSanPham.SelectedIndex = -1;
        //     lblTonKhoGiaTri.Text = "--";
        //     txtDonGia.Clear();
        //     nudSoLuong.Value = 1;
        //     chiTiet.Clear();
        //     txtMaPhieu.Text = "(Sẽ có mã sau khi lưu)";
        //     CapNhatTongTien();
        //     CapNhatTrangThaiNut();
        //     cboNhanVien.Focus();
        // }
        //
        // private void CapNhatTrangThaiNut()
        // {
        //     bool dangSua = idDangChon > 0;
        //     btnLuu.Enabled = duLieuDaSanSang && !dangSua;
        //     btnCapNhat.Enabled = duLieuDaSanSang && dangSua;
        //     btnXoaPhieu.Enabled = duLieuDaSanSang && dangSua;
        //     btnInPhieu.Enabled = duLieuDaSanSang && dangSua;
        // }
        //
        // private void btnLamTrong_Click(object? sender, EventArgs e) => LamTrongForm();
        //
        // private DTOPhieuKho LayDuLieuTuForm() => new()
        // {
        //     Loai = rbXuatKho.Checked ? "X" : "N",
        //     Ngay = dtpNgay.Value.Date,
        //     MaHD = rbXuatKho.Checked ? cboHoaDon.SelectedValue?.ToString() : null,
        //     MaNV = cboNhanVien.SelectedValue?.ToString() ?? string.Empty,
        //     GhiChu = txtGhiChu.Text.Trim(),
        //     ChiTiet = chiTiet.ToList()
        // };

        //     if (idDangChon > 0) return;

        //         bllPhieuKho.LuuPhieuKho(phieu);

        //     LamTrongForm();
        //     TaiDanhSachPhieu();

        //     if (idDangChon == 0) return;

        //     TaiDanhSachPhieu();

        //     if (idDangChon == 0) return;

        //     LamTrongForm();
        //     TaiDanhSachPhieu();

        //         var inPhieu = new PrintDocument();

        //     var fontTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
        //     var fontThuong = new Font("Segoe UI", 10);
        //     var fontDam = new Font("Segoe UI", 10, FontStyle.Bold);
        #endregion
    }
}
