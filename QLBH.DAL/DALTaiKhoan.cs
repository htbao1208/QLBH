using System;
using Microsoft.Data.SqlClient;
using QLBH.DTO;
using System.Data;

namespace QLBH.DAL
{
    public class DALTaiKhoan : DBConnection
    {
        public (string TenDangNhap, byte[] MatKhauHash, byte[] Muoi, bool QuanTri)? LayThongTinDangNhap(string tenDangNhap)
        {
            const string sql = @"SELECT TenDangNhap, MatKhauHash, Muoi, QuanTri
                                 FROM dbo.TaiKhoan
                                 WHERE TenDangNhap = @TenDangNhap
                                   AND HoatDong = 1
                                   AND (KhoaDen IS NULL OR KhoaDen <= SYSUTCDATETIME())";
            using var connection = new SqlConnection(conn.ConnectionString);
            using var command = new SqlCommand(sql, connection);
            command.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 40).Value = tenDangNhap;

            connection.Open();
            using var reader = command.ExecuteReader(CommandBehavior.SingleRow);
            if (!reader.Read())
                return null;

            return (reader.GetString(0), reader.GetFieldValue<byte[]>(1),
                    reader.GetFieldValue<byte[]>(2), reader.GetBoolean(3));
        }

        public DataTable loadTaiKhoan()
        {
            try
            {
                conn.Open();
                using SqlDataAdapter da = new SqlDataAdapter(@"SELECT tk.TenDangNhap, tk.MaNV, nv.TenNV, tk.QuanTri, tk.HoatDong
                    FROM TaiKhoan tk INNER JOIN NhanVien nv ON tk.MaNV = nv.MaNV ORDER BY tk.TenDangNhap", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            catch (SqlException ex) when (ex.Number == 208)
            {
                throw new InvalidOperationException("Database chưa có bảng Tài khoản hoặc Nhân viên. Vui lòng sử dụng bản SQL đầy đủ của nhóm.");
            }
            finally { conn.Close(); }
        }

        public bool KiemTraTenDangNhap(string tenDangNhap)
        {
            return KiemTraTonTai("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap = @GiaTri", tenDangNhap, 40);
        }

        public bool NhanVienDaCoTaiKhoan(string maNV)
        {
            return KiemTraTonTai("SELECT COUNT(*) FROM TaiKhoan WHERE MaNV = @GiaTri", maNV, 10);
        }

        private bool KiemTraTonTai(string sql, string giaTri, int doDai)
        {
            try
            {
                conn.Open();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@GiaTri", SqlDbType.VarChar, doDai).Value = giaTri;
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
            finally { conn.Close(); }
        }

        public bool InsertTaiKhoan(DTOTaiKhoan tk)
        {
            try
            {
                conn.Open();
                using SqlCommand cmd = new SqlCommand(@"INSERT INTO TaiKhoan (TenDangNhap, MaNV, MatKhauHash, Muoi, KhoiPhucHash, QuanTri, HoatDong, SoLanSai, KhoaDen, SaiKhoiPhuc, KhoaKhoiPhucDen)
                    VALUES (@TenDangNhap, @MaNV, @MatKhauHash, @Muoi, @KhoiPhucHash, @QuanTri, @HoatDong, 0, NULL, 0, NULL)", conn);
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 40).Value = tk.TenDangNhap;
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = tk.MaNV;
                cmd.Parameters.Add("@QuanTri", SqlDbType.Bit).Value = tk.QuanTri;
                cmd.Parameters.Add("@HoatDong", SqlDbType.Bit).Value = tk.HoatDong;
                GanMatKhau(cmd, tk);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc nhân viên đã có tài khoản.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Nhân viên hoặc dữ liệu liên quan không còn hợp lệ.");
            }
            finally { conn.Close(); }
        }

        public bool UpdateTaiKhoan(DTOTaiKhoan tk)
        {
            try
            {
                conn.Open();
                string sql = "UPDATE TaiKhoan SET QuanTri = @QuanTri";
                if (tk.MatKhauHash.Length > 0)
                    sql += ", MatKhauHash = @MatKhauHash, Muoi = @Muoi, KhoiPhucHash = @KhoiPhucHash, SoLanSai = 0, KhoaDen = NULL, SaiKhoiPhuc = 0, KhoaKhoiPhucDen = NULL";
                sql += " WHERE TenDangNhap = @TenDangNhap AND MaNV = @MaNV";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 40).Value = tk.TenDangNhap;
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = tk.MaNV;
                cmd.Parameters.Add("@QuanTri", SqlDbType.Bit).Value = tk.QuanTri;
                if (tk.MatKhauHash.Length > 0)
                    GanMatKhau(cmd, tk);
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc nhân viên đã có tài khoản.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Nhân viên hoặc dữ liệu liên quan không còn hợp lệ.");
            }
            finally { conn.Close(); }
        }

        public bool UpdateTrangThai(string tenDangNhap, bool hoatDongCu)
        {
            try
            {
                conn.Open();
                using SqlCommand cmd = new SqlCommand("UPDATE TaiKhoan SET HoatDong = @HoatDongMoi WHERE TenDangNhap = @TenDangNhap AND HoatDong = @HoatDongCu", conn);
                cmd.Parameters.Add("@TenDangNhap", SqlDbType.VarChar, 40).Value = tenDangNhap;
                cmd.Parameters.Add("@HoatDongCu", SqlDbType.Bit).Value = hoatDongCu;
                cmd.Parameters.Add("@HoatDongMoi", SqlDbType.Bit).Value = !hoatDongCu;
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Tên đăng nhập hoặc nhân viên đã có tài khoản.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Nhân viên hoặc dữ liệu liên quan không còn hợp lệ.");
            }
            finally { conn.Close(); }
        }

        private void GanMatKhau(SqlCommand cmd, DTOTaiKhoan tk)
        {
            cmd.Parameters.Add("@MatKhauHash", SqlDbType.Binary, 32).Value = tk.MatKhauHash;
            cmd.Parameters.Add("@Muoi", SqlDbType.Binary, 16).Value = tk.Muoi;
            cmd.Parameters.Add("@KhoiPhucHash", SqlDbType.Binary, 32).Value = tk.KhoiPhucHash;
        }
    }
}
