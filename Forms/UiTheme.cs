namespace GymManagementSystem.Helpers
{
    public static class UiTheme
    {
        // الألوان الأساسية
        public static readonly Color BackgroundColor = Color.FromArgb(244, 246, 249);
        public static readonly Color SidebarColor = Color.FromArgb(24, 34, 47);
        public static readonly Color CardColor = Color.White;
        public static readonly Color PrimaryColor = Color.FromArgb(37, 99, 235);
        public static readonly Color PrimaryHoverColor = Color.FromArgb(29, 78, 216);
        public static readonly Color DangerColor = Color.FromArgb(220, 38, 38);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        public static readonly Color BorderColor = Color.FromArgb(226, 232, 240);

        public static Font TitleFont => new("Segoe UI", 16F, FontStyle.Bold);
        public static Font SubtitleFont => new("Segoe UI", 10F, FontStyle.Regular);
        public static Font LabelFont => new("Segoe UI", 10F, FontStyle.Bold);
        public static Font InputFont => new("Segoe UI", 10.5F, FontStyle.Regular);
        public static Font ButtonFont => new("Segoe UI", 10.5F, FontStyle.Bold);

        public static void StylePrimaryButton(Button btn)
        {
            btn.BackColor = PrimaryColor;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleSecondaryButton(Button btn)
        {
            btn.BackColor = Color.FromArgb(241, 245, 249);
            btn.ForeColor = TextDark;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = BorderColor;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = ButtonFont;
            btn.Cursor = Cursors.Hand;
        }

        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = CardColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = BorderColor;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.EnableHeadersVisualStyles = false;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = SidebarColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = LabelFont;
            dgv.ColumnHeadersHeight = 38;

            dgv.DefaultCellStyle.BackColor = CardColor;
            dgv.DefaultCellStyle.ForeColor = TextDark;
            dgv.DefaultCellStyle.Font = InputFont;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = TextDark;
            dgv.RowTemplate.Height = 34;
        }
    }
}