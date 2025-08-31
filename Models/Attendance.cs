using System.ComponentModel.DataAnnotations;

namespace HR_Helper.Models
{
    /// <summary>
    /// نموذج الحضور والانصراف
    /// </summary>
    public class Attendance
    {
        [Key]
        public int Id { get; set; }
        
        [Required(ErrorMessage = "الموظف مطلوب")]
        public int EmployeeId { get; set; }
        
        [Required(ErrorMessage = "تاريخ الحضور مطلوب")]
        public DateTime Date { get; set; }
        
        [Required(ErrorMessage = "وقت الحضور مطلوب")]
        public TimeSpan CheckInTime { get; set; }
        
        public TimeSpan? CheckOutTime { get; set; }
        
        [StringLength(500, ErrorMessage = "الملاحظات يجب أن تكون أقل من 500 حرف")]
        public string? Notes { get; set; }
        
        [Required(ErrorMessage = "نوع العملية مطلوب")]
        public AttendanceType Type { get; set; }
        
        [Required(ErrorMessage = "حالة الحضور مطلوبة")]
        public AttendanceStatus Status { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = string.Empty;
        
        // العلاقات
        public virtual Employee Employee { get; set; } = null!;
    }

    /// <summary>
    /// أنواع الحضور
    /// </summary>
    public enum AttendanceType
    {
        CheckIn = 1,    // حضور
        CheckOut = 2,    // انصراف
        Break = 3        // استراحة
    }

    /// <summary>
    /// حالات الحضور
    /// </summary>
    public enum AttendanceStatus
    {
        Present = 1,     // حاضر
        Absent = 2,      // غائب
        Late = 3,        // متأخر
        HalfDay = 4      // نصف يوم
    }
}
