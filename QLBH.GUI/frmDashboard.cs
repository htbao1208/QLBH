using System.Data;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using Microsoft.Reporting.WinForms;
using QLBH.BLL;
using QLBH.DTO;

namespace QLBH.GUI
{
    public partial class frmDashboard : Form
    {
        private readonly BLLHoaDon bllHoaDon = new();
        private readonly BLLKhachHang bllKhachHang = new();

        private readonly List<DTOHoaDon> danhSachHoaDon = new();
        private readonly Dictionary<string, string> tenKhachHangTheoMa = new(StringComparer.OrdinalIgnoreCase);

        private List<DiemDoanhThuNgay> duLieuDoanhThuNgay = new();
        private List<DiemTopSanPham> duLieuTopSanPham = new();
        private readonly List<RectangleF> vungCotDoanhThu = new();
        private int chiSoCotDangDiChuot = -1;

        public frmDashboard()
        {
            InitializeComponent();
            cboLoaiBaoCao.SelectedIndex = 0;
            cboLoaiBaoCao.SelectedIndexChanged += cboLoaiBaoCao_SelectedIndexChanged;

            dgvHoaDonGanDay.AutoGenerateColumns = false;
            dgvKhachHangTiemNang.AutoGenerateColumns = false;

            BatDoubleBuffer(picBieuDoDoanhThu);
            BatDoubleBuffer(picBieuDoTopSP);
        }

        private void frmDashboard_Load(object? sender, EventArgs e)
        {
            CauHinhBang(dgvHoaDonGanDay);
            CauHinhBang(dgvKhachHangTiemNang);

            dtpDenNgay.Value = DateTime.Today;
            dtpTuNgay.Value = DateTime.Today.AddDays(-29);

            daTaiHoaDon = TaiDuLieuDashboard(tuDongDieuChinhKhoangNgay: true);
            ApDungBoLoc();
        }

        private void btnLoc_Click(object? sender, EventArgs e)
        {
            if (KhoangNgayHopLe()) HienThiTheoLuaChon(true);
        }

        private bool KhoangNgayHopLe()
        {
            if (dtpTuNgay.Value.Date > dtpDenNgay.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.",
                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpTuNgay.Focus();
                return false;
            }
            return true;
        }

        private readonly BLLBaoCao bllBaoCao = new();
        private bool daTaiHoaDon;

