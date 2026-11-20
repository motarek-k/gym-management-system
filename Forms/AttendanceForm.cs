using System.Text;
using GymManagementSystem.Data;
using GymManagementSystem.Helpers;
using GymManagementSystem.Models;

namespace GymManagementSystem.Forms
{
    public partial class AttendanceForm : Form
    {
        private readonly AttendanceRepository _attendanceRepo = new();

        private TextBox txtMemberCode = null!;
        private Button btnCheckIn = null!;
        private Panel pnlResultBanner = null!;
        private Label lblResultTitle = null!;
        private Label lblResultDetails = null!;
        private DateTimePicker dtpFilterDate = null!;
        private Button btnExportCsv = null!;
        private DataGridView dgvAttendance = null!;

        public AttendanceForm()
        {
            InitializeComponent();
            BuildResponsiveLayout();
            LoadAttendanceForSelectedDate();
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
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 215F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // بطاقة تسجيل الدخول بالكود
            var topCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(20),
                Margin = new Padding(0, 0, 0, 12)
            };

            var lblPrompt = new Label
            {
                Text = "أدخل كود العضو أو امسح البطاقة لتسجيل الحضور:",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleRight
            };

            var inputRow = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(0, 6, 0, 0),
                BackColor = Color.Transparent
            };

            txtMemberCode = new TextBox
            {
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                Dock = DockStyle.Right,
                Width = 300,
                TextAlign = HorizontalAlignment.Center
            };
            txtMemberCode.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    PerformCheckIn();
                }
            };

            var spacer = new Panel { Dock = DockStyle.Right, Width = 12 };

            btnCheckIn = new Button
            {
                Text = "تسجيل حضور",
                Dock = DockStyle.Right,
                Width = 160
            };
            UiTheme.StylePrimaryButton(btnCheckIn);
            btnCheckIn.Click += (_, _) => PerformCheckIn();

            inputRow.Controls.Add(btnCheckIn);
            inputRow.Controls.Add(spacer);
            inputRow.Controls.Add(txtMemberCode);

            pnlResultBanner = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 12, 0, 0),
                Padding = new Padding(14),
                BackColor = Color.FromArgb(241, 245, 249)
            };

            lblResultTitle = new Label
            {
                Text = "في انتظار إدخال كود العضو...",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = UiTheme.TextMuted,
                Dock = DockStyle.Top,
                Height = 28,
                TextAlign = ContentAlignment.MiddleRight
            };

            lblResultDetails = new Label
            {
                Text = "سيتم التحقق تلقائياً من صلاحية الاشتراك ومنع تكرار الحضور في نفس اليوم.",
                Font = UiTheme.SubtitleFont,
                ForeColor = UiTheme.TextMuted,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight
            };

            pnlResultBanner.Controls.Add(lblResultDetails);
            pnlResultBanner.Controls.Add(lblResultTitle);

            topCard.Controls.Add(pnlResultBanner);
            topCard.Controls.Add(inputRow);
            topCard.Controls.Add(lblPrompt);

            // بطاقة سجل الحضور مع الفلترة بالتاريخ وتصدير CSV
            var bottomCard = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = UiTheme.CardColor,
                Padding = new Padding(16)
            };

            var headerBar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 40,
                BackColor = Color.Transparent
            };

            var lblLogTitle = new Label
            {
                Text = "سجل الحضور",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextDark,
                Dock = DockStyle.Right,
                Width = 130,
                TextAlign = ContentAlignment.MiddleRight
            };

            var lblDate = new Label
            {
                Text = "التاريخ:",
                Font = UiTheme.LabelFont,
                ForeColor = UiTheme.TextMuted,
                Dock = DockStyle.Right,
                Width = 75,
                TextAlign = ContentAlignment.MiddleRight
            };

            dtpFilterDate = new DateTimePicker
            {
                Font = UiTheme.InputFont,
                Dock = DockStyle.Right,
                Width = 150,
                Format = DateTimePickerFormat.Short
            };
            dtpFilterDate.ValueChanged += (_, _) => LoadAttendanceForSelectedDate();

            var sp1 = new Panel { Dock = DockStyle.Right, Width = 14 };

            btnExportCsv = new Button
            {
                Text = "تصدير CSV",
                Dock = DockStyle.Left,
                Width = 130
            };
            UiTheme.StyleSecondaryButton(btnExportCsv);
            btnExportCsv.Click += BtnExportCsv_Click;

            headerBar.Controls.Add(btnExportCsv);
            headerBar.Controls.Add(sp1);
            headerBar.Controls.Add(dtpFilterDate);
            headerBar.Controls.Add(lblDate);
            headerBar.Controls.Add(lblLogTitle);

            var gridWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 8, 0, 0),
                BackColor = Color.Transparent
            };

            dgvAttendance = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false
            };
            UiTheme.StyleDataGridView(dgvAttendance);
            dgvAttendance.CellFormatting += DgvAttendance_CellFormatting;

            gridWrapper.Controls.Add(dgvAttendance);
            bottomCard.Controls.Add(gridWrapper);
            bottomCard.Controls.Add(headerBar);

            mainLayout.Controls.Add(topCard, 0, 0);
            mainLayout.Controls.Add(bottomCard, 0, 1);

            this.Controls.Add(mainLayout);
        }

        private void PerformCheckIn()
        {
            string code = txtMemberCode.Text.Trim();
            if (string.IsNullOrWhiteSpace(code))
            {
                MessageBox.Show("من فضلك أدخل كود العضو.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMemberCode.Focus();
                return;
            }

            try
            {
                CheckInResult res = _attendanceRepo.RecordCheckInByCode(code);

                if (!res.MemberFound)
                {
                    pnlResultBanner.BackColor = Color.FromArgb(254, 243, 199);
                    lblResultTitle.ForeColor = Color.FromArgb(180, 83, 9);
                    lblResultTitle.Text = "عضو غير موجود";
                    lblResultDetails.ForeColor = Color.FromArgb(146, 64, 14);
                    lblResultDetails.Text = res.Message;
                }
                else if (res.AlreadyCheckedInToday)
                {
                    pnlResultBanner.BackColor = Color.FromArgb(224, 242, 254);
                    lblResultTitle.ForeColor = Color.FromArgb(3, 105, 161);
                    lblResultTitle.Text = $"حضور مسجل مسبقاً: {res.MemberName} ({res.MemberCode})";
                    lblResultDetails.ForeColor = Color.FromArgb(7, 89, 133);
                    lblResultDetails.Text = $"{res.Message} | الباقة: {res.PlanName}";
                }
                else if (res.IsAllowed)
                {
                    pnlResultBanner.BackColor = Color.FromArgb(220, 252, 231);
                    lblResultTitle.ForeColor = Color.FromArgb(21, 128, 61);
                    lblResultTitle.Text = $"أهلاً بك، {res.MemberName} ({res.MemberCode})";
                    lblResultDetails.ForeColor = Color.FromArgb(22, 101, 52);
                    lblResultDetails.Text = $"الباقة: {res.PlanName} | ينتهي في: {res.EndDate:yyyy-MM-dd} | {res.Message}";
                }
                else
                {
                    pnlResultBanner.BackColor = Color.FromArgb(254, 226, 226);
                    lblResultTitle.ForeColor = Color.FromArgb(185, 28, 28);
                    lblResultTitle.Text = $"تنبيه اشتراك منتهٍ: {res.MemberName} ({res.MemberCode})";
                    lblResultDetails.ForeColor = Color.FromArgb(153, 27, 27);
                    lblResultDetails.Text = res.Message;
                }

                txtMemberCode.Clear();
                txtMemberCode.Focus();

                if (dtpFilterDate.Value.Date != DateTime.Today)
                    dtpFilterDate.Value = DateTime.Today;
                else
                    LoadAttendanceForSelectedDate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء تسجيل الحضور:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadAttendanceForSelectedDate()
        {
            try
            {
                dgvAttendance.DataSource = _attendanceRepo.GetAttendanceByDate(dtpFilterDate.Value.Date);

                if (dgvAttendance.Columns["AttendanceId"] != null)
                    dgvAttendance.Columns["AttendanceId"]!.Visible = false;
                if (dgvAttendance.Columns["MemberId"] != null)
                    dgvAttendance.Columns["MemberId"]!.Visible = false;
                if (dgvAttendance.Columns["MemberCode"] != null)
                    dgvAttendance.Columns["MemberCode"]!.HeaderText = "كود العضو";
                if (dgvAttendance.Columns["MemberName"] != null)
                    dgvAttendance.Columns["MemberName"]!.HeaderText = "اسم العضو";
                if (dgvAttendance.Columns["CheckInTime"] != null)
                    dgvAttendance.Columns["CheckInTime"]!.HeaderText = "وقت الدخول";
                if (dgvAttendance.Columns["Status"] != null)
                    dgvAttendance.Columns["Status"]!.HeaderText = "الحالة";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر تحميل سجل الحضور:\n{ex.Message}", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvAttendance_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvAttendance.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString() ?? string.Empty;
                if (status == "مسموح")
                {
                    e.CellStyle!.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(21, 128, 61);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
                else
                {
                    e.CellStyle!.BackColor = Color.FromArgb(254, 226, 226);
                    e.CellStyle.ForeColor = Color.FromArgb(185, 28, 28);
                    e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                }
            }
        }

        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            if (dgvAttendance.DataSource is not List<Attendance> rows || rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات لتصديرها في التاريخ المحدد.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"Attendance_{dtpFilterDate.Value:yyyy-MM-dd}.csv"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("MemberCode,MemberName,CheckInTime,Status");

                foreach (var r in rows)
                {
                    string safeName = $"\"{r.MemberName.Replace("\"", "\"\"")}\"";
                    string safeStatus = $"\"{r.Status}\"";
                    sb.AppendLine($"{r.MemberCode},{safeName},{r.CheckInTime:yyyy-MM-dd HH:mm:ss},{safeStatus}");
                }

                // UTF-8 BOM لضمان ظهور الحروف العربية بشكل صحيح في Excel
                File.WriteAllText(dialog.FileName, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

                MessageBox.Show("تم تصدير سجل الحضور بنجاح.", "نجاح",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}