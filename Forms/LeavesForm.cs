using System.Drawing.Drawing2D;
using System.Data;

namespace HR_Helper.Forms
{
    public partial class LeavesForm : Form
    {
        private ComboBox cmbEmployee = null!;
        private ComboBox cmbLeaveType = null!;
        private DateTimePicker dtpStartDate = null!;
        private DateTimePicker dtpEndDate = null!;
        private TextBox txtReason = null!;
        private ComboBox cmbStatus = null!;
        private Button btnRequest = null!;
        private Button btnApprove = null!;
        private Button btnReject = null!;
        private Button btnClose = null!;
        private DataGridView dgvLeaves = null!;
        private Panel mainPanel = null!;
        private Panel inputPanel = null!;
        private Panel dataPanel = null!;
        private Panel actionPanel = null!;

        public LeavesForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            this.Size = new Size(1000, 800);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "إدارة العطل والإجازات";
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            
            SetupRTL();
            CreateMainPanel();
            CreateInputPanel();
            CreateActionPanel();
            CreateDataPanel();
            LoadEmployees();
            LoadLeaveTypes();
            LoadLeavesData();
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
                Height = 280,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Title
            var lblTitle = new Label
            {
                Text = "طلب إجازة جديدة",
                Font = new Font("Tahoma", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            // Employee selection
            var lblEmployee = new Label
            {
                Text = "الموظف:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(100, 25),
                Location = new Point(750, 60),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbEmployee = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(200, 30),
                Location = new Point(530, 55),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Leave Type
            var lblLeaveType = new Label
            {
                Text = "نوع الإجازة:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(100, 25),
                Location = new Point(750, 100),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbLeaveType = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(200, 30),
                Location = new Point(530, 95),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Start Date
            var lblStartDate = new Label
            {
                Text = "تاريخ البداية:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(100, 25),
                Location = new Point(750, 140),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpStartDate = new DateTimePicker
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(200, 30),
                Location = new Point(530, 135),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today
            };

            // End Date
            var lblEndDate = new Label
            {
                Text = "تاريخ النهاية:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(100, 25),
                Location = new Point(750, 180),
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpEndDate = new DateTimePicker
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(200, 30),
                Location = new Point(530, 175),
                Format = DateTimePickerFormat.Short,
                Value = DateTime.Today.AddDays(1)
            };

            // Reason
            var lblReason = new Label
            {
                Text = "السبب:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(100, 25),
                Location = new Point(350, 60),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtReason = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(200, 30),
                Location = new Point(130, 55),
                BorderStyle = BorderStyle.FixedSingle,
                TextAlign = HorizontalAlignment.Right,
                PlaceholderText = "أدخل سبب الإجازة"
            };

            // Status
            var lblStatus = new Label
            {
                Text = "الحالة:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                Size = new Size(100, 25),
                Location = new Point(350, 100),
                TextAlign = ContentAlignment.MiddleRight
            };

            cmbStatus = new ComboBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(200, 30),
                Location = new Point(130, 95),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // Add controls
            inputPanel.Controls.AddRange(new Control[]
            {
                lblTitle, lblEmployee, cmbEmployee, lblLeaveType, cmbLeaveType,
                lblStartDate, dtpStartDate, lblEndDate, dtpEndDate,
                lblReason, txtReason, lblStatus, cmbStatus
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

            btnRequest = new Button
            {
                Text = "طلب إجازة",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(750, 15),
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnRequest.FlatAppearance.BorderSize = 0;

            btnApprove = new Button
            {
                Text = "موافقة",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(580, 15),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnApprove.FlatAppearance.BorderSize = 0;

            btnReject = new Button
            {
                Text = "رفض",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(410, 15),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnReject.FlatAppearance.BorderSize = 0;

            btnClose = new Button
            {
                Text = "إغلاق",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(240, 15),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;

            // Add events
            btnRequest.Click += BtnRequest_Click;
            btnApprove.Click += BtnApprove_Click;
            btnReject.Click += BtnReject_Click;
            btnClose.Click += BtnClose_Click;

            actionPanel.Controls.AddRange(new Control[] { btnRequest, btnApprove, btnReject, btnClose });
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
                Text = "سجل الإجازات والعطل",
                Font = new Font("Tahoma", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(33, 33, 33),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30
            };

            dgvLeaves = new DataGridView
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

            dataPanel.Controls.Add(dgvLeaves);
            dataPanel.Controls.Add(lblDataTitle);
            mainPanel.Controls.Add(dataPanel);
        }

        private void LoadEmployees()
        {
            try
            {
                var employeesData = HR_Helper.Services.DatabaseService.GetAllEmployees();
                cmbEmployee.DataSource = employeesData;
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "Id";
                
                if (cmbEmployee.Items.Count > 0)
                    cmbEmployee.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات الموظفين: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLeaveTypes()
        {
            cmbLeaveType.Items.Clear();
            cmbLeaveType.Items.AddRange(new object[]
            {
                "عطلة عائلية",
                "إجازة مرضية",
                "إجازة سنوية",
                "إجازة طارئة"
            });
            cmbLeaveType.SelectedIndex = 0;
        }

        private void LoadLeavesData()
        {
            try
            {
                var leavesData = HR_Helper.Services.DatabaseService.GetLeavesData();
                dgvLeaves.DataSource = leavesData;
                
                // Configure columns
                if (dgvLeaves.Columns.Count > 0)
                {
                    dgvLeaves.Columns["Id"].HeaderText = "المعرف";
                    dgvLeaves.Columns["FullName"].HeaderText = "اسم الموظف";
                    dgvLeaves.Columns["EmployeeNumber"].HeaderText = "رقم الموظف";
                    dgvLeaves.Columns["TypeText"].HeaderText = "نوع الإجازة";
                    dgvLeaves.Columns["StartDate"].HeaderText = "تاريخ البداية";
                    dgvLeaves.Columns["EndDate"].HeaderText = "تاريخ النهاية";
                    dgvLeaves.Columns["DaysCount"].HeaderText = "عدد الأيام";
                    dgvLeaves.Columns["Reason"].HeaderText = "السبب";
                    dgvLeaves.Columns["StatusText"].HeaderText = "الحالة";
                    dgvLeaves.Columns["ApprovalDate"].HeaderText = "تاريخ الموافقة";
                    dgvLeaves.Columns["ApprovedBy"].HeaderText = "تمت الموافقة من";
                    dgvLeaves.Columns["ApprovalNotes"].HeaderText = "ملاحظات الموافقة";
                    dgvLeaves.Columns["CreatedAt"].HeaderText = "تاريخ الإنشاء";
                    
                    // Hide internal columns
                    dgvLeaves.Columns["EmployeeId"].Visible = false;
                    dgvLeaves.Columns["Type"].Visible = false;
                    dgvLeaves.Columns["Status"].Visible = false;
                    dgvLeaves.Columns["IsPaid"].Visible = false;
                    dgvLeaves.Columns["DeductionAmount"].Visible = false;
                    dgvLeaves.Columns["CreatedBy"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل بيانات العطل: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRequest_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbEmployee.SelectedItem == null)
                {
                    MessageBox.Show("يرجى اختيار موظف", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtReason.Text))
                {
                    MessageBox.Show("يرجى إدخال سبب الإجازة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var startDate = dtpStartDate.Value.Date;
                var endDate = dtpEndDate.Value.Date;

                if (startDate > endDate)
                {
                    MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = cmbEmployee.SelectedItem as DataRowView;
                if (selectedRow == null)
                {
                    MessageBox.Show("خطأ في اختيار الموظف", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var employeeId = Convert.ToInt32(selectedRow["Id"]);
                var leaveType = cmbLeaveType.SelectedIndex + 1; // Convert to enum value
                var reason = txtReason.Text.Trim();

                if (HR_Helper.Services.DatabaseService.AddLeave(employeeId, leaveType, startDate, endDate, reason))
                {
                    MessageBox.Show("تم إرسال طلب الإجازة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    LoadLeavesData();
                }
                else
                {
                    MessageBox.Show("فشل في إرسال طلب الإجازة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إرسال طلب الإجازة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLeaves.SelectedRows.Count == 0)
                {
                    MessageBox.Show("يرجى اختيار طلب إجازة للموافقة", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dgvLeaves.SelectedRows[0];
                var leaveId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var status = selectedRow.Cells["StatusText"].Value?.ToString();

                if (status != "معلق")
                {
                    MessageBox.Show("يمكن الموافقة على الطلبات المعلقة فقط", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var approvalNotes = Microsoft.VisualBasic.Interaction.InputBox("أدخل ملاحظات الموافقة (اختياري):", "ملاحظات الموافقة", "");
                
                if (HR_Helper.Services.DatabaseService.ApproveLeave(leaveId, approvalNotes))
                {
                    MessageBox.Show("تمت الموافقة على طلب الإجازة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLeavesData();
                }
                else
                {
                    MessageBox.Show("فشل في الموافقة على طلب الإجازة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الموافقة على طلب الإجازة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReject_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLeaves.SelectedRows.Count == 0)
                {
                    MessageBox.Show("يرجى اختيار طلب إجازة للرفض", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var selectedRow = dgvLeaves.SelectedRows[0];
                var leaveId = Convert.ToInt32(selectedRow.Cells["Id"].Value);
                var status = selectedRow.Cells["StatusText"].Value?.ToString();

                if (status != "معلق")
                {
                    MessageBox.Show("يمكن رفض الطلبات المعلقة فقط", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var rejectionNotes = Microsoft.VisualBasic.Interaction.InputBox("أدخل سبب الرفض:", "سبب الرفض", "");
                
                if (HR_Helper.Services.DatabaseService.RejectLeave(leaveId, rejectionNotes))
                {
                    MessageBox.Show("تم رفض طلب الإجازة بنجاح", "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadLeavesData();
                }
                else
                {
                    MessageBox.Show("فشل في رفض طلب الإجازة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في رفض طلب الإجازة: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearInputs()
        {
            if (cmbEmployee.Items.Count > 0)
                cmbEmployee.SelectedIndex = 0;
            cmbLeaveType.SelectedIndex = 0;
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddDays(1);
            txtReason.Clear();
        }
    }
}
