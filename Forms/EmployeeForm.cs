using System.Drawing.Drawing2D;
using System.Data;

namespace HR_Helper.Forms
{
    public partial class EmployeeForm : Form
    {
        // Controls
        private TextBox txtFullName = null!;
        private TextBox txtEmployeeNumber = null!;
        private ComboBox cmbJobTitle = null!;
        private TextBox txtBaseSalary = null!;
        private ComboBox cmbSalaryType = null!;
        private ComboBox cmbShiftType = null!;
        private DateTimePicker dtpHireDate = null!;
        private TextBox txtPhoneNumber = null!;
        private ComboBox cmbStatus = null!;
        
        private Button btnAdd = null!;
        private Button btnEdit = null!;
        private Button btnDelete = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
        private Button btnClose = null!;
        
        private DataGridView dgvEmployees = null!;
        
        private bool isEditMode = false;
        private int selectedEmployeeId = 0;

        public EmployeeForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "إدارة الموظفين";
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            CreateControls();
            LoadData();
        }

        private void CreateControls()
        {
            // Title
            var lblTitle = new Label
            {
                Text = "إدارة الموظفين",
                Font = new Font("Tahoma", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Size = new Size(200, 30),
                Location = new Point(400, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Input Panel
            var inputPanel = new Panel
            {
                Size = new Size(950, 200),
                Location = new Point(25, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Row 1
            var lblFullName = new Label { Text = "الاسم الكامل:", Location = new Point(850, 20), Size = new Size(80, 25) };
            txtFullName = new TextBox { Location = new Point(650, 18), Size = new Size(180, 25), TextAlign = HorizontalAlignment.Right };

            var lblEmployeeNumber = new Label { Text = "رقم الموظف:", Location = new Point(550, 20), Size = new Size(80, 25) };
            txtEmployeeNumber = new TextBox { Location = new Point(350, 18), Size = new Size(180, 25), TextAlign = HorizontalAlignment.Right };

            var lblJobTitle = new Label { Text = "الوظيفة:", Location = new Point(250, 20), Size = new Size(80, 25) };
            cmbJobTitle = new ComboBox { Location = new Point(50, 18), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Row 2
            var lblBaseSalary = new Label { Text = "الراتب الأساسي:", Location = new Point(850, 60), Size = new Size(80, 25) };
            txtBaseSalary = new TextBox { Location = new Point(650, 58), Size = new Size(180, 25), TextAlign = HorizontalAlignment.Right };

            var lblSalaryType = new Label { Text = "نوع الراتب:", Location = new Point(550, 60), Size = new Size(80, 25) };
            cmbSalaryType = new ComboBox { Location = new Point(350, 58), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            var lblShiftType = new Label { Text = "نوع الشفت:", Location = new Point(250, 60), Size = new Size(80, 25) };
            cmbShiftType = new ComboBox { Location = new Point(50, 58), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Row 3
            var lblHireDate = new Label { Text = "تاريخ التعيين:", Location = new Point(850, 100), Size = new Size(80, 25) };
            dtpHireDate = new DateTimePicker { Location = new Point(650, 98), Size = new Size(180, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            var lblPhoneNumber = new Label { Text = "رقم الهاتف:", Location = new Point(550, 100), Size = new Size(80, 25) };
            txtPhoneNumber = new TextBox { Location = new Point(350, 98), Size = new Size(180, 25), TextAlign = HorizontalAlignment.Right };

            var lblStatus = new Label { Text = "الحالة:", Location = new Point(250, 100), Size = new Size(80, 25) };
            cmbStatus = new ComboBox { Location = new Point(50, 98), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Buttons
            btnAdd = new Button
            {
                Text = "إضافة جديد",
                Location = new Point(850, 150),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnSave = new Button
            {
                Text = "حفظ",
                Location = new Point(730, 150),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Visible = false
            };

            btnClose = new Button
            {
                Text = "إغلاق",
                Location = new Point(610, 150),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            // Data Grid
            dgvEmployees = new DataGridView
            {
                Location = new Point(25, 280),
                Size = new Size(950, 350),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false
            };

            // Add controls to input panel
            inputPanel.Controls.AddRange(new Control[]
            {
                lblFullName, txtFullName, lblEmployeeNumber, txtEmployeeNumber, lblJobTitle, cmbJobTitle,
                lblBaseSalary, txtBaseSalary, lblSalaryType, cmbSalaryType, lblShiftType, cmbShiftType,
                lblHireDate, dtpHireDate, lblPhoneNumber, txtPhoneNumber, lblStatus, cmbStatus,
                btnAdd, btnEdit, btnDelete, btnSave, btnCancel, btnClose
            });

            // Add to form
            this.Controls.Add(lblTitle);
            this.Controls.Add(inputPanel);
            this.Controls.Add(dgvEmployees);

            // Event handlers
            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += BtnCancel_Click;
            btnClose.Click += BtnClose_Click;

            // Load dropdowns
            LoadDropdowns();
        }

        private void LoadDropdowns()
        {
            // Job Titles
            cmbJobTitle.Items.Clear();
            cmbJobTitle.Items.AddRange(new object[] { "كاشير", "موظف مخزن", "موظف صيانة", "مدير", "محاسب", "موظف أمن", "موظف تنظيف" });
            cmbJobTitle.SelectedIndex = 0;

            // Salary Types
            cmbSalaryType.Items.Clear();
            cmbSalaryType.Items.AddRange(new object[] { "شهري", "بالساعة" });
            cmbSalaryType.SelectedIndex = 0;

            // Shift Types
            cmbShiftType.Items.Clear();
            cmbShiftType.Items.AddRange(new object[] { "صباحي", "مسائي", "كلاهما" });
            cmbShiftType.SelectedIndex = 0;

            // Status
            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new object[] { "نشط", "معطل", "مفصول" });
            cmbStatus.SelectedIndex = 0;
        }

        private void LoadData()
        {
            try
            {
                // Initialize database if needed
                HR_Helper.Services.DatabaseService.InitializeDatabase();
                
                var employeesData = HR_Helper.Services.DatabaseService.GetAllEmployees();
                
                // Clear existing columns first
                dgvEmployees.Columns.Clear();
                
                // Create columns manually to avoid type conversion issues
                dgvEmployees.Columns.Add("Id", "المعرف");
                dgvEmployees.Columns.Add("FullName", "الاسم الكامل");
                dgvEmployees.Columns.Add("EmployeeNumber", "رقم الموظف");
                dgvEmployees.Columns.Add("JobTitle", "الوظيفة");
                dgvEmployees.Columns.Add("BaseSalary", "الراتب الأساسي");
                dgvEmployees.Columns.Add("SalaryTypeText", "نوع الراتب");
                dgvEmployees.Columns.Add("ShiftTypeText", "نوع الشفت");
                dgvEmployees.Columns.Add("HireDate", "تاريخ التعيين");
                dgvEmployees.Columns.Add("PhoneNumber", "رقم الهاتف");
                dgvEmployees.Columns.Add("StatusText", "الحالة");
                
                // Set column properties
                dgvEmployees.Columns["Id"].Width = 60;
                dgvEmployees.Columns["FullName"].Width = 150;
                dgvEmployees.Columns["EmployeeNumber"].Width = 100;
                dgvEmployees.Columns["JobTitle"].Width = 120;
                dgvEmployees.Columns["BaseSalary"].Width = 100;
                dgvEmployees.Columns["SalaryTypeText"].Width = 100;
                dgvEmployees.Columns["ShiftTypeText"].Width = 100;
                dgvEmployees.Columns["HireDate"].Width = 100;
                dgvEmployees.Columns["PhoneNumber"].Width = 120;
                dgvEmployees.Columns["StatusText"].Width = 80;
                
                // Populate the grid manually
                foreach (DataRow row in employeesData.Rows)
                {
                    int rowIndex = dgvEmployees.Rows.Add();
                    dgvEmployees.Rows[rowIndex].Cells["Id"].Value = row["Id"];
                    dgvEmployees.Rows[rowIndex].Cells["FullName"].Value = row["FullName"];
                    dgvEmployees.Rows[rowIndex].Cells["EmployeeNumber"].Value = row["EmployeeNumber"];
                    dgvEmployees.Rows[rowIndex].Cells["JobTitle"].Value = row["JobTitle"];
                    dgvEmployees.Rows[rowIndex].Cells["BaseSalary"].Value = row["BaseSalary"];
                    dgvEmployees.Rows[rowIndex].Cells["SalaryTypeText"].Value = row["SalaryTypeText"];
                    dgvEmployees.Rows[rowIndex].Cells["ShiftTypeText"].Value = row["ShiftTypeText"];
                    dgvEmployees.Rows[rowIndex].Cells["HireDate"].Value = row["HireDate"];
                    dgvEmployees.Rows[rowIndex].Cells["PhoneNumber"].Value = row["PhoneNumber"];
                    dgvEmployees.Rows[rowIndex].Cells["StatusText"].Value = row["StatusText"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Clear inputs and show save button
            ClearInputs();
            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;
            btnSave.Visible = true;
            btnCancel.Visible = true;
            txtFullName.Focus();
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى اختيار موظف للتعديل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var selectedRow = dgvEmployees.SelectedRows[0];
                selectedEmployeeId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                
                var employee = HR_Helper.Services.DatabaseService.GetEmployeeById(selectedEmployeeId);
                if (employee != null)
                {
                    LoadEmployeeDataForEditing(employee);
                    // Show save/cancel buttons
                    btnAdd.Visible = false;
                    btnEdit.Visible = false;
                    btnDelete.Visible = false;
                    btnSave.Visible = true;
                    btnCancel.Visible = true;
                    isEditMode = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadEmployeeDataForEditing(HR_Helper.Models.Employee employee)
        {
            txtFullName.Text = employee.FullName;
            txtEmployeeNumber.Text = employee.EmployeeNumber;
            cmbJobTitle.Text = employee.JobTitle;
            txtBaseSalary.Text = employee.BaseSalary.ToString();
            cmbSalaryType.SelectedIndex = (int)employee.SalaryType - 1;
            cmbShiftType.SelectedIndex = (int)employee.ShiftType - 1;
            dtpHireDate.Value = employee.HireDate;
            txtPhoneNumber.Text = employee.PhoneNumber;
            cmbStatus.SelectedIndex = (int)employee.Status - 1;
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvEmployees.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى اختيار موظف للحذف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا الموظف؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    var selectedRow = dgvEmployees.SelectedRows[0];
                    var employeeId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                    
                    if (HR_Helper.Services.DatabaseService.DeleteEmployee(employeeId))
                    {
                        MessageBox.Show("تم حذف الموظف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("فشل في حذف الموظف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"خطأ في حذف الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            ClearInputs();
            // Show add/edit/delete buttons
            btnAdd.Visible = true;
            btnEdit.Visible = true;
            btnDelete.Visible = true;
            btnSave.Visible = false;
            btnCancel.Visible = false;
            isEditMode = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("يرجى إدخال الاسم الكامل", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmployeeNumber.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم الموظف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtBaseSalary.Text))
                {
                    MessageBox.Show("يرجى إدخال الراتب الأساسي", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtBaseSalary.Text, out var baseSalary))
                {
                    MessageBox.Show("يرجى إدخال راتب صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var employee = new HR_Helper.Models.Employee
                {
                    FullName = txtFullName.Text.Trim(),
                    EmployeeNumber = txtEmployeeNumber.Text.Trim(),
                    JobTitle = cmbJobTitle.Text,
                    BaseSalary = baseSalary,
                    SalaryType = (HR_Helper.Models.SalaryType)(cmbSalaryType.SelectedIndex + 1),
                    ShiftType = (HR_Helper.Models.ShiftType)(cmbShiftType.SelectedIndex + 1),
                    HireDate = dtpHireDate.Value,
                    PhoneNumber = txtPhoneNumber.Text.Trim(),
                    Status = (HR_Helper.Models.EmployeeStatus)(cmbStatus.SelectedIndex + 1)
                };

                bool success;
                if (isEditMode)
                {
                    employee.Id = selectedEmployeeId;
                    success = HR_Helper.Services.DatabaseService.UpdateEmployee(employee);
                }
                else
                {
                    success = HR_Helper.Services.DatabaseService.AddEmployee(employee);
                }

                if (success)
                {
                    MessageBox.Show("تم حفظ بيانات الموظف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    // Show add/edit/delete buttons
                    btnAdd.Visible = true;
                    btnEdit.Visible = true;
                    btnDelete.Visible = true;
                    btnSave.Visible = false;
                    btnCancel.Visible = false;
                    isEditMode = false;
                    LoadData();
                }
                else
                {
                    MessageBox.Show("فشل في حفظ بيانات الموظف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ بيانات الموظف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            txtFullName.Text = "";
            txtEmployeeNumber.Text = "";
            txtBaseSalary.Text = "";
            txtPhoneNumber.Text = "";
            cmbJobTitle.SelectedIndex = 0;
            cmbSalaryType.SelectedIndex = 0;
            cmbShiftType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            dtpHireDate.Value = DateTime.Today;
            selectedEmployeeId = 0;
        }
    }
}
