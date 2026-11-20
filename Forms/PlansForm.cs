using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class PlansForm : Form
    {
        private readonly PlanRepository _planRepository = new();
        private int _selectedPlanId = 0;

        private TextBox txtPlanName = null!;
        private NumericUpDown numDurationDays = null!;
        private NumericUpDown numPrice = null!;
        private CheckBox chkIsActive = null!;
        private Button btnSave = null!;
        private Button btnUpdate = null!;
        private Button btnClear = null!;
        private DataGridView dgvPlans = null!;

        public PlansForm()
        {
            InitializeComponent();
            BuildFormLayout();
            LoadPlans();
        }

        private void BuildFormLayout()
        {
            this.BackColor = UiTheme.BackgroundColor;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;

            // بطاقة إدخال البيانات في الأعلى
            var pnlFormCard = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(860, 175),
                BackColor = UiTheme.CardColor
            };

            var lblName = new Label
            {
                Text = "اسم الباقة",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Location = new Point(660, 20),
                Size = new Size(170, 24),
                TextAlign = ContentAlignment.MiddleRight
            };

            txtPlanName = new TextBox
            {
                Font = UiTheme.InputFont,
                Location = new Point(630, 48),
                Size = new Size(200, 32),
                TextAlign = HorizontalAlignment.Right
            };

            var lblDays = new Label
            {
                Text = "المدة (بالأيام)",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Location = new Point(450, 20),
                Size = new Size(150, 24),
                TextAlign = ContentAlignment.MiddleRight
            };

            numDurationDays = new NumericUpDown
            {
                Font = UiTheme.InputFont,
                Location = new Point(450, 48),
                Size = new Size(150, 32),
                Minimum = 1,
                Maximum = 3650,
                Value = 30
            };

            var lblPrice = new Label
            {
                Text = "السعر",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Location = new Point(270, 20),
                Size = new Size(150, 24),
                TextAlign = ContentAlignment.MiddleRight
            };

            numPrice = new NumericUpDown
            {
                Font = UiTheme.InputFont,
                Location = new Point(270, 48),
                Size = new Size(150, 32),
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 1000000,
                Value = 500
            };

            chkIsActive = new CheckBox
            {
                Text = "الباقة نشطة",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Location = new Point(120, 50),
                Size = new Size(130, 28),
                Checked = true
            };

            btnSave = new Button
            {
                Text = "إضافة باقة",
                Size = new Size(140, 38),
                Location = new Point(690, 110)
            };
            UiTheme.StylePrimaryButton(btnSave);
            btnSave.Click += BtnSave_Click;

            btnUpdate = new Button
            {
                Text = "تعديل المحددة",
                Size = new Size(140, 38),
                Location = new Point(535, 110),
                Enabled = false
            };
            UiTheme.StyleSecondaryButton(btnUpdate);
            btnUpdate.Click += BtnUpdate_Click;

            btnClear = new Button
            {
                Text = "تفريغ الحقول",
                Size = new Size(130, 38),
                Location = new Point(390, 110)
            };
            UiTheme.StyleSecondaryButton(btnClear);
            btnClear.Click += (_, _) => ClearForm();

            pnlFormCard.Controls.AddRange(new Control[]
            {
                lblName, txtPlanName,
                lblDays, numDurationDays,
                lblPrice, numPrice,
                chkIsActive,
                btnSave, btnUpdate, btnClear
            });

            // جدول عرض الباقات في الأسفل
            dgvPlans = new DataGridView
            {
                Location = new Point(10, 198),
                Size = new Size(860, 340),
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            UiTheme.StyleDataGridView(dgvPlans);
            dgvPlans.CellClick += DgvPlans_CellClick;

            this.Controls.AddRange(new Control[] { pnlFormCard, dgvPlans });
        }

        private void LoadPlans()
        {
            try
            {
                var plans = _planRepository.GetAll();
                dgvPlans.DataSource = plans;

                if (dgvPlans.Columns["PlanId"] != null)
                    dgvPlans.Columns["PlanId"]!.HeaderText = "الرقم";
                if (dgvPlans.Columns["PlanName"] != null)
                    dgvPlans.Columns["PlanName"]!.HeaderText = "اسم الباقة";
                if (dgvPlans.Columns["DurationDays"] != null)
                    dgvPlans.Columns["DurationDays"]!.HeaderText = "المدة (أيام)";
                if (dgvPlans.Columns["Price"] != null)
                    dgvPlans.Columns["Price"]!.HeaderText = "السعر";
                if (dgvPlans.Columns["IsActive"] != null)
                    dgvPlans.Columns["IsActive"]!.HeaderText = "نشطة";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الباقات:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlanName.Text))
            {
                MessageBox.Show("من فضلك أدخل اسم الباقة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPlanName.Focus();
                return;
            }

            var plan = new MembershipPlan
            {
                PlanName = txtPlanName.Text.Trim(),
                DurationDays = (int)numDurationDays.Value,
                Price = numPrice.Value,
                IsActive = chkIsActive.Checked
            };

            if (_planRepository.Add(plan))
            {
                MessageBox.Show("تمت إضافة الباقة بنجاح.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadPlans();
            }
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedPlanId == 0)
                return;

            if (string.IsNullOrWhiteSpace(txtPlanName.Text))
            {
                MessageBox.Show("من فضلك أدخل اسم الباقة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var plan = new MembershipPlan
            {
                PlanId = _selectedPlanId,
                PlanName = txtPlanName.Text.Trim(),
                DurationDays = (int)numDurationDays.Value,
                Price = numPrice.Value,
                IsActive = chkIsActive.Checked
            };

            if (_planRepository.Update(plan))
            {
                MessageBox.Show("تم تحديث بيانات الباقة بنجاح.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearForm();
                LoadPlans();
            }
        }

        private void DgvPlans_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvPlans.CurrentRow?.DataBoundItem is not MembershipPlan selectedPlan)
                return;

            _selectedPlanId = selectedPlan.PlanId;
            txtPlanName.Text = selectedPlan.PlanName;
            numDurationDays.Value = Math.Clamp(selectedPlan.DurationDays, 1, 3650);
            numPrice.Value = Math.Clamp(selectedPlan.Price, 0, 1000000);
            chkIsActive.Checked = selectedPlan.IsActive;

            btnUpdate.Enabled = true;
            btnSave.Enabled = false;
        }

        private void ClearForm()
        {
            _selectedPlanId = 0;
            txtPlanName.Clear();
            numDurationDays.Value = 30;
            numPrice.Value = 500;
            chkIsActive.Checked = true;

            btnUpdate.Enabled = false;
            btnSave.Enabled = true;
            txtPlanName.Focus();
        }
    }
}