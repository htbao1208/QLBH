using Microsoft.Data.SqlClient;

namespace QLBH.DAL
{
    public abstract class DBConnection
    {
        protected SqlConnection conn = TaoKetNoi();

        private static SqlConnection TaoKetNoi()
        {
            var connection = new SqlConnectionStringBuilder(@"Data Source=.\SQLEXPRESS;
                  Initial Catalog=QLBH;
                  Integrated Security=True;
                  Encrypt=False;
                  TrustServerCertificate=True");
            string? mayChu = Environment.GetEnvironmentVariable("QLBH_SQL_SERVER");
            if (!string.IsNullOrWhiteSpace(mayChu))
                connection.DataSource = mayChu.Trim();

            return new SqlConnection(connection.ConnectionString);
        }
       /* protected const string ConnectionString =
           @"Data Source=.\SQLEXPRESS;
              Initial Catalog=QLBH;
              Integrated Security=True;
              Encrypt=True;
              TrustServerCertificate=True";*/
    }
}
