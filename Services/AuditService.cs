using Microsoft.Data.Sqlite;
using HR_Helper.Models;

namespace HR_Helper.Services
{
    /// <summary>
    /// خدمة سجل العمليات
    /// </summary>
    public static class AuditService
    {
        /// <summary>
        /// تسجيل عملية
        /// </summary>
        public static void LogAction(AuditAction action, string tableName, string? recordId = null, string? oldValues = null, string? newValues = null, string? notes = null)
        {
            try
            {
                if (AuthenticationService.CurrentUser == null)
                    return;

                using var connection = DatabaseService.GetConnection();
                connection.Open();

                var query = @"
                    INSERT INTO AuditLogs (UserId, Action, TableName, RecordId, OldValues, NewValues, Notes, IPAddress, ActionDate)
                    VALUES (@UserId, @Action, @TableName, @RecordId, @OldValues, @NewValues, @Notes, @IPAddress, datetime('now'))
                ";

                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", AuthenticationService.CurrentUser.Id);
                command.Parameters.AddWithValue("@Action", (int)action);
                command.Parameters.AddWithValue("@TableName", tableName);
                command.Parameters.AddWithValue("@RecordId", recordId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@OldValues", oldValues ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@NewValues", newValues ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IPAddress", GetLocalIPAddress());

                command.ExecuteNonQuery();
            }
            catch
            {
                // تجاهل الأخطاء في تسجيل العمليات
            }
        }

        /// <summary>
        /// تسجيل إنشاء
        /// </summary>
        public static void LogCreate(string tableName, string recordId, string newValues, string? notes = null)
        {
            LogAction(AuditAction.Create, tableName, recordId, null, newValues, notes);
        }

        /// <summary>
        /// تسجيل تحديث
        /// </summary>
        public static void LogUpdate(string tableName, string recordId, string oldValues, string newValues, string? notes = null)
        {
            LogAction(AuditAction.Update, tableName, recordId, oldValues, newValues, notes);
        }

        /// <summary>
        /// تسجيل حذف
        /// </summary>
        public static void LogDelete(string tableName, string recordId, string oldValues, string? notes = null)
        {
            LogAction(AuditAction.Delete, tableName, recordId, oldValues, null, notes);
        }

        /// <summary>
        /// تسجيل قراءة
        /// </summary>
        public static void LogRead(string tableName, string recordId, string? notes = null)
        {
            LogAction(AuditAction.Read, tableName, recordId, null, null, notes);
        }

        /// <summary>
        /// الحصول على سجل العمليات
        /// </summary>
        public static List<AuditLog> GetAuditLogs(DateTime? fromDate = null, DateTime? toDate = null, string? tableName = null, AuditAction? action = null)
        {
            var logs = new List<AuditLog>();

            try
            {
                using var connection = DatabaseService.GetConnection();
                connection.Open();

                var query = @"
                    SELECT al.Id, al.UserId, al.Action, al.TableName, al.RecordId, al.OldValues, al.NewValues, 
                           al.Notes, al.IPAddress, al.ActionDate,
                           u.Username, u.FullName
                    FROM AuditLogs al
                    INNER JOIN Users u ON al.UserId = u.Id
                    WHERE 1=1
                ";

                var parameters = new List<SqliteParameter>();

                if (fromDate.HasValue)
                {
                    query += " AND date(al.ActionDate) >= date(@FromDate)";
                    parameters.Add(new SqliteParameter("@FromDate", fromDate.Value.ToString("yyyy-MM-dd")));
                }

                if (toDate.HasValue)
                {
                    query += " AND date(al.ActionDate) <= date(@ToDate)";
                    parameters.Add(new SqliteParameter("@ToDate", toDate.Value.ToString("yyyy-MM-dd")));
                }

                if (!string.IsNullOrEmpty(tableName))
                {
                    query += " AND al.TableName = @TableName";
                    parameters.Add(new SqliteParameter("@TableName", tableName));
                }

                if (action.HasValue)
                {
                    query += " AND al.Action = @Action";
                    parameters.Add(new SqliteParameter("@Action", (int)action.Value));
                }

                query += " ORDER BY al.ActionDate DESC";

                using var command = new SqliteCommand(query, connection);
                foreach (var param in parameters)
                {
                    command.Parameters.Add(param);
                }

                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    var log = new AuditLog
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        UserId = Convert.ToInt32(reader["UserId"]),
                        Action = (AuditAction)Convert.ToInt32(reader["Action"]),
                        TableName = reader["TableName"].ToString() ?? string.Empty,
                        RecordId = reader["RecordId"] == DBNull.Value ? null : reader["RecordId"].ToString(),
                        OldValues = reader["OldValues"] == DBNull.Value ? null : reader["OldValues"].ToString(),
                        NewValues = reader["NewValues"] == DBNull.Value ? null : reader["NewValues"].ToString(),
                        Notes = reader["Notes"] == DBNull.Value ? null : reader["Notes"].ToString(),
                        IPAddress = reader["IPAddress"] == DBNull.Value ? null : reader["IPAddress"].ToString(),
                        ActionDate = DateTime.Parse(reader["ActionDate"].ToString() ?? string.Empty)
                    };

                    logs.Add(log);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في الحصول على سجل العمليات: {ex.Message}", ex);
            }

            return logs;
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
    }
}
