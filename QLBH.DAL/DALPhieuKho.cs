using System.Data;
using Microsoft.Data.SqlClient;
using QLBH.DTO;

namespace QLBH.DAL
{
    public class DALPhieuKho : DBConnection
    {
        private DataTable DocDanhSach(string sql, Action<SqlCommand>? gcParams = null)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            using var command = new SqlCommand(sql, connection);
            gcParams?.Invoke(command);
            using var adapter = new SqlDataAdapter(command);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable LoadNhanVien() => DocDanhSach(
            "SELECT MaNV, MaNV + N' - ' + TenNV AS HienThi FROM dbo.NhanVien ORDER BY MaNV");

        public DataTable LoadSanPhamTonKho() => DocDanhSach(@"
            SELECT sp.MaSP, sp.TenSP, sp.DVTinh, sp.DonGia, tk.TonKho,
                sp.MaSP + N' - ' + sp.TenSP AS HienThi
            FROM dbo.SanPham sp
            JOIN dbo.vw_TonKho tk ON tk.MaSP = sp.MaSP
            ORDER BY sp.MaSP");

        // Chưa có mã phiếu nghiệp vụ riêng nên cột HienThi tạm ghép từ Id, không cần đếm/khóa gì thêm.
        public DataTable TimKiemPhieuKho(string? loai, DateTime? tuNgay, DateTime? denNgay, string? tuKhoa)
        {
            return DocDanhSach(@"
                SELECT pk.Id, pk.Loai, pk.Ngay, pk.MaHD, pk.GhiChu,
                    '#' + CAST(pk.Id AS varchar(10)) + N' - '
                    + CASE pk.Loai WHEN 'N' THEN N'Nhập kho' ELSE N'Xuất kho' END
                    + N' - ' + CONVERT(varchar(10), pk.Ngay, 103) AS HienThi
                FROM dbo.PhieuKho pk
                WHERE (@Loai IS NULL OR pk.Loai = @Loai)
                  AND (@TuNgay IS NULL OR pk.Ngay >= @TuNgay)
                  AND (@DenNgay IS NULL OR pk.Ngay < DATEADD(DAY, 1, @DenNgay))
                  AND (@TuKhoa IS NULL OR pk.GhiChu LIKE @TuKhoaLike OR pk.MaHD LIKE @TuKhoaLike)
                ORDER BY pk.Ngay DESC, pk.Id DESC",
                command =>
                {
                    command.Parameters.Add("@Loai", SqlDbType.Char, 1).Value = (object?)loai ?? DBNull.Value;
                    command.Parameters.Add("@TuNgay", SqlDbType.DateTime2).Value = (object?)tuNgay ?? DBNull.Value;
                    command.Parameters.Add("@DenNgay", SqlDbType.DateTime2).Value = (object?)denNgay ?? DBNull.Value;
                    command.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 200).Value = (object?)tuKhoa ?? DBNull.Value;
                    command.Parameters.Add("@TuKhoaLike", SqlDbType.NVarChar, 202).Value =
                        tuKhoa == null ? DBNull.Value : "%" + tuKhoa + "%";
                });
        }

        public (string TenCuaHang, string DiaChi, string DienThoai) LayThongTinCuaHang()
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            using var command = new SqlCommand("SELECT TenCuaHang, DiaChi, DienThoai FROM dbo.ThietLap WHERE Id = 1", connection);
            connection.Open();
            using var reader = command.ExecuteReader();
            if (reader.Read())
                return (reader.IsDBNull(0) ? string.Empty : reader.GetString(0),
                    reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                    reader.IsDBNull(2) ? string.Empty : reader.GetString(2));
            return (string.Empty, string.Empty, string.Empty);
        }

