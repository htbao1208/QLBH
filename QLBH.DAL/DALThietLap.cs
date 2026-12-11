using System.Data;
using Microsoft.Data.SqlClient;
using QLBH.DTO;

namespace QLBH.DAL
{
    public class DALThietLap : DBConnection
    {
        public DTOThietLap? LayThietLap()
        {
            const string sql = @"SELECT TenCuaHang, DiaChi, DienThoai, CanhBaoTon,
                                        CAST(CASE WHEN Logo IS NULL THEN 0 ELSE 1 END AS bit), TenTepLogo
                                 FROM dbo.ThietLap
                                 WHERE Id = 1";
            using var ketNoi = new SqlConnection(conn.ConnectionString);
            using var cmd = new SqlCommand(sql, ketNoi);
            ketNoi.Open();

            using var reader = cmd.ExecuteReader(CommandBehavior.SingleRow);
            if (!reader.Read())
                return null;

            return new DTOThietLap
            {
                TenCuaHang = reader.GetString(0),
                DiaChi = reader.GetString(1),
                DienThoai = reader.GetString(2),
                CanhBaoTon = reader.GetInt32(3),
                CoLogo = reader.GetBoolean(4),
                TenTepLogo = reader.IsDBNull(5) ? null : reader.GetString(5)
            };
        }

        public async Task<byte[]?> LayLogoAsync()
        {
            const string sql = "SELECT Logo FROM dbo.ThietLap WHERE Id = 1;";
            using var ketNoi = new SqlConnection(conn.ConnectionString);
            using var cmd = new SqlCommand(sql, ketNoi);
            await ketNoi.OpenAsync().ConfigureAwait(false);
            return (await cmd.ExecuteScalarAsync().ConfigureAwait(false)) as byte[];
        }

        public void LuuThietLap(DTOThietLap thietLap, byte[]? logoMoi)
        {
            const string sql = @"
                UPDATE dbo.ThietLap WITH (UPDLOCK, SERIALIZABLE)
                SET TenCuaHang = @TenCuaHang, DiaChi = @DiaChi,
                    DienThoai = @DienThoai, CanhBaoTon = @CanhBaoTon,
                    Logo = CASE WHEN @Logo IS NULL THEN Logo ELSE @Logo END,
                    TenTepLogo = CASE WHEN @Logo IS NULL THEN TenTepLogo ELSE @TenTepLogo END
                WHERE Id = 1;

                IF @@ROWCOUNT = 0
                    INSERT dbo.ThietLap (Id, TenCuaHang, DiaChi, DienThoai, CanhBaoTon, Logo, TenTepLogo)
                    VALUES (1, @TenCuaHang, @DiaChi, @DienThoai, @CanhBaoTon, @Logo, @TenTepLogo);";

            using var ketNoi = new SqlConnection(conn.ConnectionString);
            ketNoi.Open();
            using var giaoDich = ketNoi.BeginTransaction();
            using var cmd = new SqlCommand(sql, ketNoi, giaoDich);
            cmd.Parameters.Add("@TenCuaHang", SqlDbType.NVarChar, 100).Value = thietLap.TenCuaHang;
            cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 150).Value = thietLap.DiaChi;
            cmd.Parameters.Add("@DienThoai", SqlDbType.VarChar, 20).Value = thietLap.DienThoai;
            cmd.Parameters.Add("@CanhBaoTon", SqlDbType.Int).Value = thietLap.CanhBaoTon;
            cmd.Parameters.Add("@Logo", SqlDbType.VarBinary, -1).Value = (object?)logoMoi ?? DBNull.Value;
            cmd.Parameters.Add("@TenTepLogo", SqlDbType.NVarChar, 255).Value =
                (object?)(logoMoi != null ? thietLap.TenTepLogo : null) ?? DBNull.Value;

            cmd.ExecuteNonQuery();
            giaoDich.Commit();
        }
    }
}
