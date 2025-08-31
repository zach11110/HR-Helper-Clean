using System.Drawing.Drawing2D;

namespace HR_Helper.Forms
{
    public partial class SalaryForm : Form
    {
        private ComboBox cmbEmployee = null!;
        private ComboBox cmbMonth = null!;
        private ComboBox cmbYear = null!;
        private TextBox txtBaseSalary = null!;
        private TextBox txtAllowances = null!;
        private TextBox txtDeductions = null!;
        private TextBox txtOvertimeHours = null!;
        private TextBox txtOvertimeRate = null!;
        private TextBox txtNetSalary = null!;
        private Button btnCalculate = null!;
        private Button btnSave = null!;
        private Button btnPrint = null!;
        private Button btnClose = null!;
        private DataGridView dgvSalaries = null!;
        private Panel mainPanel = null!;
        private Panel inputPanel = null!;
        private Panel dataPanel = null!;
        private Panel actionPanel = null!;

        public SalaryForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(1100, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "إدارة الرواتب";
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            
            SetupRTL();
            CreateMainPanel();
            CreateInputPanel();
            CreateActionPanel();
            CreateDataPanel();
            LoadEmployees();
            LoadMonths();
            LoadYears();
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
                Height = 400,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Title
            var lblTitle = new Label
            {
                Text = "حساب الراتب الشهري",
                Font = new Font("Tahoma", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            // Employee
            var lblEmployee = new Label
            {
                Text = "الموظف:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 60),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbEmployee = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 55),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Month
            var lblMonth = new Label
            {
                Text = "الشهر:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 100),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbMonth = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 95),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Year
            var lblYear = new Label
            {
                Text = "السنة:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 140),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbYear = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 135),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Base Salary
            var lblBaseSalary = new Label
            {
                Text = "الراتب الأساسي:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 180),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtBaseSalary = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 175),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252)
            };

            // Allowances
            var lblAllowances = new Label
            {
                Text = "البدلات:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 220),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtAllowances = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 215),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                PlaceholderText = "أدخل البدلات"
            };

            // Deductions
            var lblDeductions = new Label
            {
                Text = "الخصومات:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 260),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtDeductions = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 255),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                PlaceholderText = "أدخل الخصومات"
            };

            // Overtime Hours
            var lblOvertimeHours = new Label
            {
                Text = "ساعات العمل الإضافي:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 300),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtOvertimeHours = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 295),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                PlaceholderText = "أدخل ساعات العمل الإضافي"
            };

            // Overtime Rate
            var lblOvertimeRate = new Label
            {
                Text = "معدل العمل الإضافي:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(800, 340),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtOvertimeRate = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 30),
                Location = new Point(530, 335),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                PlaceholderText = "أدخل معدل العمل الإضافي"
            };

            // Net Salary
            var lblNetSalary = new Label
            {
                Text = "صافي الراتب:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(120, 25),
                Location = new Point(350, 60),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtNetSalary = new TextBox
            {
                Font = new Font("Tahoma", 14F, FontStyle.Bold),
                Size = new Size(250, 35),
                Location = new Point(80, 55),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                ReadOnly = true,
                BackColor = Color.FromArgb(232, 245, 233),
                ForeColor = Color.FromArgb(27, 94, 32)
            };

            // Add controls
            inputPanel.Controls.AddRange(new Control[]
            {
                lblTitle, lblEmployee, cmbEmployee, lblMonth, cmbMonth, lblYear, cmbYear,
                lblBaseSalary, txtBaseSalary, lblAllowances, txtAllowances, lblDeductions, txtDeductions,
                lblOvertimeHours, txtOvertimeHours, lblOvertimeRate, txtOvertimeRate,
                lblNetSalary, txtNetSalary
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

            btnCalculate = new Button
            {
                Text = "حساب الراتب",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(800, 15),
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnCalculate.FlatAppearance.BorderSize = 0;

            btnSave = new Button
            {
                Text = "حفظ الراتب",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(630, 15),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;

            btnPrint = new Button
            {
                Text = "طباعة مسير الراتب",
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
            btnCalculate.Click += BtnCalculate_Click;
            btnSave.Click += BtnSave_Click;
            btnPrint.Click += BtnPrint_Click;
            btnClose.Click += BtnClose_Click;

            actionPanel.Controls.AddRange(new Control[] { btnCalculate, btnSave, btnPrint, btnClose });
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
                Text = "سجل الرواتب",
                Font = new Font("Tahoma", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            dgvSalaries = new DataGridView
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

            dataPanel.Controls.Add(dgvSalaries);
            dataPanel.Controls.Add(lblDataTitle);
            mainPanel.Controls.Add(dataPanel);
        }

        private void LoadEmployees()
        {
            try
            {
                cmbEmployee.Items.Clear();
                cmbEmployee.Items.Add("اختر موظف");
                cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadMonths()
        {
            try
            {
                cmbMonth.Items.Clear();
                cmbMonth.Items.AddRange(new object[] 
                { 
                    "يناير", "فبراير", "مارس", "أبريل", "مايو", "يونيو",
                    "يوليو", "أغسطس", "سبتمبر", "أكتوبر", "نوفمبر", "ديسمبر"
                });
                cmbMonth.SelectedIndex = DateTime.Now.Month - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الأشهر: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadYears()
        {
            try
            {
                cmbYear.Items.Clear();
                int currentYear = DateTime.Now.Year;
                for (int i = currentYear - 5; i <= currentYear + 1; i++)
                {
                    cmbYear.Items.Add(i);
                }
                cmbYear.SelectedItem = currentYear;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل السنوات: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmployee.SelectedItem == null || cmbEmployee.SelectedIndex == 0)
                {
                    MessageBox.Show("يرجى اختيار موظف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBaseSalary.Text))
                {
                    MessageBox.Show("يرجى إدخال الراتب الأساسي", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal baseSalary = decimal.Parse(txtBaseSalary.Text);
                decimal allowances = string.IsNullOrWhiteSpace(txtAllowances.Text) ? 0 : decimal.Parse(txtAllowances.Text);
                decimal deductions = string.IsNullOrWhiteSpace(txtDeductions.Text) ? 0 : decimal.Parse(txtDeductions.Text);
                decimal overtimeHours = string.IsNullOrWhiteSpace(txtOvertimeHours.Text) ? 0 : decimal.Parse(txtOvertimeHours.Text);
                decimal overtimeRate = string.IsNullOrWhiteSpace(txtOvertimeRate.Text) ? 0 : decimal.Parse(txtOvertimeRate.Text);

                decimal overtimePay = overtimeHours * overtimeRate;
                decimal netSalary = baseSalary + allowances + overtimePay - deductions;

                txtNetSalary.Text = netSalary.ToString("F2");

                MessageBox.Show("تم حساب الراتب بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حساب الراتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNetSalary.Text))
                {
                    MessageBox.Show("يرجى حساب الراتب أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: Save salary to database
                MessageBox.Show("تم حفظ الراتب بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                
                // Clear inputs
                ClearInputs();
                LoadSalariesData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ الراتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNetSalary.Text))
                {
                    MessageBox.Show("يرجى حساب الراتب أولاً", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // TODO: Print salary slip
                MessageBox.Show("تم إرسال مسير الراتب للطباعة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في طباعة مسير الراتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            txtAllowances.Text = "";
            txtDeductions.Text = "";
            txtOvertimeHours.Text = "";
            txtOvertimeRate.Text = "";
            txtNetSalary.Text = "";
            cmbEmployee.SelectedIndex = 0;
        }

        private void LoadSalariesData()
        {
            try
            {
                dgvSalaries.Columns.Clear();
                dgvSalaries.Columns.AddRange(new DataGridViewColumn[]
                {
                    new DataGridViewTextBoxColumn { HeaderText = "الموظف", Name = "Employee" },
                    new DataGridViewTextBoxColumn { HeaderText = "الشهر", Name = "Month" },
                    new DataGridViewTextBoxColumn { HeaderText = "السنة", Name = "Year" },
                    new DataGridViewTextBoxColumn { HeaderText = "الراتب الأساسي", Name = "BaseSalary" },
                    new DataGridViewTextBoxColumn { HeaderText = "البدلات", Name = "Allowances" },
                    new DataGridViewTextBoxColumn { HeaderText = "الخصومات", Name = "Deductions" },
                    new DataGridViewTextBoxColumn { HeaderText = "صافي الراتب", Name = "NetSalary" }
                });

                // TODO: Load real data from database
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات الرواتب: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
