using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly User _currentUser;
        private readonly DashboardRepository _dashboardRepository = new();

        private Panel pnlSidebar = null!;
        private Panel pnlHeader = null!;
        private Panel pnlContent = null!;
        private TableLayoutPanel pnlDashboardHome = null!;
        private TableLayoutPanel pnlStatsCards = null!;
        private DataGridView dgvAlerts = null!;

        private Label lblCurrentPage = null!;
        private Label lblUserInfo = null!;
        private Label lblTotalMembersValue = null!;
        private Label lblActiveSubsValue = null!;
        private Label lblExpiringSubsValue = null!;
        private Label lblTodayAttendanceValue = null!;

        private Button btnDashboard = null!;
        private Button btnMembers = null!;
        private Button btnPlans = null!;
        private Button btnAttendance = null!;
        private Button btnLogout = null!;

        public DashboardForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            BuildLayout();
            ApplyRolePermissions();
            LoadDashboardData();
        }

        private void BuildLayout()
        {
            this.Text = "نظام إدارة الصالة الرياضية - لوحة التحكم";
            this.Size = new Size(1180, 720);
            this.MinimumSize = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UiTheme.BackgroundColor;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;

            // 1. القائمة الجانبية
            pnlSidebar = new Panel
            {
                Dock = DockStyle.Right,
                Width = 230,
                BackColor = UiTheme.SidebarColor
            };

            var lblBrand = new Label
            {
                Text = "GYM SYSTEM",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 70
            };

            var pnlNavStack = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(12, 16, 12, 10),
                BackColor = Color.Transparent
            };

            btnDashboard = CreateNavButton("لوحة التحكم");
            btnDashboard.BackColor = UiTheme.PrimaryColor;
            btnDashboard.Click += (_, _) => ShowDashboardHome();

            btnMembers = CreateNavButton("الأعضاء والاشتراكات");
            btnMembers.Click += (_, _) => OpenChildForm(btnMembers, "الأعضاء والاشتراكات", new MembersForm());

            btnPlans = CreateNavButton("الباقات");
            btnPlans.Click += (_, _) => OpenChildForm(btnPlans, "إدارة الباقات", new PlansForm());

            btnAttendance = CreateNavButton("تسجيل الحضور");
            btnAttendance.Click += (_, _) => OpenChildForm(btnAttendance, "تسجيل الحضور", new AttendanceForm());

            pnlNavStack.Controls.AddRange(new Control[]
            {
                btnDashboard, btnMembers, btnPlans, btnAttendance
            });

            // زر تسجيل الخروج مثبت في الأسفل دائماً
            var pnlLogoutContainer = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 66,
                Padding = new Padding(12, 10, 12, 14),
                BackColor = Color.Transparent
            };

            btnLogout = new Button
            {
                Text = "   تسجيل الخروج",
                Dock = DockStyle.Fill,
                BackColor = UiTheme.DangerColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UiTheme.ButtonFont,
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = Cursors.Hand
            };
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Click += BtnLogout_Click;
            pnlLogoutContainer.Controls.Add(btnLogout);

            pnlSidebar.Controls.Add(pnlNavStack);
            pnlSidebar.Controls.Add(lblBrand);
            pnlSidebar.Controls.Add(pnlLogoutContainer);

            // 2. الشريط العلوي المتجاوب
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 65,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(20, 0, 20, 0)
            };

            lblCurrentPage = new Label
            {
                Text = "لوحة التحكم",
                Font = UiTheme.TitleFont,
                ForeColor = UiTheme.TextDark,
                AutoSize = true,
                Dock = DockStyle.Right,
                Padding = new Padding(0, 16, 0, 0)
            };

            string roleArabic = _currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase)
                ? "مدير النظام (Admin)"
                : "موظف استقبال (Reception)";

            lblUserInfo = new Label
            {
                Text = $"المستخدم: {_currentUser.FullName}  |  الصلاحية: {roleArabic}",
                Font = UiTheme.SubtitleFont,
                ForeColor = UiTheme.TextMuted,
                AutoSize = true,
                Dock = DockStyle.Left,
                Padding = new Padding(0, 22, 0, 0)
            };

            pnlHeader.Controls.Add(lblUserInfo);
            pnlHeader.Controls.Add(lblCurrentPage);

            // 3. منطقة المحتوى الرئيسية
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.BackgroundColor,
                Padding = new Padding(20)
            };

            // تقسيم لوحة التحكم إلى صف علوي (البطاقات) وصف سفلي (جدول التنبيهات)
            pnlDashboardHome = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            pnlDashboardHome.RowStyles.Add(new RowStyle(SizeType.Absolute, 160F));
            pnlDashboardHome.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlStatsCards = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 12)
            };
            pnlStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            pnlStatsCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

            var card1 = CreateStatCard("إجمالي الأعضاء", "0", UiTheme.PrimaryColor, out lblTotalMembersValue);
            var card2 = CreateStatCard("الاشتراكات النشطة", "0", Color.FromArgb(22, 163, 74), out lblActiveSubsValue);
            var card3 = CreateStatCard("منتهية / قريبة الانتهاء", "0", Color.FromArgb(217, 119, 6), out lblExpiringSubsValue);
            var card4 = CreateStatCard("حضور اليوم", "0", Color.FromArgb(79, 70, 229), out lblTodayAttendanceValue);

            pnlStatsCards.Controls.Add(card1, 0, 0);
            pnlStatsCards.Controls.Add(card2, 1, 0);
            pnlStatsCards.Controls.Add(card3, 2, 0);
            pnlStatsCards.Controls.Add(card4, 3, 0);

            // بطاقة جدول التنبيهات في الأسفل
            var pnlAlertsCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(16)
            };

            var lblAlertsTitle = new Label
            {
                Text = "تنبيهات الاشتراكات المنتهية والقريبة من الانتهاء (خلال 7 أيام)",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Height = 32,
                TextAlign = ContentAlignment.MiddleRight
            };

            dgvAlerts = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            UiTheme.StyleDataGridView(dgvAlerts);
            dgvAlerts.CellFormatting += DgvAlerts_CellFormatting;

            pnlAlertsCard.Controls.Add(dgvAlerts);
            pnlAlertsCard.Controls.Add(lblAlertsTitle);

            pnlDashboardHome.Controls.Add(pnlStatsCards, 0, 0);
            pnlDashboardHome.Controls.Add(pnlAlertsCard, 0, 1);

            pnlContent.Controls.Add(pnlDashboardHome);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(pnlSidebar);
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = _currentUser.Role.Equals("Admin", StringComparison.OrdinalIgnoreCase);

            // موظف الاستقبال لا يمكنه تعديل الباقات والأسعار
            btnPlans.Visible = isAdmin;
        }

        private Button CreateNavButton(string text)
        {
            var btn = new Button
            {
                Text = $"   {text}",
                Width = 206,
                Height = 44,
                Margin = new Padding(0, 0, 0, 8),
                BackColor = UiTheme.SidebarColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = UiTheme.ButtonFont,
                TextAlign = ContentAlignment.MiddleRight,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Panel CreateStatCard(string title, string initialValue, Color accentColor, out Label valueLabel)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 4, 6, 4),
                BackColor = UiTheme.CardColor
            };

            var stripe = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = accentColor
            };

            var lblTitle = new Label
            {
                Text = title,
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextMuted,
                Location = new Point(16, 20),
                AutoSize = true
            };

            valueLabel = new Label
            {
                Text = initialValue,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(16, 58),
                AutoSize = true
            };

            card.Controls.AddRange(new Control[] { stripe, lblTitle, valueLabel });
            return card;
        }

        private void OpenChildForm(Button activeBtn, string pageTitle, Form childForm)
        {
            HighlightActiveButton(activeBtn);
            lblCurrentPage.Text = pageTitle;
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void HighlightActiveButton(Button activeBtn)
        {
            Button[] navButtons = { btnDashboard, btnMembers, btnPlans, btnAttendance };
            foreach (var btn in navButtons)
            {
                btn.BackColor = btn == activeBtn ? UiTheme.PrimaryColor : UiTheme.SidebarColor;
            }
        }

        private void ShowDashboardHome()
        {
            HighlightActiveButton(btnDashboard);
            lblCurrentPage.Text = "لوحة التحكم";
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(pnlDashboardHome);
            LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                DashboardStats stats = _dashboardRepository.GetStats();
                lblTotalMembersValue.Text = stats.TotalMembers.ToString();
                lblActiveSubsValue.Text = stats.ActiveSubscriptions.ToString();
                lblExpiringSubsValue.Text = stats.ExpiringOrExpiredSubscriptions.ToString();
                lblTodayAttendanceValue.Text = stats.TodayAttendance.ToString();

                dgvAlerts.DataSource = _dashboardRepository.GetExpiringOrExpiredAlerts();

                if (dgvAlerts.Columns["MemberCode"] != null)
                    dgvAlerts.Columns["MemberCode"]!.HeaderText = "كود العضو";
                if (dgvAlerts.Columns["FullName"] != null)
                    dgvAlerts.Columns["FullName"]!.HeaderText = "اسم العضو";
                if (dgvAlerts.Columns["Phone"] != null)
                    dgvAlerts.Columns["Phone"]!.HeaderText = "الهاتف";
                if (dgvAlerts.Columns["PlanName"] != null)
                    dgvAlerts.Columns["PlanName"]!.HeaderText = "الباقة";
                if (dgvAlerts.Columns["EndDate"] != null)
                    dgvAlerts.Columns["EndDate"]!.HeaderText = "تاريخ الانتهاء";
                if (dgvAlerts.Columns["DaysLeft"] != null)
                    dgvAlerts.Columns["DaysLeft"]!.Visible = false;
                if (dgvAlerts.Columns["Status"] != null)
                    dgvAlerts.Columns["Status"]!.HeaderText = "حالة الاشتراك";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل بيانات لوحة التحكم:\n{ex.Message}", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvAlerts_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAlerts.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string statusText = e.Value.ToString() ?? string.Empty;
                if (statusText == "منتهٍ")
                {
                    e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle!.BackColor = Color.FromArgb(254, 243, 199);
                    e.CellStyle.ForeColor = Color.FromArgb(180, 83, 9);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }
        }

        private void BtnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("هل تريد تسجيل الخروج؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.Retry;
                this.Close();
            }
        }
    }
}