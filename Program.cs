using System.Globalization;
using System.Threading;
using HR_Helper.Forms;
using HR_Helper.Services;

namespace HR_Helper
{
    internal static class Program
    {
        /// <summary>
        /// النقطة الرئيسية للتطبيق
        /// </summary>
        [STAThread]
        static void Main()
        {
            // تعيين الثقافة العربية
            Thread.CurrentThread.CurrentCulture = new CultureInfo("ar-SA");
            Thread.CurrentThread.CurrentUICulture = new CultureInfo("ar-SA");
            CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("ar-SA");
            CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("ar-SA");

            // تهيئة قاعدة البيانات
            DatabaseService.InitializeDatabase();

            // تشغيل التطبيق
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
