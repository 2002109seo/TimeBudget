using System.Globalization;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class ExcludedDatesForm : Form
{
    private readonly HashSet<DateTime> selectedDates = new();
    private readonly List<Button> dayButtons = new();
    private DateTime displayedMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime? selectionStart;
    private DateTime? selectionEnd;
    private bool updatingMonthSelectors;

    public ExcludedDatesForm()
        : this(Array.Empty<DateTime>())
    {
    }

    public ExcludedDatesForm(IEnumerable<DateTime> initialDates)
    {
        InitializeComponent();
        InitializeMonthSelectors();
        BuildCalendarGrid();

        foreach (DateTime date in initialDates)
        {
            selectedDates.Add(date.Date);
        }

        RefreshSelectedDates();
        UpdateSelectionHint();
        RenderCalendar();
    }

    public IReadOnlyList<DateTime> SelectedDates => selectedDates.OrderBy(date => date).ToArray();

    private void InitializeMonthSelectors()
    {
        updatingMonthSelectors = true;

        int currentYear = DateTime.Today.Year;
        for (int year = currentYear - 10; year <= currentYear + 15; year++)
        {
            cmbYear.Items.Add(year);
        }

        for (int month = 1; month <= 12; month++)
        {
            cmbMonth.Items.Add($"{month}월");
        }

        SyncMonthSelectors();
        updatingMonthSelectors = false;
    }

    private void BuildCalendarGrid()
    {
        string[] weekdays = { "일", "월", "화", "수", "목", "금", "토" };
        for (int column = 0; column < weekdays.Length; column++)
        {
            Label weekdayLabel = new()
            {
                BackColor = UiTheme.SurfaceAlt,
                Dock = DockStyle.Fill,
                Font = UiTheme.SmallFont,
                ForeColor = column switch
                {
                    0 => UiTheme.Fixed,
                    6 => UiTheme.Auto,
                    _ => UiTheme.Muted
                },
                Margin = new Padding(2),
                Text = weekdays[column],
                TextAlign = ContentAlignment.MiddleCenter
            };
            calendarGrid.Controls.Add(weekdayLabel, column, 0);
        }

        for (int index = 0; index < 42; index++)
        {
            Button dayButton = new()
            {
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                Font = UiTheme.BodyFont,
                Margin = new Padding(2),
                Padding = new Padding(0),
                TabStop = false,
                UseVisualStyleBackColor = false
            };
            dayButton.Click += DayButton_Click;
            dayButtons.Add(dayButton);
            calendarGrid.Controls.Add(dayButton, index % 7, (index / 7) + 1);
        }
    }

    private void RenderCalendar()
    {
        DateTime firstOfMonth = new(displayedMonth.Year, displayedMonth.Month, 1);
        DateTime firstCellDate = firstOfMonth.AddDays(-(int)firstOfMonth.DayOfWeek);

        for (int index = 0; index < dayButtons.Count; index++)
        {
            DateTime date = firstCellDate.AddDays(index).Date;
            Button button = dayButtons[index];
            button.Tag = date;
            button.Text = date.Day.ToString(CultureInfo.InvariantCulture);
            StyleDayButton(button, date);
        }
    }

    private void StyleDayButton(Button button, DateTime date)
    {
        bool isCurrentMonth = date.Month == displayedMonth.Month && date.Year == displayedMonth.Year;
        bool isAdded = selectedDates.Contains(date);
        DateTime? rangeFirst = selectionStart;
        DateTime? rangeLast = selectionEnd ?? selectionStart;

        if (rangeFirst.HasValue && rangeLast.HasValue && rangeFirst > rangeLast)
        {
            (rangeFirst, rangeLast) = (rangeLast, rangeFirst);
        }

        bool isInCurrentRange = rangeFirst.HasValue
            && rangeLast.HasValue
            && date >= rangeFirst.Value
            && date <= rangeLast.Value;
        bool isRangeEdge = isInCurrentRange
            && (date == rangeFirst || date == rangeLast);

        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.BorderColor = UiTheme.Line;
        button.FlatAppearance.MouseDownBackColor = UiTheme.BrandSoft;
        button.FlatAppearance.MouseOverBackColor = UiTheme.BrandSoft;
        button.BackColor = isCurrentMonth ? UiTheme.Surface : UiTheme.SurfaceAlt;
        button.ForeColor = isCurrentMonth
            ? date.DayOfWeek switch
            {
                DayOfWeek.Sunday => UiTheme.Fixed,
                DayOfWeek.Saturday => UiTheme.Auto,
                _ => UiTheme.Text
            }
            : UiTheme.Muted;

        if (isAdded)
        {
            button.BackColor = UiTheme.AutoSoft;
            button.ForeColor = UiTheme.Auto;
            button.FlatAppearance.BorderColor = UiTheme.Auto;
            button.FlatAppearance.BorderSize = 2;
        }

        if (isInCurrentRange)
        {
            button.BackColor = isRangeEdge ? UiTheme.Brand : UiTheme.BrandSoft;
            button.ForeColor = isRangeEdge ? Color.White : UiTheme.Brand;
            button.FlatAppearance.BorderColor = UiTheme.Brand;
            button.FlatAppearance.BorderSize = isRangeEdge ? 3 : 2;
        }
        else if (date == DateTime.Today)
        {
            button.FlatAppearance.BorderColor = UiTheme.Brand;
            button.FlatAppearance.BorderSize = 2;
        }
    }

    private void DayButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button { Tag: DateTime date })
        {
            return;
        }

        if (date.Month != displayedMonth.Month || date.Year != displayedMonth.Year)
        {
            displayedMonth = new DateTime(date.Year, date.Month, 1);
            SyncMonthSelectors();
        }

        if (!selectionStart.HasValue || selectionEnd.HasValue)
        {
            selectionStart = date.Date;
            selectionEnd = null;
        }
        else
        {
            selectionEnd = date.Date;
            if (selectionEnd < selectionStart)
            {
                (selectionStart, selectionEnd) = (selectionEnd, selectionStart);
            }
        }

        UpdateSelectionHint();
        RenderCalendar();
    }

    private void BtnPreviousMonth_Click(object? sender, EventArgs e)
    {
        ChangeDisplayedMonth(displayedMonth.AddMonths(-1));
    }

    private void BtnNextMonth_Click(object? sender, EventArgs e)
    {
        ChangeDisplayedMonth(displayedMonth.AddMonths(1));
    }

    private void BtnToday_Click(object? sender, EventArgs e)
    {
        displayedMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        selectionStart = DateTime.Today;
        selectionEnd = null;
        SyncMonthSelectors();
        UpdateSelectionHint();
        RenderCalendar();
    }

    private void MonthSelector_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (updatingMonthSelectors
            || cmbYear.SelectedItem is not int year
            || cmbMonth.SelectedIndex < 0)
        {
            return;
        }

        ChangeDisplayedMonth(new DateTime(year, cmbMonth.SelectedIndex + 1, 1), false);
    }

    private void ChangeDisplayedMonth(DateTime month, bool syncSelectors = true)
    {
        displayedMonth = new DateTime(month.Year, month.Month, 1);
        if (syncSelectors)
        {
            SyncMonthSelectors();
        }

        RenderCalendar();
    }

    private void SyncMonthSelectors()
    {
        updatingMonthSelectors = true;

        if (!cmbYear.Items.Contains(displayedMonth.Year))
        {
            cmbYear.Items.Add(displayedMonth.Year);
        }

        cmbYear.SelectedItem = displayedMonth.Year;
        cmbMonth.SelectedIndex = displayedMonth.Month - 1;
        updatingMonthSelectors = false;
    }

    private void BtnAddSelection_Click(object? sender, EventArgs e)
    {
        if (!selectionStart.HasValue)
        {
            return;
        }

        DateTime date = selectionStart.Value.Date;
        DateTime end = (selectionEnd ?? selectionStart).Value.Date;
        while (date <= end)
        {
            selectedDates.Add(date);
            date = date.AddDays(1);
        }

        selectionStart = null;
        selectionEnd = null;
        RefreshSelectedDates();
        UpdateSelectionHint();
    }

    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        DateTime[] datesToRemove = listSelectedDates.SelectedItems
            .Cast<DateTime>()
            .ToArray();

        foreach (DateTime date in datesToRemove)
        {
            selectedDates.Remove(date.Date);
        }

        RefreshSelectedDates();
    }

    private void BtnClear_Click(object? sender, EventArgs e)
    {
        selectedDates.Clear();
        selectionStart = null;
        selectionEnd = null;
        RefreshSelectedDates();
        UpdateSelectionHint();
    }

    private void ListSelectedDates_Format(object? sender, ListControlConvertEventArgs e)
    {
        if (e.ListItem is DateTime date)
        {
            e.Value = date.ToString("yyyy년 M월 d일 (ddd)", CultureInfo.GetCultureInfo("ko-KR"));
        }
    }

    private void UpdateSelectionHint()
    {
        CultureInfo culture = CultureInfo.GetCultureInfo("ko-KR");
        if (!selectionStart.HasValue)
        {
            lblSelectionHint.Text = "날짜를 클릭하세요. 두 번째 날짜를 클릭하면 기간으로 선택됩니다.";
            btnAddSelection.Enabled = false;
            return;
        }

        btnAddSelection.Enabled = true;
        if (!selectionEnd.HasValue)
        {
            lblSelectionHint.Text = selectionStart.Value.ToString(
                "yyyy년 M월 d일 선택 · 한 날짜만 추가하거나 끝 날짜를 클릭하세요.",
                culture);
            return;
        }

        int dayCount = (selectionEnd.Value - selectionStart.Value).Days + 1;
        lblSelectionHint.Text = $"{selectionStart:yyyy.MM.dd} ~ {selectionEnd:yyyy.MM.dd} · {dayCount}일 선택";
    }

    private void RefreshSelectedDates()
    {
        listSelectedDates.BeginUpdate();
        listSelectedDates.Items.Clear();
        foreach (DateTime date in selectedDates.OrderBy(date => date))
        {
            listSelectedDates.Items.Add(date);
        }

        listSelectedDates.EndUpdate();
        lblSelectedCount.Text = $"총 {selectedDates.Count}일";
        btnRemove.Enabled = listSelectedDates.SelectedItems.Count > 0;
        btnClear.Enabled = selectedDates.Count > 0;
        lblEmpty.Visible = selectedDates.Count == 0;
        if (lblEmpty.Visible)
        {
            lblEmpty.BringToFront();
        }

        RenderCalendar();
    }

    private void ListSelectedDates_SelectedIndexChanged(object? sender, EventArgs e)
    {
        btnRemove.Enabled = listSelectedDates.SelectedItems.Count > 0;
    }
}
