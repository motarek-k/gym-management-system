using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class MembersForm : Form
    {
        private readonly MemberSubscriptionRepository _repo = new();
        private readonly PlanRepository _planRepository = new();

        private int _selectedMemberId = 0;

        // حقول بيانات العضو
        private TextBox txtMemberCode = null!;
        private TextBox txtFullName = null!;
        private TextBox txtPhone = null!;
        private ComboBox cmbGender = null!;
        private TextBox txtNotes = null!;
        private Button btnAddMember = null!;
        private Button btnUpdateMember = null!;
        private Button btnDeactivateMember = null!;
        private Button btnClearMember = null!;

        // حقول الاشتراك / التجديد
        private Label lblSelectedMember = null!;
        private ComboBox cmbPlans = null!;
        private DateTimePicker dtpStartDate = null!;
        private DateTimePicker dtpEndDate = null!;
        private NumericUpDown numPaidAmount = null!;
        private ComboBox cmbPaymentStatus = null!;
        private Button btnSaveSubscription = null!;

        // البحث والجدول
        private TextBox txtSearch = null!;
        private DataGridView dgvMembers = null!;

        public MembersForm()
        {
            InitializeComponent();
            BuildResponsiveLayout();
            LoadPlansIntoCombo();
            RecalculateEndDate();
            LoadMembers();
        }

        private void BuildResponsiveLayout()
        {
            this.BackColor = UiTheme.BackgroundColor;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = false;
            this.Padding = new Padding(16);

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            var topCardsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 12)
            };
            topCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            topCardsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));

            var pnlMemberCard = BuildMemberCard();
            pnlMemberCard.Margin = new Padding(0, 0, 8, 0);

            var pnlSubCard = BuildSubscriptionCard();
            pnlSubCard.Margin = new Padding(8, 0, 0, 0);

            topCardsLayout.Controls.Add(pnlMemberCard, 0, 0);
            topCardsLayout.Controls.Add(pnlSubCard, 1, 0);

            var bottomPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(14)
            };

            var searchBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };

            var lblSearch = new Label
            {
                Text = "بحث (الاسم / الهاتف / الكود):",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Right,
                Width = 220,
                TextAlign = ContentAlignment.MiddleRight
            };

            txtSearch = new TextBox
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Right,
                Width = 280,
                TextAlign = HorizontalAlignment.Right
            };
            txtSearch.TextChanged += (_, _) => LoadMembers();

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12 };

            searchBar.Controls.Add(txtSearch);
            searchBar.Controls.Add(spacer);
            searchBar.Controls.Add(lblSearch);

            dgvMembers = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            UiTheme.StyleDataGridView(dgvMembers);
            dgvMembers.CellClick += DgvMembers_CellClick;
            dgvMembers.CellFormatting += DgvMembers_CellFormatting;

            var gridWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Color.Transparent
            };
            gridWrapper.Controls.Add(dgvMembers);

            bottomPanel.Controls.Add(gridWrapper);
            bottomPanel.Controls.Add(searchBar);

            mainLayout.Controls.Add(topCardsLayout, 0, 0);
            mainLayout.Controls.Add(bottomPanel, 0, 1);

            this.Controls.Add(mainLayout);
        }

        private Panel BuildMemberCard()
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(14)
            };

            var lblTitle = new Label
            {
                Text = "بيانات العضو (إضافة / تعديل / تعطيل)",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryColor,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleRight
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            txtMemberCode = CreateFieldControl("كود العضو", out var cCode);
            txtFullName = CreateFieldControl("الاسم الكامل", out var cName);
            txtPhone = CreateFieldControl("رقم الهاتف", out var cPhone);

            cmbGender = new ComboBox
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbGender.Items.AddRange(new object[] { "ذكر", "أنثى" });
            cmbGender.SelectedIndex = 0;
            var cGender = WrapWithLabel("النوع", cmbGender);

            txtNotes = CreateFieldControl("ملاحظات", out var cNotes);

            // صف أزرار إدارة العضو تحت خانة ملاحظات مع تباعد بسيط بين الأزرار
            var actionsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Margin = new Padding(0, 10, 4, 0),
                BackColor = Color.Transparent
            };

            btnAddMember = new Button
            {
                Text = "إضافة",
                Size = new Size(58, 34),
                Margin = new Padding(6, 0, 0, 0)
            };
            UiTheme.StylePrimaryButton(btnAddMember);
            btnAddMember.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAddMember.Click += BtnAddMember_Click;

            btnUpdateMember = new Button
            {
                Text = "تعديل",
                Size = new Size(56, 34),
                Margin = new Padding(6, 0, 0, 0),
                Enabled = false
            };
            UiTheme.StyleSecondaryButton(btnUpdateMember);
            btnUpdateMember.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnUpdateMember.Click += BtnUpdateMember_Click;

            btnDeactivateMember = new Button
            {
                Text = "تعطيل",
                Size = new Size(58, 34),
                Margin = new Padding(6, 0, 0, 0),
                Enabled = false,
                BackColor = UiTheme.DangerColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDeactivateMember.FlatAppearance.BorderSize = 0;
            btnDeactivateMember.Click += BtnDeactivateMember_Click;

            btnClearMember = new Button
            {
                Text = "جديد",
                Size = new Size(56, 34),
                Margin = new Padding(0, 0, 0, 0)
            };
            UiTheme.StyleSecondaryButton(btnClearMember);
            btnClearMember.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClearMember.Click += (_, _) => ClearMemberSelection();

            foreach (var b in new[] { btnAddMember, btnUpdateMember, btnDeactivateMember, btnClearMember })
            {
                actionsPanel.Controls.Add(b);
            }

            grid.Controls.Add(cCode, 0, 0);
            grid.Controls.Add(cName, 1, 0);
            grid.Controls.Add(cPhone, 0, 1);
            grid.Controls.Add(cGender, 1, 1);
            grid.Controls.Add(cNotes, 0, 2);
            grid.Controls.Add(actionsPanel, 1, 3);

            card.Controls.Add(grid);
            card.Controls.Add(lblTitle);
            return card;
        }

        private Panel BuildSubscriptionCard()
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(14)
            };

            lblSelectedMember = new Label
            {
                Text = "اشتراك عضو: اختر عضواً من الجدول",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = UiTheme.PrimaryColor,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleRight
            };

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 4,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 4, 0, 0)
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));

            cmbPlans = new ComboBox
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPlans.SelectedIndexChanged += (_, _) => OnPlanOrStartDateChanged();
            var cPlan = WrapWithLabel("الباقة", cmbPlans);

            dtpStartDate = new DateTimePicker
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short
            };
            dtpStartDate.ValueChanged += (_, _) => OnPlanOrStartDateChanged();
            var cStart = WrapWithLabel("تاريخ البداية", dtpStartDate);

            dtpEndDate = new DateTimePicker
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                Format = DateTimePickerFormat.Short,
                Enabled = false
            };
            var cEnd = WrapWithLabel("تاريخ النهاية (تلقائي)", dtpEndDate);

            numPaidAmount = new NumericUpDown
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                DecimalPlaces = 2,
                Minimum = 0,
                Maximum = 1000000
            };
            var cPaid = WrapWithLabel("المبلغ المدفوع", numPaidAmount);

            cmbPaymentStatus = new ComboBox
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPaymentStatus.Items.AddRange(new object[] { "Paid", "Partial" });
            cmbPaymentStatus.SelectedIndex = 0;
            var cStatus = WrapWithLabel("حالة الدفع", cmbPaymentStatus);

            // زر تسجيل الاشتراك أسفل حالة الدفع مع مسافة فاصلة بسيطة من الأعلى
            btnSaveSubscription = new Button
            {
                Text = "تسجيل الاشتراك",
                Size = new Size(165, 36),
                Anchor = AnchorStyles.Right | AnchorStyles.Top,
                Margin = new Padding(0, 10, 4, 0),
                Enabled = false
            };
            UiTheme.StylePrimaryButton(btnSaveSubscription);
            btnSaveSubscription.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSaveSubscription.Click += BtnSaveSubscription_Click;

            grid.Controls.Add(cPlan, 0, 0);
            grid.Controls.Add(cStart, 1, 0);
            grid.Controls.Add(cEnd, 0, 1);
            grid.Controls.Add(cPaid, 1, 1);
            grid.Controls.Add(cStatus, 0, 2);
            grid.Controls.Add(btnSaveSubscription, 1, 3);

            card.Controls.Add(grid);
            card.Controls.Add(lblSelectedMember);
            return card;
        }

        private TextBox CreateFieldControl(string labelText, out Panel wrapper)
        {
            var txt = new TextBox
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Fill,
                TextAlign = HorizontalAlignment.Right
            };
            wrapper = WrapWithLabel(labelText, txt);
            return txt;
        }

        private Panel WrapWithLabel(string labelText, Control inputControl)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 4, 3),
                BackColor = Color.Transparent
            };

            var lbl = new Label
            {
                Text = labelText,
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Height = 20,
                TextAlign = ContentAlignment.MiddleRight
            };

            panel.Controls.Add(inputControl);
            panel.Controls.Add(lbl);
            return panel;
        }

        private void LoadPlansIntoCombo()
        {
            var activePlans = _planRepository.GetAll(onlyActive: true);
            cmbPlans.DisplayMember = nameof(MembershipPlan.PlanName);
            cmbPlans.ValueMember = nameof(MembershipPlan.PlanId);
            cmbPlans.DataSource = activePlans;
        }

        private void OnPlanOrStartDateChanged()
        {
            RecalculateEndDate();
            if (cmbPlans.SelectedItem is MembershipPlan plan)
            {
                numPaidAmount.Value = Math.Clamp(plan.Price, numPaidAmount.Minimum, numPaidAmount.Maximum);
            }
        }

        private void RecalculateEndDate()
        {
            if (cmbPlans.SelectedItem is MembershipPlan plan)
            {
                dtpEndDate.Value = dtpStartDate.Value.Date.AddDays(plan.DurationDays);
            }
            else
            {
                dtpEndDate.Value = dtpStartDate.Value.Date.AddDays(30);
            }
        }

        private void LoadMembers()
        {
            try
            {
                var data = _repo.GetMembersWithStatus(txtSearch.Text);
                dgvMembers.DataSource = data;

                if (dgvMembers.Columns["MemberId"] != null)
                    dgvMembers.Columns["MemberId"]!.Visible = false;
                if (dgvMembers.Columns["Notes"] != null)
                    dgvMembers.Columns["Notes"]!.Visible = false;
                if (dgvMembers.Columns["MemberCode"] != null)
                    dgvMembers.Columns["MemberCode"]!.HeaderText = "الكود";
                if (dgvMembers.Columns["FullName"] != null)
                    dgvMembers.Columns["FullName"]!.HeaderText = "الاسم";
                if (dgvMembers.Columns["Phone"] != null)
                    dgvMembers.Columns["Phone"]!.HeaderText = "الهاتف";
                if (dgvMembers.Columns["Gender"] != null)
                    dgvMembers.Columns["Gender"]!.HeaderText = "النوع";
                if (dgvMembers.Columns["JoinDate"] != null)
                    dgvMembers.Columns["JoinDate"]!.HeaderText = "تاريخ الانضمام";
                if (dgvMembers.Columns["CurrentPlan"] != null)
                    dgvMembers.Columns["CurrentPlan"]!.HeaderText = "الباقة الحالية";
                if (dgvMembers.Columns["EndDate"] != null)
                    dgvMembers.Columns["EndDate"]!.HeaderText = "تاريخ الانتهاء";
                if (dgvMembers.Columns["SubscriptionStatus"] != null)
                    dgvMembers.Columns["SubscriptionStatus"]!.HeaderText = "الحالة";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل الأعضاء:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvMembers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvMembers.Columns[e.ColumnIndex].Name == "SubscriptionStatus" && e.Value != null)
            {
                string status = e.Value.ToString() ?? string.Empty;
                if (status == "نشط")
                {
                    e.CellStyle!.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else if (status == "منتهٍ")
                {
                    e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle!.BackColor = Color.FromArgb(241, 245, 249);
                    e.CellStyle.ForeColor = UiTheme.TextMuted;
                }
            }
        }

        private void BtnAddMember_Click(object? sender, EventArgs e)
        {
            if (!ValidateMemberInputs())
                return;

            if (_repo.IsMemberCodeExists(txtMemberCode.Text))
            {
                MessageBox.Show("كود العضو مستخدم بالفعل، يرجى إدخال كود آخر.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMemberCode.Focus();
                return;
            }

            try
            {
                var member = new Member
                {
                    MemberCode = txtMemberCode.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Gender = cmbGender.SelectedItem?.ToString(),
                    JoinDate = DateTime.Today,
                    Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim(),
                    IsActive = true
                };

                int newId = _repo.AddMember(member);
                MessageBox.Show("تمت إضافة العضو بنجاح. يمكنك الآن تسجيل اشتراكه.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadMembers();
                SelectMemberRowById(newId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر إضافة العضو:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateMember_Click(object? sender, EventArgs e)
        {
            if (_selectedMemberId == 0 || !ValidateMemberInputs())
                return;

            if (_repo.IsMemberCodeExists(txtMemberCode.Text, _selectedMemberId))
            {
                MessageBox.Show("كود العضو مستخدم لعضو آخر.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var member = new Member
                {
                    MemberId = _selectedMemberId,
                    MemberCode = txtMemberCode.Text.Trim(),
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    Gender = cmbGender.SelectedItem?.ToString(),
                    Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim()
                };

                if (_repo.UpdateMember(member))
                {
                    MessageBox.Show("تم تحديث بيانات العضو بنجاح.", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMembers();
                    SelectMemberRowById(_selectedMemberId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحديث بيانات العضو:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeactivateMember_Click(object? sender, EventArgs e)
        {
            if (_selectedMemberId == 0)
                return;

            var confirm = MessageBox.Show(
                "هل تريد تعطيل هذا العضو؟ سيظل سجله التاريخي محفوظاً ولن يظهر ضمن الأعضاء النشطين.",
                "تأكيد التعطيل", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                if (_repo.DeactivateMember(_selectedMemberId))
                {
                    MessageBox.Show("تم تعطيل العضو بنجاح.", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearMemberSelection();
                    LoadMembers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تعطيل العضو:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateMemberInputs()
        {
            if (string.IsNullOrWhiteSpace(txtMemberCode.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("من فضلك أدخل كود العضو والاسم الكامل ورقم الهاتف.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void DgvMembers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvMembers.CurrentRow?.DataBoundItem is not MemberOverviewRow row)
                return;

            PopulateMemberFields(row);
        }

        private void SelectMemberRowById(int memberId)
        {
            foreach (DataGridViewRow r in dgvMembers.Rows)
            {
                if (r.DataBoundItem is MemberOverviewRow row && row.MemberId == memberId)
                {
                    r.Selected = true;
                    PopulateMemberFields(row);
                    break;
                }
            }
        }

        private void PopulateMemberFields(MemberOverviewRow row)
        {
            _selectedMemberId = row.MemberId;
            txtMemberCode.Text = row.MemberCode;
            txtFullName.Text = row.FullName;
            txtPhone.Text = row.Phone;
            cmbGender.SelectedItem = row.Gender == "أنثى" ? "أنثى" : "ذكر";
            txtNotes.Text = row.Notes ?? string.Empty;

            btnAddMember.Enabled = false;
            btnUpdateMember.Enabled = true;
            btnDeactivateMember.Enabled = true;

            lblSelectedMember.Text = $"اشتراك عضو: {row.FullName}";
            btnSaveSubscription.Enabled = true;
            OnPlanOrStartDateChanged();
        }

        private void ClearMemberSelection()
        {
            _selectedMemberId = 0;
            txtMemberCode.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtNotes.Clear();
            cmbGender.SelectedIndex = 0;

            btnAddMember.Enabled = true;
            btnUpdateMember.Enabled = false;
            btnDeactivateMember.Enabled = false;

            lblSelectedMember.Text = "اشتراك عضو: اختر عضواً من الجدول";
            btnSaveSubscription.Enabled = false;
            txtMemberCode.Focus();
        }

        private void BtnSaveSubscription_Click(object? sender, EventArgs e)
        {
            if (_selectedMemberId == 0)
            {
                MessageBox.Show("اختر عضواً أولاً من الجدول.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPlans.SelectedItem is not MembershipPlan selectedPlan)
            {
                MessageBox.Show("لا توجد باقة نشطة متاحة.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sub = new Subscription
                {
                    MemberId = _selectedMemberId,
                    PlanId = selectedPlan.PlanId,
                    StartDate = dtpStartDate.Value.Date,
                    EndDate = dtpStartDate.Value.Date.AddDays(selectedPlan.DurationDays),
                    PaidAmount = numPaidAmount.Value,
                    PaymentStatus = cmbPaymentStatus.SelectedItem?.ToString() ?? "Paid"
                };

                if (_repo.AddSubscription(sub))
                {
                    MessageBox.Show($"تم تسجيل الاشتراك بنجاح حتى تاريخ {sub.EndDate:yyyy-MM-dd}.", "نجاح",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    int currentId = _selectedMemberId;
                    LoadMembers();
                    SelectMemberRowById(currentId);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ الاشتراك:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}