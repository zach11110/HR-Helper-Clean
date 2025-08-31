using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج العطل
    /// </summary>
    public class Leave
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "الموظف مطلوب")]
        public int EmployeeId { get; set; }
        
        [Required(ErrorMessage = "نوع العطلة مطلوب")]
        public LeaveType Type { get; set; }
        
        [Required(ErrorMessage = "تاريخ بداية العطلة مطلوب")]
        public DateTime StartDate { get; set; }
        
        [Required(ErrorMessage = "تاريخ نهاية العطلة مطلوب")]
        public DateTime EndDate { get; set; }
        
        [Required(ErrorMessage = "عدد أيام العطلة مطلوب")]
        [Range(1, 365, ErrorMessage = "عدد أيام العطلة يجب أن يكون بين 1 و 365")]
        public int DaysCount { get; set; }
        
        [Required(ErrorMessage = "سبب العطلة مطلوب")]
        [StringLength(500, ErrorMessage = "سبب العطلة يجب أن يكون أقل من 500 حرف")]
        public string Reason { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "حالة الطلب مطلوبة")]
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovedBy { get; set; }
        
        [StringLength(500, ErrorMessage = "ملاحظات الموافقة يجب أن تكون أقل من 500 حرف")]
        public string? ApprovalNotes { get; set; }
        
        public bool IsPaid { get; set; } = true;
        public decimal? DeductionAmount { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        
        // العلاقات
        public virtual Employee Employee { get; set; } = null!;
    }

    /// <summary>
    /// أنواع العطل
    /// </summary>
    public enum LeaveType
    {
        Annual = 1,      // عطلة سنوية
        Sick = 2,        // عطلة مرضية
        Emergency = 3,   // عطلة اضطرارية
        Unpaid = 4,      // عطلة بدون راتب
        Other = 5        // أخرى
    }

    /// <summary>
    /// حالات العطل
    /// </summary>
    public enum LeaveStatus
    {
        Pending = 1,     // معلق
        Approved = 2,    // موافق عليه
        Rejected = 3,    // مرفوض
        Cancelled = 4    // ملغي
    }
}
