using System.Drawing.Drawing2D;
using System.Data;

namespace HR_Helper.Forms
{
    public partial class AdvancesForm : Form
    {
        // Controls
        private ComboBox cmbEmployee = null!;
        private TextBox txtAmount = null!;
        private TextBox txtReason = null!;
        private DateTimePicker dtpRequestDate = null!;
        
        private Button btnRequest = null!;
        private Button btnApprove = null!;
        private Button btnReject = null!;
        private Button btnClose = null!;
        
        private DataGridView dgvAdvances = null!;
        
        public AdvancesForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "إدارة طلبات السلف";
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
                Text = "إدارة طلبات السلف",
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

            // Amount
            var lblAmount = new Label { Text = "المبلغ:", Location = new Point(550, 20), Size = new Size(80, 25) };
            txtAmount = new TextBox { Location = new Point(350, 18), Size = new Size(180, 25), TextAlign = HorizontalAlignment.Right };

            // Reason
            var lblReason = new Label { Text = "السبب:", Location = new Point(250, 20), Size = new Size(80, 25) };
            txtReason = new TextBox { Location = new Point(50, 18), Size = new Size(180, 25), TextAlign = HorizontalAlignment.Right };

            // Request Date
            var lblRequestDate = new Label { Text = "تاريخ الطلب:", Location = new Point(850, 60), Size = new Size(80, 25) };
            dtpRequestDate = new DateTimePicker { Location = new Point(650, 58), Size = new Size(180, 25), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            // Buttons
            btnRequest = new Button
            {
                Text = "طلب سلف جديد",
                Location = new Point(850, 100),
                Size = new Size(120, 35),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnApprove = new Button
            {
                Text = "موافقة",
                Location = new Point(710, 100),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnReject = new Button
            {
                Text = "رفض",
                Location = new Point(590, 100),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnClose = new Button
            {
                Text = "إغلاق",
                Location = new Point(470, 100),
                Size = new Size(100, 35),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            // Data Grid
            dgvAdvances = new DataGridView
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
                lblEmployee, cmbEmployee, lblAmount, txtAmount, lblReason, txtReason,
                lblRequestDate, dtpRequestDate, btnRequest, btnApprove, btnReject, btnClose
            });

            // Add to form
            this.Controls.Add(lblTitle);
            this.Controls.Add(inputPanel);
            this.Controls.Add(dgvAdvances);

            // Event handlers
            btnRequest.Click += BtnRequest_Click;
            btnApprove.Click += BtnApprove_Click;
            btnReject.Click += BtnReject_Click;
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
                var advancesData = HR_Helper.Services.DatabaseService.GetAdvancesData();
                
                // Clear existing columns first
                dgvAdvances.Columns.Clear();
                
                // Create columns manually
                dgvAdvances.Columns.Add("Id", "المعرف");
                dgvAdvances.Columns.Add("EmployeeName", "اسم الموظف");
                dgvAdvances.Columns.Add("EmployeeNumber", "رقم الموظف");
                dgvAdvances.Columns.Add("Amount", "المبلغ");
                dgvAdvances.Columns.Add("Reason", "السبب");
                dgvAdvances.Columns.Add("RequestDate", "تاريخ الطلب");
                dgvAdvances.Columns.Add("Status", "الحالة");
                dgvAdvances.Columns.Add("ApprovalDate", "تاريخ الموافقة");
                dgvAdvances.Columns.Add("ApprovalNotes", "ملاحظات الموافقة");
                
                // Set column properties
                dgvAdvances.Columns["Id"].Width = 60;
                dgvAdvances.Columns["EmployeeName"].Width = 150;
                dgvAdvances.Columns["EmployeeNumber"].Width = 100;
                dgvAdvances.Columns["Amount"].Width = 100;
                dgvAdvances.Columns["Reason"].Width = 150;
                dgvAdvances.Columns["RequestDate"].Width = 100;
                dgvAdvances.Columns["Status"].Width = 80;
                dgvAdvances.Columns["ApprovalDate"].Width = 100;
                dgvAdvances.Columns["ApprovalNotes"].Width = 150;
                
                // Populate the grid
                foreach (DataRow row in advancesData.Rows)
                {
                    int rowIndex = dgvAdvances.Rows.Add();
                    dgvAdvances.Rows[rowIndex].Cells["Id"].Value = row["Id"];
                    dgvAdvances.Rows[rowIndex].Cells["EmployeeName"].Value = row["EmployeeName"];
                    dgvAdvances.Rows[rowIndex].Cells["EmployeeNumber"].Value = row["EmployeeNumber"];
                    dgvAdvances.Rows[rowIndex].Cells["Amount"].Value = row["Amount"];
                    dgvAdvances.Rows[rowIndex].Cells["Reason"].Value = row["Reason"];
                    dgvAdvances.Rows[rowIndex].Cells["RequestDate"].Value = row["RequestDate"];
                    dgvAdvances.Rows[rowIndex].Cells["Status"].Value = row["StatusText"];
                    dgvAdvances.Rows[rowIndex].Cells["ApprovalDate"].Value = row["ApprovalDate"];
                    dgvAdvances.Rows[rowIndex].Cells["ApprovalNotes"].Value = row["ApprovalNotes"];
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات السلف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRequest_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmployee.SelectedIndex == 0)
                {
                    MessageBox.Show("يرجى اختيار موظف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtAmount.Text))
                {
                    MessageBox.Show("يرجى إدخال المبلغ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtAmount.Text, out var amount))
                {
                    MessageBox.Show("يرجى إدخال مبلغ صحيح", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReason.Text))
                {
                    MessageBox.Show("يرجى إدخال سبب الطلب", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                
                var success = HR_Helper.Services.DatabaseService.AddAdvance(employeeId, amount, txtReason.Text.Trim(), dtpRequestDate.Value);
                
                if (success)
                {
                    MessageBox.Show("تم إرسال طلب السلف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadData();
                }
                else
                {
                    MessageBox.Show("فشل في إرسال طلب السلف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إرسال طلب السلف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAdvances.SelectedRows.Count == 0)
                {
                    MessageBox.Show("يرجى اختيار طلب سلف للموافقة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dgvAdvances.SelectedRows[0];
                var advanceId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var status = selectedRow.Cells["Status"].Value.ToString();
                
                if (status != "معلق")
                {
                    MessageBox.Show("يمكن الموافقة على الطلبات المعلقة فقط", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var notes = Microsoft.VisualBasic.Interaction.InputBox("أدخل ملاحظات الموافقة (اختياري):", "ملاحظات الموافقة", "");
                
                var success = HR_Helper.Services.DatabaseService.ApproveAdvance(advanceId, notes);
                
                if (success)
                {
                    MessageBox.Show("تم الموافقة على طلب السلف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("فشل في الموافقة على طلب السلف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الموافقة على طلب السلف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvAdvances.SelectedRows.Count == 0)
                {
                    MessageBox.Show("يرجى اختيار طلب سلف للرفض", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dgvAdvances.SelectedRows[0];
                var advanceId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var status = selectedRow.Cells["Status"].Value.ToString();
                
                if (status != "معلق")
                {
                    MessageBox.Show("يمكن رفض الطلبات المعلقة فقط", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var reason = Microsoft.VisualBasic.Interaction.InputBox("أدخل سبب الرفض:", "سبب الرفض", "");
                
                if (string.IsNullOrWhiteSpace(reason))
                {
                    MessageBox.Show("يرجى إدخال سبب الرفض", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var success = HR_Helper.Services.DatabaseService.RejectAdvance(advanceId, reason);
                
                if (success)
                {
                    MessageBox.Show("تم رفض طلب السلف بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("فشل في رفض طلب السلف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في رفض طلب السلف: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            cmbEmployee.SelectedIndex = 0;
            txtAmount.Clear();
            txtReason.Clear();
            dtpRequestDate.Value = DateTime.Today;
        }
    }
}