        public DTOPhieuKho? LayPhieuKho(int id)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            connection.Open();
            // Đọc đầu phiếu và chi tiết trong cùng transaction để dữ liệu nhất quán với nhau.
            using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
            DTOPhieuKho? phieu = null;
            using (var command = new SqlCommand(@"
                SELECT Id, Loai, Ngay, MaHD, MaNV, GhiChu FROM dbo.PhieuKho WHERE Id = @Id;
                SELECT ct.MaSP, sp.TenSP, sp.DVTinh, ct.SoLuong, ct.DonGia
                FROM dbo.ChiTietPhieuKho ct JOIN dbo.SanPham sp ON sp.MaSP = ct.MaSP
                WHERE ct.PhieuId = @Id ORDER BY ct.MaSP", connection, transaction))
            {
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    phieu = new DTOPhieuKho
                    {
                        Id = reader.GetInt32(0),
                        Loai = reader.GetString(1),
                        Ngay = reader.GetDateTime(2),
                        MaHD = reader.IsDBNull(3) ? null : reader.GetString(3),
                        MaNV = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        GhiChu = reader.IsDBNull(5) ? string.Empty : reader.GetString(5)
                    };
                }
                reader.NextResult();
                while (phieu != null && reader.Read())
                {
                    phieu.ChiTiet.Add(new DTOChiTietPhieuKho
                    {
                        MaSP = reader.GetString(0),
                        TenSP = reader.GetString(1),
                        DVTinh = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        SoLuong = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                        DonGia = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                    });
                }
            }
            transaction.Commit();
            return phieu;
        }

