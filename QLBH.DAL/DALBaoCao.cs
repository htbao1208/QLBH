using Microsoft.Data.SqlClient;
using System.Data;

namespace QLBH.DAL
{
    public class DALBaoCao : DBConnection
    {
        public DataTable NhapXuatTon(DateTime tuNgay, DateTime denNgay)
        {
            // Chỉ trừ phiếu xuất, không trừ thêm chi tiết hóa đơn đã sinh phiếu.
            const string sql = @"
                WITH PhatSinh AS (
                    SELECT ct.MaSP, p.Loai, p.Ngay, CONVERT(bigint, ct.SoLuong) AS SL
                    FROM dbo.PhieuKho p
                    JOIN dbo.ChiTietPhieuKho ct ON ct.PhieuId = p.Id
                    WHERE p.Ngay < @NgayKeTiep
                )
                SELECT sp.MaSP, sp.TenSP, sp.DVTinh,
                    SUM(CASE WHEN p.Ngay < @TuNgay AND p.Loai = 'N' THEN p.SL
                             WHEN p.Ngay < @TuNgay AND p.Loai = 'X' THEN -p.SL ELSE 0 END) AS DauKy,
                    SUM(CASE WHEN p.Ngay >= @TuNgay AND p.Loai = 'N' THEN p.SL ELSE 0 END) AS Nhap,
                    SUM(CASE WHEN p.Ngay >= @TuNgay AND p.Loai = 'X' THEN p.SL ELSE 0 END) AS Xuat
                FROM dbo.SanPham sp
                LEFT JOIN PhatSinh p ON p.MaSP = sp.MaSP
                GROUP BY sp.MaSP, sp.TenSP, sp.DVTinh
                ORDER BY sp.MaSP";

            using var connection = new SqlConnection(conn.ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@TuNgay", SqlDbType.Date).Value = tuNgay.Date;
            command.Parameters.Add("@NgayKeTiep", SqlDbType.Date).Value = denNgay.Date.AddDays(1);
            using var adapter = new SqlDataAdapter(command);
            var ketQua = new DataTable();
            adapter.Fill(ketQua);
            return ketQua;
        }
    }
}
