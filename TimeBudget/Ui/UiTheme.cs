namespace TimeBudget.Ui;

internal static class UiTheme
{
    public static readonly Color Background = Color.FromArgb(238, 242, 247);
    public static readonly Color Surface = Color.White;
    public static readonly Color SurfaceAlt = Color.FromArgb(247, 249, 252);
    public static readonly Color Line = Color.FromArgb(220, 227, 236);
    public static readonly Color Text = Color.FromArgb(23, 32, 51);
    public static readonly Color Muted = Color.FromArgb(104, 117, 138);
    public static readonly Color Brand = Color.FromArgb(54, 95, 197);
    public static readonly Color BrandSoft = Color.FromArgb(233, 239, 255);
    public static readonly Color Auto = Color.FromArgb(77, 115, 213);
    public static readonly Color AutoSoft = Color.FromArgb(234, 240, 255);
    public static readonly Color Fixed = Color.FromArgb(237, 155, 37);
    public static readonly Color FixedSoft = Color.FromArgb(255, 243, 223);
    public static readonly Color Success = Color.FromArgb(34, 122, 80);
    public static readonly Color Warning = Color.FromArgb(184, 108, 0);

    public static readonly Font TitleFont = new("맑은 고딕", 17F, FontStyle.Bold);
    public static readonly Font HeadingFont = new("맑은 고딕", 11F, FontStyle.Bold);
    public static readonly Font BodyFont = new("맑은 고딕", 9F, FontStyle.Regular);
    public static readonly Font SmallFont = new("맑은 고딕", 8F, FontStyle.Regular);

    public static void StylePrimaryButton(Button button)
    {
        button.BackColor = Brand;
        button.ForeColor = Color.White;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Brand;
        button.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.Padding = new Padding(8, 2, 8, 2);
    }

    public static void StyleSecondaryButton(Button button)
    {
        button.BackColor = Surface;
        button.ForeColor = Text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = Line;
        button.Font = new Font("맑은 고딕", 9F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
        button.Padding = new Padding(8, 2, 8, 2);
    }

    public static void StyleTabButton(Button button, bool active)
    {
        button.BackColor = active ? BrandSoft : Surface;
        button.ForeColor = active ? Brand : Muted;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.Font = new Font("맑은 고딕", 9.5F, FontStyle.Bold);
        button.Cursor = Cursors.Hand;
    }

    public static void StyleGrid(DataGridView grid)
    {
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Line;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersDefaultCellStyle.BackColor = SurfaceAlt;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Muted;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("맑은 고딕", 8.5F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = SurfaceAlt;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Muted;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = BrandSoft;
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.RowHeadersVisible = false;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.ReadOnly = true;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
    }

    public static Label CreateSectionTitle(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            Font = HeadingFont,
            ForeColor = Text,
            Margin = new Padding(0, 0, 0, 8)
        };
    }

    public static Label CreateMutedLabel(string text)
    {
        return new Label
        {
            AutoSize = true,
            Text = text,
            Font = BodyFont,
            ForeColor = Muted
        };
    }

    public static void EnableDateTimePickerMouseWheel(Control root)
    {
        if (root is DateTimePicker picker)
        {
            picker.MouseWheel -= DateTimePicker_MouseWheel;
            picker.MouseWheel += DateTimePicker_MouseWheel;
        }

        foreach (Control child in root.Controls)
        {
            EnableDateTimePickerMouseWheel(child);
        }
    }

    private static void DateTimePicker_MouseWheel(object? sender, MouseEventArgs e)
    {
        if (sender is not DateTimePicker picker || e.Delta == 0)
        {
            return;
        }

        int notches = e.Delta / SystemInformation.MouseWheelScrollDelta;
        if (notches == 0)
        {
            return;
        }

        long stepTicks = IsTimeOnlyPicker(picker)
            ? TimeSpan.FromMinutes(30).Ticks
            : TimeSpan.FromDays(1).Ticks;

        picker.Value = AddWithClamp(
            picker.Value,
            picker.MinDate,
            picker.MaxDate,
            stepTicks,
            notches);

        if (e is HandledMouseEventArgs handledEventArgs)
        {
            handledEventArgs.Handled = true;
        }
    }

    private static bool IsTimeOnlyPicker(DateTimePicker picker)
    {
        if (picker.Format == DateTimePickerFormat.Time)
        {
            return true;
        }

        if (picker.Format != DateTimePickerFormat.Custom)
        {
            return false;
        }

        string format = picker.CustomFormat ?? string.Empty;
        bool containsTime = format.IndexOfAny(new[] { 'H', 'h', 'm', 's', 't' }) >= 0;
        bool containsDate = format.IndexOfAny(new[] { 'y', 'M', 'd' }) >= 0;

        return containsTime && !containsDate;
    }

    private static DateTime AddWithClamp(
        DateTime value,
        DateTime minimum,
        DateTime maximum,
        long stepTicks,
        int notches)
    {
        long currentTicks = value.Ticks;

        if (notches > 0)
        {
            long remainingTicks = maximum.Ticks - currentTicks;
            if ((long)notches > remainingTicks / stepTicks)
            {
                return maximum;
            }

            return value.AddTicks(stepTicks * notches);
        }

        long backwardNotches = -(long)notches;
        long availableTicks = currentTicks - minimum.Ticks;
        if (backwardNotches > availableTicks / stepTicks)
        {
            return minimum;
        }

        return value.AddTicks(-stepTicks * backwardNotches);
    }
}
