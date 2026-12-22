using System.Collections;

namespace QLBH.DTO
{
    public enum LoaiBaoCao
    {
        TongQuan, DoanhThuNgay, NhapXuatTon, DoanhThuNhanVien, KhachHang
    }

    public record DTOBaoCao(LoaiBaoCao Loai, DateTime TuNgay, DateTime DenNgay,
        string TenCuaHang, IEnumerable DuLieu);
}
