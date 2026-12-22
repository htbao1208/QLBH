using System.Drawing.Printing;
using System.Globalization;
using QLBH.DTO;

namespace QLBH.GUI
{
    internal static class InPhieuKho
    {
        private enum LoaiDong { TieuDe, ChiTiet, Tong }
        private static readonly CultureInfo TienViet = CultureInfo.GetCultureInfo("vi-VN");

        public static PrintDocument TaoTaiLieu(DTOPhieuKho phieu,
            (string TenCuaHang, string DiaChi, string DienThoai) cuaHang)
        {
            string tieuDe = phieu.Loai == "N" ? "PHIẾU NHẬP KHO" : "PHIẾU XUẤT KHO";
            var taiLieu = new PrintDocument { DocumentName = $"{tieuDe} #{phieu.Id}" };
            taiLieu.DefaultPageSettings.Margins = new Margins(55, 55, 55, 55);

            // Xem trước và in thật là hai lượt in riêng.
            int dong = 0, trang = 0;
            taiLieu.BeginPrint += (_, _) => { dong = 0; trang = 0; };
            taiLieu.PrintPage += (_, e) => VeTrang(e, phieu, cuaHang, tieuDe, ref dong, ++trang);
            return taiLieu;
        }

        private static void VeTrang(PrintPageEventArgs e, DTOPhieuKho phieu,
            (string TenCuaHang, string DiaChi, string DienThoai) cuaHang,
            string tieuDe, ref int dong, int trang)
        {
            var g = e.Graphics ?? throw new InvalidOperationException("Không thể tạo trang in.");
            Rectangle le = e.MarginBounds;
            using var tenCuaHang = new Font("Segoe UI", 13, FontStyle.Bold);
            using var tenPhieu = new Font("Segoe UI", 16, FontStyle.Bold);
            using var thuong = new Font("Segoe UI", 10);
            using var dam = new Font("Segoe UI", 10, FontStyle.Bold);
            using var nho = new Font("Segoe UI", 9);
            using var giua = new StringFormat { Alignment = StringAlignment.Center };
            using var phai = new StringFormat { Alignment = StringAlignment.Far };

            float y = le.Top;
            void VietDong(string chu, Font font, StringFormat? can = null)
            {
                if (string.IsNullOrWhiteSpace(chu)) return;
                float cao = MathF.Ceiling(g.MeasureString(chu, font, le.Width, can).Height) + 4;
                g.DrawString(chu, font, Brushes.Black, new RectangleF(le.Left, y, le.Width, cao), can);
                y += cao;
            }

            VietDong(cuaHang.TenCuaHang, tenCuaHang, giua);
            VietDong(cuaHang.DiaChi, thuong, giua);
            if (!string.IsNullOrWhiteSpace(cuaHang.DienThoai))
                VietDong("Điện thoại: " + cuaHang.DienThoai, thuong, giua);
            y += 6;
            g.DrawLine(Pens.DimGray, le.Left, y, le.Right, y);
            y += 10;
            VietDong(tieuDe, tenPhieu, giua);
            VietDong($"Mã phiếu: #{phieu.Id}     •     Ngày lập: {phieu.Ngay:dd/MM/yyyy}", thuong, giua);
            y += 12;
            string nhanVien = $"Nhân viên thực hiện: {phieu.MaNV}";
            if (phieu.Loai == "X" && !string.IsNullOrWhiteSpace(phieu.MaHD))
                nhanVien += $"          Hóa đơn liên quan: {phieu.MaHD}";
            VietDong(nhanVien, thuong);
            if (trang == 1 && !string.IsNullOrWhiteSpace(phieu.GhiChu))
                VietDong("Ghi chú: " + phieu.GhiChu, thuong);
            y += 10;

            // Biên các cột tính theo phần trăm chiều rộng vùng in.
            int[] moc = { 0, 13, 45, 55, 65, 81, 100 };
            int[] x = moc.Select(m => le.Left + le.Width * m / 100).ToArray();
            string[] tieuDeCot = { "Mã SP", "Tên sản phẩm", "ĐVT", "SL", "Đơn giá", "Thành tiền" };
            float caoTieuDe = DoCaoDong(g, tieuDeCot, x, dam);
            VeDong(g, tieuDeCot, x, y, caoTieuDe, dam, LoaiDong.TieuDe);
            y += caoTieuDe;

            g.DrawString($"Trang {trang}", nho, Brushes.DimGray,
                new RectangleF(le.Left, le.Bottom - 20, le.Width, 20), phai);

            int[] cotTong = { le.Left, x[^2], le.Right };
            string[] tong = { "Tổng tiền (đồng)", phieu.TongTien.ToString("N0", TienViet) };
            float caoTong = DoCaoDong(g, tong, cotTong, dam);
            int dongDau = dong;
            while (dong < phieu.ChiTiet.Count)
            {
                var ct = phieu.ChiTiet[dong];
                string[] giaTri = { ct.MaSP, ct.TenSP, ct.DVTinh, ct.SoLuong.ToString("N0", TienViet),
                    ct.DonGia.ToString("N0", TienViet), ct.ThanhTien.ToString("N0", TienViet) };
                float cao = DoCaoDong(g, giaTri, x, thuong);
                // Dòng cuối đi cùng tổng tiền và khoảng trống dành cho chữ ký.
                float choTrong = dong == phieu.ChiTiet.Count - 1 ? caoTong + 165 : 30;
                if (y + cao + choTrong > le.Bottom)
                {
                    if (dong == dongDau)
                        throw new InvalidOperationException("Không đủ chỗ in chi tiết phiếu kho. Vui lòng chọn khổ giấy lớn hơn.");
                    e.HasMorePages = true;
                    return;
                }
                VeDong(g, giaTri, x, y, cao, thuong, LoaiDong.ChiTiet);
                y += cao;
                dong++;
            }

            VeDong(g, tong, cotTong, y, caoTong, dam, LoaiDong.Tong);
            y += caoTong + 26;

            float nua = le.Width / 2f;
            string[] chuKy = { "Người lập phiếu", "Người giao / nhận hàng" };
            for (int i = 0; i < chuKy.Length; i++)
            {
                float trai = le.Left + i * nua;
                g.DrawString(chuKy[i], dam, Brushes.Black, new RectangleF(trai, y, nua, 24), giua);
                g.DrawString("(Ký, ghi rõ họ tên)", nho, Brushes.DimGray,
                    new RectangleF(trai, y + 23, nua, 22), giua);
            }
            e.HasMorePages = false;
        }

