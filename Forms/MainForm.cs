using HR_Helper.Services;
using HR_Helper.Models;

namespace HR_Helper.Forms
{
    public partial class MainForm : Form
    {
        private System.Windows.Forms.Timer _timer = null!;
        private Label _lblDateTime = null!;
        private Label _lblWelcome = null!;
        private MenuStrip _menuStrip = null!;
        private Panel _sidebarPanel = null!;
        private Panel _contentPanel = null!;
        private Panel _headerPanel = null!;

        public MainForm()
        {
            InitializeComponent();
            SetupForm();
            SetupRTL();
            CreateLayout();
            LoadDashboardData();
            StartTimer();
        }

        private void SetupForm()
        {
            // تعيين خصائص النموذج
            this.Text = "نظام إدارة كافيه البوظة - لوحة التحكم";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Tahoma", 9);
        }

        private void SetupRTL()
        {
            // تعيين اتجاه النص من اليمين إلى اليسار
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
        }

        private void CreateLayout()
        {
            CreateHeaderPanel();
            CreateSidebarPanel();
            CreateContentPanel();
            CreateMainMenu();
        }

        private void CreateHeaderPanel()
        {
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(33, 150, 243),
                Padding = new Padding(20, 15, 20, 15)
            };

            // عنوان الترحيب
            _lblWelcome = new Label
            {
                Text = $"مرحباً بك {AuthenticationService.CurrentUser?.FullName}",
                Font = new Font("Tahoma", 16, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(400, 30),
                Location = new Point(20, 15)
            };

            // التاريخ والوقت
            _lblDateTime = new Label
            {
                Text = DateTime.Now.ToString("dddd dd MMMM yyyy - HH:mm:ss"),
                Font = new Font("Tahoma", 12, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 230, 255),
                TextAlign = ContentAlignment.MiddleLeft,
                Size = new Size(400, 25),
                Location = new Point(20, 45)
            };

            // معلومات المستخدم
            var userInfoPanel = new Panel
            {
                Size = new Size(200, 50),
                Location = new Point(1200, 15),
                BackColor = Color.FromArgb(30, 136, 229),
                BorderStyle = BorderStyle.None
            };

            var lblUserType = new Label
            {
                Text = GetUserTypeText(AuthenticationService.CurrentUser?.Type ?? UserType.Employee),
                Font = new Font("Tahoma", 10, FontStyle.Regular),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(200, 25),
                Location = new Point(0, 0)
            };

            var lblLastLogin = new Label
            {
                Text = $"آخر دخول: {DateTime.Now:HH:mm}",
                Font = new Font("Tahoma", 8, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 230, 255),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(200, 20),
                Location = new Point(0, 25)
            };

            userInfoPanel.Controls.AddRange(new Control[] { lblUserType, lblLastLogin });

            _headerPanel.Controls.AddRange(new Control[] { _lblWelcome, _lblDateTime, userInfoPanel });
            this.Controls.Add(_headerPanel);
        }

        private void CreateSidebarPanel()
        {
            _sidebarPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 280,
                BackColor = Color.FromArgb(255, 255, 255),
                BorderStyle = BorderStyle.None
            };

            // عنوان الشريط الجانبي
            var sidebarTitle = new Label
            {
                Text = "القائمة السريعة",
                Font = new Font("Tahoma", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(280, 40),
                Location = new Point(0, 20),
                BackColor = Color.FromArgb(245, 247, 250)
            };

            // أزرار سريعة
            var quickButtons = CreateQuickActionButtons();
            quickButtons.ForEach(btn => btn.Location = new Point(20, 80 + (quickButtons.IndexOf(btn) * 70)));

            // زر تحديث الإحصائيات
            var btnRefresh = new Button
            {
                Text = "🔄 تحديث الإحصائيات",
                Size = new Size(240, 40),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(103, 58, 183),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Location = new Point(20, 400)
            };
            btnRefresh.Click += (s, e) => UpdateDashboardStats();

            // إحصائيات سريعة
            var statsPanel = CreateQuickStatsPanel();
            statsPanel.Location = new Point(20, 460);

            _sidebarPanel.Controls.Add(sidebarTitle);
            quickButtons.ForEach(btn => _sidebarPanel.Controls.Add(btn));
            _sidebarPanel.Controls.Add(btnRefresh);
            _sidebarPanel.Controls.Add(statsPanel);

            this.Controls.Add(_sidebarPanel);
        }

