using HR_Helper.Services;
using HR_Helper.Utils;
using System.Drawing.Drawing2D;

namespace HR_Helper.Forms
{
    public partial class LoginForm : Form
    {
        // UI Controls
        private TextBox txtUsername = null!;
        private TextBox txtPassword = null!;
        private Button btnLogin = null!;
        private Button btnExit = null!;
        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblUsername = null!;
        private Label lblPassword = null!;
        private Label lblDefaultAccount = null!;
        private Panel mainContainer = null!;
        private Panel loginCard = null!;
        private Panel headerPanel = null!;
        private Panel inputPanel = null!;
        private Panel buttonPanel = null!;
        private Panel infoPanel = null!;

        public LoginForm()
        {
            InitializeComponent();
            SetupForm();
        }

        private void SetupForm()
        {
            // Form settings
            this.Size = new Size(600, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(240, 242, 245);
            this.Font = new Font("Tahoma", 9F, FontStyle.Regular);
            
            // Setup RTL
            SetupRTL();
            
            // Create UI
            CreateMainContainer();
            CreateHeaderPanel();
            CreateLoginCard();
            CreateInfoPanel();
            
            // Setup events
            SetupEvents();
        }

        private void SetupRTL()
        {
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
        }

        private void CreateMainContainer()
        {
            mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 242, 245),
                Padding = new Padding(20)
            };
            this.Controls.Add(mainContainer);
        }

        private void CreateHeaderPanel()
        {
            headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.FromArgb(25, 118, 210),
                Padding = new Padding(20)
            };

            // Main title
            lblTitle = new Label
            {
                Text = "نظام إدارة كافيه البوظة",
                Font = new Font("Tahoma", 24F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 60
            };

            // Subtitle
            lblSubtitle = new Label
            {
                Text = "نظام إدارة الموظفين والرواتب",
                Font = new Font("Tahoma", 12F, FontStyle.Regular),
                ForeColor = Color.FromArgb(200, 200, 200),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 40
            };

            headerPanel.Controls.Add(lblSubtitle);
            headerPanel.Controls.Add(lblTitle);
            mainContainer.Controls.Add(headerPanel);
        }

        private void CreateLoginCard()
        {
            loginCard = new Panel
            {
                BackColor = Color.White,
                Size = new Size(500, 400),
                Location = new Point(50, 160),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };

            // Add shadow effect
            AddShadowEffect(loginCard);

            // Create input panel
            CreateInputPanel();
            
            // Create button panel
            CreateButtonPanel();

            mainContainer.Controls.Add(loginCard);
        }

        private void CreateInputPanel()
        {
            inputPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 200,
                Padding = new Padding(40, 30, 40, 20)
            };

            // Username section
            lblUsername = new Label
            {
                Text = "اسم المستخدم:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(120, 30),
                Location = new Point(320, 30)
            };

            txtUsername = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 35),
                Location = new Point(50, 25),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(50, 50, 50),
                TextAlign = HorizontalAlignment.Right,
                Padding = new Padding(10, 8, 10, 8)
            };

            // Password section
            lblPassword = new Label
            {
                Text = "كلمة المرور:",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                ForeColor = Color.FromArgb(50, 50, 50),
                TextAlign = ContentAlignment.MiddleRight,
                Size = new Size(120, 30),
                Location = new Point(320, 90)
            };

            txtPassword = new TextBox
            {
                Font = new Font("Tahoma", 12F),
                Size = new Size(250, 35),
                Location = new Point(50, 85),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(248, 250, 252),
                ForeColor = Color.FromArgb(50, 50, 50),
                TextAlign = HorizontalAlignment.Right,
                PasswordChar = '●',
                Padding = new Padding(10, 8, 10, 8)
            };

            // Add controls to input panel
            inputPanel.Controls.Add(lblUsername);
            inputPanel.Controls.Add(txtUsername);
            inputPanel.Controls.Add(lblPassword);
            inputPanel.Controls.Add(txtPassword);

            loginCard.Controls.Add(inputPanel);
        }

        private void CreateButtonPanel()
        {
            buttonPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 80,
                Padding = new Padding(40, 20, 40, 20)
            };

            // Login button
            btnLogin = new Button
            {
                Text = "تسجيل الدخول",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(50, 15),
                BackColor = Color.FromArgb(25, 118, 210),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            btnLogin.FlatAppearance.BorderSize = 0;

            // Exit button
            btnExit = new Button
            {
                Text = "خروج",
                Font = new Font("Tahoma", 12F, FontStyle.Bold),
                Size = new Size(150, 45),
                Location = new Point(220, 15),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            btnExit.FlatAppearance.BorderSize = 0;

            // Add hover effects
            AddButtonHoverEffects(btnLogin, Color.FromArgb(21, 101, 192), Color.FromArgb(25, 118, 210));
            AddButtonHoverEffects(btnExit, Color.FromArgb(200, 35, 51), Color.FromArgb(220, 53, 69));

            buttonPanel.Controls.Add(btnLogin);
            buttonPanel.Controls.Add(btnExit);
            loginCard.Controls.Add(buttonPanel);
        }

        private void CreateInfoPanel()
        {
            infoPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(20)
            };

            lblDefaultAccount = new Label
            {
                Text = "الحساب الافتراضي: admin / 123456",
                Font = new Font("Tahoma", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(100, 100, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            infoPanel.Controls.Add(lblDefaultAccount);
            mainContainer.Controls.Add(infoPanel);
        }

        private void AddShadowEffect(Panel panel)
        {
            panel.Paint += (sender, e) =>
            {
                using (var path = new GraphicsPath())
                {
                    path.AddRectangle(panel.ClientRectangle);
                    using (var brush = new PathGradientBrush(path))
                    {
                        brush.CenterColor = Color.FromArgb(20, 0, 0, 0);
                        brush.SurroundColors = new Color[] { Color.Transparent };
                        e.Graphics.FillPath(brush, path);
                    }
                }
            };
        }

        private void AddButtonHoverEffects(Button button, Color hoverColor, Color normalColor)
        {
            button.MouseEnter += (sender, e) => button.BackColor = hoverColor;
            button.MouseLeave += (sender, e) => button.BackColor = normalColor;
        }

        private void SetupEvents()
        {
            btnLogin.Click += BtnLogin_Click;
            btnExit.Click += BtnExit_Click;
            this.Load += LoginForm_Load;
            
            // Enter key support
            txtPassword.KeyPress += (sender, e) =>
            {
                if (e.KeyChar == (char)Keys.Enter)
                {
                    e.Handled = true;
                    BtnLogin_Click(sender, EventArgs.Empty);
                }
            };
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                btnLogin.Text = "جاري التحقق...";
                btnLogin.Enabled = false;
                Application.DoEvents();

                if (AuthenticationService.Login(txtUsername.Text.Trim(), txtPassword.Text.Trim()))
                {
                    this.Hide();
                    var mainForm = new MainForm();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة", "خطأ في تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تسجيل الدخول: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLogin.Text = "تسجيل الدخول";
                btnLogin.Enabled = true;
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل أنت متأكد من الخروج من النظام؟", "تأكيد الخروج", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            txtUsername.Focus();
        }
    }
}
