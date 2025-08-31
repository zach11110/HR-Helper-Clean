using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج المستخدم
    /// </summary>
    public class User
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "اسم المستخدم مطلوب")]
        [StringLength(50, ErrorMessage = "اسم المستخدم يجب أن يكون أقل من 50 حرف")]
        public string Username { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "كلمة المرور مطلوبة")]
        [StringLength(100, ErrorMessage = "كلمة المرور يجب أن تكون أقل من 100 حرف")]
        public string Password { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الاسم الكامل مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم الكامل يجب أن يكون أقل من 100 حرف")]
        public string FullName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "نوع المستخدم مطلوب")]
        public UserType Type { get; set; }
        
        [Required(ErrorMessage = "حالة المستخدم مطلوبة")]
        public UserStatus Status { get; set; } = UserStatus.Active;
        
        public DateTime? LastLoginDate { get; set; }
        public string? LastLoginIP { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }

    /// <summary>
    /// أنواع المستخدمين
    /// </summary>
    public enum UserType
    {
        Admin = 1,       // مدير
        Cashier = 2,     // كاشيرة
        Employee = 3     // موظف
    }

    /// <summary>
    /// حالات المستخدم
    /// </summary>
    public enum UserStatus
    {
        Active = 1,      // نشط
        Inactive = 2,    // غير نشط
        Locked = 3       // مقفل
    }
}
