using System.Data;
using QLBH.DAL;
using QLBH.DTO;

namespace QLBH.BLL
{
    public class BLLPhieuKho
    {
        private readonly DALPhieuKho dal = new();

        public DataTable LoadNhanVien() => dal.LoadNhanVien();
        public DataTable LoadSanPhamTonKho() => dal.LoadSanPhamTonKho();

        public DataTable TimKiemPhieuKho(string? loai, DateTime? tuNgay, DateTime? denNgay, string? tuKhoa)
        {
            if (tuNgay?.Date > denNgay?.Date)
                throw new ArgumentException("Ngày bắt đầu phải trước hoặc bằng ngày kết thúc.");
            return dal.TimKiemPhieuKho(loai, tuNgay?.Date, denNgay?.Date, tuKhoa);
        }

        public DTOPhieuKho LayPhieuKho(int id) =>
            dal.LayPhieuKho(id) ?? throw new InvalidOperationException("Phiếu kho không còn tồn tại. Vui lòng tải lại danh sách.");

        public (string TenCuaHang, string DiaChi, string DienThoai) LayThongTinCuaHang() => dal.LayThongTinCuaHang();

        public static int TinhTongTien(IEnumerable<DTOChiTietPhieuKho> chiTiet)
        {
            decimal tong = 0;
            var maSanPham = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var dong in chiTiet)
            {
                if (string.IsNullOrWhiteSpace(dong.MaSP) || dong.MaSP.Length > 10)
                    throw new ArgumentException("Mã sản phẩm không hợp lệ.");
                if (!maSanPham.Add(dong.MaSP.Trim()))
                    throw new ArgumentException("Sản phẩm đã có trong phiếu, không được thêm trùng dòng.");
                if (dong.SoLuong <= 0)
                    throw new ArgumentException("Số lượng phải lớn hơn 0.");
                if (dong.DonGia < 0)
                    throw new ArgumentException("Đơn giá không được âm.");
                tong += dong.ThanhTien;
                if (tong > int.MaxValue)
                    throw new ArgumentException("Tổng tiền vượt giới hạn 2.147.483.647 đồng của cơ sở dữ liệu.");
            }
            return (int)tong;
        }

        private void KiemTraPhieu(DTOPhieuKho phieu)
        {
            phieu.Loai = phieu.Loai.Trim().ToUpperInvariant();
            if (phieu.Loai != "N" || phieu.MaHD != null)
                throw new ArgumentException("Phiếu xuất được tạo tự động khi lưu hóa đơn và không thể sửa tại Kho.");

            phieu.MaNV = phieu.MaNV.Trim();
            if (phieu.MaNV.Length == 0 || phieu.MaNV.Length > 10)
                throw new ArgumentException("Vui lòng chọn nhân viên thực hiện.");

            if (phieu.Ngay < new DateTime(1753, 1, 1))
                throw new ArgumentException("Ngày lập phiếu không hợp lệ.");

            if (phieu.ChiTiet.Count == 0)
                throw new ArgumentException("Phiếu phải có ít nhất một dòng sản phẩm.");

            TinhTongTien(phieu.ChiTiet);
        }

        public int LuuPhieuKho(DTOPhieuKho phieu)
        {
            phieu.Id = 0;
            KiemTraPhieu(phieu);
            return dal.LuuPhieuKho(phieu);
        }

        public void CapNhatPhieuKho(DTOPhieuKho phieu)
        {
            KiemTraPhieu(phieu);
            dal.CapNhatPhieuKho(phieu);
        }

        public void XoaPhieuKho(int id) => dal.XoaPhieuKho(id);

        #region Mã gốc của Huy đã ngừng sử dụng
        // Nhánh Thoa tạo phiếu xuất khi lưu hóa đơn. Giữ lại các đoạn cũ để đối chiếu.
        // public DataTable LoadHoaDonKhaDung(string? maHDDangGiu) => dal.LoadHoaDonKhaDung(maHDDangGiu);
        //
        // public DataTable TimKiemPhieuKho(string? loai, DateTime? tuNgay, DateTime? denNgay, string? tuKhoa) =>
        //     dal.TimKiemPhieuKho(loai, tuNgay, denNgay, tuKhoa);

        // public int LayTonKho(string maSP) => dal.LayTonKho(maSP);

        // private void KiemTraPhieu(DTOPhieuKho phieu)
        // {
        //     phieu.Loai = phieu.Loai.Trim().ToUpperInvariant();
        //     if (phieu.Loai != "N" && phieu.Loai != "X")
        //         throw new ArgumentException("Vui lòng chọn loại phiếu Nhập hoặc Xuất.");
        //
        //     phieu.MaNV = phieu.MaNV.Trim();
        //     if (phieu.MaNV.Length == 0 || phieu.MaNV.Length > 10)
        //         throw new ArgumentException("Vui lòng chọn nhân viên thực hiện.");
        //
        //     if (phieu.Ngay < new DateTime(1753, 1, 1))
        //         throw new ArgumentException("Ngày lập phiếu không hợp lệ.");
        //
        //     if (phieu.ChiTiet.Count == 0)
        //         throw new ArgumentException("Phiếu phải có ít nhất một dòng sản phẩm.");
        //
        //     if (phieu.Loai == "N")
        //     {
        //         phieu.MaHD = null;
        //     }
        //     else
        //     {
        //         phieu.MaHD = phieu.MaHD?.Trim();
        //         if (string.IsNullOrEmpty(phieu.MaHD))
        //             throw new ArgumentException("Phiếu xuất phải chọn 1 hóa đơn để gắn vào.");
        //     }
        //
        //     TinhTongTien(phieu.ChiTiet);
        //
        //     if (phieu.Loai == "X")
        //         KiemTraTonKho(phieu);
        // }
        //
        // // Kiểm tra sơ bộ tồn kho trước khi lưu; nếu đang sửa 1 phiếu xuất cũ thì cộng lại
        // // số lượng phiếu cũ của sản phẩm đó vào tồn hiện tại trước khi so sánh, tránh báo thiếu nhầm.
        // private void KiemTraTonKho(DTOPhieuKho phieu)
        // {
        //     DTOPhieuKho? phieuCu = phieu.Id > 0 ? dal.LayPhieuKho(phieu.Id) : null;
        //     foreach (var dong in phieu.ChiTiet)
        //     {
        //         int tonHienTai = dal.LayTonKho(dong.MaSP);
        //         var dongCu = phieuCu?.ChiTiet.Find(d => d.MaSP == dong.MaSP);
        //         if (phieuCu != null && phieuCu.Loai == "X" && dongCu != null)
        //             tonHienTai += dongCu.SoLuong;
        //         if (dong.SoLuong > tonHienTai)
        //             throw new ArgumentException($"Sản phẩm {dong.MaSP} chỉ còn tồn {tonHienTai}, không đủ để xuất {dong.SoLuong}.");
        //     }
        // }
        #endregion
    }
}
