using System.Drawing.Printing;
using QLBH.DTO;

namespace QLBH.GUI
{
    internal static class InHoaDon
    {
        public static void XemTruocVaIn(DTOHoaDon hoaDon, IWin32Window owner)
        {
            using var taiLieu = new PrintDocument
            {
                DocumentName = "Hóa đơn " + hoaDon.MaHD
            };
            taiLieu.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);

            int dongDangIn = 0;
            int trang = 0;
            taiLieu.BeginPrint += (_, _) =>
            {
                dongDangIn = 0;
                trang = 0;
            };
            taiLieu.PrintPage += (_, e) => VeTrang(e, hoaDon, ref dongDangIn, ++trang);

            using var hopThoai = new PrintPreviewDialog
            {
                Document = taiLieu,
                Text = "Xem trước hóa đơn " + hoaDon.MaHD,
                Width = 900,
                Height = 750,
                StartPosition = FormStartPosition.CenterParent
            };
            hopThoai.ShowDialog(owner);
        }

        private static void VeTrang(PrintPageEventArgs e, DTOHoaDon hd,
            ref int dongDangIn, int trang)
        {
            Graphics g = e.Graphics ?? throw new InvalidOperationException("Không thể tạo trang in.");
            RectangleF le = e.MarginBounds;
            using var fontCuaHang = new Font("Segoe UI", 17F, FontStyle.Bold);
            using var fontTieuDe = new Font("Segoe UI", 15F, FontStyle.Bold);
            using var fontNoiDung = new Font("Segoe UI", 10F);
            using var fontBang = new Font("Segoe UI", 9F);
            using var fontDam = new Font("Segoe UI", 10F, FontStyle.Bold);

            float y = le.Top;
            y = VeVanBan(g, hd.TenCuaHang, fontCuaHang, le, y, StringAlignment.Center);
            if (!string.IsNullOrWhiteSpace(hd.DiaChiCuaHang))
                y = VeVanBan(g, hd.DiaChiCuaHang, fontNoiDung, le, y, StringAlignment.Center);
            if (!string.IsNullOrWhiteSpace(hd.DienThoaiCuaHang))
                y = VeVanBan(g, "Điện thoại: " + hd.DienThoaiCuaHang,
                    fontNoiDung, le, y, StringAlignment.Center);

            y += 12;
            g.DrawLine(Pens.DimGray, le.Left, y, le.Right, y);
            y += 12;
            y = VeVanBan(g, "HÓA ĐƠN BÁN HÀNG", fontTieuDe, le, y, StringAlignment.Center);
            y += 8;
            y = VeVanBan(g, $"Mã hóa đơn: {hd.MaHD}", fontNoiDung, le, y);
            y = VeVanBan(g, "Ngày lập: " + (hd.NgayLap?.ToString("dd/MM/yyyy") ?? "Chưa ghi ngày"),
                fontNoiDung, le, y);
            y = VeVanBan(g, $"Khách hàng: {hd.MaKH} - {hd.TenKH}", fontNoiDung, le, y);
            y = VeVanBan(g, $"Nhân viên: {hd.MaNV} - {hd.TenNV}", fontNoiDung, le, y);
            y += 10;

            float[] tyLe = { 0.065F, 0.125F, 0.32F, 0.10F, 0.08F, 0.15F, 0.16F };
            float[] rongCot = tyLe.Select(t => t * le.Width).ToArray();
            rongCot[^1] = le.Width - rongCot.Take(rongCot.Length - 1).Sum();

            string[] tieuDeCot = { "STT", "Mã SP", "Tên sản phẩm", "ĐVT", "SL", "Đơn giá", "Thành tiền" };
            float caoTieuDe = DoCaoDong(g, tieuDeCot, rongCot, fontDam);
            VeDong(g, tieuDeCot, rongCot, fontDam, le.Left, y, caoTieuDe, true);
            y += caoTieuDe;

            const float choTongVaChanTrang = 85F;
            int dongDauTrang = dongDangIn;
            while (dongDangIn < hd.ChiTiet.Count)
            {
                DTOChiTietHoaDon dong = hd.ChiTiet[dongDangIn];
                string[] noiDung =
                {
                    (dongDangIn + 1).ToString(),
                    dong.MaSP,
                    dong.TenSP,
                    dong.DVTinh,
                    dong.SoLuong.ToString("N0"),
                    dong.GiaBan.ToString("N0"),
                    dong.ThanhTien.ToString("N0")
                };
                float caoDong = DoCaoDong(g, noiDung, rongCot, fontBang);
                if (y + caoDong > le.Bottom - choTongVaChanTrang)
                {
                    if (dongDangIn == dongDauTrang)
                        throw new InvalidOperationException("Khổ giấy quá nhỏ để in hóa đơn. Vui lòng chọn khổ giấy lớn hơn.");
                    VeChanTrang(g, fontBang, le, trang);
                    e.HasMorePages = true;
                    return;
                }

                VeDong(g, noiDung, rongCot, fontBang, le.Left, y, caoDong, false);
                y += caoDong;
                dongDangIn++;
            }

            if (y > le.Bottom - choTongVaChanTrang)
                throw new InvalidOperationException("Khổ giấy quá nhỏ để in phần tổng tiền.");

            y += 12;
            y = VeVanBan(g, $"Tổng tiền thanh toán: {hd.ThanhTien:N0} đồng",
                fontDam, le, y, StringAlignment.Far);
            y += 8;
            VeVanBan(g, "Cảm ơn quý khách!", fontNoiDung, le, y, StringAlignment.Center);
            VeChanTrang(g, fontBang, le, trang);
            e.HasMorePages = false;
        }

