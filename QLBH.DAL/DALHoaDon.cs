using System.Data;
using Microsoft.Data.SqlClient;
using QLBH.DTO;

namespace QLBH.DAL
{
    public class DALHoaDon : DBConnection
    {
        private DataTable DocDanhSach(string sql, params SqlParameter[] thamSo)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.AddRange(thamSo);
            using var adapter = new SqlDataAdapter(command);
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

        public DataTable LoadDanhSachHoaDon(string maHD = "", DateTime? tuNgay = null,
            DateTime? denNgay = null, string? maKH = null, string? maNV = null) => DocDanhSach(@"
            SELECT hd.MaHD, hd.NgayHD, hd.MaKH, ISNULL(kh.TenKH, N'') AS TenKH,
                hd.MaNV, nv.TenNV,
                hd.MaKH + N' - ' + ISNULL(kh.TenKH, N'') AS KhachHang,
                hd.MaNV + N' - ' + nv.TenNV AS NhanVien,
                COALESCE((
                    SELECT SUM(CONVERT(bigint, ct.SoLuong) * CONVERT(bigint, ct.GiaBan))
                    FROM dbo.ChiTietHoaDon ct WHERE ct.MaHD = hd.MaHD
                ), CONVERT(bigint, 0)) AS ThanhTien,
                hd.MaHD + N' - ' + ISNULL(kh.TenKH, N'') AS HienThi
            FROM dbo.HoaDon hd
            JOIN dbo.KhachHang kh ON hd.MaKH = kh.MaKH
            JOIN dbo.NhanVien nv ON hd.MaNV = nv.MaNV
            WHERE (@MaHD IS NULL OR CHARINDEX(@MaHD, hd.MaHD) > 0)
                AND (@TuNgay IS NULL OR hd.NgayHD >= @TuNgay)
                AND (@DenNgay IS NULL OR CONVERT(date, hd.NgayHD) <= @DenNgay)
                AND (@MaKH IS NULL OR hd.MaKH = @MaKH)
                AND (@MaNV IS NULL OR hd.MaNV = @MaNV)
            ORDER BY hd.NgayHD DESC, hd.MaHD DESC",
            new SqlParameter("@MaHD", SqlDbType.VarChar, -1)
            {
                Value = string.IsNullOrWhiteSpace(maHD) ? DBNull.Value : maHD
            },
            new SqlParameter("@TuNgay", SqlDbType.Date) { Value = (object?)tuNgay ?? DBNull.Value },
            new SqlParameter("@DenNgay", SqlDbType.Date) { Value = (object?)denNgay ?? DBNull.Value },
            new SqlParameter("@MaKH", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(maKH) ? DBNull.Value : maKH
            },
            new SqlParameter("@MaNV", SqlDbType.VarChar, 10)
            {
                Value = string.IsNullOrWhiteSpace(maNV) ? DBNull.Value : maNV
            });

