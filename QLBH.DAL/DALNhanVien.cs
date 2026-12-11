using System;
using Microsoft.Data.SqlClient;
using QLBH.DTO;
using System.Data;

namespace QLBH.DAL
{
    public class DALNhanVien : DBConnection
    {
        public DataTable loadNhanVien()
        {
            return SearchNhanVien("");
        }

        public DataTable SearchNhanVien(string tuKhoa)
        {
            try
            {
                conn.Open();
                using SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT MaNV, TenNV, GioiTinh, DiaChi, DienThoai FROM NhanVien WHERE MaNV LIKE @TuKhoa ESCAPE '~' OR TenNV LIKE @TuKhoa ESCAPE '~' ORDER BY MaNV", conn);
                string tim = tuKhoa.Replace("~", "~~").Replace("%", "~%").Replace("_", "~_").Replace("[", "~[");
                da.SelectCommand.Parameters.Add("@TuKhoa", SqlDbType.NVarChar, 102).Value = "%" + tim + "%";
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
            finally { conn.Close(); }
        }

        public bool KiemTraTonTai(string maNV)
        {
            return DemDuLieu("SELECT COUNT(*) FROM NhanVien WHERE MaNV = @MaNV", maNV) > 0;
        }

        private int DemDuLieu(string sql, string maNV)
        {
            try
            {
                conn.Open();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = maNV;
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
            finally { conn.Close(); }
        }

        public bool InsertNhanVien(DTONhanVien nv)
        {
            return LuuNhanVien("INSERT INTO NhanVien (MaNV, TenNV, GioiTinh, DiaChi, DienThoai) VALUES (@MaNV, @TenNV, @GioiTinh, @DiaChi, @DienThoai)", nv);
        }

        public bool UpdateNhanVien(DTONhanVien nv)
        {
            return LuuNhanVien("UPDATE NhanVien SET TenNV = @TenNV, GioiTinh = @GioiTinh, DiaChi = @DiaChi, DienThoai = @DienThoai WHERE MaNV = @MaNV", nv);
        }

        private bool LuuNhanVien(string sql, DTONhanVien nv)
        {
            try
            {
                conn.Open();
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = nv.MaNV;
                cmd.Parameters.Add("@TenNV", SqlDbType.NVarChar, 50).Value = nv.TenNV;
                cmd.Parameters.Add("@GioiTinh", SqlDbType.Bit).Value = nv.GioiTinh.HasValue ? (object)nv.GioiTinh.Value : DBNull.Value;
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 50).Value = nv.DiaChi == "" ? (object)DBNull.Value : nv.DiaChi;
                cmd.Parameters.Add("@DienThoai", SqlDbType.VarChar, 15).Value = nv.DienThoai == "" ? (object)DBNull.Value : nv.DienThoai;
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Mã nhân viên đã tồn tại.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Không thể thực hiện vì dữ liệu nhân viên đang có liên kết.");
            }
            finally { conn.Close(); }
        }

        public bool DeleteNhanVien(string maNV)
        {
            try
            {
                conn.Open();
                using SqlCommand cmd = new SqlCommand("DELETE FROM NhanVien WHERE MaNV = @MaNV", conn);
                cmd.Parameters.Add("@MaNV", SqlDbType.VarChar, 10).Value = maNV;
                return cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                throw new InvalidOperationException("Mã nhân viên đã tồn tại.");
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                throw new InvalidOperationException("Không thể thực hiện vì dữ liệu nhân viên đang có liên kết.");
            }
            finally { conn.Close(); }
        }
    }
}
