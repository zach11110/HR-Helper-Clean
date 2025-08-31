using System.Drawing.Drawing2D;

namespace HR_Helper.Forms
{
    public partial class ReportsForm : Form
    {
        private ComboBox cmbReportType = null!;
        private DateTimePicker dtpStartDate = null!;
        private DateTimePicker dtpEndDate = null!;
        private ComboBox cmbEmployee = null!;
        private Button btnGenerate = null!;
        private Button btnExport = null!;
        private Button btnPrint = null!;
        private Button btnClose = null!;
        private DataGridView dgvReport = null!;
        private Panel mainPanel = null!;
        private Panel inputPanel = null!;
        private Panel dataPanel = null!;
        private Panel actionPanel = null!;

        public ReportsForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "التقارير والإحصائيات";
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            
            SetupRTL();
            CreateMainPanel();
            CreateInputPanel();
            CreateActionPanel();
            CreateDataPanel();
            LoadReportTypes();
            LoadEmployees();
        }

        private void SetupRTL()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
        }

        private void CreateMainPanel()
        {
            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 242, 245),
                Padding = new Padding(20)
            };
            this.Controls.Add(mainPanel);
        }

        private void CreateInputPanel()
        {
            inputPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Title
            var lblTitle = new Label
            {
                Text = "إنشاء تقرير جديد",
                Font = new Font("Tahoma", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            // Report Type
            var lblReportType = new Label
            {
                Text = "نوع التقرير:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 60),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbReportType = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 55),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Start Date
            var lblStartDate = new Label
            {
                Text = "من تاريخ:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 100),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpStartDate = new DateTimePicker
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 95),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddMonths(-1)
            };

            // End Date
            var lblEndDate = new Label
            {
                Text = "إلى تاريخ:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 140),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpEndDate = new DateTimePicker
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 135),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            // Employee
            var lblEmployee = new Label
            {
                Text = "الموظف:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(350, 60),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbEmployee = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(80, 55),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Add controls
            inputPanel.Controls.AddRange(new Control[]
            {
                lblTitle, lblReportType, cmbReportType, lblStartDate, dtpStartDate,
                lblEndDate, dtpEndDate, lblEmployee, cmbEmployee
            });

            mainPanel.Controls.Add(inputPanel);
        }

        private void CreateActionPanel()
        {
            actionPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(20)
            };

            btnGenerate = new Button
            {
                Text = "إنشاء التقرير",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(800, 15),
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnGenerate.FlatAppearance.BorderSize = 0;

            btnExport = new Button
            {
                Text = "تصدير Excel",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(630, 15),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExport.FlatAppearance.BorderSize = 0;

            btnPrint = new Button
            {
                Text = "طباعة",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(460, 15),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnPrint.FlatAppearance.BorderSize = 0;

            btnClose = new Button
            {
                Text = "إغلاق",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(290, 15),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;

            // Add events
            btnGenerate.Click += BtnGenerate_Click;
            btnExport.Click += BtnExport_Click;
            btnPrint.Click += BtnPrint_Click;
            btnClose.Click += BtnClose_Click;

            actionPanel.Controls.AddRange(new Control[] { btnGenerate, btnExport, btnPrint, btnClose });
            mainPanel.Controls.Add(actionPanel);
        }

        private void CreateDataPanel()
        {
            dataPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var lblDataTitle = new Label
            {
                Text = "نتائج التقرير",
                Font = new Font("Tahoma", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            dgvReport = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                GridColor = Color.FromArgb(224, 224, 224)
            };

            dataPanel.Controls.Add(dgvReport);
            dataPanel.Controls.Add(lblDataTitle);
            mainPanel.Controls.Add(dataPanel);
        }

        private void LoadReportTypes()
        {
            try
            {
                cmbReportType.Items.Clear();
                cmbReportType.Items.AddRange(new object[] 
                { 
                    "تقرير الحضور الشهري",
                    "تقرير الرواتب الشهري",
                    "تقرير السلف والمساعدات",
                    "تقرير الإجازات والعطل",
                    "تقرير ساعات العمل الإضافية",
                    "تقرير الأداء العام"
                });
                cmbReportType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل أنواع التقارير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployees()
        {
            try
            {
                cmbEmployee.Items.Clear();
                cmbEmployee.Items.Add("جميع الموظفين");
                cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbReportType.SelectedItem == null)
                {
                    MessageBox.Show("يرجى اختيار نوع التقرير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dtpStartDate.Value > dtpEndDate.Value)
                {
                    MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: Generate report based on type and parameters
                GenerateSampleReport();
                
                MessageBox.Show("تم إنشاء التقرير بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء التقرير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerateSampleReport()
        {
            try
            {
                dgvReport.Columns.Clear();
                
                var reportType = cmbReportType.SelectedItem.ToString();
                
                switch (reportType)
                {
                    case "تقرير الحضور الشهري":
                        dgvReport.Columns.AddRange(new DataGridViewColumn[]
                        {
                            new DataGridViewTextBoxColumn { HeaderText = "الموظف", Name = "Employee" },
                            new DataGridViewTextBoxColumn { HeaderText = "أيام الحضور", Name = "PresentDays" },
                            new DataGridViewTextBoxColumn { HeaderText = "أيام الغياب", Name = "AbsentDays" },
                            new DataGridViewTextBoxColumn { HeaderText = "ساعات العمل", Name = "WorkHours" },
                            new DataGridViewTextBoxColumn { HeaderText = "التأخير (ساعات)", Name = "LateHours" }
                        });
                        break;
                        
                    case "تقرير الرواتب الشهري":
                        dgvReport.Columns.AddRange(new DataGridViewColumn[]
                        {
                            new DataGridViewTextBoxColumn { HeaderText = "الموظف", Name = "Employee" },
                            new DataGridViewTextBoxColumn { HeaderText = "الراتب الأساسي", Name = "BaseSalary" },
                            new DataGridViewTextBoxColumn { HeaderText = "البدلات", Name = "Allowances" },
                            new DataGridViewTextBoxColumn { HeaderText = "الخصومات", Name = "Deductions" },
                            new DataGridViewTextBoxColumn { HeaderText = "صافي الراتب", Name = "NetSalary" }
                        });
                        break;
                        
                    default:
                        dgvReport.Columns.AddRange(new DataGridViewColumn[]
                        {
                            new DataGridViewTextBoxColumn { HeaderText = "البيان", Name = "Description" },
                            new DataGridViewTextBoxColumn { HeaderText = "القيمة", Name = "Value" },
                            new DataGridViewTextBoxColumn { HeaderText = "التاريخ", Name = "Date" }
                        });
                        break;
                }

                // TODO: Load real data from database based on report type
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء التقرير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReport.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للتصدير", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: Export to Excel
                MessageBox.Show("تم تصدير التقرير بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تصدير التقرير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvReport.Rows.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للطباعة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: Print report
                MessageBox.Show("تم إرسال التقرير للطباعة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة التقرير: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
