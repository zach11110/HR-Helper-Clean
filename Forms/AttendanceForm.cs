using System.Drawing.Drawing2D;
using System.Data;

namespace HR_Helper.Forms
{
    public partial class AttendanceForm : Form
    {
        // Controls
        private ComboBox cmbEmployee = null!;
        private DateTimePicker dtpDate = null!;
        private DateTimePicker dtpCheckIn = null!;
        private DateTimePicker dtpCheckOut = null!;
        
        private Button btnRecord = null!;
        private Button btnCheckOut = null!;
        private Button btnClose = null!;
        
        private DataGridView dgvAttendance = null!;
        
        public AttendanceForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "إدارة الحضور والانصراف";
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
                Text = "إدارة الحضور والانصراف",
                Font = new Font("Tahoma", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                Size = new Size(300, 30),
                Location = new Point(350, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Input Panel
            var inputPanel = new Panel
            {
                Size = new Size(950, 150),
                Location = new Point(25, 60),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Employee Selection
            var lblEmployee = new Label { Text = "الموظف:", Location = new Point(850, 20), Size = new Size(80, 25) };
            cmbEmployee = new ComboBox { Location = new Point(650, 18), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };

            // Date Selection
            var lblDate = new Label { Text = "التاريخ:", Location = new Point(550, 20), Size = new Size(80, 25) };
            dtpDate = new DateTimePicker { Location = new Point(350, 18), Size = new Size(180, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            // Check In Time
            var lblCheckIn = new Label { Text = "وقت الحضور:", Location = new Point(250, 20), Size = new Size(80, 25) };
            dtpCheckIn = new DateTimePicker { Location = new Point(50, 18), Size = new Size(180, 25), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Now };

            // Check Out Time
            var lblCheckOut = new Label { Text = "وقت الانصراف:", Location = new Point(850, 60), Size = new Size(80, 25) };
            dtpCheckOut = new DateTimePicker { Location = new Point(650, 58), Size = new Size(180, 25), Format = DateTimePickerFormat.Time, ShowUpDown = true, Value = DateTime.Now };

            // Buttons
            btnRecord = new Button
            {
                Text = "تسجيل الحضور",
                Location = new Point(850, 100),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnCheckOut = new Button
            {
                Text = "تسجيل الانصراف",
                Location = new Point(710, 100),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnClose = new Button
            {
                Text = "إغلاق",
                Location = new Point(570, 100),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            // Data Grid
            dgvAttendance = new DataGridView
            {
                Location = new Point(25, 230),
                Size = new Size(950, 400),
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
                lblEmployee, cmbEmployee, lblDate, dtpDate, lblCheckIn, dtpCheckIn,
                lblCheckOut, dtpCheckOut, btnRecord, btnCheckOut, btnClose
            });

            // Add to form
            this.Controls.Add(lblTitle);
            this.Controls.Add(inputPanel);
            this.Controls.Add(dgvAttendance);

            // Event handlers
            btnRecord.Click += BtnRecord_Click;
            btnCheckOut.Click += BtnCheckOut_Click;
            btnClose.Click += BtnClose_Click;

            // Load employees
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                var employees = HR_Helper.Services.DatabaseService.GetAllEmployees();
                cmbEmployee.Items.Clear();
                cmbEmployee.Items.Add("-- اختر الموظف --");
                
                foreach (DataRow row in employees.Rows)
                {
                    cmbEmployee.Items.Add($"{row["FullName"]} ({row["EmployeeNumber"]})");
                }
                
                cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                var attendanceData = HR_Helper.Services.DatabaseService.GetAttendanceData();
                
                // Clear existing columns first
                dgvAttendance.Columns.Clear();
                
                // Create columns manually
                dgvAttendance.Columns.Add("Id", "المعرف");
                dgvAttendance.Columns.Add("EmployeeName", "اسم الموظف");
                dgvAttendance.Columns.Add("EmployeeNumber", "رقم الموظف");
                dgvAttendance.Columns.Add("Date", "التاريخ");
                dgvAttendance.Columns.Add("CheckInTime", "وقت الحضور");
                dgvAttendance.Columns.Add("CheckOutTime", "وقت الانصراف");
                dgvAttendance.Columns.Add("TotalHours", "إجمالي الساعات");
                dgvAttendance.Columns.Add("Status", "الحالة");
                
                // Set column properties
                dgvAttendance.Columns["Id"].Width = 60;
                dgvAttendance.Columns["EmployeeName"].Width = 150;
                dgvAttendance.Columns["EmployeeNumber"].Width = 100;
                dgvAttendance.Columns["Date"].Width = 100;
                dgvAttendance.Columns["CheckInTime"].Width = 100;
                dgvAttendance.Columns["CheckOutTime"].Width = 100;
                dgvAttendance.Columns["TotalHours"].Width = 100;
                dgvAttendance.Columns["Status"].Width = 80;
                
                // Populate the grid
                foreach (DataRow row in attendanceData.Rows)
                {
                    int rowIndex = dgvAttendance.Rows.Add();
                    dgvAttendance.Rows[rowIndex].Cells["Id"].Value = row["Id"];
                    dgvAttendance.Rows[rowIndex].Cells["EmployeeName"].Value = row["EmployeeName"];
                    dgvAttendance.Rows[rowIndex].Cells["EmployeeNumber"].Value = row["EmployeeNumber"];
                    dgvAttendance.Rows[rowIndex].Cells["Date"].Value = row["Date"];
                    dgvAttendance.Rows[rowIndex].Cells["CheckInTime"].Value = row["CheckInTime"];
                    dgvAttendance.Rows[rowIndex].Cells["CheckOutTime"].Value = row["CheckOutTime"];
                    dgvAttendance.Rows[rowIndex].Cells["TotalHours"].Value = row["TotalHours"];
                    dgvAttendance.Rows[rowIndex].Cells["Status"].Value = row["Status"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات الحضور: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmployee.SelectedIndex == 0)
                {
                    MessageBox.Show("يرجى اختيار موظف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedEmployeeText = cmbEmployee.Text;
                var employeeNumber = selectedEmployeeText.Substring(selectedEmployeeText.IndexOf('(') + 1, selectedEmployeeText.IndexOf(')') - selectedEmployeeText.IndexOf('(') - 1);
                
                // Get employee ID from employee number
                var employees = HR_Helper.Services.DatabaseService.GetAllEmployees();
                int employeeId = 0;
                foreach (DataRow row in employees.Rows)
                {
                    if (row["EmployeeNumber"].ToString() == employeeNumber)
                    {
                        employeeId = Convert.ToInt32(row["Id"]);
                        break;
                    }
                }
                
                if (employeeId == 0)
                {
                    MessageBox.Show("لم يتم العثور على الموظف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                
                var success = HR_Helper.Services.DatabaseService.RecordAttendance(employeeId, dtpDate.Value, dtpCheckIn.Value);
                
                if (success)
                {
                    MessageBox.Show("تم تسجيل الحضور بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("فشل في تسجيل الحضور", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تسجيل الحضور: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckOut_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAttendance.SelectedRows.Count == 0)
                {
                    MessageBox.Show("يرجى اختيار سجل حضور لتسجيل الانصراف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dgvAttendance.SelectedRows[0];
                var attendanceId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                
                var success = HR_Helper.Services.DatabaseService.RecordCheckOut(attendanceId, dtpCheckOut.Value);
                
                if (success)
                {
                    MessageBox.Show("تم تسجيل الانصراف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("فشل في تسجيل الانصراف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تسجيل الانصراف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
