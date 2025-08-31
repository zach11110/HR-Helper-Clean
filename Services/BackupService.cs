using Microsoft.Data.Sqlite;
using System.IO;
using System.IO.Compression;
using HR_Helper.Utils;

namespace HR_Helper.Services
{
    /// <summary>
    /// خدمة النسخ الاحتياطي والاستعادة
    /// </summary>
    public static class BackupService
    {
        private static readonly string BackupDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backups");
        private static readonly string DatabasePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "HR_Database.db");

        /// <summary>
        /// إنشاء نسخة احتياطية
        /// </summary>
        public static string CreateBackup(string? customName = null)
        {
            try
            {
                // إنشاء مجلد النسخ الاحتياطية إذا لم يكن موجوداً
                if (!Directory.Exists(BackupDirectory))
                {
                    Directory.CreateDirectory(BackupDirectory);
                }

                // اسم الملف
                var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                var fileName = customName ?? $"HR_Backup_{timestamp}";
                var backupPath = Path.Combine(BackupDirectory, $"{fileName}.zip");

                // إنشاء نسخة احتياطية مضغوطة
                using (var archive = ZipFile.Open(backupPath, ZipArchiveMode.Create))
                {
                    // إضافة قاعدة البيانات
                    if (File.Exists(DatabasePath))
                    {
                        var databaseEntry = archive.CreateEntry("HR_Database.db");
                        using (var entryStream = databaseEntry.Open())
                        using (var fileStream = File.OpenRead(DatabasePath))
                        {
                            fileStream.CopyTo(entryStream);
                        }
                    }

                    // إضافة ملف معلومات النسخة الاحتياطية
                    var infoEntry = archive.CreateEntry("backup_info.txt");
                    using (var entryStream = infoEntry.Open())
                    using (var writer = new StreamWriter(entryStream))
                    {
                        writer.WriteLine($"معلومات النسخة الاحتياطية");
                        writer.WriteLine($"تاريخ الإنشاء: {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
                        writer.WriteLine($"المستخدم: {AuthenticationService.CurrentUser?.FullName}");
                        writer.WriteLine($"حجم قاعدة البيانات: {GetFileSize(DatabasePath)}");
                        writer.WriteLine($"إصدار النظام: 1.0.0");
                    }
                }

                // تسجيل العملية
                AuditService.LogAction(Models.AuditAction.Backup, "System", null, null, null, $"تم إنشاء نسخة احتياطية: {fileName}");

                return backupPath;
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في إنشاء النسخة الاحتياطية: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// استعادة نسخة احتياطية
        /// </summary>
        public static void RestoreBackup(string backupPath)
        {
            try
            {
                if (!File.Exists(backupPath))
                {
                    throw new FileNotFoundException("ملف النسخة الاحتياطية غير موجود");
                }

                // التحقق من صحة الملف
                if (!IsValidBackupFile(backupPath))
                {
                    throw new Exception("ملف النسخة الاحتياطية غير صالح");
                }

                // إنشاء نسخة احتياطية من قاعدة البيانات الحالية قبل الاستعادة
                var currentBackup = CreateBackup($"PreRestore_{DateTime.Now:yyyyMMdd_HHmmss}");

                // استخراج النسخة الاحتياطية
                var tempDirectory = Path.Combine(Path.GetTempPath(), $"HR_Restore_{Guid.NewGuid()}");
                Directory.CreateDirectory(tempDirectory);

                try
                {
                    ZipFile.ExtractToDirectory(backupPath, tempDirectory);

                    var databaseFile = Path.Combine(tempDirectory, "HR_Database.db");
                    if (!File.Exists(databaseFile))
                    {
                        throw new Exception("ملف قاعدة البيانات غير موجود في النسخة الاحتياطية");
                    }

                    // إيقاف جميع الاتصالات بقاعدة البيانات
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    // نسخ قاعدة البيانات المستعادة
                    var restoredDatabasePath = Path.Combine(Path.GetDirectoryName(DatabasePath)!, "HR_Database_Restored.db");
                    File.Copy(databaseFile, restoredDatabasePath, true);

                    // اختبار قاعدة البيانات المستعادة
                    if (!TestRestoredDatabase(restoredDatabasePath))
                    {
                        throw new Exception("قاعدة البيانات المستعادة غير صالحة");
                    }

                    // استبدال قاعدة البيانات الحالية
                    var currentDatabaseBackup = DatabasePath + ".old";
                    if (File.Exists(DatabasePath))
                    {
                        File.Move(DatabasePath, currentDatabaseBackup);
                    }

                    File.Move(restoredDatabasePath, DatabasePath);

                    // تسجيل العملية
                    AuditService.LogAction(Models.AuditAction.Restore, "System", null, null, null, $"تم استعادة النسخة الاحتياطية: {Path.GetFileName(backupPath)}");

                    // إعادة تهيئة قاعدة البيانات
                    DatabaseService.InitializeDatabase();
                }
                finally
                {
                    // تنظيف الملفات المؤقتة
                    if (Directory.Exists(tempDirectory))
                    {
                        Directory.Delete(tempDirectory, true);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في استعادة النسخة الاحتياطية: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// الحصول على قائمة النسخ الاحتياطية
        /// </summary>
        public static List<BackupInfo> GetBackups()
        {
            var backups = new List<BackupInfo>();

            try
            {
                if (!Directory.Exists(BackupDirectory))
                {
                    return backups;
                }

                var backupFiles = Directory.GetFiles(BackupDirectory, "*.zip");
                foreach (var file in backupFiles)
                {
                    try
                    {
                        var fileInfo = new FileInfo(file);
                        var backupInfo = new BackupInfo
                        {
                            FilePath = file,
                            FileName = Path.GetFileName(file),
                            FileSize = fileInfo.Length,
                            CreationDate = fileInfo.CreationTime,
                            IsValid = IsValidBackupFile(file)
                        };

                        // محاولة استخراج معلومات إضافية
                        try
                        {
                            using var archive = ZipFile.OpenRead(file);
                            var infoEntry = archive.GetEntry("backup_info.txt");
                            if (infoEntry != null)
                            {
                                using var reader = new StreamReader(infoEntry.Open());
                                var info = reader.ReadToEnd();
                                backupInfo.Description = info;
                            }
                        }
                        catch
                        {
                            // تجاهل الأخطاء في قراءة المعلومات الإضافية
                        }

                        backups.Add(backupInfo);
                    }
                    catch
                    {
                        // تجاهل الملفات التالفة
                    }
                }

                // ترتيب حسب التاريخ (الأحدث أولاً)
                backups = backups.OrderByDescending(b => b.CreationDate).ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في الحصول على قائمة النسخ الاحتياطية: {ex.Message}", ex);
            }

            return backups;
        }

        /// <summary>
        /// حذف نسخة احتياطية
        /// </summary>
        public static void DeleteBackup(string backupPath)
        {
            try
            {
                if (File.Exists(backupPath))
                {
                    File.Delete(backupPath);
                    
                    // تسجيل العملية
                    AuditService.LogAction(Models.AuditAction.Delete, "System", null, null, null, $"تم حذف النسخة الاحتياطية: {Path.GetFileName(backupPath)}");
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"خطأ في حذف النسخة الاحتياطية: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// التحقق من صحة ملف النسخة الاحتياطية
        /// </summary>
        private static bool IsValidBackupFile(string backupPath)
        {
            try
            {
                using var archive = ZipFile.OpenRead(backupPath);
                var databaseEntry = archive.GetEntry("HR_Database.db");
                return databaseEntry != null;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// اختبار قاعدة البيانات المستعادة
        /// </summary>
        private static bool TestRestoredDatabase(string databasePath)
        {
            try
            {
                var connectionString = $"Data Source={databasePath}";
                using var connection = new SqliteConnection(connectionString);
                connection.Open();

                // اختبار الاتصال
                using var command = new SqliteCommand("SELECT COUNT(*) FROM sqlite_master WHERE type='table'", connection);
                var tableCount = Convert.ToInt32(command.ExecuteScalar());
                
                return tableCount > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// الحصول على حجم الملف
        /// </summary>
        private static string GetFileSize(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    return "غير موجود";

                var fileInfo = new FileInfo(filePath);
                var bytes = fileInfo.Length;

                if (bytes < 1024)
                    return $"{bytes} بايت";
                else if (bytes < 1024 * 1024)
                    return $"{bytes / 1024:F2} كيلوبايت";
                else
                    return $"{bytes / (1024 * 1024):F2} ميجابايت";
            }
            catch
            {
                return "غير معروف";
            }
        }

        /// <summary>
        /// إنشاء نسخة احتياطية تلقائية
        /// </summary>
        public static void CreateAutomaticBackup()
        {
            try
            {
                var backupName = $"AutoBackup_{DateTime.Now:yyyyMMdd_HHmmss}";
                CreateBackup(backupName);
            }
            catch
            {
                // تجاهل الأخطاء في النسخ الاحتياطي التلقائي
            }
        }
    }

    /// <summary>
    /// معلومات النسخة الاحتياطية
    /// </summary>
    public class BackupInfo
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public DateTime CreationDate { get; set; }
        public bool IsValid { get; set; }
        public string Description { get; set; } = string.Empty;

        public string FileSizeFormatted
        {
            get
            {
                if (FileSize < 1024)
                    return $"{FileSize} بايت";
                else if (FileSize < 1024 * 1024)
                    return $"{FileSize / 1024:F2} كيلوبايت";
                else
                    return $"{FileSize / (1024 * 1024):F2} ميجابايت";
            }
        }

        public string CreationDateFormatted => CreationDate.ToString("dd/MM/yyyy HH:mm:ss");
    }
}
