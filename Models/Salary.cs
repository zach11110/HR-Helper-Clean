using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج الراتب
    /// </summary>
    public class Salary
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "الموظف مطلوب")]
        public int EmployeeId { get; set; }
        
        [Required(ErrorMessage = "الشهر مطلوب")]
        public int Month { get; set; }
        
        [Required(ErrorMessage = "السنة مطلوبة")]
        public int Year { get; set; }
        
        [Required(ErrorMessage = "الراتب الأساسي مطلوب")]
        [Range(0, double.MaxValue, ErrorMessage = "الراتب الأساسي يجب أن يكون رقم موجب")]
        public decimal BaseSalary { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "ساعات إضافية يجب أن تكون رقم موجب")]
        public decimal OvertimeHours { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "معدل الساعة الإضافية يجب أن يكون رقم موجب")]
        public decimal OvertimeRate { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "علاوة الشفت الليلي يجب أن تكون رقم موجب")]
        public decimal NightShiftAllowance { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "علاوة العطل يجب أن تكون رقم موجب")]
        public decimal HolidayAllowance { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "إجمالي المستحقات يجب أن يكون رقم موجب")]
        public decimal TotalEarnings { get; set; }
        
        // الخصومات
        [Range(0, double.MaxValue, ErrorMessage = "خصم السلف يجب أن يكون رقم موجب")]
        public decimal AdvanceDeduction { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "خصم التأخير يجب أن يكون رقم موجب")]
        public decimal LateDeduction { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "خصم الغياب يجب أن يكون رقم موجب")]
        public decimal AbsenceDeduction { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "خصم العطل يجب أن يكون رقم موجب")]
        public decimal LeaveDeduction { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "إجمالي الخصومات يجب أن يكون رقم موجب")]
        public decimal TotalDeductions { get; set; }
        
        [Required(ErrorMessage = "صافي الراتب مطلوب")]
        [Range(0, double.MaxValue, ErrorMessage = "صافي الراتب يجب أن يكون رقم موجب")]
        public decimal NetSalary { get; set; }
        
        public bool IsPaid { get; set; } = false;
        public DateTime? PaymentDate { get; set; }
        public string? PaymentMethod { get; set; }
        
        [StringLength(500, ErrorMessage = "ملاحظات الراتب يجب أن تكون أقل من 500 حرف")]
        public string? Notes { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        
        // العلاقات
        public virtual Employee Employee { get; set; } = null!;
    }
}