        public int LuuPhieuKho(DTOPhieuKho phieu)
        {
            if (phieu.Loai != "N" || phieu.MaHD != null)
                throw new InvalidOperationException("Phiếu xuất được tạo tự động khi lưu hóa đơn.");
            int id = 0;
            TrongTransaction((connection, transaction) =>
            {
                using (var command = new SqlCommand(@"
                    INSERT INTO dbo.PhieuKho (Loai, Ngay, MaHD, MaNV, GhiChu)
                    OUTPUT INSERTED.Id
                    VALUES (@Loai, @Ngay, @MaHD, @MaNV, @GhiChu)", connection, transaction))
                {
                    command.Parameters.Add("@Loai", SqlDbType.Char, 1).Value = phieu.Loai;
                    command.Parameters.Add("@Ngay", SqlDbType.DateTime2).Value = phieu.Ngay;
                    command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = (object?)phieu.MaHD ?? DBNull.Value;
                    command.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = phieu.MaNV;
                    command.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 200).Value = phieu.GhiChu;
                    id = (int)command.ExecuteScalar()!;
                }
                GhiChiTiet(connection, transaction, id, phieu.ChiTiet);
            });
            return id;
        }

        public void CapNhatPhieuKho(DTOPhieuKho phieu)
        {
            TrongTransaction((connection, transaction) =>
            {
                if (phieu.Loai != "N" || phieu.MaHD != null)
                    throw new InvalidOperationException("Không được sửa phiếu xuất gắn với hóa đơn.");
                KiemTraGiamNhap(connection, transaction, phieu.Id, phieu.ChiTiet);
                using (var command = new SqlCommand(@"
                    UPDATE dbo.PhieuKho SET Ngay = @Ngay, MaNV = @MaNV, GhiChu = @GhiChu
                    WHERE Id = @Id AND Loai = 'N' AND MaHD IS NULL", connection, transaction))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = phieu.Id;
                    command.Parameters.Add("@Ngay", SqlDbType.DateTime2).Value = phieu.Ngay;
                    command.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = phieu.MaNV;
                    command.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 200).Value = phieu.GhiChu;
                    if (command.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Phiếu không còn tồn tại hoặc đã gắn với hóa đơn nên không thể sửa.");
                }
                XoaChiTietPhieu(connection, transaction, phieu.Id);
                GhiChiTiet(connection, transaction, phieu.Id, phieu.ChiTiet);
            });
        }

        // Tính cả dòng bị bỏ khỏi phiếu nhập, kể cả khi xóa toàn bộ phiếu.
        private static void KiemTraGiamNhap(SqlConnection connection, SqlTransaction transaction,
            int id, List<DTOChiTietPhieuKho> chiTietMoi)
        {
            using var command = new SqlCommand(@"
                SELECT ct.MaSP, ct.SoLuong, v.TonKho
                FROM dbo.ChiTietPhieuKho ct
                JOIN dbo.PhieuKho p ON p.Id = ct.PhieuId AND p.Loai = 'N'
                JOIN dbo.vw_TonKho v ON v.MaSP = ct.MaSP
                WHERE ct.PhieuId = @Id", connection, transaction);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                string maSP = reader.GetString(0);
                int soMoi = chiTietMoi.Find(d => string.Equals(d.MaSP, maSP, StringComparison.OrdinalIgnoreCase))?.SoLuong ?? 0;
                long giam = reader.GetInt32(1) - soMoi;
                if (giam > 0 && giam > Convert.ToInt64(reader[2]))
                    throw new InvalidOperationException($"Không thể giảm lượng nhập vì sẽ làm âm tồn kho của {maSP}.");
            }
        }

        private static void GhiChiTiet(SqlConnection connection, SqlTransaction transaction, int phieuId, List<DTOChiTietPhieuKho> chiTiet)
        {
            using var command = new SqlCommand(@"
                INSERT INTO dbo.ChiTietPhieuKho (PhieuId, MaSP, SoLuong, DonGia)
                VALUES (@PhieuId, @MaSP, @SoLuong, @DonGia)", connection, transaction);
            command.Parameters.Add("@PhieuId", SqlDbType.Int).Value = phieuId;
            command.Parameters.Add("@MaSP", SqlDbType.VarChar, 10);
            command.Parameters.Add("@SoLuong", SqlDbType.Int);
            command.Parameters.Add("@DonGia", SqlDbType.Int);
            foreach (var dong in chiTiet)
            {
                command.Parameters["@MaSP"].Value = dong.MaSP;
                command.Parameters["@SoLuong"].Value = dong.SoLuong;
                command.Parameters["@DonGia"].Value = dong.DonGia;
                command.ExecuteNonQuery();
            }
        }

        private static void XoaChiTietPhieu(SqlConnection connection, SqlTransaction transaction, int phieuId)
        {
            using var command = new SqlCommand("DELETE FROM dbo.ChiTietPhieuKho WHERE PhieuId = @PhieuId", connection, transaction);
            command.Parameters.Add("@PhieuId", SqlDbType.Int).Value = phieuId;
            command.ExecuteNonQuery();
        }

        public void XoaPhieuKho(int id)
        {
            TrongTransaction((connection, transaction) =>
            {
                KiemTraGiamNhap(connection, transaction, id, []);
                // Chỉ xóa phiếu độc lập. Khóa ngoại ON DELETE CASCADE sẽ xóa chi tiết.
                using var command = new SqlCommand(
                    "DELETE FROM dbo.PhieuKho WHERE Id = @Id AND MaHD IS NULL", connection, transaction);
                command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                if (command.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Phiếu không còn tồn tại hoặc đã gắn với hóa đơn nên không thể xóa.");
            });
        }

        private void TrongTransaction(Action<SqlConnection, SqlTransaction> thucHien)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.Serializable);
            try
            {
                thucHien(connection, transaction);
                transaction.Commit();
            }
            catch (Exception loiLuu)
            {
                try
                {
                    if (transaction.Connection != null) transaction.Rollback();
                }
                catch (Exception loiRollback)
                {
                    throw new AggregateException("Không thể xử lý phiếu kho; cần kiểm tra lại kết nối cơ sở dữ liệu.", loiLuu, loiRollback);
                }
                if (loiLuu is SqlException sqlException)
                {
                    if (sqlException.Number == 547)
                        throw new InvalidOperationException("Dữ liệu đang được tham chiếu hoặc sản phẩm/nhân viên/hóa đơn không còn tồn tại. Vui lòng tải lại dữ liệu.", loiLuu);
                }
                throw;
            }
        }

        #region Mã gốc của Huy đã ngừng sử dụng
        // Nhánh Thoa tạo phiếu xuất khi lưu hóa đơn. Giữ lại các đoạn cũ để đối chiếu.
        // public DataTable LoadHoaDonKhaDung(string? maHDDangGiu)
        // {
        //     return DocDanhSach(@"
        //         SELECT hd.MaHD, hd.MaHD + N' - ' + ISNULL(kh.TenKH, N'') AS HienThi
        //         FROM dbo.HoaDon hd
        //         JOIN dbo.KhachHang kh ON kh.MaKH = hd.MaKH
        //         WHERE NOT EXISTS (SELECT 1 FROM dbo.PhieuKho pk WHERE pk.MaHD = hd.MaHD)
        //            OR hd.MaHD = @MaHDDangGiu
        //         ORDER BY hd.NgayHD DESC, hd.MaHD DESC",
        //         command => command.Parameters.Add("@MaHDDangGiu", SqlDbType.VarChar, 10).Value =
        //             (object?)maHDDangGiu ?? DBNull.Value);
        // }

        // public int LayTonKho(string maSP)
        // {
        //     using var connection = new SqlConnection(conn.ConnectionString);
        //     using var command = new SqlCommand("SELECT TonKho FROM dbo.vw_TonKho WHERE MaSP = @MaSP", connection);
        //     command.Parameters.Add("@MaSP", SqlDbType.VarChar, 10).Value = maSP;
        //     connection.Open();
        //     var ketQua = command.ExecuteScalar();
        //     return ketQua == null || ketQua == DBNull.Value ? 0 : Convert.ToInt32(ketQua);
        // }

        // public void CapNhatPhieuKho(DTOPhieuKho phieu)
        // {
        //     TrongTransaction((connection, transaction) =>
        //     {
        //         using (var command = new SqlCommand(@"
        //             UPDATE dbo.PhieuKho SET Loai = @Loai, Ngay = @Ngay, MaHD = @MaHD, MaNV = @MaNV, GhiChu = @GhiChu
        //             WHERE Id = @Id", connection, transaction))
        //         {
        //             command.Parameters.Add("@Id", SqlDbType.Int).Value = phieu.Id;
        //             command.Parameters.Add("@Loai", SqlDbType.Char, 1).Value = phieu.Loai;
        //             command.Parameters.Add("@Ngay", SqlDbType.DateTime2).Value = phieu.Ngay;
        //             command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = (object?)phieu.MaHD ?? DBNull.Value;
        //             command.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = phieu.MaNV;
        //             command.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 200).Value = phieu.GhiChu;
        //             if (command.ExecuteNonQuery() == 0)
        //                 throw new InvalidOperationException("Phiếu kho không còn tồn tại. Vui lòng chọn lại.");
        //         }
        //         XoaChiTietPhieu(connection, transaction, phieu.Id);
        //         GhiChiTiet(connection, transaction, phieu.Id, phieu.ChiTiet);
        //     });
        // }

        // public void XoaPhieuKho(int id)
        // {
        //     TrongTransaction((connection, transaction) =>
        //     {
        //         XoaChiTietPhieu(connection, transaction, id);
        //         using var command = new SqlCommand("DELETE FROM dbo.PhieuKho WHERE Id = @Id", connection, transaction);
        //         command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        //         if (command.ExecuteNonQuery() == 0)
        //             throw new InvalidOperationException("Phiếu kho không còn tồn tại. Vui lòng chọn lại.");
        //     });
        // }

        //     using var transaction = connection.BeginTransaction();

        //             transaction.Rollback();

        //             if (sqlException.Number == 2601 || sqlException.Number == 2627)
        //                 throw new InvalidOperationException("Hóa đơn này đã được gắn với 1 phiếu xuất khác. Vui lòng chọn hóa đơn khác.", loiLuu);
        //             if (sqlException.Number == 547 && sqlException.Message.Contains("CK_PhieuKho_Loai"))
        //                 throw new InvalidOperationException("Loại phiếu và hóa đơn liên kết không khớp (phiếu Nhập không được gắn hóa đơn, phiếu Xuất bắt buộc phải gắn 1 hóa đơn). Vui lòng kiểm tra lại.", loiLuu);
        #endregion
    }
}
