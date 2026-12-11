using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;
using QLBH.DTO;

namespace QLBH.DAL
{
    public class DALHoaDon : DBConnection
    {
        private DataTable DocDanhSach(string sql)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            using var adapter = new SqlDataAdapter(sql, connection);
            var table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public DataTable LoadKhachHang() => DocDanhSach(
            "SELECT MaKH, MaKH + N' - ' + ISNULL(TenKH, N'') AS HienThi FROM dbo.KhachHang ORDER BY MaKH");

        public DataTable LoadNhanVien() => DocDanhSach(
            "SELECT MaNV, MaNV + N' - ' + TenNV AS HienThi FROM dbo.NhanVien ORDER BY MaNV");

        public DataTable LoadSanPham() => DocDanhSach(
            "SELECT MaSP, TenSP, DVTinh, DonGia, MaSP + N' - ' + TenSP AS HienThi FROM dbo.SanPham ORDER BY MaSP");

        public DataTable LoadDanhSachHoaDon() => DocDanhSach(@"
            SELECT hd.MaHD, hd.MaHD + N' - ' + ISNULL(kh.TenKH, N'') AS HienThi
            FROM dbo.HoaDon hd JOIN dbo.KhachHang kh ON hd.MaKH = kh.MaKH
            ORDER BY hd.NgayHD DESC, hd.MaHD DESC");

        public DTOHoaDon? LayHoaDon(string maHD)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            connection.Open();
            // Giữ thông tin đầu đơn nhất quán với các dòng chi tiết đang đọc.
            /* using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);*/
            using var transaction = connection.BeginTransaction(System.Data.IsolationLevel.Serializable);
            DTOHoaDon? hoaDon = null;
            using (var command = new SqlCommand(@"
                SELECT MaHD, MaKH, MaNV, NgayHD FROM dbo.HoaDon WHERE MaHD = @MaHD;
                SELECT ct.MaSP, sp.TenSP, sp.DVTinh, ct.SoLuong, ct.GiaBan
                FROM dbo.ChiTietHoaDon ct JOIN dbo.SanPham sp ON ct.MaSP = sp.MaSP
                WHERE ct.MaHD = @MaHD ORDER BY ct.MaSP", connection, transaction))
            {
                command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    hoaDon = new DTOHoaDon
                    {
                        MaHD = reader.GetString(0),
                        MaKH = reader.GetString(1),
                        MaNV = reader.GetString(2),
                        NgayHD = reader.IsDBNull(3) ? DateTime.Today : reader.GetDateTime(3)
                    };
                }
                reader.NextResult();
                while (hoaDon != null && reader.Read())
                {
                    hoaDon.ChiTiet.Add(new DTOChiTietHoaDon
                    {
                        MaSP = reader.GetString(0),
                        TenSP = reader.GetString(1),
                        DVTinh = reader.IsDBNull(2) ? string.Empty : reader.GetString(2),
                        SoLuong = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                        GiaBan = reader.IsDBNull(4) ? 0 : reader.GetInt32(4)
                    });
                }
            }
            transaction.Commit();
            return hoaDon;
        }
        private static string TaoMaHoaDonMoi(SqlConnection connection, SqlTransaction transaction, DateTime ngayHoaDon)
        {
            string tienTo = ngayHoaDon.ToString("yy'/'MM'/'", CultureInfo.InvariantCulture);
            const string sql = @"SELECT ISNULL (MAX(TRY_CONVERT(int, RIGHT(MaHD, 4))), 0) + 1
                               FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)
                               WHERE MaHD LIKE @TienTo + '%' AND LEN(MaHD) = 10";
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@TienTo", SqlDbType.VarChar, 6).Value = tienTo;
            int soThuTu = Convert.ToInt32(command.ExecuteScalar());
            if (soThuTu > 9999)
            {
                throw new InvalidOperationException("Số lượng hóa đơn trong tháng đã vượt quá 9999. Vui lòng liên hệ quản trị viên để xử lý.");
            }    
            return tienTo + soThuTu.ToString("D4", CultureInfo.InvariantCulture);
        }
        //Kiểm tra tồn kho trước khi lưu hóa đơn
        private static void KiemTraTonKho(SqlConnection connection, SqlTransaction transaction, IEnumerable<DTOChiTietHoaDon> chiTiet)
        {
            const string sql = @"SELECT COALESCE(SUM(CASE
                WHEN pk.Loai = 'N' THEN CONVERT(bigint, ct.SoLuong)
                WHEN pk.Loai = 'X' THEN -CONVERT(bigint, ct.SoLuong)
                ELSE 0 END), 0)
                FROM dbo.ChiTietPhieuKho ct WITH (UPDLOCK, HOLDLOCK)
                INNER JOIN dbo.PhieuKho pk ON pk.Id = ct.PhieuId
                WHERE ct.MaSP = @MaSP";
            using var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.Add("@MaSP", SqlDbType.VarChar, 10);