        private void cboLoaiBaoCao_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboLoaiBaoCao.SelectedIndex < 0) return;
            if (cboLoaiBaoCao.SelectedIndex > 0 && !KhoangNgayHopLe())
            {
                cboLoaiBaoCao.SelectedIndex = 0;
                return;
            }
            HienThiTheoLuaChon(false);
        }

        private void HienThiTheoLuaChon(bool taiLai)
        {
            var loai = (LoaiBaoCao)cboLoaiBaoCao.SelectedIndex;
            AutoScrollPosition = Point.Empty;
            if (loai == LoaiBaoCao.TongQuan)
            {
                HienTongQuan(true);
                if (taiLai)
                    daTaiHoaDon = TaiDuLieuDashboard(tuDongDieuChinhKhoangNgay: false);
                ApDungBoLoc();
                return;
            }

            try
            {
                UseWaitCursor = true;
                if (loai != LoaiBaoCao.NhapXuatTon && (taiLai || !daTaiHoaDon))
                {
                    daTaiHoaDon = TaiDuLieuDashboard(tuDongDieuChinhKhoangNgay: false);
                    if (!daTaiHoaDon)
                    {
                        cboLoaiBaoCao.SelectedIndex = 0;
                        return;
                    }
                }

                string ten = danhSachHoaDon.FirstOrDefault()?.TenCuaHang
                    ?? new BLLPhieuKho().LayThongTinCuaHang().TenCuaHang;
                var bc = bllBaoCao.LapBaoCao(loai, dtpTuNgay.Value, dtpDenNgay.Value,
                    LayHoaDonTrongKy(), ten);

                HienTongQuan(false);
                XemBaoCao(bc);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không thể xem báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cboLoaiBaoCao.SelectedIndex = 0;
            }
            finally
            {
                UseWaitCursor = false;
            }
        }

        private void XemBaoCao(DTOBaoCao bc)
        {
            reportViewer1.Reset();
            reportViewer1.ProcessingMode = ProcessingMode.Local;
            // Mỗi loại báo cáo có một mẫu RDLC cùng tên trong thư mục Reports.
            reportViewer1.LocalReport.ReportEmbeddedResource = $"QLBH.GUI.Reports.{bc.Loai}.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(new ReportDataSource("DataSetBaoCao", bc.DuLieu));
            reportViewer1.LocalReport.SetParameters(new ReportParameter[]
            {
                new ReportParameter("pTenCuaHang", bc.TenCuaHang),
                new ReportParameter("pTuNgay", bc.TuNgay.ToString("dd/MM/yyyy")),
                new ReportParameter("pDenNgay", bc.DenNgay.ToString("dd/MM/yyyy"))
            });
            reportViewer1.RefreshReport();
        }

        private void HienTongQuan(bool hien)
        {
            reportViewer1.Visible = !hien;
            if (hien && reportViewer1.LocalReport.ReportEmbeddedResource != null)
                reportViewer1.Reset();
            lblTieuDe.Text = hien ? "TỔNG QUAN BÁN HÀNG" : "BÁO CÁO";
            foreach (var panel in new[] { pnlKpiDoanhThu, pnlKpiHoaDon, pnlKpiSanPham, pnlKpiKhachHang,
                pnlBieuDoDoanhThu, pnlBieuDoTopSP, pnlHoaDonGanDay, pnlKhachHangTiemNang })
                panel.Visible = hien;
        }

        private bool TaiDuLieuDashboard(bool tuDongDieuChinhKhoangNgay)
        {
            try
            {
                danhSachHoaDon.Clear();
                tenKhachHangTheoMa.Clear();

                DataTable dtKhachHang = bllKhachHang.loadKhachHang();
                foreach (DataRow row in dtKhachHang.Rows)
                {
                    string maKH = Convert.ToString(row["MaKH"])?.Trim() ?? string.Empty;
                    string tenKH = Convert.ToString(row["TenKH"])?.Trim() ?? string.Empty;
                    if (maKH.Length > 0)
                        tenKhachHangTheoMa[maKH] = tenKH.Length > 0 ? tenKH : maKH;
                }

                DataTable dtHoaDon = bllHoaDon.LoadDanhSachHoaDon();
                foreach (DataRow row in dtHoaDon.Rows)
                {
                    string maHD = Convert.ToString(row["MaHD"])?.Trim() ?? string.Empty;
                    if (maHD.Length == 0)
                        continue;

                    DTOHoaDon hoaDon = bllHoaDon.LayHoaDon(maHD);
                    danhSachHoaDon.Add(hoaDon);
                }

                if (tuDongDieuChinhKhoangNgay && danhSachHoaDon.Count > 0)
                {
                    DateTime ngayCuNhat = danhSachHoaDon.Min(hd => hd.NgayHD.Date);
                    DateTime ngayMoiNhat = danhSachHoaDon.Max(hd => hd.NgayHD.Date);

                    if (ngayMoiNhat < dtpTuNgay.Value.Date || ngayCuNhat > dtpDenNgay.Value.Date)
                    {
                        dtpDenNgay.Value = ngayMoiNhat;
                        DateTime macDinhTuNgay = ngayMoiNhat.AddDays(-29);
                        dtpTuNgay.Value = ngayCuNhat > macDinhTuNgay ? ngayCuNhat : macDinhTuNgay;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                danhSachHoaDon.Clear();
                MessageBox.Show("Không thể tải dữ liệu tổng quan: " + ex.Message
                    + "\nVui lòng kiểm tra kết nối cơ sở dữ liệu.",
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private List<DTOHoaDon> LayHoaDonTrongKy()
        {
            DateTime tuNgay = dtpTuNgay.Value.Date;
            DateTime denNgay = dtpDenNgay.Value.Date;

            return danhSachHoaDon
                .Where(hd => hd.NgayHD.Date >= tuNgay && hd.NgayHD.Date <= denNgay)
                .OrderByDescending(hd => hd.NgayHD)
                .ThenByDescending(hd => hd.MaHD, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private void ApDungBoLoc()
        {
            var hoaDonTrongKy = LayHoaDonTrongKy();

            // 1. Cập nhật 4 thẻ KPI
            decimal tongDoanhThu = hoaDonTrongKy.Sum(hd => (decimal)hd.ThanhTien);
            int tongSoHoaDon = hoaDonTrongKy.Count;
            int tongSanPhamDaBan = hoaDonTrongKy.Sum(hd => hd.ChiTiet.Sum(ct => ct.SoLuong));
            int soKhachMuaHang = hoaDonTrongKy
                .Select(hd => hd.MaKH.Trim())
                .Where(ma => ma.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();

            int tongKhachHeThong = tenKhachHangTheoMa.Count > 0
                ? tenKhachHangTheoMa.Count
                : danhSachHoaDon.Select(hd => hd.MaKH.Trim())
                    .Where(ma => ma.Length > 0)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Count();

            lblGiaTriDoanhThu.Text = DinhDangTienRutGon(tongDoanhThu) + " đ";
            lblGhiChuDoanhThu.Text = $"TB {(tongSoHoaDon > 0 ? DinhDangTienRutGon(tongDoanhThu / tongSoHoaDon) : "0")} đ/đơn";

            lblGiaTriHoaDon.Text = tongSoHoaDon.ToString("N0");
            lblGhiChuHoaDon.Text = $"Tổng hệ thống: {danhSachHoaDon.Count:N0} đơn";

            lblGiaTriSanPham.Text = tongSanPhamDaBan.ToString("N0");
            lblGhiChuSanPham.Text = "Tổng số lượng sản phẩm bán ra";

            lblGiaTriKhachHang.Text = tongKhachHeThong.ToString("N0");
            lblGhiChuKhachHang.Text = $"{soKhachMuaHang:N0} khách phát sinh đơn";

            // 2. Dữ liệu biểu đồ doanh thu theo ngày
            duLieuDoanhThuNgay = hoaDonTrongKy
                .GroupBy(hd => hd.NgayHD.Date)
                .OrderBy(g => g.Key)
                .Select(g => new DiemDoanhThuNgay
                {
                    Ngay = g.Key,
                    DoanhThu = g.Sum(x => (decimal)x.ThanhTien),
                    SoHoaDon = g.Count()
                })
                .ToList();

            // 3. Dữ liệu Top 5 sản phẩm bán chạy
            duLieuTopSanPham = hoaDonTrongKy
                .SelectMany(hd => hd.ChiTiet)
                .GroupBy(ct => ct.MaSP.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g =>
                {
                    string tenSP = g.Select(x => x.TenSP).FirstOrDefault(t => !string.IsNullOrWhiteSpace(t)) ?? g.Key;
                    return new DiemTopSanPham
                    {
                        MaSP = g.Key,
                        TenSP = tenSP.Trim(),
                        SoLuong = g.Sum(x => x.SoLuong),
                        DoanhThu = g.Sum(x => x.ThanhTien)
                    };
                })
                .OrderByDescending(sp => sp.SoLuong)
                .ThenByDescending(sp => sp.DoanhThu)
                .Take(5)
                .ToList();

            // 4. Bảng hóa đơn gần đây (10 đơn mới nhất)
            List<DongHoaDonGanDay> dsHoaDonGanDay = hoaDonTrongKy
                .Take(10)
                .Select(hd => new DongHoaDonGanDay
                {
                    MaHD = hd.MaHD,
                    NgayLap = hd.NgayHD.ToString("dd/MM/yyyy"),
                    KhachHang = LayTenKhachHang(hd.MaKH),
                    TongTien = hd.ThanhTien.ToString("N0") + " đ"
                })
                .ToList();

            dgvHoaDonGanDay.DataSource = dsHoaDonGanDay;
            dgvHoaDonGanDay.ClearSelection();

            // 5. Bảng Top 5 khách hàng tiềm năng
            List<DongKhachHangTiemNang> dsKhachHangTiemNang = hoaDonTrongKy
                .GroupBy(hd => hd.MaKH.Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new
                {
                    MaKH = g.Key,
                    TenKH = LayTenKhachHang(g.Key),
                    SoDon = g.Count(),
                    TongChiTieu = g.Sum(x => (decimal)x.ThanhTien)
                })
                .OrderByDescending(kh => kh.TongChiTieu)
                .ThenByDescending(kh => kh.SoDon)
                .Take(5)
                .Select((kh, idx) => new DongKhachHangTiemNang
                {
                    Hang = (idx + 1).ToString(),
                    TenKH = kh.TenKH,
                    SoDon = kh.SoDon.ToString("N0"),
                    TongChiTieu = kh.TongChiTieu.ToString("N0") + " đ"
                })
                .ToList();

            dgvKhachHangTiemNang.DataSource = dsKhachHangTiemNang;
            dgvKhachHangTiemNang.ClearSelection();

            chiSoCotDangDiChuot = -1;
            picBieuDoDoanhThu.Invalidate();
            picBieuDoTopSP.Invalidate();
        }

        private string LayTenKhachHang(string maKH)
        {
            string ma = maKH.Trim();
            if (ma.Length == 0)
                return "Khách lẻ";
            return tenKhachHangTheoMa.TryGetValue(ma, out string? ten) && !string.IsNullOrWhiteSpace(ten)
                ? ten
                : ma;
        }

        private static void CauHinhBang(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 32;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 0, 4, 0);

            dgv.RowTemplate.Height = 28;
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 8.75F);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dgv.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        private void PanelThe_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Panel pnl)
                return;
            using Pen pen = new(Color.FromArgb(229, 231, 235), 1f);
            e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
        }

        private void picBieuDoDoanhThu_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            vungCotDoanhThu.Clear();

            int w = picBieuDoDoanhThu.Width;
            int h = picBieuDoDoanhThu.Height;
            if (w <= 60 || h <= 60)
                return;

            if (duLieuDoanhThuNgay.Count == 0)
            {
                VeTrangThaiRong(g, w, h, "Chưa có dữ liệu doanh thu trong khoảng thời gian đã chọn.");
                return;
            }

            const float leTrai = 54f;
            const float lePhai = 12f;
            const float leTren = 12f;
            const float leDuoi = 28f;

            RectangleF vungVe = new(leTrai, leTren, w - leTrai - lePhai, h - leTren - leDuoi);
            if (vungVe.Width <= 20 || vungVe.Height <= 20)
                return;

            decimal doanhThuMax = duLieuDoanhThuNgay.Max(p => p.DoanhThu);
            if (doanhThuMax <= 0)
                doanhThuMax = 100_000m;

            const int soMoc = 4;
            decimal buoc = TinhBuocChiaTruc(doanhThuMax, soMoc);
            decimal dinhTruc = buoc * soMoc;

            using Pen penLuoi = new(Color.FromArgb(241, 245, 249), 1f);
            using Pen penTruc = new(Color.FromArgb(203, 213, 225), 1f);
            using Font fontTruc = new("Segoe UI", 7.75F);
            using Brush brushTruc = new SolidBrush(Color.FromArgb(100, 116, 139));
            using StringFormat dinhDangPhai = new() { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using StringFormat dinhDangGiua = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near };

            for (int i = 0; i <= soMoc; i++)
            {
                decimal giaTriMoc = buoc * i;
                float y = vungVe.Bottom - (float)(giaTriMoc / dinhTruc) * vungVe.Height;
                g.DrawLine(i == 0 ? penTruc : penLuoi, vungVe.Left, y, vungVe.Right, y);
                g.DrawString(DinhDangTienRutGon(giaTriMoc), fontTruc, brushTruc,
                    new RectangleF(0, y - 9, leTrai - 6, 18), dinhDangPhai);
            }

            int n = duLieuDoanhThuNgay.Count;
            float doRongNhom = vungVe.Width / n;
            float doRongCot = Math.Clamp(doRongNhom * 0.56f, 8f, 34f);
            int buocNhanX = Math.Max(1, (int)Math.Ceiling(n / 7.0));

            for (int i = 0; i < n; i++)
            {
                DiemDoanhThuNgay diem = duLieuDoanhThuNgay[i];
                float chieuCaoCot = (float)(diem.DoanhThu / dinhTruc) * vungVe.Height;
                if (diem.DoanhThu > 0 && chieuCaoCot < 3f)
                    chieuCaoCot = 3f;

                float x = vungVe.Left + i * doRongNhom + (doRongNhom - doRongCot) / 2f;
                float y = vungVe.Bottom - chieuCaoCot;
                RectangleF rectCot = new(x, y, doRongCot, chieuCaoCot);
                vungCotDoanhThu.Add(rectCot);

                bool dangDiChuot = (i == chiSoCotDangDiChuot);
                Color mauTren = dangDiChuot ? Color.FromArgb(29, 78, 216) : Color.FromArgb(59, 130, 246);
                Color mauDuoi = dangDiChuot ? Color.FromArgb(37, 99, 235) : Color.FromArgb(96, 165, 250);

                if (chieuCaoCot > 0.5f)
                {
                    using LinearGradientBrush brushCot = new(
                        new RectangleF(x, y, doRongCot, Math.Max(chieuCaoCot, 1f)),
                        mauTren, mauDuoi, LinearGradientMode.Vertical);
                    using GraphicsPath pathCot = TaoHinhChuNhatBoTren(rectCot, Math.Min(4f, doRongCot / 2f));
                    g.FillPath(brushCot, pathCot);
                }

                if (i % buocNhanX == 0 || i == n - 1)
                {
                    string nhanNgay = diem.Ngay.ToString("dd/MM");
                    float rongNhan = Math.Max(doRongNhom * buocNhanX, 38f);
                    g.DrawString(nhanNgay, fontTruc, brushTruc,
                        new RectangleF(x + doRongCot / 2f - rongNhan / 2f, vungVe.Bottom + 5, rongNhan, 18),
                        dinhDangGiua);
                }
            }

            // Đường trung bình doanh thu/ngày
            decimal trungBinh = duLieuDoanhThuNgay.Average(p => p.DoanhThu);
            float yTrungBinh = vungVe.Bottom - (float)(trungBinh / dinhTruc) * vungVe.Height;
            using Pen penTrungBinh = new(Color.FromArgb(245, 158, 11), 1.3f) { DashStyle = DashStyle.Dash };
            g.DrawLine(penTrungBinh, vungVe.Left, yTrungBinh, vungVe.Right, yTrungBinh);

            // Hộp chú thích khi rê chuột vào cột
            if (chiSoCotDangDiChuot >= 0 && chiSoCotDangDiChuot < duLieuDoanhThuNgay.Count)
            {
                DiemDoanhThuNgay diemChon = duLieuDoanhThuNgay[chiSoCotDangDiChuot];
                RectangleF cotChon = vungCotDoanhThu[chiSoCotDangDiChuot];
                string noiDung = $"{diemChon.Ngay:dd/MM/yyyy}: {diemChon.DoanhThu:N0} đ ({diemChon.SoHoaDon} đơn)";

                using Font fontTip = new("Segoe UI", 8F, FontStyle.Bold);
                SizeF kichThuocChu = g.MeasureString(noiDung, fontTip);
                float tipW = kichThuocChu.Width + 14f;
                float tipH = kichThuocChu.Height + 6f;
                float tipX = Math.Clamp(cotChon.Left + cotChon.Width / 2f - tipW / 2f, 4f, w - tipW - 4f);
                float tipY = Math.Max(2f, cotChon.Top - tipH - 5f);

                RectangleF rectTip = new(tipX, tipY, tipW, tipH);
                using Brush brushNenTip = new SolidBrush(Color.FromArgb(30, 41, 59));
                using Brush brushChuTip = new SolidBrush(Color.White);
                g.FillRectangle(brushNenTip, rectTip);
                g.DrawString(noiDung, fontTip, brushChuTip, tipX + 7f, tipY + 3f);
            }
        }

        private void picBieuDoDoanhThu_MouseMove(object? sender, MouseEventArgs e)
        {
            int timThay = -1;
            for (int i = 0; i < vungCotDoanhThu.Count; i++)
            {
                RectangleF hit = RectangleF.Inflate(vungCotDoanhThu[i], 3f, 8f);
                if (hit.Contains(e.Location))
                {
                    timThay = i;
                    break;
                }
            }

            if (timThay != chiSoCotDangDiChuot)
            {
                chiSoCotDangDiChuot = timThay;
                picBieuDoDoanhThu.Cursor = timThay >= 0 ? Cursors.Hand : Cursors.Default;
                picBieuDoDoanhThu.Invalidate();
            }
        }

        private void picBieuDoDoanhThu_MouseLeave(object? sender, EventArgs e)
        {
            if (chiSoCotDangDiChuot != -1)
            {
                chiSoCotDangDiChuot = -1;
                picBieuDoDoanhThu.Cursor = Cursors.Default;
                picBieuDoDoanhThu.Invalidate();
            }
        }

        private void picBieuDoTopSP_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Color.White);

            int w = picBieuDoTopSP.Width;
            int h = picBieuDoTopSP.Height;
            if (w <= 60 || h <= 60)
                return;

            if (duLieuTopSanPham.Count == 0)
            {
                VeTrangThaiRong(g, w, h, "Chưa có sản phẩm bán ra trong kỳ.");
                return;
            }

            Color[] bangMau =
            {
                Color.FromArgb(37, 99, 235),
                Color.FromArgb(16, 185, 129),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(139, 92, 246),
                Color.FromArgb(236, 72, 153)
            };

            int soLuongMax = Math.Max(1, duLieuTopSanPham.Max(x => x.SoLuong));
            int soDong = duLieuTopSanPham.Count;
            float chieuCaoDong = (h - 8f) / Math.Max(soDong, 5);
            float leTrai = 8f;
            float lePhai = 52f;
            float chieuRongThanhMax = Math.Max(40f, w - leTrai - lePhai);

            using Font fontTen = new("Segoe UI", 8.25F, FontStyle.Bold);
            using Font fontSoLieu = new("Segoe UI", 8F, FontStyle.Bold);
            using Brush brushTen = new SolidBrush(Color.FromArgb(51, 65, 85));
            using Brush brushNenThanh = new SolidBrush(Color.FromArgb(241, 245, 249));
            using StringFormat dinhDangPhai = new() { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };

            for (int i = 0; i < soDong; i++)
            {
                DiemTopSanPham sp = duLieuTopSanPham[i];
                float yTop = 4f + i * chieuCaoDong;

                string tenHienThi = $"{i + 1}. {sp.TenSP}";
                if (tenHienThi.Length > 26)
                    tenHienThi = tenHienThi[..25] + "…";

                g.DrawString(tenHienThi, fontTen, brushTen, leTrai, yTop + 1f);

                float yThanh = yTop + 17f;
                float hThanh = 9f;
                g.FillRectangle(brushNenThanh, leTrai, yThanh, chieuRongThanhMax, hThanh);

                float wThanh = Math.Max(6f, (float)sp.SoLuong / soLuongMax * chieuRongThanhMax);
                using Brush brushThanh = new SolidBrush(bangMau[i % bangMau.Length]);
                g.FillRectangle(brushThanh, leTrai, yThanh, wThanh, hThanh);

                using Brush brushSo = new SolidBrush(bangMau[i % bangMau.Length]);
                g.DrawString($"{sp.SoLuong:N0} sp", fontSoLieu, brushSo,
                    new RectangleF(w - lePhai, yThanh - 4f, lePhai - 4f, 17f), dinhDangPhai);
            }
        }

        private static void VeTrangThaiRong(Graphics g, int w, int h, string thongBao)
        {
            using Font font = new("Segoe UI", 9F);
            using Brush brush = new SolidBrush(Color.FromArgb(148, 163, 184));
            using StringFormat sf = new() { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(thongBao, font, brush, new RectangleF(12, 12, w - 24, h - 24), sf);
        }

        private static GraphicsPath TaoHinhChuNhatBoTren(RectangleF rect, float banKinh)
        {
            GraphicsPath path = new();
            float d = banKinh * 2f;
            if (d <= 0.5f || rect.Height < d)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddLine(rect.Right, rect.Bottom, rect.X, rect.Bottom);
            path.CloseFigure();
            return path;
        }

        private static decimal TinhBuocChiaTruc(decimal giaTriLonNhat, int soMoc)
        {
            decimal buocTho = giaTriLonNhat / soMoc;
            double luyThua = Math.Pow(10, Math.Floor(Math.Log10((double)buocTho)));
            double phanLe = (double)buocTho / luyThua;

            double buocDep = phanLe <= 1.0 ? 1.0
                : phanLe <= 2.0 ? 2.0
                : phanLe <= 2.5 ? 2.5
                : phanLe <= 5.0 ? 5.0
                : 10.0;

            return (decimal)(buocDep * luyThua);
        }

        private static string DinhDangTienRutGon(decimal soTien)
        {
            if (soTien >= 1_000_000_000m)
                return (soTien / 1_000_000_000m).ToString("0.##") + " tỷ";
            if (soTien >= 1_000_000m)
                return (soTien / 1_000_000m).ToString("0.##") + " tr";
            if (soTien >= 1_000m)
                return (soTien / 1_000m).ToString("0.#") + "k";
            return soTien.ToString("N0");
        }

        private static void BatDoubleBuffer(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private sealed class DiemDoanhThuNgay
        {
            public DateTime Ngay { get; init; }
            public decimal DoanhThu { get; init; }
            public int SoHoaDon { get; init; }
        }

        private sealed class DiemTopSanPham
        {
            public string MaSP { get; init; } = string.Empty;
            public string TenSP { get; init; } = string.Empty;
            public int SoLuong { get; init; }
            public decimal DoanhThu { get; init; }
        }

        private sealed class DongHoaDonGanDay
        {
            public string MaHD { get; init; } = string.Empty;
            public string NgayLap { get; init; } = string.Empty;
            public string KhachHang { get; init; } = string.Empty;
            public string TongTien { get; init; } = string.Empty;
        }

        private sealed class DongKhachHangTiemNang
        {
            public string Hang { get; init; } = string.Empty;
            public string TenKH { get; init; } = string.Empty;
            public string SoDon { get; init; } = string.Empty;
            public string TongChiTieu { get; init; } = string.Empty;
        }
    }
}