        private List<Button> CreateQuickActionButtons()
        {
            var buttons = new List<Button>();

            var btnAttendance = new Button
            {
                Text = "🕐 تسجيل حضور/انصراف",
                Size = new Size(240, 50),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            var btnAdvances = new Button
            {
                Text = "💰 إدارة السلف",
                Size = new Size(240, 50),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            var btnLeaves = new Button
            {
                Text = "🏖️ العطل والإجازات",
                Size = new Size(240, 50),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            var btnReports = new Button
            {
                Text = "📊 التقارير",
                Size = new Size(240, 50),
                Font = new Font("Tahoma", 10, FontStyle.Bold),
                BackColor = Color.FromArgb(156, 39, 176),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            // ربط الأحداث
            btnAttendance.Click += Attendance_Click;
            btnAdvances.Click += ManageAdvances_Click;
            btnLeaves.Click += ManageLeaves_Click;
            btnReports.Click += GeneralReport_Click;

            // تأثيرات بصرية
            var allButtons = new[] { btnAttendance, btnAdvances, btnLeaves, btnReports };
            foreach (var btn in allButtons)
            {
                var originalColor = btn.BackColor;
                btn.MouseEnter += (s, e) => 
                {
                    var darkerColor = Color.FromArgb(
                        Math.Max(0, originalColor.R - 20),
                        Math.Max(0, originalColor.G - 20),
                        Math.Max(0, originalColor.B - 20)
                    );
                    btn.BackColor = darkerColor;
                };
                btn.MouseLeave += (s, e) => btn.BackColor = originalColor;
            }

            buttons.AddRange(allButtons);
            return buttons;
        }

        private Panel CreateQuickStatsPanel()
        {
            var panel = new Panel
            {
                Size = new Size(240, 200),
                BackColor = Color.FromArgb(250, 250, 250),
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblStatsTitle = new Label
            {
                Text = "📊 إحصائيات سريعة",
                Font = new Font("Tahoma", 12, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Size = new Size(220, 25),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblPresentCount = new Label
            {
                Name = "lblPresentCount",
                Text = "الموظفين الحاضرين: 6 من 7",
                Font = new Font("Tahoma", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(76, 175, 80),
                Size = new Size(220, 20),
                Location = new Point(10, 40)
            };

            var lblHoursCount = new Label
            {
                Name = "lblHoursCount",
                Text = "إجمالي ساعات اليوم: 42 ساعة",
                Font = new Font("Tahoma", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(255, 152, 0),
                Size = new Size(220, 20),
                Location = new Point(10, 65)
            };

            var lblAdvancesCount = new Label
            {
                Name = "lblAdvancesCount",
                Text = "طلبات السلف المعلقة: 2",
                Font = new Font("Tahoma", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(244, 67, 54),
                Size = new Size(220, 20),
                Location = new Point(10, 90)
            };

            var lblLeavesCount = new Label
            {
                Name = "lblLeavesCount",
                Text = "طلبات العطل المعلقة: 1",
                Font = new Font("Tahoma", 10, FontStyle.Regular),
                ForeColor = Color.FromArgb(156, 39, 176),
                Size = new Size(220, 20),
                Location = new Point(10, 115)
            };

            panel.Controls.AddRange(new Control[]
            {
                lblStatsTitle, lblPresentCount, lblHoursCount, lblAdvancesCount, lblLeavesCount
            });

            return panel;
        }

        private void CreateContentPanel()
        {
            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            // عنوان لوحة التحكم
            var dashboardTitle = new Label
            {
                Text = "🎯 لوحة التحكم الرئيسية",
                Font = new Font("Tahoma", 18, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Size = new Size(400, 40),
                Location = new Point(20, 20)
            };

            // بطاقات المعلومات
            var infoCards = CreateInfoCards();
            infoCards.ForEach(card => card.Location = new Point(20, 80 + (infoCards.IndexOf(card) * 120)));

            _contentPanel.Controls.Add(dashboardTitle);
            infoCards.ForEach(card => _contentPanel.Controls.Add(card));

            this.Controls.Add(_contentPanel);
        }

        private List<Panel> CreateInfoCards()
        {
            var cards = new List<Panel>();

            try
            {
                var stats = HR_Helper.Services.DatabaseService.GetDashboardStats();
                
                var totalEmployees = Convert.ToInt32(stats["TotalEmployees"]);
                var presentEmployees = Convert.ToInt32(stats["PresentEmployees"]);
                var totalHours = Convert.ToDouble(stats["TotalHours"]);
                var pendingAdvances = Convert.ToInt32(stats["PendingAdvances"]);
                var pendingLeaves = Convert.ToInt32(stats["PendingLeaves"]);

                // بطاقة الموظفين
                var employeesCard = CreateInfoCard("👥 الموظفين", $"إجمالي الموظفين: {totalEmployees}", $"الحاضرين: {presentEmployees}", Color.FromArgb(33, 150, 243));
                var attendanceCard = CreateInfoCard("🕐 الحضور", $"ساعات العمل: {totalHours:F1}", "المتأخرين: 0", Color.FromArgb(76, 175, 80));
                var advancesCard = CreateInfoCard("💰 السلف", $"المطلوب: {pendingAdvances}", "المعتمد: 1", Color.FromArgb(255, 152, 0));
                var leavesCard = CreateInfoCard("🏖️ العطل", $"المطلوب: {pendingLeaves}", "المعتمد: 0", Color.FromArgb(156, 39, 176));

                cards.AddRange(new[] { employeesCard, attendanceCard, advancesCard, leavesCard });
            }
            catch
            {
                // Fallback to default values if database is not available
                var employeesCard = CreateInfoCard("👥 الموظفين", "إجمالي الموظفين: 0", "الحاضرين: 0", Color.FromArgb(33, 150, 243));
                var attendanceCard = CreateInfoCard("🕐 الحضور", "ساعات العمل: 0", "المتأخرين: 0", Color.FromArgb(76, 175, 80));
                var advancesCard = CreateInfoCard("💰 السلف", "المطلوب: 0", "المعتمد: 0", Color.FromArgb(255, 152, 0));
                var leavesCard = CreateInfoCard("🏖️ العطل", "المطلوب: 0", "المعتمد: 0", Color.FromArgb(156, 39, 176));

                cards.AddRange(new[] { employeesCard, attendanceCard, advancesCard, leavesCard });
            }

            return cards;
        }

        private Panel CreateInfoCard(string title, string info1, string info2, Color color)
        {
            var card = new Panel
            {
                Size = new Size(250, 100),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            // إضافة ظل للبطاقة
            card.Paint += (s, e) =>
            {
                using (var brush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, card.Width, card.Height);
                }
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = new Font("Tahoma", 14, FontStyle.Bold),
                ForeColor = color,
                Size = new Size(230, 25),
                Location = new Point(10, 10),
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblInfo1 = new Label
            {
                Text = info1,
                Font = new Font("Tahoma", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(66, 66, 66),
                Size = new Size(230, 20),
                Location = new Point(10, 40),
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblInfo2 = new Label
            {
                Text = info2,
                Font = new Font("Tahoma", 11, FontStyle.Regular),
                ForeColor = Color.FromArgb(96, 96, 96),
                Size = new Size(230, 20),
                Location = new Point(10, 65),
                TextAlign = ContentAlignment.MiddleRight
            };

            card.Controls.AddRange(new Control[] { lblTitle, lblInfo1, lblInfo2 });
            return card;
        }

        private void CreateMainMenu()
        {
            _menuStrip = new MenuStrip();
            _menuStrip.BackColor = Color.FromArgb(33, 150, 243);
            _menuStrip.ForeColor = Color.White;
            _menuStrip.Font = new Font("Tahoma", 9, FontStyle.Regular);

            // قائمة الملف
            var fileMenu = new ToolStripMenuItem("الملف");
            var logoutItem = new ToolStripMenuItem("تسجيل خروج", null, Logout_Click);
            var exitItem = new ToolStripMenuItem("خروج", null, Exit_Click);
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { logoutItem, exitItem });

            // قائمة الموظفين
            var employeesMenu = new ToolStripMenuItem("الموظفين");
            var addEmployeeItem = new ToolStripMenuItem("إضافة موظف جديد", null, AddEmployee_Click);
            var manageEmployeesItem = new ToolStripMenuItem("إدارة الموظفين", null, ManageEmployees_Click);
            employeesMenu.DropDownItems.AddRange(new ToolStripItem[] { addEmployeeItem, manageEmployeesItem });

            // قائمة الحضور
            var attendanceMenu = new ToolStripMenuItem("الحضور");
            var attendanceItem = new ToolStripMenuItem("تسجيل الحضور والانصراف", null, Attendance_Click);
            var attendanceReportItem = new ToolStripMenuItem("تقرير الحضور", null, AttendanceReport_Click);
            attendanceMenu.DropDownItems.AddRange(new ToolStripItem[] { attendanceItem, attendanceReportItem });

            // قائمة السلف
            var advancesMenu = new ToolStripMenuItem("السلف");
            var requestAdvanceItem = new ToolStripMenuItem("طلب سلفة", null, RequestAdvance_Click);
            var manageAdvancesItem = new ToolStripMenuItem("إدارة السلف", null, ManageAdvances_Click);
            advancesMenu.DropDownItems.AddRange(new ToolStripItem[] { requestAdvanceItem, manageAdvancesItem });

            // قائمة العطل
            var leavesMenu = new ToolStripMenuItem("العطل");
            var requestLeaveItem = new ToolStripMenuItem("طلب عطلة", null, RequestLeave_Click);
            var manageLeavesItem = new ToolStripMenuItem("إدارة العطل", null, ManageLeaves_Click);
            leavesMenu.DropDownItems.AddRange(new ToolStripItem[] { requestLeaveItem, manageLeavesItem });

            // قائمة الرواتب
            var salariesMenu = new ToolStripMenuItem("الرواتب");
            var calculateSalaryItem = new ToolStripMenuItem("حساب الرواتب", null, CalculateSalary_Click);
            var salaryReportItem = new ToolStripMenuItem("تقرير الرواتب", null, SalaryReport_Click);
            salariesMenu.DropDownItems.AddRange(new ToolStripItem[] { calculateSalaryItem, salaryReportItem });

            // قائمة التقارير
            var reportsMenu = new ToolStripMenuItem("التقارير");
            var generalReportItem = new ToolStripMenuItem("التقرير العام", null, GeneralReport_Click);
            var auditLogItem = new ToolStripMenuItem("سجل العمليات", null, AuditLog_Click);
            reportsMenu.DropDownItems.AddRange(new ToolStripItem[] { generalReportItem, auditLogItem });

            // قائمة الإعدادات
            var settingsMenu = new ToolStripMenuItem("الإعدادات");
            var backupItem = new ToolStripMenuItem("نسخ احتياطي", null, Backup_Click);
            var restoreItem = new ToolStripMenuItem("استعادة", null, Restore_Click);
            var usersItem = new ToolStripMenuItem("إدارة المستخدمين", null, ManageUsers_Click);
            settingsMenu.DropDownItems.AddRange(new ToolStripItem[] { backupItem, restoreItem, usersItem });

            // إضافة القوائم
            _menuStrip.Items.AddRange(new ToolStripItem[] 
            { 
                fileMenu, employeesMenu, attendanceMenu, advancesMenu, 
                leavesMenu, salariesMenu, reportsMenu, settingsMenu 
            });

            this.MainMenuStrip = _menuStrip;
            this.Controls.Add(_menuStrip);
        }

        private string GetUserTypeText(UserType userType)
        {
            return userType switch
            {
                UserType.Admin => "👑 مدير النظام",
                UserType.Cashier => "💼 كاشيرة",
                UserType.Employee => "👤 موظف",
                _ => "مستخدم"
            };
        }

        private void StartTimer()
        {
            _timer = new System.Windows.Forms.Timer();
            _timer.Interval = 1000; // تحديث كل ثانية
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _lblDateTime.Text = DateTime.Now.ToString("dddd dd MMMM yyyy - HH:mm:ss");
            UpdateDashboardStats();
        }

        private void LoadDashboardData()
        {
            try
            {
                // هنا سيتم تحميل البيانات الفعلية من قاعدة البيانات
                // حالياً نضع قيم افتراضية
                var lblPresentCount = _sidebarPanel.Controls.Find("lblPresentCount", true).FirstOrDefault() as Label;
                var lblHoursCount = _sidebarPanel.Controls.Find("lblHoursCount", true).FirstOrDefault() as Label;
                var lblAdvancesCount = _sidebarPanel.Controls.Find("lblAdvancesCount", true).FirstOrDefault() as Label;
                var lblLeavesCount = _sidebarPanel.Controls.Find("lblLeavesCount", true).FirstOrDefault() as Label;

                if (lblPresentCount != null) lblPresentCount.Text = "الموظفين الحاضرين: 6 من 7";
                if (lblHoursCount != null) lblHoursCount.Text = "إجمالي ساعات اليوم: 42 ساعة";
                if (lblAdvancesCount != null) lblAdvancesCount.Text = "طلبات السلف المعلقة: 2";
                if (lblLeavesCount != null) lblLeavesCount.Text = "طلبات العطل المعلقة: 1";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateDashboardStats()
        {
            try
            {
                var stats = HR_Helper.Services.DatabaseService.GetDashboardStats();
                
                // Update quick stats panel - find labels in sidebar panel
                var lblPresentCount = _sidebarPanel.Controls.Find("lblPresentCount", true).FirstOrDefault() as Label;
                var lblHoursCount = _sidebarPanel.Controls.Find("lblHoursCount", true).FirstOrDefault() as Label;
                var lblAdvancesCount = _sidebarPanel.Controls.Find("lblAdvancesCount", true).FirstOrDefault() as Label;
                var lblLeavesCount = _sidebarPanel.Controls.Find("lblLeavesCount", true).FirstOrDefault() as Label;

                if (lblPresentCount != null) lblPresentCount.Text = $"الموظفين الحاضرين: {Convert.ToInt32(stats["PresentEmployees"])} من {Convert.ToInt32(stats["TotalEmployees"])}";
                if (lblHoursCount != null) lblHoursCount.Text = $"إجمالي ساعات اليوم: {Convert.ToDouble(stats["TotalHours"]):F1} ساعة";
                if (lblAdvancesCount != null) lblAdvancesCount.Text = $"طلبات السلف المعلقة: {Convert.ToInt32(stats["PendingAdvances"])}";
                if (lblLeavesCount != null) lblLeavesCount.Text = $"طلبات العطل المعلقة: {Convert.ToInt32(stats["PendingLeaves"])}";

                // Update info cards with real data
                UpdateInfoCards();
            }
            catch (Exception ex)
            {
                // Silently handle errors to avoid disrupting the UI
                System.Diagnostics.Debug.WriteLine($"Error updating dashboard stats: {ex.Message}");
            }
        }

        private void UpdateInfoCards()
        {
            try
            {
                var stats = HR_Helper.Services.DatabaseService.GetDashboardStats();
                
                // Update employee count
                var lblEmployeeCount = _contentPanel.Controls.Find("lblEmployeeCount", true).FirstOrDefault() as Label;
                if (lblEmployeeCount != null) lblEmployeeCount.Text = Convert.ToInt32(stats["TotalEmployees"]).ToString();
                
                // Update attendance info
                var lblAttendanceInfo = _contentPanel.Controls.Find("lblAttendanceInfo", true).FirstOrDefault() as Label;
                if (lblAttendanceInfo != null) 
                {
                    var today = DateTime.Today.ToString("dd/MM/yyyy");
                    var presentEmployees = Convert.ToInt32(stats["PresentEmployees"]);
                    var totalEmployees = Convert.ToInt32(stats["TotalEmployees"]);
                    lblAttendanceInfo.Text = $"الحضور اليوم ({today}): {presentEmployees} من {totalEmployees}";
                }
                
                // Update advances info
                var lblAdvancesInfo = _contentPanel.Controls.Find("lblAdvancesInfo", true).FirstOrDefault() as Label;
                if (lblAdvancesInfo != null) 
                {
                    var pendingAdvances = Convert.ToInt32(stats["PendingAdvances"]);
                    lblAdvancesInfo.Text = $"طلبات السلف: {pendingAdvances} معلق";
                }
                
                // Update leaves info
                var lblLeavesInfo = _contentPanel.Controls.Find("lblLeavesInfo", true).FirstOrDefault() as Label;
                if (lblLeavesInfo != null) 
                {
                    var pendingLeaves = Convert.ToInt32(stats["PendingLeaves"]);
                    lblLeavesInfo.Text = $"طلبات الإجازات: {pendingLeaves} معلق";
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating info cards: {ex.Message}");
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Initialize database with sample data
                HR_Helper.Services.DatabaseService.InitializeDatabase();
                UpdateDashboardStats();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تهيئة قاعدة البيانات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #region Menu Event Handlers

        private void Logout_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد تسجيل الخروج؟", "تأكيد تسجيل الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                AuthenticationService.Logout();
                this.Close();
            }
        }

        private void Exit_Click(object? sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد الخروج من النظام؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void AddEmployee_Click(object? sender, EventArgs e)
        {
            try
            {
                var employeeForm = new EmployeeForm();
                employeeForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ManageEmployees_Click(object? sender, EventArgs e)
        {
            try
            {
                var employeeForm = new EmployeeForm();
                employeeForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Attendance_Click(object? sender, EventArgs e)
        {
            try
            {
                var attendanceForm = new AttendanceForm();
                attendanceForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الحضور: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AttendanceReport_Click(object? sender, EventArgs e)
        {
            try
            {
                var reportsForm = new ReportsForm();
                reportsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج التقارير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RequestAdvance_Click(object? sender, EventArgs e)
        {
            try
            {
                var advancesForm = new AdvancesForm();
                advancesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج السلف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ManageAdvances_Click(object? sender, EventArgs e)
        {
            try
            {
                var advancesForm = new AdvancesForm();
                advancesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج السلف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RequestLeave_Click(object? sender, EventArgs e)
        {
            try
            {
                var leavesForm = new LeavesForm();
                leavesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الإجازات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ManageLeaves_Click(object? sender, EventArgs e)
        {
            try
            {
                var leavesForm = new LeavesForm();
                leavesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الإجازات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CalculateSalary_Click(object? sender, EventArgs e)
        {
            try
            {
                var salaryForm = new SalaryForm();
                salaryForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الرواتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SalaryReport_Click(object? sender, EventArgs e)
        {
            try
            {
                var salaryForm = new SalaryForm();
                salaryForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج الرواتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GeneralReport_Click(object? sender, EventArgs e)
        {
            try
            {
                var reportsForm = new ReportsForm();
                reportsForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح نموذج التقارير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AuditLog_Click(object? sender, EventArgs e)
        {
            // TODO: فتح سجل العمليات
            MessageBox.Show("سيتم إضافة هذه الميزة قريباً", "قيد التطوير", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Backup_Click(object? sender, EventArgs e)
        {
            // TODO: فتح نموذج النسخ الاحتياطي
            MessageBox.Show("سيتم إضافة هذه الميزة قريباً", "قيد التطوير", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Restore_Click(object? sender, EventArgs e)
        {
            // TODO: فتح نموذج الاستعادة
            MessageBox.Show("سيتم إضافة هذه الميزة قريباً", "قيد التطوير", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ManageUsers_Click(object? sender, EventArgs e)
        {
            // TODO: فتح نموذج إدارة المستخدمين
            MessageBox.Show("سيتم إضافة هذه الميزة قريباً", "قيد التطوير", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        #endregion

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
            }
            base.OnFormClosing(e);
        }
    }
}
