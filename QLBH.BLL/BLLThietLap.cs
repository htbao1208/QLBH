using QLBH.DAL;
using QLBH.DTO;

namespace QLBH.BLL
{
    public class BLLThietLap
    {
        private readonly DALThietLap dalThietLap = new DALThietLap();

        public DTOThietLap LayThietLap()
        {
            return dalThietLap.LayThietLap() ?? new DTOThietLap();
        }

        public Task<byte[]?> LayLogoAsync()
        {
            return dalThietLap.LayLogoAsync();
        }

        public void LuuThietLap(DTOThietLap thietLap, byte[]? logoMoi = null)
        {
            thietLap.TenCuaHang = thietLap.TenCuaHang.Trim();
            thietLap.DiaChi = thietLap.DiaChi.Trim();
            thietLap.DienThoai = thietLap.DienThoai.Trim();

            if (thietLap.TenCuaHang.Length == 0 || thietLap.TenCuaHang.Length > 100)
                throw new ArgumentException("Tên cửa hàng không được trống và tối đa 100 ký tự.");
            if (thietLap.DiaChi.Length > 150)
                throw new ArgumentException("Địa chỉ tối đa 150 ký tự.");
            if (thietLap.DienThoai.Length > 20)
                throw new ArgumentException("Điện thoại tối đa 20 ký tự.");
            if (thietLap.CanhBaoTon < 0)
                throw new ArgumentException("Ngưỡng cảnh báo tồn kho phải từ 0 trở lên.");

            if (logoMoi != null && (logoMoi.Length == 0 || string.IsNullOrWhiteSpace(thietLap.TenTepLogo)
                || thietLap.TenTepLogo.Length > 255))
                throw new ArgumentException("Tên tệp logo không hợp lệ.");

            dalThietLap.LuuThietLap(thietLap, logoMoi);
        }
    }
}
