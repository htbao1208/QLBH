using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Text;

namespace QLBH.DAL
{
    public class DALLichSuNhapXuat : DBConnection
    {
        public DataTable LoadTheoMaSP(string maSP)
        {
            const string sql = @"SELECT pk.Id As PhieuId, ct.MaSP, 
                               CASE pk.Loai WHEN 'N' THEN N'Nhập'
                                            WHEN 'X' THEN N'Xuất'
                                            ELSE N'Không xác định' END AS LoaiGiaoDich,
                                            pk.Ngay, ct.SoLuong, ct.DonGia, pk.MaHD, pk.MaNV, pk.GhiChu
                               FROM dbo.PhieuKho pk
                                 INNER JOIN dbo.ChiTietPhieuKho ct ON pk.Id = ct.PhieuId
                                 WHERE ct.MaSP = @MaSP
                                 ORDER BY pk.Ngay DESC, pk.Id DESC";

            DataTable table = new DataTable();
            using SqlConnection connection = new SqlConnection(conn.ConnectionString);
            using SqlDataAdapter adapter = new SqlDataAdapter(sql, connection);
            adapter.SelectCommand.Parameters.AddWithValue("@MaSP", maSP);
            adapter.Fill(table);
            return table;
        }
    }
}