        private static float VeVanBan(Graphics g, string text, Font font,
            RectangleF le, float y, StringAlignment canh = StringAlignment.Near)
        {
            float cao = g.MeasureString(text, font, Math.Max(1, (int)le.Width)).Height + 4F;
            using var format = new StringFormat { Alignment = canh };
            g.DrawString(text, font, Brushes.Black,
                new RectangleF(le.Left, y, le.Width, cao), format);
            return y + cao;
        }

        private static float DoCaoDong(Graphics g, string[] noiDung, float[] rongCot, Font font)
        {
            float cao = 28F;
            for (int i = 0; i < noiDung.Length; i++)
            {
                int rong = Math.Max(1, (int)(rongCot[i] - 8F));
                cao = Math.Max(cao, g.MeasureString(noiDung[i], font, rong).Height + 10F);
            }
            return (float)Math.Ceiling(cao);
        }

        private static void VeDong(Graphics g, string[] noiDung, float[] rongCot,
            Font font, float x, float y, float cao, bool laTieuDe)
        {
            for (int i = 0; i < noiDung.Length; i++)
            {
                float rong = rongCot[i];
                if (laTieuDe)
                    g.FillRectangle(Brushes.Gainsboro, x, y, rong, cao);

                g.DrawRectangle(Pens.DimGray, x, y, rong, cao);
                using var format = new StringFormat
                {
                    LineAlignment = StringAlignment.Center,
                    Alignment = laTieuDe || i == 0 ? StringAlignment.Center :
                        i >= 4 ? StringAlignment.Far : StringAlignment.Near
                };
                g.DrawString(noiDung[i], font, Brushes.Black,
                    new RectangleF(x + 4F, y + 4F, Math.Max(1F, rong - 8F), cao - 8F), format);
                x += rong;
            }
        }

        private static void VeChanTrang(Graphics g, Font font, RectangleF le, int trang)
        {
            using var format = new StringFormat { Alignment = StringAlignment.Far };
            g.DrawString($"Trang {trang}", font, Brushes.DimGray,
                new RectangleF(le.Left, le.Bottom - 20F, le.Width, 20F), format);
        }
    }
}
