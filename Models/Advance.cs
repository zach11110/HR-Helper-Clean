using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج السلف
    /// </summary>
    public class Advance
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "الموظف مطلوب")]
        public int EmployeeId { get; set; }
        
        [Required(ErrorMessage = "مبلغ السلفة مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "مبلغ السلفة يجب أن يكون أكبر من صفر")]
        public decimal Amount { get; set; }
        
        [Required(ErrorMessage = "سبب السلفة مطلوب")]
        [StringLength(500, ErrorMessage = "سبب السلفة يجب أن يكون أقل من 500 حرف")]
        public string Reason { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "تاريخ الطلب مطلوب")]
        public DateTime RequestDate { get; set; } = DateTime.Now;
        
        [Required(ErrorMessage = "حالة الطلب مطلوبة")]
        public AdvanceStatus Status { get; set; } = AdvanceStatus.Pending;
        
        public DateTime? ApprovalDate { get; set; }
        public string? ApprovedBy { get; set; }
        
        [StringLength(500, ErrorMessage = "ملاحظات الموافقة يجب أن تكون أقل من 500 حرف")]
        public string? ApprovalNotes { get; set; }
        
        public DateTime? RepaymentDate { get; set; }
        public decimal? RepaymentAmount { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        
        // العلاقات
        public virtual Employee Employee { get; set; } = null!;
    }

    /// <summary>
    /// حالات السلف
    /// </summary>
    public enum AdvanceStatus
    {
        Pending = 1,     // معلق
        Approved = 2,    // موافق عليه
        Rejected = 3,    // مرفوض
        Repaid = 4,      // مسدد
        PartiallyRepaid = 5  // مسدد جزئياً
    }
}
