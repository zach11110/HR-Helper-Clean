namespace HR_Helper.Utils
{
    /// <summary>
    /// الثوابت العامة للنظام
    /// </summary>
    public static class Constants
    {
        // ألوان النظام
        public static class Colors
        {
            public static readonly Color Primary = Color.FromArgb(33, 150, 243);      // أزرق
            public static readonly Color Secondary = Color.FromArgb(76, 175, 80);     // أخضر
            public static readonly Color Warning = Color.FromArgb(255, 152, 0);       // برتقالي
            public static readonly Color Danger = Color.FromArgb(244, 67, 54);        // أحمر
            public static readonly Color Info = Color.FromArgb(156, 39, 176);         // بنفسجي
            public static readonly Color Light = Color.FromArgb(240, 248, 255);       // أزرق فاتح
            public static readonly Color Dark = Color.FromArgb(33, 33, 33);           // أسود
            public static readonly Color Gray = Color.FromArgb(96, 125, 139);         // رمادي
        }

        // الرسائل
        public static class Messages
        {
            public static readonly string ConfirmDelete = "هل تريد حذف هذا العنصر؟";
            public static readonly string ConfirmSave = "هل تريد حفظ التغييرات؟";
            public static readonly string ConfirmExit = "هل تريد الخروج من النظام؟";
            public static readonly string ConfirmLogout = "هل تريد تسجيل الخروج؟";
            public static readonly string SaveSuccess = "تم الحفظ بنجاح";
            public static readonly string DeleteSuccess = "تم الحذف بنجاح";
            public static readonly string UpdateSuccess = "تم التحديث بنجاح";
            public static readonly string ErrorOccurred = "حدث خطأ أثناء العملية";
            public static readonly string ValidationError = "يرجى التأكد من صحة البيانات";
            public static readonly string NoDataFound = "لا توجد بيانات";
            public static readonly string AccessDenied = "ليس لديك صلاحية للوصول لهذه الصفحة";
        }

        // أنواع الوظائف
        public static class JobTitles
        {
            public static readonly string[] Titles = new string[]
            {
                "مدير",
                "كاشير",
                "محضر بوظة",
                "منظف",
                "شيف",
                "مضيف",
                "حارس أمن",
                "سائق توصيل",
                "محاسب",
                "موظف إداري"
            };
        }

        // أنواع الراتب
        public static class SalaryTypes
        {
            public static readonly string Monthly = "شهري ثابت";
            public static readonly string Hourly = "بالساعة";
        }

        // أنواع الشفت
        public static class ShiftTypes
        {
            public static readonly string Morning = "صباحي";
            public static readonly string Evening = "مسائي";
            public static readonly string Both = "كلاهما";
        }

        // حالات الموظف
        public static class EmployeeStatuses
        {
            public static readonly string Active = "نشط";
            public static readonly string Suspended = "معطل";
            public static readonly string Terminated = "مفصول";
        }

        // أنواع العطل
        public static class LeaveTypes
        {
            public static readonly string Annual = "عطلة سنوية";
            public static readonly string Sick = "عطلة مرضية";
            public static readonly string Emergency = "عطلة اضطرارية";
            public static readonly string Unpaid = "عطلة بدون راتب";
            public static readonly string Other = "أخرى";
        }

        // حالات السلف
        public static class AdvanceStatuses
        {
            public static readonly string Pending = "معلق";
            public static readonly string Approved = "موافق عليه";
            public static readonly string Rejected = "مرفوض";
            public static readonly string Repaid = "مسدد";
            public static readonly string PartiallyRepaid = "مسدد جزئياً";
        }

        // حالات العطل
        public static class LeaveStatuses
        {
            public static readonly string Pending = "معلق";
            public static readonly string Approved = "موافق عليه";
            public static readonly string Rejected = "مرفوض";
            public static readonly string Cancelled = "ملغي";
        }

        // حالات الحضور
        public static class AttendanceStatuses
        {
            public static readonly string Present = "حاضر";
            public static readonly string Absent = "غائب";
            public static readonly string Late = "متأخر";
            public static readonly string HalfDay = "نصف يوم";
        }

        // أنواع العمليات
        public static class AuditActions
        {
            public static readonly string Create = "إنشاء";
            public static readonly string Read = "قراءة";
            public static readonly string Update = "تحديث";
            public static readonly string Delete = "حذف";
            public static readonly string Login = "تسجيل دخول";
            public static readonly string Logout = "تسجيل خروج";
            public static readonly string Export = "تصدير";
            public static readonly string Import = "استيراد";
            public static readonly string Backup = "نسخ احتياطي";
            public static readonly string Restore = "استعادة";
        }

        // إعدادات النظام
        public static class SystemSettings
        {
            public static readonly int MaxLoginAttempts = 3;
            public static readonly int SessionTimeoutMinutes = 30;
            public static readonly int MaxAdvanceAmount = 10000; // ريال
            public static readonly int MaxLeaveDays = 30;
            public static readonly int OvertimeRate = 15; // ريال للساعة
            public static readonly int NightShiftAllowance = 50; // ريال للشفت
            public static readonly int LateDeduction = 15; // ريال للتأخير
            public static readonly int AbsenceDeduction = 50; // ريال للغياب
        }

        // تنسيقات التاريخ والوقت
        public static class DateTimeFormats
        {
            public static readonly string DateOnly = "dd/MM/yyyy";
            public static readonly string TimeOnly = "HH:mm";
            public static readonly string DateTime = "dd/MM/yyyy HH:mm";
            public static readonly string FullDateTime = "dddd dd MMMM yyyy HH:mm:ss";
            public static readonly string MonthYear = "MMMM yyyy";
        }

        // مسارات الملفات
        public static class FilePaths
        {
            public static readonly string Database = "Database";
            public static readonly string Reports = "Reports";
            public static readonly string Backups = "Backups";
            public static readonly string Logs = "Logs";
            public static readonly string Temp = "Temp";
        }

        // أسماء الجداول
        public static class TableNames
        {
            public static readonly string Users = "Users";
            public static readonly string Employees = "Employees";
            public static readonly string Attendance = "Attendance";
            public static readonly string Advances = "Advances";
            public static readonly string Leaves = "Leaves";
            public static readonly string Salaries = "Salaries";
            public static readonly string AuditLogs = "AuditLogs";
        }
    }
}
