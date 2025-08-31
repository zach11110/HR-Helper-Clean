using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج سجل العمليات
    /// </summary>
    public class AuditLog
    {
        [Key]
        public int Id { get; set; }

        /// <summary>
        /// معرف المستخدم الذي قام بالعمليةty
        /// </summary>
        [Required]
        public int UserId { get; set; }

        /// <summary>
        /// نوع العملية
        /// </summary>
        [Required]
        public AuditAction Action { get; set; }

        /// <summary>
        /// اسم الجدول
        /// </summary>
        [Required]
        [MaxLength(100)]
        public string TableName { get; set; } = string.Empty;

        /// <summary>
        /// معرف السجل
        /// </summary>
        [MaxLength(50)]
        public string? RecordId { get; set; }

        /// <summary>
        /// القيم القديمة (JSON)
        /// </summary>
        public string? OldValues { get; set; }

        /// <summary>
        /// القيم الجديدة (JSON)
        /// </summary>
        public string? NewValues { get; set; }

        /// <summary>
        /// ملاحظات إضافية
        /// </summary>
        [MaxLength(500)]
        public string? Notes { get; set; }

        /// <summary>
        /// عنوان IP
        /// </summary>
        [MaxLength(45)]
        public string? IPAddress { get; set; }

        /// <summary>
        /// تاريخ العملية
        /// </summary>
        [Required]
        public DateTime ActionDate { get; set; } = DateTime.Now;

        // Navigation Properties
        public virtual User? User { get; set; }
    }

    /// <summary>
    /// أنواع العمليات
    /// </summary>
    public enum AuditAction
    {
        /// <summary>
        /// إنشاء
        /// </summary>
        Create = 1,

        /// <summary>
        /// تحديث
        /// </summary>
        Update = 2,

        /// <summary>
        /// حذف
        /// </summary>
        Delete = 3,

        /// <summary>
        /// تسجيل دخول
        /// </summary>
        Login = 4,

        /// <summary>
        /// قراءة
        /// </summary>
        Read = 10,

        /// <summary>
        /// تسجيل خروج
        /// </summary>
        Logout = 5,

        /// <summary>
        /// طباعة تقرير
        /// </summary>
        PrintReport = 6,

        /// <summary>
        /// تصدير بيانات
        /// </summary>
        ExportData = 7,

        /// <summary>
        /// نسخ احتياطي
        /// </summary>
        Backup = 8,

        /// <summary>
        /// استعادة نسخة احتياطية
        /// </summary>
        Restore = 9
    }
}
