using Microsoft.Data.SqlClient;

namespace BilliardsClub.DAL
{
    public static class DBConnection
    {
        private static readonly string[] CandidateConnectionStrings =
        {
            @"Server=.\SQLEXPRESS;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;",
            @"Server=(localdb)\MSSQLLocalDB;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;",
            @"Server=.;Database=BilliardsDB;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=2;"
        };

        private static bool _initialized;
        private static string _activeConnectionString = CandidateConnectionStrings[0];

        public static bool UseSqlServer { get; private set; }
        public static string DataSourceStatus { get; private set; } = "Chưa kiểm tra kết nối";

        /// <summary>
        /// Tự động kiểm tra kết nối SQL Server (BilliardsDB).
        /// Nếu CSDL chưa được khởi tạo hoặc chưa chạy SQL Server, tự động chuyển sang kho dữ liệu DataTable mô phỏng (In-Memory) để ứng dụng luôn vận hành mượt mà.
        /// </summary>
        public static void EnsureInitialized()
        {
            if (_initialized) return;

            foreach (string cs in CandidateConnectionStrings)
            {
                try
                {
                    using var conn = new SqlConnection(cs);
                    conn.Open();
                    using var cmd = new SqlCommand("SELECT COUNT(1) FROM dbo.BanBida", conn);
                    _ = cmd.ExecuteScalar();
                    _activeConnectionString = cs;
                    UseSqlServer = true;
                    DataSourceStatus = $"SQL Server ({conn.DataSource} / BilliardsDB)";
                    _initialized = true;
                    return;
                }
                catch
                {
                    // Thử chuỗi kết nối tiếp theo
                }
            }

            UseSqlServer = false;
            DataSourceStatus = "In-Memory DataSet/DataTable (Offline Demo - Chưa chạy ScriptDB.sql)";
            _initialized = true;
        }

        public static SqlConnection GetConnection()
        {
            EnsureInitialized();
            return new SqlConnection(_activeConnectionString);
        }
    }
}