            // Kiểm tra theo cùng thứ tự mã.
            foreach (var dong in chiTiet.OrderBy(dong => dong.MaSP, StringComparer.OrdinalIgnoreCase))
            {
                command.Parameters["@MaSP"].Value = dong.MaSP;
                long tonKho = Convert.ToInt64(command.ExecuteScalar() ?? 0);
                if (dong.SoLuong > tonKho)
                {
                    throw new InvalidOperationException(
                        $"Sản phẩm {dong.MaSP} chỉ còn {tonKho} đơn vị, không đủ để bán {dong.SoLuong}. "
                        + "Vui lòng giảm số lượng hoặc xóa sản phẩm khỏi hóa đơn.");
                }
            }
        }

        public void LuuHoaDon(DTOHoaDon hoaDon) => GhiHoaDon(hoaDon, false);
        public void CapNhatHoaDon(DTOHoaDon hoaDon) => GhiHoaDon(hoaDon, true);

        private void GhiHoaDon(DTOHoaDon hoaDon, bool capNhat)
        {
            string maHD = hoaDon.MaHD;
            TrongTransaction((connection, transaction) =>
            {
                if (capNhat)
                {
                    // Trả lượng xuất cũ về tồn kho trong giao dịch trước khi kiểm tra số lượng mới.
                    XoaChiTietKho(connection, transaction, maHD);
                }

                KiemTraTonKho(connection, transaction, hoaDon.ChiTiet);
                if (!capNhat)
                    maHD = TaoMaHoaDonMoi(connection, transaction, hoaDon.NgayHD);

                string sql = capNhat
                    ? @"UPDATE dbo.HoaDon SET MaKH = @MaKH, MaNV = @MaNV,
                        NgayHD = @NgayHD, ThanhTien = @ThanhTien WHERE MaHD = @MaHD"
                    : @"INSERT INTO dbo.HoaDon (MaHD, MaKH, MaNV, NgayHD, NgayNhan, ThanhTien)
                        VALUES (@MaHD, @MaKH, @MaNV, @NgayHD, NULL, @ThanhTien)";
                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                    command.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = hoaDon.MaKH;
                    command.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = hoaDon.MaNV;
                    command.Parameters.Add("@NgayHD", SqlDbType.DateTime).Value = hoaDon.NgayHD;
                    command.Parameters.Add("@ThanhTien", SqlDbType.Int).Value = hoaDon.ThanhTien;
                    if (command.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Hóa đơn không còn tồn tại. Vui lòng chọn lại hóa đơn.");
                }

                if (capNhat)
                    XoaChiTiet(connection, transaction, maHD);

                using var detailCommand = new SqlCommand(@"
                    INSERT INTO dbo.ChiTietHoaDon (MaHD, MaSP, SoLuong, GiaBan)
                    VALUES (@MaHD, @MaSP, @SoLuong, @GiaBan)", connection, transaction);
                detailCommand.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                detailCommand.Parameters.Add("@MaSP", SqlDbType.VarChar, 10);
                detailCommand.Parameters.Add("@SoLuong", SqlDbType.Int);
                detailCommand.Parameters.Add("@GiaBan", SqlDbType.Int);
                foreach (var dong in hoaDon.ChiTiet)
                {
                    detailCommand.Parameters["@MaSP"].Value = dong.MaSP;
                    detailCommand.Parameters["@SoLuong"].Value = dong.SoLuong;
                    detailCommand.Parameters["@GiaBan"].Value = dong.GiaBan;
                    detailCommand.ExecuteNonQuery();
                }
                //Tạp phiếu kho xuất theo hóa đơn
                int phieuId;
                using (var khoCommand = new SqlCommand(@"INSERT INTO dbo.PhieuKho
                                                               (Loai, Ngay, MaHD, MaNV, GhiChu)
                                                      VALUES
                                                               ('X', @Ngay, @MaHD, @MaNV, @GhiChu);
                                                      SELECT CAST(SCOPE_IDENTITY() AS INT)", connection, transaction))
                {
                    khoCommand.Parameters.Add("@Ngay", SqlDbType.DateTime2).Value = hoaDon.NgayHD;
                    khoCommand.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                    khoCommand.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = hoaDon.MaNV;
                    //khoCommand.Parameters.Add("@Loai", SqlDbType.Int).Value = 1; // Giả sử 1 đại diện cho loại phiếu kho
                    khoCommand.Parameters.Add("@GhiChu", SqlDbType.NVarChar, 200).Value = "Xuất theo hóa đơn";
                    phieuId = (int)khoCommand.ExecuteScalar();
                }
                //Tạo chi tiết phiếu xuất kho
                using (var chiTietKhoCommand = new SqlCommand(@"INSERT INTO dbo.ChiTietPhieuKho 
                                                                       (PhieuId, MaSP, SoLuong, DonGia) 
                                                                SELECT @PhieuId, MaSP, SoLuong, GiaBan
                                                                FROM dbo.ChiTietHoaDon
                                                                WHERE MaHD = @MaHD", connection, transaction))
                {
                    chiTietKhoCommand.Parameters.Add("@PhieuId", SqlDbType.Int).Value = phieuId;
                    chiTietKhoCommand.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                    chiTietKhoCommand.ExecuteNonQuery();
                }
            });
            hoaDon.MaHD = maHD;
        }
        private static void XoaChiTietKho(SqlConnection connection, SqlTransaction transaction, string maHD)
        {
            using var command = new SqlCommand(@"
                DELETE ct FROM dbo.ChiTietPhieuKho ct INNER JOIN dbo.PhieuKho pk ON pk.Id = ct.PhieuId WHERE pk.MaHD = @MaHD;
                DELETE FROM dbo.PhieuKho WHERE MaHD = @MaHD; ", connection, transaction);
            command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
            command.ExecuteNonQuery();
        }

        private static void XoaChiTiet(SqlConnection connection, SqlTransaction transaction, string maHD)
        {
            using var command = new SqlCommand("DELETE FROM dbo.ChiTietHoaDon WHERE MaHD = @MaHD", connection, transaction);
            command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
            command.ExecuteNonQuery();
        }

        public void XoaHoaDon(string maHD)
        {
            TrongTransaction((connection, transaction) =>
            {
                // Xóa bảng con trước để giữ đúng khóa ngoại của SQL mẫu.
                XoaChiTiet(connection, transaction, maHD);
                using var command = new SqlCommand("DELETE FROM dbo.HoaDon WHERE MaHD = @MaHD", connection, transaction);
                command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                if (command.ExecuteNonQuery() == 0)
                    throw new InvalidOperationException("Hóa đơn không còn tồn tại. Vui lòng chọn lại hóa đơn.");
            });
        }

        private void TrongTransaction(Action<SqlConnection, SqlTransaction> thucHien)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                thucHien(connection, transaction);
                transaction.Commit();
            }
            catch (Exception loiLuu)
            {
                try
                {
                    transaction.Rollback();
                }
                catch (Exception loiRollback)
                {
                    throw new AggregateException("Không thể xử lý hóa đơn; cần kiểm tra lại kết nối cơ sở dữ liệu.", loiLuu, loiRollback);
                }
                if (loiLuu is SqlException sqlException)
                {
                    if (sqlException.Number == 2601 || sqlException.Number == 2627)
                    {
                        throw new InvalidOperationException(
                            $"Lỗi SQL {sqlException.Number}: "
                            + sqlException.Message,
                            loiLuu);
                    }
                    if (sqlException.Number == 547)
                        throw new InvalidOperationException("Dữ liệu đang được tham chiếu hoặc khách hàng, nhân viên, sản phẩm không còn tồn tại. Vui lòng tải lại dữ liệu.", loiLuu);
                }
                throw;
            }
        }
    }
}