        public DTOHoaDon? LayHoaDon(string maHD)
        {
            using var connection = new SqlConnection(conn.ConnectionString);
            connection.Open();
            using var transaction = connection.BeginTransaction(IsolationLevel.RepeatableRead);
            DTOHoaDon? hoaDon = null;
            using (var command = new SqlCommand(@"
                SELECT hd.MaHD, hd.MaKH, hd.MaNV, hd.NgayHD,
                    ISNULL(kh.TenKH, N'') AS TenKH, nv.TenNV,
                    COALESCE(NULLIF(tl.TenCuaHang, N''), N'Toybox') AS TenCuaHang,
                    ISNULL(tl.DiaChi, N'') AS DiaChiCuaHang,
                    ISNULL(tl.DienThoai, '') AS DienThoaiCuaHang
                FROM dbo.HoaDon hd
                JOIN dbo.KhachHang kh ON kh.MaKH = hd.MaKH
                JOIN dbo.NhanVien nv ON nv.MaNV = hd.MaNV
                LEFT JOIN dbo.ThietLap tl ON tl.Id = 1
                WHERE hd.MaHD = @MaHD;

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
                        NgayHD = reader.IsDBNull(3) ? null : reader.GetDateTime(3),
                        TenKH = reader.GetString(4),
                        TenNV = reader.GetString(5),
                        TenCuaHang = reader.GetString(6),
                        DiaChiCuaHang = reader.GetString(7),
                        DienThoaiCuaHang = reader.GetString(8)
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

        public void LuuHoaDon(DTOHoaDon hoaDon) => GhiHoaDon(hoaDon, false);
        public void CapNhatHoaDon(DTOHoaDon hoaDon) => GhiHoaDon(hoaDon, true);

        private void GhiHoaDon(DTOHoaDon hoaDon, bool capNhat)
        {
            DateTime ngayHD = hoaDon.NgayHD ?? throw new ArgumentException("Ngày hóa đơn không hợp lệ.");
            TrongTransaction((connection, transaction) =>
            {
                string sql = capNhat
                    ? @"UPDATE dbo.HoaDon SET MaKH = @MaKH, MaNV = @MaNV,
                        NgayHD = @NgayHD, ThanhTien = @ThanhTien WHERE MaHD = @MaHD"
                    : @"INSERT INTO dbo.HoaDon (MaHD, MaKH, MaNV, NgayHD, NgayNhan, ThanhTien)
                        VALUES (@MaHD, @MaKH, @MaNV, @NgayHD, NULL, @ThanhTien)";
                using (var command = new SqlCommand(sql, connection, transaction))
                {
                    command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = hoaDon.MaHD;
                    command.Parameters.Add("@MaKH", SqlDbType.VarChar, 10).Value = hoaDon.MaKH;
                    command.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = hoaDon.MaNV;
                    command.Parameters.Add("@NgayHD", SqlDbType.DateTime).Value = ngayHD;
                    command.Parameters.Add("@ThanhTien", SqlDbType.Int).Value = hoaDon.ThanhTien;
                    if (command.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Hóa đơn không còn tồn tại. Vui lòng chọn lại hóa đơn.");
                }

                KiemTraTonKho(connection, transaction, hoaDon);

                if (capNhat)
                    XoaChiTiet(connection, transaction, hoaDon.MaHD);

                using (var detailCommand = new SqlCommand(@"
                    INSERT INTO dbo.ChiTietHoaDon (MaHD, MaSP, SoLuong, GiaBan)
                    VALUES (@MaHD, @MaSP, @SoLuong, @GiaBan)", connection, transaction))
                {
                    detailCommand.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = hoaDon.MaHD;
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
                }

                // Hóa đơn, chi tiết và phiếu xuất được ghi trong cùng một giao dịch.
                DongBoPhieuXuat(connection, transaction, hoaDon, ngayHD);
            });
        }

        private static void KiemTraTonKho(SqlConnection connection,
            SqlTransaction transaction, DTOHoaDon hoaDon)
        {
            var dongSanPham = hoaDon.ChiTiet.OrderBy(d => d.MaSP, StringComparer.OrdinalIgnoreCase).ToList();

            // Khóa theo cùng thứ tự mã sản phẩm giữa các hóa đơn để hạn chế xung đột.
            using (var khoa = new SqlCommand(@"
                SELECT MaSP FROM dbo.SanPham WITH (UPDLOCK, HOLDLOCK)
                WHERE MaSP = @MaSP", connection, transaction))
            {
                khoa.Parameters.Add("@MaSP", SqlDbType.VarChar, 10);
                foreach (var dong in dongSanPham)
                {
                    khoa.Parameters["@MaSP"].Value = dong.MaSP;
                    if (khoa.ExecuteScalar() == null)
                        throw new InvalidOperationException($"Sản phẩm {dong.MaSP} không còn tồn tại.");
                }
            }

            // Khi sửa, cộng lại số lượng đã xuất của chính hóa đơn này.
            // Như vậy phần số lượng cũ không bị trừ lần thứ hai.
            using var command = new SqlCommand(@"
                SELECT v.TonKho + COALESCE((
                    SELECT SUM(CONVERT(bigint, ct.SoLuong))
                    FROM dbo.PhieuKho p
                    JOIN dbo.ChiTietPhieuKho ct ON ct.PhieuId = p.Id
                    WHERE p.MaHD = @MaHD AND p.Loai = 'X' AND ct.MaSP = @MaSP
                ), CONVERT(bigint, 0))
                FROM dbo.vw_TonKho v WHERE v.MaSP = @MaSP", connection, transaction);
            command.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = hoaDon.MaHD;
            command.Parameters.Add("@MaSP", SqlDbType.VarChar, 10);
            foreach (var dong in dongSanPham)
            {
                command.Parameters["@MaSP"].Value = dong.MaSP;
                object? ketQua = command.ExecuteScalar();
                if (ketQua == null || ketQua == DBNull.Value)
                    throw new InvalidOperationException($"Không xác định được tồn kho sản phẩm {dong.MaSP}.");
                long soLuongKhaDung = Convert.ToInt64(ketQua);
                if (dong.SoLuong > soLuongKhaDung)
                    throw new InvalidOperationException(
                        $"Sản phẩm {dong.MaSP} - {dong.TenSP} chỉ còn {Math.Max(0L, soLuongKhaDung):N0} sản phẩm có thể bán. " +
                        $"Số lượng yêu cầu: {dong.SoLuong:N0}.");
            }
        }

        private static void DongBoPhieuXuat(SqlConnection connection,
            SqlTransaction transaction, DTOHoaDon hoaDon, DateTime ngayHD)
        {
            int phieuId;
            using (var timPhieu = new SqlCommand(@"
                SELECT Id FROM dbo.PhieuKho WITH (UPDLOCK, HOLDLOCK)
                WHERE MaHD = @MaHD AND Loai = 'X'", connection, transaction))
            {
                timPhieu.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = hoaDon.MaHD;
                object? id = timPhieu.ExecuteScalar();
                phieuId = id == null ? 0 : Convert.ToInt32(id);
            }

            if (phieuId == 0)
            {
                using var taoPhieu = new SqlCommand(@"
                    INSERT INTO dbo.PhieuKho (Loai, Ngay, MaHD, MaNV, GhiChu)
                    OUTPUT INSERTED.Id
                    VALUES ('X', @Ngay, @MaHD, @MaNV, N'Xuất theo hóa đơn')", connection, transaction);
                taoPhieu.Parameters.Add("@Ngay", SqlDbType.DateTime2).Value = ngayHD;
                taoPhieu.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = hoaDon.MaHD;
                taoPhieu.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = hoaDon.MaNV;
                phieuId = Convert.ToInt32(taoPhieu.ExecuteScalar());
            }
            else
            {
                using (var suaPhieu = new SqlCommand(@"
                    UPDATE dbo.PhieuKho SET Ngay = @Ngay, MaNV = @MaNV WHERE Id = @Id",
                    connection, transaction))
                {
                    suaPhieu.Parameters.Add("@Ngay", SqlDbType.DateTime2).Value = ngayHD;
                    suaPhieu.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = hoaDon.MaNV;
                    suaPhieu.Parameters.Add("@Id", SqlDbType.Int).Value = phieuId;
                    suaPhieu.ExecuteNonQuery();
                }
                using var xoaDong = new SqlCommand(
                    "DELETE FROM dbo.ChiTietPhieuKho WHERE PhieuId = @Id", connection, transaction);
                xoaDong.Parameters.Add("@Id", SqlDbType.Int).Value = phieuId;
                xoaDong.ExecuteNonQuery();
            }

            using var themDong = new SqlCommand(@"
                INSERT INTO dbo.ChiTietPhieuKho (PhieuId, MaSP, SoLuong, DonGia)
                VALUES (@PhieuId, @MaSP, @SoLuong, @DonGia)", connection, transaction);
            themDong.Parameters.Add("@PhieuId", SqlDbType.Int).Value = phieuId;
            themDong.Parameters.Add("@MaSP", SqlDbType.VarChar, 10);
            themDong.Parameters.Add("@SoLuong", SqlDbType.Int);
            themDong.Parameters.Add("@DonGia", SqlDbType.Int);
            foreach (var dong in hoaDon.ChiTiet)
            {
                themDong.Parameters["@MaSP"].Value = dong.MaSP;
                themDong.Parameters["@SoLuong"].Value = dong.SoLuong;
                themDong.Parameters["@DonGia"].Value = dong.GiaBan;
                themDong.ExecuteNonQuery();
            }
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
                using (var khoa = new SqlCommand(@"
                    SELECT MaHD FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK) WHERE MaHD = @MaHD",
                    connection, transaction))
                {
                    khoa.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                    if (khoa.ExecuteScalar() == null)
                        throw new InvalidOperationException("Hóa đơn không còn tồn tại. Vui lòng chọn lại hóa đơn.");
                }

                // ChiTietPhieuKho có ON DELETE CASCADE. Xóa phiếu xuất trước hóa đơn
                // để khôi phục tồn kho và đáp ứng khóa ngoại PhieuKho.MaHD.
                using (var xoaPhieu = new SqlCommand(
                    "DELETE FROM dbo.PhieuKho WHERE MaHD = @MaHD AND Loai = 'X'", connection, transaction))
                {
                    xoaPhieu.Parameters.Add("@MaHD", SqlDbType.VarChar, 10).Value = maHD;
                    xoaPhieu.ExecuteNonQuery();
                }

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
            // Giữ dữ liệu tồn kho nhất quán tới lúc ghi xong phiếu xuất.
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
                    if (transaction.Connection != null)
                        transaction.Rollback();
                }
                catch (Exception loiRollback)
                {
                    throw new AggregateException("Không thể xử lý hóa đơn; cần kiểm tra lại kết nối cơ sở dữ liệu.", loiLuu, loiRollback);
                }
                if (loiLuu is SqlException sqlException)
                {
                    if (sqlException.Number == 2601 || sqlException.Number == 2627)
                        throw new InvalidOperationException("Mã hóa đơn đã tồn tại hoặc chi tiết bị trùng. Vui lòng kiểm tra lại.", loiLuu);
                    if (sqlException.Number == 547)
                        throw new InvalidOperationException("Dữ liệu đang được tham chiếu hoặc khách hàng, nhân viên, sản phẩm không còn tồn tại. Vui lòng tải lại dữ liệu.", loiLuu);
                    if (sqlException.Number == 1205)
                        throw new InvalidOperationException("Dữ liệu đang được xử lý bởi người dùng khác. Vui lòng thử lại.", loiLuu);
                }
                throw;
            }
        }
    }
}
