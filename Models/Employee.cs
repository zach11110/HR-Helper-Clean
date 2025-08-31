using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج الموظف
    /// </summary>
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "الاسم مطلوب")]
        [StringLength(100, ErrorMessage = "الاسم يجب أن يكون أقل من 100 حرف")]
        public string FullName { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "رقم الموظف مطلوب")]
        [StringLength(20, ErrorMessage = "رقم الموظف يجب أن يكون أقل من 20 حرف")]
        public string EmployeeNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الوظيفة مطلوبة")]
        public string JobTitle { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "الراتب الأساسي مطلوب")]
        [Range(0, double.MaxValue, ErrorMessage = "الراتب يجب أن يكون رقم موجب")]
        public decimal BaseSalary { get; set; }
        
        [Required(ErrorMessage = "نوع الراتب مطلوب")]
        public SalaryType SalaryType { get; set; }
        
        [Required(ErrorMessage = "نوع الشفت مطلوب")]
        public ShiftType ShiftType { get; set; }
        
        [Required(ErrorMessage = "تاريخ التوظيف مطلوب")]
        public DateTime HireDate { get; set; }
        
        [StringLength(20, ErrorMessage = "رقم الهاتف يجب أن يكون أقل من 20 حرف")]
        public string PhoneNumber { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "حالة الموظف مطلوبة")]
        public EmployeeStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        
        // العلاقات
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<Advance> Advances { get; set; } = new List<Advance>();
        public virtual ICollection<Leave> Leaves { get; set; } = new List<Leave>();
        public virtual ICollection<Salary> Salaries { get; set; } = new List<Salary>();
    }

    /// <summary>
    /// أنواع الراتب
    /// </summary>
    public enum SalaryType
    {
        Monthly = 1,    // شهري ثابت
        Hourly = 2      // بالساعة
    }

    /// <summary>
    /// أنواع الشفت
    /// </summary>
    public enum ShiftType
    {
        Morning = 1,    // صباحي
        Evening = 2,    // مسائي
        Both = 3        // كلاهما
    }

    /// <summary>
    /// حالات الموظف
    /// </summary>
    public enum EmployeeStatus
    {
        Active = 1,     // نشط
        Suspended = 2,  // معطل
        Terminated = 3  // مفصول
    }
}
