using System.Collections;
using System.Data;
using QLBH.DAL;
using QLBH.DTO;

namespace QLBH.BLL
{
    public class BLLBaoCao
    {
        private readonly DALBaoCao dal = new();

        public DTOBaoCao LapBaoCao(LoaiBaoCao loai, DateTime tuNgay, DateTime denNgay,
            List<DTOHoaDon> hoaDonTrongKy, string tenCuaHang)
        {
            // Truyền số và ngày giữ nguyên kiểu để RDLC nhóm, tính tổng và xuất Excel.
            IEnumerable duLieu = loai switch
            {
                LoaiBaoCao.DoanhThuNgay => DoanhThuNgay(hoaDonTrongKy),
                LoaiBaoCao.NhapXuatTon => NhapXuatTon(tuNgay, denNgay),
                LoaiBaoCao.DoanhThuNhanVien => ThongKeTheoNguoi(hoaDonTrongKy, true),
                LoaiBaoCao.KhachHang => ThongKeTheoNguoi(hoaDonTrongKy, false),
                _ => throw new ArgumentException("Vui lòng chọn loại báo cáo.")
            };
            return new DTOBaoCao(loai, tuNgay.Date, denNgay.Date, tenCuaHang, duLieu);
        }

        private static IEnumerable DoanhThuNgay(List<DTOHoaDon> ds)
        {
            return ds.OrderBy(h => h.NgayHD).ThenBy(h => h.MaHD)
                .Select(h => new
                {
                    Ngay = h.NgayHD.Date,
                    h.MaHD,
                    TenKH = string.IsNullOrWhiteSpace(h.TenKH) ? h.MaKH : h.TenKH,
                    h.TenNV,
                    ThanhTien = (decimal)h.ThanhTien
                }).ToList();
        }

        private static IEnumerable ThongKeTheoNguoi(List<DTOHoaDon> ds, bool nhanVien)
        {
            return ds.GroupBy(h => (nhanVien ? h.MaNV : h.MaKH).Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new
                {
                    Ma = g.Key, HoTen = nhanVien ? g.First().TenNV : g.First().TenKH,
                    SoDon = g.Count(), TongTien = g.Sum(h => (decimal)h.ThanhTien)
                })
                .OrderByDescending(x => x.TongTien).ThenByDescending(x => x.SoDon)
                .ThenBy(x => x.Ma).ToList();
        }

        private IEnumerable NhapXuatTon(DateTime tuNgay, DateTime denNgay)
        {
            return dal.NhapXuatTon(tuNgay, denNgay).AsEnumerable().Select(row =>
            {
                long dau = (long)row["DauKy"], nhap = (long)row["Nhap"], xuat = (long)row["Xuat"];
                return new
                {
                    MaSP = (string)row["MaSP"], TenSP = (string)row["TenSP"],
                    DVTinh = Convert.ToString(row["DVTinh"]),
                    DauKy = dau, Nhap = nhap, Xuat = xuat, CuoiKy = dau + nhap - xuat
                };
            }).ToList();
        }
    }
}
