using Microsoft.Data.Sqlite;
using HR_Helper.Models;

namespace HR_Helper.Services
{
    /// <summary>
    /// خدمة المصادقة
    /// </summary>
    public static class AuthenticationService
    {
        private static User? _currentUser;

        /// <summary>
        /// المستخدم الحالي
        /// </summary>
        public static User? CurrentUser => _currentUser;

        /// <summary>
        /// تسجيل الدخول
        /// </summary>
        public static bool Login(string username, string password)
        {
            try
            {
                using var connection = DatabaseService.GetConnection();
                connection.Open();

                var query = @"
                    SELECT Id, Username, Password, FullName, Type, Status, LastLoginDate, LastLoginIP, CreatedAt
                    FROM Users 
                    WHERE Username = @Username AND Password = @Password AND Status = 1
                ";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    _currentUser = new User
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Username = reader["Username"].ToString() ?? string.Empty,
                        Password = reader["Password"].ToString() ?? string.Empty,
                        FullName = reader["FullName"].ToString() ?? string.Empty,
                        Type = (UserType)Convert.ToInt32(reader["Type"]),
                        Status = (UserStatus)Convert.ToInt32(reader["Status"]),
                        LastLoginDate = reader["LastLoginDate"] == DBNull.Value ? null : 
                            (DateTime.TryParse(reader["LastLoginDate"].ToString(), out var lastLogin) ? lastLogin : null),
                        LastLoginIP = reader["LastLoginIP"] == DBNull.Value ? null : reader["LastLoginIP"].ToString(),
                        CreatedAt = reader["CreatedAt"] == DBNull.Value ? DateTime.Now : 
                            (DateTime.TryParse(reader["CreatedAt"].ToString(), out var created) ? created : DateTime.Now)
                    };

                    // تحديث آخر تسجيل دخول
                    UpdateLastLogin(_currentUser.Id);
                    
                    // تسجيل العملية في سجل العمليات
                    AuditService.LogAction(AuditAction.Login, "Users", _currentUser.Id.ToString(), null, null, "تسجيل دخول ناجح");

                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تسجيل الدخول: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// تسجيل الخروج
        /// </summary>
        public static void Logout()
        {
            if (_currentUser != null)
            {
                // تسجيل العملية في سجل العمليات
                AuditService.LogAction(AuditAction.Logout, "Users", _currentUser.Id.ToString(), null, null, "تسجيل خروج");
                
                _currentUser = null;
            }
        }

        /// <summary>
        /// تحديث آخر تسجيل دخول
        /// </summary>
        private static void UpdateLastLogin(int userId)
        {
            try
            {
                using var connection = DatabaseService.GetConnection();
                connection.Open();

                var query = @"
                    UPDATE Users 
                    SET LastLoginDate = datetime('now'), LastLoginIP = @IPAddress
                    WHERE Id = @UserId
                ";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", userId);
                command.Parameters.AddWithValue("@IPAddress", GetLocalIPAddress());
                command.ExecuteNonQuery();
            }
            catch
            {
                // تجاهل الأخطاء في تحديث آخر تسجيل دخول
            }
        }

        /// <summary>
        /// الحصول على عنوان IP المحلي
        /// </summary>
        private static string GetLocalIPAddress()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
                return "127.0.0.1";
            }
            catch
            {
                return "127.0.0.1";
            }
        }

        /// <summary>
        /// التحقق من الصلاحيات
        /// </summary>
        public static bool HasPermission(UserType requiredType)
        {
            return _currentUser?.Type == requiredType || _currentUser?.Type == UserType.Admin;
        }

        /// <summary>
        /// التحقق من أن المستخدم مدير
        /// </summary>
        public static bool IsAdmin => _currentUser?.Type == UserType.Admin;

        /// <summary>
        /// التحقق من أن المستخدم كاشيرة
        /// </summary>
        public static bool IsCashier => _currentUser?.Type == UserType.Cashier || _currentUser?.Type == UserType.Admin;

        /// <summary>
        /// التحقق من أن المستخدم موظف
        /// </summary>
        public static bool IsEmployee => _currentUser?.Type == UserType.Employee || _currentUser?.Type == UserType.Cashier || _currentUser?.Type == UserType.Admin;
    }
}