        private static float DoCaoDong(Graphics g, string[] noiDung, int[] x, Font font)
        {
            float cao = 32;
            for (int i = 0; i < noiDung.Length; i++)
            {
                int rong = x[i + 1] - x[i] - 12;
                cao = Math.Max(cao, g.MeasureString(noiDung[i], font, rong).Height + 12);
            }
            return MathF.Ceiling(cao);
        }

        private static void VeDong(Graphics g, string[] noiDung, int[] x, float y, float cao,
            Font font, LoaiDong loai)
        {
            bool tieuDe = loai == LoaiDong.TieuDe;
            bool tong = loai == LoaiDong.Tong;
            if (tieuDe || tong)
                g.FillRectangle(tieuDe ? Brushes.Gainsboro : Brushes.WhiteSmoke, x[0], y, x[^1] - x[0], cao);

            using var can = new StringFormat { LineAlignment = StringAlignment.Center };
            for (int i = 0; i < noiDung.Length; i++)
            {
                int rong = x[i + 1] - x[i];
                g.DrawRectangle(Pens.DimGray, x[i], y, rong, cao);
                can.Alignment = tong ? StringAlignment.Far :
                    tieuDe || i == 0 || i == 2 ? StringAlignment.Center :
                    i == 1 ? StringAlignment.Near : StringAlignment.Far;
                g.DrawString(noiDung[i], font, Brushes.Black,
                    new RectangleF(x[i] + 6, y + 5, rong - 12, cao - 10), can);
            }
        }
    }
}
