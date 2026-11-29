using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class LoginForm : Form
    {
        private readonly UserRepository _userRepository = new();

        public User? LoggedInUser { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            BuildModernLoginLayout();
        }

        private void BuildModernLoginLayout()
        {
            this.Text = "نظام إدارة الصالة الرياضية - تسجيل الدخول";
            this.Size = new Size(820, 480);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.BackColor = UiTheme.BackgroundColor;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            // لوحة جانبية تعريفية على اليمين
            var pnlSide = new Panel
            {
                Location = new Point(540, 0),
                Size = new Size(280, 480),
                BackColor = UiTheme.SidebarColor
            };

            var lblBrand = new Label
            {
                Text = "GYM PRO",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 22F, FontStyle.Bold),
                Location = new Point(30, 120),
                Size = new Size(220, 45),
                TextAlign = ContentAlignment.MiddleCenter
            };

            var lblDesc = new Label
            {
                Text = "نظام إدارة الصالات الرياضية\nالأعضاء • الباقات • الاشتراكات • الحضور",
                ForeColor = Color.FromArgb(203, 213, 225),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                Location = new Point(20, 180),
                Size = new Size(240, 60),
                TextAlign = ContentAlignment.TopCenter
            };

            pnlSide.Controls.AddRange(new Control[] { lblBrand, lblDesc });

            // بطاقة تسجيل الدخول على اليسار
            var pnlCard = new Panel
            {
                Location = new Point(45, 45),
                Size = new Size(450, 370),
                BackColor = UiTheme.CardColor
            };

            // تنسيق العنوان
            lblTitle.Parent = pnlCard;
            lblTitle.Text = "تسجيل الدخول";
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.TextDark;
            lblTitle.AutoSize = false;
            lblTitle.Size = new Size(370, 40);
            lblTitle.Location = new Point(40, 25);
            lblTitle.TextAlign = ContentAlignment.MiddleRight;

            // اسم المستخدم
            lblUsername.Parent = pnlCard;
            lblUsername.Text = "اسم المستخدم";
            lblUsername.Font = UiTheme.LabelFont;
            lblUsername.ForeColor = UiTheme.TextDark;
            lblUsername.AutoSize = false;
            lblUsername.Size = new Size(370, 24);
            lblUsername.Location = new Point(40, 82);
            lblUsername.TextAlign = ContentAlignment.MiddleRight;

            txtUsername.Parent = pnlCard;
            txtUsername.Font = UiTheme.InputFont;
            txtUsername.Size = new Size(370, 34);
            txtUsername.Location = new Point(40, 110);
            txtUsername.TextAlign = HorizontalAlignment.Right;

            // كلمة المرور
            lblPassword.Parent = pnlCard;
            lblPassword.Text = "كلمة المرور";
            lblPassword.Font = UiTheme.LabelFont;
            lblPassword.ForeColor = UiTheme.TextDark;
            lblPassword.AutoSize = false;
            lblPassword.Size = new Size(370, 24);
            lblPassword.Location = new Point(40, 162);
            lblPassword.TextAlign = ContentAlignment.MiddleRight;

            txtPassword.Parent = pnlCard;
            txtPassword.Font = UiTheme.InputFont;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.Size = new Size(370, 34);
            txtPassword.Location = new Point(40, 190);
            txtPassword.TextAlign = HorizontalAlignment.Right;

            // أزرار الدخول والخروج
            btnLogin.Parent = pnlCard;
            btnLogin.Text = "تسجيل الدخول";
            btnLogin.Size = new Size(220, 42);
            btnLogin.Location = new Point(190, 255);
            UiTheme.StylePrimaryButton(btnLogin);
            btnLogin.Click -= btnLogin_Click;
            btnLogin.Click += btnLogin_Click;

            btnExit.Parent = pnlCard;
            btnExit.Text = "خروج";
            btnExit.Size = new Size(130, 42);
            btnExit.Location = new Point(40, 255);
            UiTheme.StyleSecondaryButton(btnExit);
            btnExit.Click -= btnExit_Click;
            btnExit.Click += btnExit_Click;

            this.AcceptButton = btnLogin;

            this.Controls.Clear();
            this.Controls.Add(pnlCard);
            this.Controls.Add(pnlSide);
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("من فضلك أدخل اسم المستخدم.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("من فضلك أدخل كلمة المرور.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            try
            {
                User? user = _userRepository.Authenticate(username, password);

                if (user == null)
                {
                    MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة، أو الحساب غير نشط.",
                        "فشل تسجيل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                LoggedInUser = user;

                MessageBox.Show($"مرحباً بك يا {user.FullName} ({user.Role})",
                    "تم تسجيل الدخول بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء الاتصال بقاعدة البيانات:\n{ex.Message}",
                    "خطأ في الاتصال", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}