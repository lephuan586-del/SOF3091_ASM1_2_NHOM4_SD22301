using CoffeeShop.Tests.Config;
using Microsoft.Data.SqlClient;

namespace CoffeeShop.Tests.Scenario
{
    /// <summary>
    /// Hỗ trợ truy vấn / cập nhật trực tiếp trên CSDL kiểm thử (QuanLyQuanCafeDB_Test)
    /// cho các test case cần kiểm tra hash mật khẩu, reset_code, reset_expired_at hoặc đối chiếu SQL báo cáo.
    /// </summary>
    public static class DbHelper
    {
        private static string ConnStr => ConfigReader.Settings.ConnectionString;

        public static object? ExecuteScalar(string sql, params (string name, object? value)[] parameters)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            foreach (var (name, value) in parameters)
            {
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }
            return cmd.ExecuteScalar();
        }

        public static int ExecuteNonQuery(string sql, params (string name, object? value)[] parameters)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            foreach (var (name, value) in parameters)
            {
                cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);
            }
            return cmd.ExecuteNonQuery();
        }

        public static string? GetUserPasswordHash(string email)
        {
            return ExecuteScalar("SELECT password FROM users WHERE email = @email", ("@email", email))?.ToString();
        }

        public static (string? code, DateTime? expiredAt) GetResetInfo(string email)
        {
            using var conn = new SqlConnection(ConnStr);
            conn.Open();
            using var cmd = new SqlCommand("SELECT reset_code, reset_expired_at FROM users WHERE email = @email", conn);
            cmd.Parameters.AddWithValue("@email", email);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                var code = reader.IsDBNull(0) ? null : reader.GetString(0);
                var exp = reader.IsDBNull(1) ? (DateTime?)null : reader.GetDateTime(1);
                return (code, exp);
            }
            return (null, null);
        }

        public static void ExpireResetCode(string email)
        {
            ExecuteNonQuery(
                "UPDATE users SET reset_expired_at = DATEADD(MINUTE, -10, GETDATE()) WHERE email = @email",
                ("@email", email));
        }

        public static string? GetLatestBillCodeByUser(string email, string? status = null)
        {
            var sql = status == null
                ? @"SELECT TOP 1 b.code FROM bills b JOIN users u ON b.user_id = u.id WHERE u.email = @email ORDER BY b.id DESC"
                : @"SELECT TOP 1 b.code FROM bills b JOIN users u ON b.user_id = u.id WHERE u.email = @email AND b.status = @status ORDER BY b.id DESC";
            return ExecuteScalar(sql, ("@email", email), ("@status", status))?.ToString();
        }

        public static int GetMemberPoints(string phone)
        {
            var val = ExecuteScalar("SELECT points FROM members WHERE phone = @phone", ("@phone", phone));
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }

        public static string? GetMemberCode(string phone)
        {
            // Hội viên vừa tạo qua UI: poll ngắn phòng trường hợp đọc DB trước khi transaction hiển thị.
            var deadline = DateTime.UtcNow.AddSeconds(3);
            string? code;
            do
            {
                code = ExecuteScalar("SELECT code FROM members WHERE phone = @phone", ("@phone", phone))?.ToString();
                if (!string.IsNullOrEmpty(code)) return code;
                Thread.Sleep(150);
            } while (DateTime.UtcNow < deadline);
            return code;
        }

        public static int GetPaidRevenueToday()
        {
            var val = ExecuteScalar(
                "SELECT ISNULL(SUM(total), 0) FROM bills WHERE status = 'PAID' AND CAST(created_at AS DATE) = CAST(GETDATE() AS DATE)");
            return Convert.ToInt32(val);
        }

        public static int GetPaidBillCountToday()
        {
            var val = ExecuteScalar(
                "SELECT COUNT(*) FROM bills WHERE status = 'PAID' AND CAST(created_at AS DATE) = CAST(GETDATE() AS DATE)");
            return Convert.ToInt32(val);
        }
    }
}
