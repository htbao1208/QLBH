using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace QLBH.GUI
{
    internal static class LogoCuaHang
    {
        public static Bitmap? TaoAnh(byte[]? logo)
        {
            if (logo is not { Length: > 0 })
                return null;

            try
            {
                using var stream = new MemoryStream(logo, writable: false);
                using var anh = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
                return new Bitmap(anh);
            }
            catch (Exception ex) when (ex is ArgumentException or ExternalException or OutOfMemoryException)
            {
                return null;
            }
        }

        public static byte[] DocTepLogo(string duongDan)
        {
            using var stream = File.OpenRead(duongDan);
            try
            {
                using var anh = Image.FromStream(stream, useEmbeddedColorManagement: false, validateImageData: true);
                if (anh.RawFormat.Guid != ImageFormat.Png.Guid && anh.RawFormat.Guid != ImageFormat.Jpeg.Guid)
                    throw new InvalidDataException("Vui lòng chọn ảnh PNG hoặc JPG hợp lệ.");

                // Giữ tỷ lệ và giảm kích thước ảnh lớn trước khi lưu lên SQL.
                double tyLe = Math.Min(1d, Math.Min(680d / anh.Width, 192d / anh.Height));
                int rong = Math.Max(1, (int)Math.Round(anh.Width * tyLe));
                int cao = Math.Max(1, (int)Math.Round(anh.Height * tyLe));
                using var ketQua = new Bitmap(rong, cao, PixelFormat.Format32bppArgb);
                using (var ve = Graphics.FromImage(ketQua))
                {
                    ve.CompositingMode = CompositingMode.SourceCopy;
                    ve.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    ve.DrawImage(anh, new Rectangle(0, 0, rong, cao));
                }

                using var png = new MemoryStream();
                ketQua.Save(png, ImageFormat.Png);
                return png.ToArray();
            }
            catch (Exception ex) when (ex is ArgumentException or ExternalException or OutOfMemoryException)
            {
                throw new InvalidDataException("Không đọc được ảnh. Vui lòng chọn ảnh PNG hoặc JPG hợp lệ.", ex);
            }
        }
    }
}
