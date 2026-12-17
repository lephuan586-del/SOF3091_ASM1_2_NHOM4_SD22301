using BCrypt.Net;
using CoffeeShop.Tests.Config;
using CoffeeShop.Tests.Scenario;
using Microsoft.Data.SqlClient;

namespace CoffeeShop.Tests.Scenario
{
    /// <summary>
    /// Lưu thông tin định danh và giá trị chuẩn của các tài khoản dùng chung,
    /// cho phép khôi phục theo Id kể cả khi email/SĐT đã bị test thay đổi.
    /// </summary>
    public static class ScenarioBaseline
    {
        private sealed class BaselineUser
        {
            public required int Id { get; init; }
            public required string Email { get; init; }
            public required string FullName { get; init; }
            public required string Phone { get; init; }
            public required bool Role { get; init; }
            public required string Password { get; init; }
        }

        private static readonly object Sync = new();
        private static readonly Dictionary<string, BaselineUser> UsersByCanonicalEmail = new(StringComparer.OrdinalIgnoreCase);
        private static readonly Dictionary<int, BaselineUser> UsersById = new();

        public static void Initialize()
        {
            lock (Sync)
            {
                UsersByCanonicalEmail.Clear();
                UsersById.Clear();

                var candidates = new[]
                {
                    new BaselineUser
                    {
                        Id = 0,
                        Email = ScenarioData.ManagerEmail,
                        FullName = ScenarioData.ManagerName,
                        Phone = ScenarioData.ManagerPhone,
                        Role = true,
                        Password = ScenarioData.ManagerPass
                    },
                    new BaselineUser
                    {
                        Id = 0,
                        Email = ScenarioData.Nv01Email,
                        FullName = ScenarioData.Nv01Name,
                        Phone = ScenarioData.Nv01Phone,
                        Role = false,
                        Password = ScenarioData.Nv01Pass
                    },
                    new BaselineUser
                    {
                        Id = 0,
                        Email = ScenarioData.Nv02Email,
                        FullName = ScenarioData.Nv02Name,
                        Phone = ScenarioData.Nv02Phone,
                        Role = false,
                        Password = ScenarioData.Nv02Pass
                    },
                    new BaselineUser
                    {
                        Id = 0,
                        Email = ScenarioData.Nv03Email,
                        FullName = ScenarioData.Nv03Name,
                        Phone = ScenarioData.Nv03Phone,
                        Role = false,
                        Password = ScenarioData.Nv03Pass
                    }
                };

                using var conn = new SqlConnection(ConfigReader.Settings.ConnectionString);
                conn.Open();
                foreach (var candidate in candidates)
                {
                    using var cmd = new SqlCommand(
                        "SELECT id FROM users WHERE email = @email",
                        conn);
                    cmd.Parameters.AddWithValue("@email", candidate.Email);
                    var idObj = cmd.ExecuteScalar();
                    if (idObj == null || idObj == DBNull.Value) continue;

                    var user = new BaselineUser
                    {
                        Id = Convert.ToInt32(idObj),
                        Email = candidate.Email,
                        FullName = candidate.FullName,
                        Phone = candidate.Phone,
                        Role = candidate.Role,
                        Password = candidate.Password
                    };
                    UsersByCanonicalEmail[user.Email] = user;
                    UsersById[user.Id] = user;
                }
            }
        }

        public static bool TryGetUserId(string canonicalEmail, out int userId)
        {
            lock (Sync)
            {
                if (UsersByCanonicalEmail.TryGetValue(canonicalEmail, out var user))
                {
                    userId = user.Id;
                    return true;
                }
            }
            userId = 0;
            return false;
        }

        public static void RestoreByEmail(string canonicalEmail)
        {
            lock (Sync)
            {
                if (!UsersByCanonicalEmail.TryGetValue(canonicalEmail, out var user))
                {
                    throw new InvalidOperationException($"Chua khoi tao baseline cho tai khoan {canonicalEmail}");
                }
                RestoreUser(user.Id);
            }
        }

        public static void RestoreUser(int userId)
        {
            BaselineUser? user;
            lock (Sync)
            {
                if (!UsersById.TryGetValue(userId, out user))
                {
                    throw new InvalidOperationException($"Khong tim thay baseline user Id={userId}");
                }
            }

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(user.Password);
            DbHelper.ExecuteNonQuery(
                @"UPDATE users
                  SET email = @email,
                      full_name = @fullName,
                      phone = @phone,
                      role = @role,
                      active = 1,
                      reset_code = NULL,
                      reset_expired_at = NULL,
                      password = @password
                  WHERE id = @id",
                ("@id", user.Id),
                ("@email", user.Email),
                ("@fullName", user.FullName),
                ("@phone", user.Phone),
                ("@role", user.Role),
                ("@password", passwordHash));
        }

        /// <summary>
        /// Đảm bảo HV1 còn dùng được cho các giai đoạn sau: nếu Phase3 để HV1 bị
        /// khóa hoặc ẩn danh hóa ngoài ý muốn (TC-UC18-N04 hủy confirm nhưng app
        /// vẫn ghi nhận ẩn danh), khôi phục lại trạng thái chuẩn. Không ghi đè
        /// hồ sơ khi phone chưa bị đổi thành dạng ẩn danh "X...".
        /// </summary>
        public static void EnsureMemberHv1Usable()
        {
            var code = ScenarioContext.Hv1Code ?? "HV000001";
            DbHelper.ExecuteNonQuery(
                @"UPDATE members
                  SET active = 1,
                      full_name = CASE WHEN phone LIKE 'X%' THEN @name ELSE full_name END,
                      phone = CASE WHEN phone LIKE 'X%' THEN @phone ELSE phone END,
                      email = CASE WHEN phone LIKE 'X%' THEN @email ELSE email END,
                      birthday = CASE WHEN phone LIKE 'X%' THEN @bday ELSE birthday END
                  WHERE code = @code",
                ("@code", code),
                ("@name", ScenarioData.Hv1Name),
                ("@phone", ScenarioData.Hv1Phone),
                ("@email", ScenarioData.Hv1Email),
                ("@bday", ScenarioData.Hv1Birthday));
        }
    }
}
