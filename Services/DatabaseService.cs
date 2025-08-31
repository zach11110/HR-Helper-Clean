using Microsoft.Data.Sqlite;
using System.IO;
using HR_Helper.Models;
using System.Data;

namespace HR_Helper.Services
{
    /// <summary>
    /// خدمة قاعدة البيانات
    /// </summary>
    public static class DatabaseService
    {
        private static readonly string DatabasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "HR_Database.db");
        private static readonly string ConnectionString = $"Data Source={DatabasePath}";

        /// <summary>
        /// تهيئة قاعدة البيانات
        /// </summary>
        public static void InitializeDatabase()
        {
            try
            {
                // إنشاء مجلد قاعدة البيانات إذا لم يكن موجوداً
                var databaseDir = Path.GetDirectoryName(DatabasePath);
                if (!Directory.Exists(databaseDir))
                {
                    Directory.CreateDirectory(databaseDir!);
                }

                // إنشاء قاعدة البيانات إذا لم تكن موجودة
                if (!File.Exists(DatabasePath))
                {
                    CreateTables();
                    InsertDefaultData();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في تهيئة قاعدة البيانات: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// إنشاء الجداول
        /// </summary>
        private static void CreateTables()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            // جدول المستخدمين
            var createUsersTable = @"
                CREATE TABLE Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    Password TEXT NOT NULL,
                    FullName TEXT NOT NULL,
                    Type INTEGER NOT NULL,
                    Status INTEGER NOT NULL DEFAULT 1,
                    LastLoginDate TEXT,
                    LastLoginIP TEXT,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT
                )";

            // جدول الموظفين
            var createEmployeesTable = @"
                CREATE TABLE Employees (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT NOT NULL,
                    EmployeeNumber TEXT NOT NULL UNIQUE,
                    JobTitle TEXT NOT NULL,
                    BaseSalary REAL NOT NULL,
                    SalaryType INTEGER NOT NULL,
                    ShiftType INTEGER NOT NULL,
                    HireDate TEXT NOT NULL,
                    PhoneNumber TEXT,
                    Status INTEGER NOT NULL DEFAULT 1,
                    CreatedAt TEXT NOT NULL,
                    UpdatedAt TEXT
                )";

            // جدول الحضور
            var createAttendanceTable = @"
                CREATE TABLE Attendance (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    Date TEXT NOT NULL,
                    CheckInTime TEXT NOT NULL,
                    CheckOutTime TEXT,
                    Notes TEXT,
                    Type INTEGER NOT NULL,
                    Status INTEGER NOT NULL,
                    CreatedAt TEXT NOT NULL,
                    CreatedBy TEXT NOT NULL,
                    FOREIGN KEY (EmployeeId) REFERENCES Employees (Id)
                )";

            // جدول السلف
            var createAdvancesTable = @"
                CREATE TABLE Advances (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    Amount REAL NOT NULL,
                    Reason TEXT NOT NULL,
                    RequestDate TEXT NOT NULL,
                    Status INTEGER NOT NULL DEFAULT 1,
                    ApprovalDate TEXT,
                    ApprovedBy TEXT,
                    ApprovalNotes TEXT,
                    RepaymentDate TEXT,
                    RepaymentAmount REAL,
                    CreatedAt TEXT NOT NULL,
                    CreatedBy TEXT NOT NULL,
                    FOREIGN KEY (EmployeeId) REFERENCES Employees (Id)
                )";

            // جدول العطل
            var createLeavesTable = @"
                CREATE TABLE Leaves (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    Type INTEGER NOT NULL,
                    StartDate TEXT NOT NULL,
                    EndDate TEXT NOT NULL,
                    DaysCount INTEGER NOT NULL,
                    Reason TEXT NOT NULL,
                    Status INTEGER NOT NULL DEFAULT 1,
                    ApprovalDate TEXT,
                    ApprovedBy TEXT,
                    ApprovalNotes TEXT,
                    IsPaid INTEGER NOT NULL DEFAULT 1,
                    DeductionAmount REAL,
                    CreatedAt TEXT NOT NULL,
                    CreatedBy TEXT NOT NULL,
                    FOREIGN KEY (EmployeeId) REFERENCES Employees (Id)
                )";

            // جدول الرواتب
            var createSalariesTable = @"
                CREATE TABLE Salaries (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    EmployeeId INTEGER NOT NULL,
                    Month INTEGER NOT NULL,
                    Year INTEGER NOT NULL,
                    BaseSalary REAL NOT NULL,
                    OvertimeHours REAL NOT NULL DEFAULT 0,
                    OvertimeRate REAL NOT NULL DEFAULT 0,
                    NightShiftAllowance REAL NOT NULL DEFAULT 0,
                    HolidayAllowance REAL NOT NULL DEFAULT 0,
                    TotalEarnings REAL NOT NULL DEFAULT 0,
                    AdvanceDeduction REAL NOT NULL DEFAULT 0,
                    LateDeduction REAL NOT NULL DEFAULT 0,
                    AbsenceDeduction REAL NOT NULL DEFAULT 0,
                    LeaveDeduction REAL NOT NULL DEFAULT 0,
                    TotalDeductions REAL NOT NULL DEFAULT 0,
                    NetSalary REAL NOT NULL DEFAULT 0,
                    IsPaid INTEGER NOT NULL DEFAULT 0,
                    PaymentDate TEXT,
                    PaymentMethod TEXT,
                    Notes TEXT,
                    CreatedAt TEXT NOT NULL,
                    CreatedBy TEXT NOT NULL,
                    FOREIGN KEY (EmployeeId) REFERENCES Employees (Id)
                )";

            // جدول سجل العمليات
            var createAuditLogsTable = @"
                CREATE TABLE AuditLogs (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Action INTEGER NOT NULL,
                    TableName TEXT NOT NULL,
                    RecordId TEXT,
                    OldValues TEXT,
                    NewValues TEXT,
                    Notes TEXT,
                    IPAddress TEXT,
                    ActionDate TEXT NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES Users (Id)
                )";

            // إنشاء الجداول
            using var command = new SqliteCommand();
            command.Connection = connection;
            
            command.CommandText = createUsersTable;
            command.ExecuteNonQuery();
            
            command.CommandText = createEmployeesTable;
            command.ExecuteNonQuery();
            
            command.CommandText = createAttendanceTable;
            command.ExecuteNonQuery();
            
            command.CommandText = createAdvancesTable;
            command.ExecuteNonQuery();
            
            command.CommandText = createLeavesTable;
            command.ExecuteNonQuery();
            
            command.CommandText = createSalariesTable;
            command.ExecuteNonQuery();
            
            command.CommandText = createAuditLogsTable;
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// إدخال البيانات الافتراضية
        /// </summary>
        private static void InsertDefaultData()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            // إضافة المستخدم الافتراضي (مدير)
            var insertAdmin = @"
                INSERT INTO Users (Username, Password, FullName, Type, Status, CreatedAt)
                VALUES ('admin', '123456', 'مدير النظام', 1, 1, datetime('now'))
            ";

            // إضافة موظفين تجريبيين
            var insertSampleEmployees = @"
                INSERT INTO Employees (FullName, EmployeeNumber, JobTitle, BaseSalary, SalaryType, ShiftType, HireDate, PhoneNumber, Status, CreatedAt)
                VALUES 
                ('أحمد محمد علي', 'EMP001', 'كاشير', 2500.0, 1, 1, '2024-01-15', '0501234567', 1, datetime('now')),
                ('فاطمة أحمد حسن', 'EMP002', 'كاشير', 2500.0, 1, 2, '2024-02-01', '0502345678', 1, datetime('now')),
                ('محمد سعيد عبدالله', 'EMP003', 'موظف مخزن', 2200.0, 1, 1, '2024-01-20', '0503456789', 1, datetime('now')),
                ('عائشة محمد سالم', 'EMP004', 'كاشير', 2500.0, 1, 2, '2024-02-10', '0504567890', 1, datetime('now')),
                ('علي حسن محمد', 'EMP005', 'موظف صيانة', 2800.0, 1, 3, '2024-01-25', '0505678901', 1, datetime('now'))
            ";

            // إضافة بيانات حضور تجريبية
            var insertSampleAttendance = @"
                INSERT INTO Attendance (EmployeeId, Date, CheckInTime, CheckOutTime, Notes, Type, Status, CreatedAt, CreatedBy)
                VALUES 
                (1, date('now'), '08:00', '16:00', 'حضور عادي', 1, 1, datetime('now'), 'admin'),
                (2, date('now'), '16:00', '00:00', 'شفت مسائي', 1, 1, datetime('now'), 'admin'),
                (3, date('now'), '08:00', '16:00', 'حضور عادي', 1, 1, datetime('now'), 'admin'),
                (4, date('now'), '16:00', '00:00', 'شفت مسائي', 1, 1, datetime('now'), 'admin'),
                (5, date('now'), '08:00', '16:00', 'حضور عادي', 1, 1, datetime('now'), 'admin')
            ";

            // إضافة بيانات سلف تجريبية
            var insertSampleAdvances = @"
                INSERT INTO Advances (EmployeeId, Amount, Reason, RequestDate, Status, CreatedAt, CreatedBy)
                VALUES 
                (1, 500.0, 'مصاريف طبية', date('now'), 1, datetime('now'), 'admin'),
                (3, 300.0, 'مصاريف عائلية', date('now'), 1, datetime('now'), 'admin')
            ";

            // إضافة بيانات عطل تجريبية
            var insertSampleLeaves = @"
                INSERT INTO Leaves (EmployeeId, Type, StartDate, EndDate, DaysCount, Reason, Status, CreatedAt, CreatedBy)
                VALUES 
                (2, 1, date('now', '+1 day'), date('now', '+2 days'), 2, 'عطلة عائلية', 1, datetime('now'), 'admin')
            ";

            using var command = new SqliteCommand();
            command.Connection = connection;
            
            command.CommandText = insertAdmin;
            command.ExecuteNonQuery();
            
            command.CommandText = insertSampleEmployees;
            command.ExecuteNonQuery();
            
            command.CommandText = insertSampleAttendance;
            command.ExecuteNonQuery();
            
            command.CommandText = insertSampleAdvances;
            command.ExecuteNonQuery();
            
            command.CommandText = insertSampleLeaves;
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// الحصول على اتصال قاعدة البيانات
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }

        /// <summary>
        /// اختبار الاتصال
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                return true;
            }
            catch
            {
                return false;
            }
        }

        #region Employee Operations

        /// <summary>
        /// الحصول على جميع الموظفين
        /// </summary>
        public static DataTable GetAllEmployees()
        {
            var dt = new DataTable();
            using var connection = GetConnection();
            connection.Open();
            
            var query = @"
                SELECT e.*, 
                       CASE e.Status WHEN 1 THEN 'نشط' WHEN 2 THEN 'معطل' WHEN 3 THEN 'مفصول' END as StatusText,
                       CASE e.SalaryType WHEN 1 THEN 'شهري' WHEN 2 THEN 'بالساعة' END as SalaryTypeText,
                       CASE e.ShiftType WHEN 1 THEN 'صباحي' WHEN 2 THEN 'مسائي' WHEN 3 THEN 'كلاهما' END as ShiftTypeText
                FROM Employees e 
                ORDER BY e.FullName";
            
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();
            
            // Create columns based on the reader schema
            for (int i = 0; i < reader.FieldCount; i++)
            {
                dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
            }
            
            // Fill the DataTable with data
            while (reader.Read())
            {
                var row = dt.NewRow();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                }
                dt.Rows.Add(row);
            }
            
            return dt;
        }

        /// <summary>
        /// إضافة موظف جديد
        /// </summary>
        public static bool AddEmployee(Employee employee)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    INSERT INTO Employees (FullName, EmployeeNumber, JobTitle, BaseSalary, SalaryType, ShiftType, HireDate, PhoneNumber, Status, CreatedAt)
                    VALUES (@FullName, @EmployeeNumber, @JobTitle, @BaseSalary, @SalaryType, @ShiftType, @HireDate, @PhoneNumber, @Status, datetime('now'))";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@FullName", employee.FullName);
                command.Parameters.AddWithValue("@EmployeeNumber", employee.EmployeeNumber);
                command.Parameters.AddWithValue("@JobTitle", employee.JobTitle);
                command.Parameters.AddWithValue("@BaseSalary", employee.BaseSalary);
                command.Parameters.AddWithValue("@SalaryType", (int)employee.SalaryType);
                command.Parameters.AddWithValue("@ShiftType", (int)employee.ShiftType);
                command.Parameters.AddWithValue("@HireDate", employee.HireDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber ?? "");
                command.Parameters.AddWithValue("@Status", (int)employee.Status);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// تحديث بيانات موظف
        /// </summary>
        public static bool UpdateEmployee(Employee employee)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    UPDATE Employees 
                    SET FullName = @FullName, EmployeeNumber = @EmployeeNumber, JobTitle = @JobTitle, 
                        BaseSalary = @BaseSalary, SalaryType = @SalaryType, ShiftType = @ShiftType, 
                        HireDate = @HireDate, PhoneNumber = @PhoneNumber, Status = @Status, UpdatedAt = datetime('now')
                    WHERE Id = @Id";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", employee.Id);
                command.Parameters.AddWithValue("@FullName", employee.FullName);
                command.Parameters.AddWithValue("@EmployeeNumber", employee.EmployeeNumber);
                command.Parameters.AddWithValue("@JobTitle", employee.JobTitle);
                command.Parameters.AddWithValue("@BaseSalary", employee.BaseSalary);
                command.Parameters.AddWithValue("@SalaryType", (int)employee.SalaryType);
                command.Parameters.AddWithValue("@ShiftType", (int)employee.ShiftType);
                command.Parameters.AddWithValue("@HireDate", employee.HireDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@PhoneNumber", employee.PhoneNumber ?? "");
                command.Parameters.AddWithValue("@Status", (int)employee.Status);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// حذف موظف
        /// </summary>
        public static bool DeleteEmployee(int employeeId)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = "DELETE FROM Employees WHERE Id = @Id";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", employeeId);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// الحصول على موظف بواسطة المعرف
        /// </summary>
        public static Employee? GetEmployeeById(int id)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = "SELECT * FROM Employees WHERE Id = @Id";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", id);
                
                using var reader = command.ExecuteReader();
                if (reader.Read())
                {
                    return new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        FullName = reader["FullName"].ToString() ?? "",
                        EmployeeNumber = reader["EmployeeNumber"].ToString() ?? "",
                        JobTitle = reader["JobTitle"].ToString() ?? "",
                        BaseSalary = Convert.ToDecimal(reader["BaseSalary"]),
                        SalaryType = (SalaryType)Convert.ToInt32(reader["SalaryType"]),
                        ShiftType = (ShiftType)Convert.ToInt32(reader["ShiftType"]),
                        HireDate = DateTime.Parse(reader["HireDate"].ToString() ?? DateTime.Today.ToString()),
                        PhoneNumber = reader["PhoneNumber"].ToString() ?? "",
                        Status = (EmployeeStatus)Convert.ToInt32(reader["Status"]),
                        CreatedAt = DateTime.Parse(reader["CreatedAt"].ToString() ?? DateTime.Now.ToString()),
                        UpdatedAt = reader["UpdatedAt"] != DBNull.Value ? DateTime.Parse(reader["UpdatedAt"].ToString() ?? "") : null
                    };
                }
                return null;
            }
            catch
            {
                return null;
            }
        }

        #endregion

        #region Attendance Operations

        /// <summary>
        /// الحصول على بيانات الحضور
        /// </summary>
        public static DataTable GetAttendanceData(DateTime? date = null)
        {
            var dt = new DataTable();
            using var connection = GetConnection();
            connection.Open();
            
            var query = @"
                SELECT a.*, e.FullName, e.EmployeeNumber,
                       CASE a.Status WHEN 1 THEN 'حاضر' WHEN 2 THEN 'غائب' WHEN 3 THEN 'متأخر' END as StatusText,
                       CASE a.Type WHEN 1 THEN 'حضور عادي' WHEN 2 THEN 'إجازة' WHEN 3 THEN 'مرضي' END as TypeText
                FROM Attendance a
                INNER JOIN Employees e ON a.EmployeeId = e.Id";
            
            if (date.HasValue)
            {
                query += " WHERE a.Date = @Date";
            }
            
            query += " ORDER BY a.Date DESC, e.FullName";
            
            using var command = new SqliteCommand(query, connection);
            if (date.HasValue)
            {
                command.Parameters.AddWithValue("@Date", date.Value.ToString("yyyy-MM-dd"));
            }
            
            using var reader = command.ExecuteReader();
            
            // Create columns based on the reader schema
            for (int i = 0; i < reader.FieldCount; i++)
            {
                dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
            }
            
            // Fill the DataTable with data
            while (reader.Read())
            {
                var row = dt.NewRow();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                }
                dt.Rows.Add(row);
            }
            
            return dt;
        }

        /// <summary>
        /// تسجيل حضور
        /// </summary>
        public static bool RecordAttendance(int employeeId, DateTime date, DateTime checkInTime, string? notes = null)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    INSERT INTO Attendance (EmployeeId, Date, CheckInTime, Notes, Type, Status, CreatedAt, CreatedBy)
                    VALUES (@EmployeeId, @Date, @CheckInTime, @Notes, 1, 1, datetime('now'), 'admin')";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                command.Parameters.AddWithValue("@Date", date.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@CheckInTime", checkInTime.ToString("HH:mm"));
                command.Parameters.AddWithValue("@Notes", notes ?? "");
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// تسجيل انصراف
        /// </summary>
        public static bool RecordCheckOut(int attendanceId, DateTime checkOutTime)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = "UPDATE Attendance SET CheckOutTime = @CheckOutTime WHERE Id = @Id";
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@CheckOutTime", checkOutTime.ToString("HH:mm"));
                command.Parameters.AddWithValue("@Id", attendanceId);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Advances Operations

        /// <summary>
        /// الحصول على بيانات السلف
        /// </summary>
        public static DataTable GetAdvancesData()
        {
            var dt = new DataTable();
            using var connection = GetConnection();
            connection.Open();
            
            var query = @"
                SELECT a.*, e.FullName, e.EmployeeNumber,
                       CASE a.Status WHEN 1 THEN 'معلق' WHEN 2 THEN 'موافق' WHEN 3 THEN 'مرفوض' END as StatusText
                FROM Advances a
                INNER JOIN Employees e ON a.EmployeeId = e.Id
                ORDER BY a.RequestDate DESC";
            
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();
            
            // Create columns based on the reader schema
            for (int i = 0; i < reader.FieldCount; i++)
            {
                dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
            }
            
            // Fill the DataTable with data
            while (reader.Read())
            {
                var row = dt.NewRow();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                }
                dt.Rows.Add(row);
            }
            
            return dt;
        }

        /// <summary>
        /// إضافة طلب سلف جديد
        /// </summary>
        public static bool AddAdvance(int employeeId, decimal amount, string reason, DateTime requestDate)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    INSERT INTO Advances (EmployeeId, Amount, Reason, RequestDate, Status, CreatedAt, CreatedBy)
                    VALUES (@EmployeeId, @Amount, @Reason, @RequestDate, 1, datetime('now'), 'admin')";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                command.Parameters.AddWithValue("@Amount", amount);
                command.Parameters.AddWithValue("@Reason", reason);
                command.Parameters.AddWithValue("@RequestDate", requestDate.ToString("yyyy-MM-dd"));
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// الموافقة على طلب سلف
        /// </summary>
        public static bool ApproveAdvance(int advanceId, string approvalNotes = "")
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    UPDATE Advances 
                    SET Status = 2, ApprovalDate = datetime('now'), ApprovedBy = 'admin', ApprovalNotes = @Notes
                    WHERE Id = @Id";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", advanceId);
                command.Parameters.AddWithValue("@Notes", approvalNotes);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// رفض طلب سلف
        /// </summary>
        public static bool RejectAdvance(int advanceId, string rejectionNotes = "")
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    UPDATE Advances 
                    SET Status = 3, ApprovalDate = datetime('now'), ApprovedBy = 'admin', ApprovalNotes = @Notes
                    WHERE Id = @Id";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", advanceId);
                command.Parameters.AddWithValue("@Notes", rejectionNotes);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Leaves Operations

        /// <summary>
        /// الحصول على بيانات العطل
        /// </summary>
        public static DataTable GetLeavesData()
        {
            var dt = new DataTable();
            using var connection = GetConnection();
            connection.Open();
            
            var query = @"
                SELECT l.*, e.FullName, e.EmployeeNumber,
                       CASE l.Status WHEN 1 THEN 'معلق' WHEN 2 THEN 'موافق' WHEN 3 THEN 'مرفوض' END as StatusText,
                       CASE l.Type WHEN 1 THEN 'عطلة عائلية' WHEN 2 THEN 'إجازة مرضية' WHEN 3 THEN 'إجازة سنوية' END as TypeText
                FROM Leaves l
                INNER JOIN Employees e ON l.EmployeeId = e.Id
                ORDER BY l.StartDate DESC";
            
            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();
            
            // Create columns based on the reader schema
            for (int i = 0; i < reader.FieldCount; i++)
            {
                dt.Columns.Add(reader.GetName(i), reader.GetFieldType(i));
            }
            
            // Fill the DataTable with data
            while (reader.Read())
            {
                var row = dt.NewRow();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[i] = reader.IsDBNull(i) ? DBNull.Value : reader.GetValue(i);
                }
                dt.Rows.Add(row);
            }
            
            return dt;
        }

        /// <summary>
        /// إضافة طلب عطلة جديد
        /// </summary>
        public static bool AddLeave(int employeeId, int type, DateTime startDate, DateTime endDate, string reason)
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var daysCount = (endDate - startDate).Days + 1;
                
                var query = @"
                    INSERT INTO Leaves (EmployeeId, Type, StartDate, EndDate, DaysCount, Reason, Status, CreatedAt, CreatedBy)
                    VALUES (@EmployeeId, @Type, @StartDate, @EndDate, @DaysCount, @Reason, 1, datetime('now'), 'admin')";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);
                command.Parameters.AddWithValue("@Type", type);
                command.Parameters.AddWithValue("@StartDate", startDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@EndDate", endDate.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@DaysCount", daysCount);
                command.Parameters.AddWithValue("@Reason", reason);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// الموافقة على طلب عطلة
        /// </summary>
        public static bool ApproveLeave(int leaveId, string approvalNotes = "")
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    UPDATE Leaves 
                    SET Status = 2, ApprovalDate = datetime('now'), ApprovedBy = 'admin', ApprovalNotes = @Notes
                    WHERE Id = @Id";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", leaveId);
                command.Parameters.AddWithValue("@Notes", approvalNotes);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// رفض طلب عطلة
        /// </summary>
        public static bool RejectLeave(int leaveId, string rejectionNotes = "")
        {
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                var query = @"
                    UPDATE Leaves 
                    SET Status = 3, ApprovalDate = datetime('now'), ApprovedBy = 'admin', ApprovalNotes = @Notes
                    WHERE Id = @Id";
                
                using var command = new SqliteCommand(query, connection);
                command.Parameters.AddWithValue("@Id", leaveId);
                command.Parameters.AddWithValue("@Notes", rejectionNotes);
                
                return command.ExecuteNonQuery() > 0;
            }
            catch
            {
                return false;
            }
        }

        #endregion

        #region Dashboard Statistics

        /// <summary>
        /// الحصول على إحصائيات لوحة التحكم
        /// </summary>
        public static Dictionary<string, object> GetDashboardStats()
        {
            var stats = new Dictionary<string, object>();
            
            try
            {
                using var connection = GetConnection();
                connection.Open();
                
                // إجمالي الموظفين
                var totalEmployeesQuery = "SELECT COUNT(*) FROM Employees WHERE Status = 1";
                using var totalEmployeesCommand = new SqliteCommand(totalEmployeesQuery, connection);
                stats["TotalEmployees"] = Convert.ToInt32(totalEmployeesCommand.ExecuteScalar());
                
                // الموظفين الحاضرين اليوم
                var presentEmployeesQuery = "SELECT COUNT(DISTINCT EmployeeId) FROM Attendance WHERE Date = date('now')";
                using var presentEmployeesCommand = new SqliteCommand(presentEmployeesQuery, connection);
                stats["PresentEmployees"] = Convert.ToInt32(presentEmployeesCommand.ExecuteScalar());
                
                // إجمالي ساعات العمل اليوم
                var totalHoursQuery = @"
                    SELECT COALESCE(SUM(
                        CASE 
                            WHEN CheckOutTime IS NOT NULL THEN 
                                (strftime('%H', CheckOutTime) - strftime('%H', CheckInTime)) + 
                                (strftime('%M', CheckOutTime) - strftime('%M', CheckInTime)) / 60.0
                            ELSE 8.0
                        END
                    ), 0) as TotalHours
                    FROM Attendance 
                    WHERE Date = date('now')";
                using var totalHoursCommand = new SqliteCommand(totalHoursQuery, connection);
                var totalHours = totalHoursCommand.ExecuteScalar();
                stats["TotalHours"] = totalHours != DBNull.Value ? Convert.ToDouble(totalHours) : 0.0;
                
                // طلبات السلف المعلقة
                var pendingAdvancesQuery = "SELECT COUNT(*) FROM Advances WHERE Status = 1";
                using var pendingAdvancesCommand = new SqliteCommand(pendingAdvancesQuery, connection);
                stats["PendingAdvances"] = Convert.ToInt32(pendingAdvancesCommand.ExecuteScalar());
                
                // طلبات العطل المعلقة
                var pendingLeavesQuery = "SELECT COUNT(*) FROM Leaves WHERE Status = 1";
                using var pendingLeavesCommand = new SqliteCommand(pendingLeavesQuery, connection);
                stats["PendingLeaves"] = Convert.ToInt32(pendingLeavesCommand.ExecuteScalar());
            }
            catch
            {
                // في حالة حدوث خطأ، إرجاع قيم افتراضية
                stats["TotalEmployees"] = 0;
                stats["PresentEmployees"] = 0;
                stats["TotalHours"] = 0.0;
                stats["PendingAdvances"] = 0;
                stats["PendingLeaves"] = 0;
            }
            
            return stats;
        }

        #endregion
    }
}
