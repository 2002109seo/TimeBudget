using TimeBudget.Dtos;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class MainForm : Form
{
    private readonly CalendarService? calendarService;
    private readonly DailyAllocationService? dailyAllocationService;
    private readonly AvailabilityService? availabilityService;
    private readonly ScheduleService? scheduleService;
    private readonly FixedScheduleService? fixedScheduleService;
    private readonly CategoryService? categoryService;
    private readonly ScheduleAllocationService? scheduleAllocationService;
    private readonly Dictionary<DateTime, List<CalendarEntry>> calendarEntriesByDate = new();

    private Panel homePagePanel = null!;
    private Panel schedulesPagePanel = null!;
    private Panel allocationPagePanel = null!;

    private SelectedDayScheduleControl selectedDayScheduleControl = null!;
    private ScheduleManagementControl? scheduleManagementControl;
    private AutoAllocationControl? autoAllocationControl;
    private TableLayoutPanel calendarGrid = null!;
    private Label calendarMonthLabel = null!;
    private ComboBox calendarYearComboBox = null!;
    private ComboBox calendarMonthComboBox = null!;

    private Label todayScheduleValueLabel = null!;
    private Label todayScheduleHintLabel = null!;
    private Label weeklyAllocationValueLabel = null!;
    private Label weeklyAllocationHintLabel = null!;
    private Label overdueScheduleValueLabel = null!;
    private Label overdueScheduleHintLabel = null!;
    private Label availableTimeValueLabel = null!;
    private Label availableTimeHintLabel = null!;

    private Button recalculateButton = null!;
    private Button automaticAllocationButton = null!;

    // 아래 필드는 화면에서 더 이상 사용하지 않는 기존 일정관리 시안 메서드 전용입니다.
    // 최종 병합 때 시안 메서드를 삭제하면 함께 제거할 수 있습니다.
    private DataGridView automaticSchedulesGrid = null!;
    private DataGridView fixedSchedulesGrid = null!;
    private DataGridView? selectedScheduleGrid;
    private Button editScheduleButton = null!;
    private Button deleteScheduleButton = null!;

    private bool todayScheduleDisplayed;
    private bool updatingCalendarSelectors;
    private DateTime lastObservedToday = DateTime.Today;
    private System.Windows.Forms.Timer todayRefreshTimer = null!;
    private DateTime displayedMonth = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    private DateTime selectedCalendarDate = DateTime.Today;

    public MainForm()
        : this(
            calendarService: null,
            dailyAllocationService: null,
            availabilityService: null,
            scheduleService: null,
            fixedScheduleService: null,
            categoryService: null,
            scheduleAllocationService: null)
    {
    }

    /// <summary>기존 CalendarService 전용 호출 코드와의 호환을 위한 생성자입니다.</summary>
    public MainForm(CalendarService? calendarService)
        : this(
            calendarService,
            dailyAllocationService: null,
            availabilityService: null,
            scheduleService: null,
            fixedScheduleService: null,
            categoryService: null,
            scheduleAllocationService: null)
    {
    }

    /// <summary>
    /// 달력 조회, 자동일정 결과 처리, 가용시간 설정에 필요한 Service를 전달받습니다.
    /// </summary>
    public MainForm(
        CalendarService? calendarService,
        DailyAllocationService? dailyAllocationService,
        AvailabilityService? availabilityService)
        : this(
            calendarService,
            dailyAllocationService,
            availabilityService,
            scheduleService: null,
            fixedScheduleService: null,
            categoryService: null,
            scheduleAllocationService: null)
    {
    }

    /// <summary>
    /// MainForm과 하위 Control이 사용하는 Service를 한곳에서 전달받습니다.
    /// </summary>
    public MainForm(
        CalendarService? calendarService,
        DailyAllocationService? dailyAllocationService,
        AvailabilityService? availabilityService,
        ScheduleAllocationService? scheduleAllocationService)
        : this(
            calendarService,
            dailyAllocationService,
            availabilityService,
            scheduleService: null,
            fixedScheduleService: null,
            categoryService: null,
            scheduleAllocationService: scheduleAllocationService)
    {
    }

    /// <summary>
    /// MainForm과 병합된 하위 Form·Control이 사용하는 Service를 한곳에서 전달받습니다.
    /// </summary>
    public MainForm(
        CalendarService? calendarService,
        DailyAllocationService? dailyAllocationService,
        AvailabilityService? availabilityService,
        ScheduleService? scheduleService,
        FixedScheduleService? fixedScheduleService,
        CategoryService? categoryService,
        ScheduleAllocationService? scheduleAllocationService)
    {
        this.calendarService = calendarService;
        this.dailyAllocationService = dailyAllocationService;
        this.availabilityService = availabilityService;
        this.scheduleService = scheduleService;
        this.fixedScheduleService = fixedScheduleService;
        this.categoryService = categoryService;
        this.scheduleAllocationService = scheduleAllocationService;

        InitializeComponent();
        currentDateLabel.Text = $"{DateTime.Today:yyyy년 M월 d일} {GetKoreanDayName(DateTime.Today.DayOfWeek)}요일";
        BuildPages();
        ShowPage(homePagePanel, homeTabButton);
        UpdateCalendarSelection();

        // 앱을 자정 넘겨 켜 두어도 오늘 표시와 상단 날짜가 이전 날짜에 머물지 않게 확인합니다.
        todayRefreshTimer = new System.Windows.Forms.Timer(components!)
        {
            Interval = 60_000
        };
        todayRefreshTimer.Tick += TodayRefreshTimer_Tick;
        todayRefreshTimer.Start();
    }

    private void BuildPages()
    {
        homePagePanel = BuildHomePage();
        schedulesPagePanel = BuildSchedulesPage();
        allocationPagePanel = BuildAllocationPage();

        contentHostPanel.Controls.Add(allocationPagePanel);
        contentHostPanel.Controls.Add(schedulesPagePanel);
        contentHostPanel.Controls.Add(homePagePanel);
    }

    private Panel BuildHomePage()
    {
        var page = CreatePagePanel("homePagePanel");
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        TableLayoutPanel summary = BuildHomeSummaryStrip();

        var body = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var calendarCard = BuildCalendarCard();
        calendarCard.Margin = new Padding(0, 0, 10, 0);
        selectedDayScheduleControl = new SelectedDayScheduleControl(
            calendarService,
            dailyAllocationService)
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 0, 0, 0)
        };
        selectedDayScheduleControl.DataChanged +=
            SelectedDayScheduleControl_DataChanged;
        selectedDayScheduleControl.ScheduleManagementRequested +=
            SelectedDayScheduleControl_ScheduleManagementRequested;
        selectedDayScheduleControl.ScheduleAddRequested +=
            SelectedDayScheduleControl_ScheduleAddRequested;
        selectedDayScheduleControl.AutomaticRecalculationRequestedAsync =
            RecalculateAndSaveAutomaticallyAsync;

        body.Controls.Add(calendarCard, 0, 0);
        body.Controls.Add(selectedDayScheduleControl, 1, 0);

        layout.Controls.Add(summary, 0, 0);
        layout.Controls.Add(body, 0, 1);
        page.Controls.Add(layout);
        return page;
    }

    private TableLayoutPanel BuildHomeSummaryStrip()
    {
        TableLayoutPanel strip = new()
        {
            BackColor = UiTheme.Background,
            ColumnCount = 4,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 14),
            RowCount = 1
        };
        strip.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        for (int index = 0; index < 4; index++)
        {
            strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }

        Panel todayCard = CreateSummaryCard(
            "오늘 일정",
            "0개",
            "조회 전",
            UiTheme.Brand,
            out todayScheduleValueLabel,
            out todayScheduleHintLabel);
        Panel weekCard = CreateSummaryCard(
            "이번 주 배정",
            "0시간",
            "조회 전",
            UiTheme.Auto,
            out weeklyAllocationValueLabel,
            out weeklyAllocationHintLabel);
        Panel overdueCard = CreateSummaryCard(
            "마감일 초과",
            "0개",
            "미완료 일정",
            UiTheme.Fixed,
            out overdueScheduleValueLabel,
            out overdueScheduleHintLabel);
        Panel availableCard = CreateSummaryCard(
            "설정 가용시간",
            "0시간",
            "오늘 기준",
            UiTheme.Success,
            out availableTimeValueLabel,
            out availableTimeHintLabel);

        Panel[] cards = { todayCard, weekCard, overdueCard, availableCard };
        for (int index = 0; index < cards.Length; index++)
        {
            cards[index].Margin = new Padding(
                index == 0 ? 0 : 7,
                0,
                index == cards.Length - 1 ? 0 : 7,
                0);
            strip.Controls.Add(cards[index], index, 0);
        }

        return strip;
    }

    private Control BuildCalendarCard()
    {
        var card = CreateCard();
        card.Padding = new Padding(18);

        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var heading = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        heading.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        calendarMonthLabel = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Text = "달력",
            TextAlign = ContentAlignment.MiddleLeft
        };
        var selectorPanel = new FlowLayoutPanel
        {
            Anchor = AnchorStyles.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0),
            WrapContents = false
        };
        var previousMonthButton = CreateCalendarNavigationButton("‹");
        previousMonthButton.AccessibleName = "이전 달";
        previousMonthButton.Click += PreviousMonthButton_Click;

        calendarYearComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = UiTheme.SmallFont,
            Margin = new Padding(6, 4, 3, 0),
            Width = 76
        };
        for (var year = 2020; year <= 2035; year++)
        {
            calendarYearComboBox.Items.Add(year);
        }
        calendarYearComboBox.SelectedItem = displayedMonth.Year;

        calendarMonthComboBox = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Font = UiTheme.SmallFont,
            Margin = new Padding(3, 4, 6, 0),
            Width = 60
        };
        for (var month = 1; month <= 12; month++)
        {
            calendarMonthComboBox.Items.Add($"{month}월");
        }
        calendarMonthComboBox.SelectedIndex = displayedMonth.Month - 1;

        var nextMonthButton = CreateCalendarNavigationButton("›");
        nextMonthButton.AccessibleName = "다음 달";
        nextMonthButton.Click += NextMonthButton_Click;
        var legendLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(12, 9, 0, 0),
            Text = "빨간 글씨: 공휴일  ·  반투명 막대: 자동 일정  ·  점: 고정 일정"
        };
        selectorPanel.Controls.Add(previousMonthButton);
        selectorPanel.Controls.Add(calendarYearComboBox);
        selectorPanel.Controls.Add(calendarMonthComboBox);
        selectorPanel.Controls.Add(nextMonthButton);
        selectorPanel.Controls.Add(legendLabel);
        calendarYearComboBox.SelectedIndexChanged += CalendarSelector_SelectedIndexChanged;
        calendarMonthComboBox.SelectedIndexChanged += CalendarSelector_SelectedIndexChanged;
        heading.Controls.Add(calendarMonthLabel, 0, 0);
        heading.Controls.Add(selectorPanel, 1, 0);

        var weekHeader = new TableLayoutPanel
        {
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        for (var column = 0; column < 7; column++)
        {
            weekHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
        }

        var weekNames = new[] { "일", "월", "화", "수", "목", "금", "토" };
        for (var column = 0; column < weekNames.Length; column++)
        {
            var dayName = new Label
            {
                Dock = DockStyle.Fill,
                Font = UiTheme.SmallFont,
                ForeColor = column == 0
                    ? Color.FromArgb(196, 72, 72)
                    : column == 6 ? UiTheme.Brand : UiTheme.Muted,
                Text = weekNames[column],
                TextAlign = ContentAlignment.MiddleCenter
            };
            weekHeader.Controls.Add(dayName, column, 0);
        }

        calendarGrid = new TableLayoutPanel
        {
            BackColor = UiTheme.Line,
            CellBorderStyle = TableLayoutPanelCellBorderStyle.None,
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 6
        };
        for (var column = 0; column < 7; column++)
        {
            calendarGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
        }

        for (var row = 0; row < 6; row++)
        {
            calendarGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6F));
        }

        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(weekHeader, 0, 1);
        layout.Controls.Add(calendarGrid, 0, 2);
        card.Controls.Add(layout);
        RenderCalendar();
        return card;
    }

    private static Button CreateCalendarNavigationButton(string text)
    {
        var button = new Button
        {
            BackColor = UiTheme.Surface,
            Cursor = Cursors.Hand,
            FlatStyle = FlatStyle.Flat,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(2),
            Size = new Size(34, 32),
            Text = text,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderColor = UiTheme.Line;
        button.FlatAppearance.BorderSize = 1;
        return button;
    }

    private void RenderCalendar()
    {
        calendarGrid.SuspendLayout();
        var previousDayButtons = calendarGrid.Controls.Cast<Control>().ToArray();
        calendarGrid.Controls.Clear();
        foreach (var previousDayButton in previousDayButtons)
        {
            previousDayButton.Dispose();
        }

        calendarMonthLabel.Text = $"{displayedMonth:yyyy년 M월}";
        SyncCalendarSelectors();

        var firstDay = new DateTime(displayedMonth.Year, displayedMonth.Month, 1);
        var firstVisibleDate = firstDay.AddDays(-(int)firstDay.DayOfWeek);
        for (var index = 0; index < 42; index++)
        {
            var date = firstVisibleDate.AddDays(index);
            var isCurrentMonth = date.Year == displayedMonth.Year && date.Month == displayedMonth.Month;
            calendarGrid.Controls.Add(CreateCalendarDayButton(date, isCurrentMonth), index % 7, index / 7);
        }

        calendarGrid.ResumeLayout();
    }

    private Button CreateCalendarDayButton(DateTime date, bool isCurrentMonth)
    {
        string? holidayName = KoreanHolidayProvider.GetHolidayName(date);
        var button = new CalendarDayButton(date, isCurrentMonth, holidayName)
        {
            IsSelected = date.Date == selectedCalendarDate.Date,
            Tag = date
        };
        button.AccessibleName = string.IsNullOrWhiteSpace(holidayName)
            ? $"{date:yyyy년 M월 d일}"
            : $"{date:yyyy년 M월 d일}, {holidayName}";

        IReadOnlyList<CalendarEntry> entries =
            calendarEntriesByDate.TryGetValue(date.Date, out List<CalendarEntry>? dateEntries)
                ? dateEntries
                : Array.Empty<CalendarEntry>();
        button.SetEntries(entries);

        button.Click += CalendarDayButton_Click;
        button.MouseDown += CalendarDayButton_MouseDown;
        calendarToolTip.SetToolTip(
            button,
            GetCalendarToolTip(date, holidayName, entries));
        return button;
    }

    private void UpdateCalendarSelection()
    {
        foreach (var button in calendarGrid.Controls.OfType<CalendarDayButton>())
        {
            button.IsSelected = button.Date.Date == selectedCalendarDate.Date;
        }
    }

    private void SyncCalendarSelectors()
    {
        updatingCalendarSelectors = true;
        if (!calendarYearComboBox.Items.Contains(displayedMonth.Year))
        {
            calendarYearComboBox.Items.Add(displayedMonth.Year);
        }

        calendarYearComboBox.SelectedItem = displayedMonth.Year;
        calendarMonthComboBox.SelectedIndex = displayedMonth.Month - 1;
        updatingCalendarSelectors = false;
    }

    private async Task ChangeDisplayedMonthAsync(DateTime month)
    {
        displayedMonth = new DateTime(month.Year, month.Month, 1);
        selectedCalendarDate = displayedMonth;
        RenderCalendar();
        await selectedDayScheduleControl.LoadDateAsync(selectedCalendarDate);
        await RefreshCalendarEntriesAsync();
    }

    private static string GetCalendarToolTip(
        DateTime date,
        string? holidayName,
        IReadOnlyList<CalendarEntry> entries)
    {
        string heading = $"{date:yyyy년 M월 d일} 일정";
        List<string> lines = new() { heading };
        if (!string.IsNullOrWhiteSpace(holidayName))
        {
            lines.Add($"공휴일 · {holidayName}");
        }

        if (entries.Count == 0)
        {
            lines.Add("등록된 일정이 없습니다.");
            return string.Join(Environment.NewLine, lines);
        }

        foreach (CalendarEntry entry in entries.Take(5))
        {
            string kind = entry.IsFixedSchedule ? "고정" : "자동";
            lines.Add(
                $"{entry.StartTime:hh\\:mm} [{kind}] {entry.Title}");

            if (!string.IsNullOrWhiteSpace(entry.Memo))
            {
                lines.Add($"  {entry.Memo.Trim()}");
            }
        }

        if (entries.Count > 5)
        {
            lines.Add($"외 {entries.Count - 5}개 일정");
        }

        return string.Join(Environment.NewLine, lines);
    }

    private Panel BuildSchedulesPage()
    {
        Panel page = CreatePagePanel("schedulesPagePanel");

        if (scheduleService is null
            || fixedScheduleService is null
            || categoryService is null)
        {
            Panel unavailableCard = CreateCard();
            unavailableCard.Padding = new Padding(24);
            unavailableCard.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Font = UiTheme.BodyFont,
                ForeColor = UiTheme.Muted,
                Text = "일정 관리 Service가 연결되지 않았습니다.\r\ndbsettings.json과 DB 연결을 확인해 주세요.",
                TextAlign = ContentAlignment.MiddleCenter
            });
            page.Controls.Add(unavailableCard);
            return page;
        }

        scheduleManagementControl = new ScheduleManagementControl(
            scheduleService,
            fixedScheduleService,
            categoryService)
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        scheduleManagementControl.SetInitialDate(selectedCalendarDate);
        scheduleManagementControl.DataChanged +=
            ScheduleManagementControl_DataChanged;

        page.Controls.Add(scheduleManagementControl);
        return page;
    }

    // 1차 통합 전 화면 시안입니다. 실행 경로에서는 사용하지 않습니다.
    private Panel BuildLegacySchedulesPage()
    {
        var page = CreatePagePanel("schedulesPagePanel");
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 3
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        var actionCard = CreateCard();
        actionCard.Margin = new Padding(0, 0, 0, 14);
        actionCard.Padding = new Padding(18, 12, 18, 12);
        var actionLayout = new TableLayoutPanel
        {
            ColumnCount = 5,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        actionLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
        actionLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var headingPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "일정 관리"
        };
        var subtitleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 26),
            Text = "자동 일정과 고정 일정을 한곳에서 확인합니다"
        };
        headingPanel.Controls.Add(titleLabel);
        headingPanel.Controls.Add(subtitleLabel);

        var searchTextBox = new TextBox
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            BackColor = UiTheme.SurfaceAlt,
            BorderStyle = BorderStyle.FixedSingle,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(8, 0, 12, 0),
            PlaceholderText = "일정 이름 검색",
            Size = new Size(260, 31)
        };
        var addScheduleButton = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 1, 0, 1),
            Text = "+  일정 추가",
            UseVisualStyleBackColor = false
        };
        UiTheme.StylePrimaryButton(addScheduleButton);
        addScheduleButton.Click += AddScheduleButton_Click;
        editScheduleButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(8, 1, 0, 1),
            Text = "일정 수정",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(editScheduleButton);
        deleteScheduleButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(8, 1, 0, 1),
            Text = "일정 삭제",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(deleteScheduleButton);
        deleteScheduleButton.ForeColor = Color.FromArgb(184, 57, 57);
        deleteScheduleButton.FlatAppearance.BorderColor = Color.FromArgb(235, 190, 190);

        actionLayout.Controls.Add(headingPanel, 0, 0);
        actionLayout.Controls.Add(searchTextBox, 1, 0);
        actionLayout.Controls.Add(addScheduleButton, 2, 0);
        actionLayout.Controls.Add(editScheduleButton, 3, 0);
        actionLayout.Controls.Add(deleteScheduleButton, 4, 0);
        actionCard.Controls.Add(actionLayout);

        automaticSchedulesGrid = CreateScheduleGrid(
            new[] { "일정명", "카테고리", "시작일", "마감일", "예상 시간", "우선순위", "상태" },
            Array.Empty<string[]>());
        fixedSchedulesGrid = CreateScheduleGrid(
            new[] { "일정명", "날짜", "시간", "카테고리", "상태" },
            Array.Empty<string[]>());
        ConfigureScheduleSelectionGrid(automaticSchedulesGrid);
        ConfigureScheduleSelectionGrid(fixedSchedulesGrid);
        var automaticSection = CreateGridSection(
            "자동 일정",
            "마감일과 예상 작업시간을 기준으로 빈 시간에 배치되는 일정",
            UiTheme.Auto,
            automaticSchedulesGrid);
        automaticSection.Margin = new Padding(0, 0, 0, 7);
        var fixedSection = CreateGridSection(
            "고정 일정",
            "회의나 약속처럼 날짜와 시간이 정해져 이동할 수 없는 일정",
            UiTheme.Fixed,
            fixedSchedulesGrid);
        fixedSection.Margin = new Padding(0, 7, 0, 0);

        layout.Controls.Add(actionCard, 0, 0);
        layout.Controls.Add(automaticSection, 0, 1);
        layout.Controls.Add(fixedSection, 0, 2);
        page.Controls.Add(layout);
        return page;
    }

    private Panel BuildAllocationPage()
    {
        Panel page = CreatePagePanel("allocationPagePanel");

        if (scheduleAllocationService is null)
        {
            Panel unavailableCard = CreateCard();
            unavailableCard.Padding = new Padding(24);
            unavailableCard.Controls.Add(new Label
            {
                Dock = DockStyle.Fill,
                Font = UiTheme.BodyFont,
                ForeColor = UiTheme.Muted,
                Text = "자동배치 Service가 연결되지 않았습니다.\r\ndbsettings.json과 DB 연결을 확인해 주세요.",
                TextAlign = ContentAlignment.MiddleCenter
            });
            page.Controls.Add(unavailableCard);
            return page;
        }

        autoAllocationControl = new AutoAllocationControl(
            scheduleAllocationService)
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        autoAllocationControl.DataChanged +=
            AutoAllocationControl_DataChanged;

        page.Controls.Add(autoAllocationControl);
        return page;
    }

    // 미리보기 모달 연결 전 화면 시안입니다. 실행 경로에서는 사용하지 않습니다.
    private Panel BuildLegacyAllocationPage()
    {
        var page = CreatePagePanel("allocationPagePanel");
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 4
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var headingCard = CreateCard();
        headingCard.Margin = new Padding(0, 0, 0, 12);
        headingCard.Padding = new Padding(18, 11, 18, 11);
        var headingLayout = new TableLayoutPanel
        {
            ColumnCount = 3,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160F));
        headingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 168F));
        headingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        var textPanel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(0, 0),
            Text = "자동 배치"
        };
        var subtitleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(1, 27),
            Text = "고정 일정은 유지하고 자동 일정을 가용시간에 나누어 보여 줍니다"
        };
        textPanel.Controls.Add(titleLabel);
        textPanel.Controls.Add(subtitleLabel);
        recalculateButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(0, 1, 8, 1),
            Text = "미리보기 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StyleSecondaryButton(recalculateButton);
        automaticAllocationButton = new Button
        {
            Dock = DockStyle.Fill,
            Enabled = false,
            Margin = new Padding(0, 1, 0, 1),
            Text = "자동배치 계산",
            UseVisualStyleBackColor = false
        };
        UiTheme.StylePrimaryButton(automaticAllocationButton);
        headingLayout.Controls.Add(textPanel, 0, 0);
        headingLayout.Controls.Add(recalculateButton, 1, 0);
        headingLayout.Controls.Add(automaticAllocationButton, 2, 0);
        headingCard.Controls.Add(headingLayout);

        var flowCard = CreateCard();
        flowCard.Margin = new Padding(0, 0, 0, 12);
        flowCard.Padding = new Padding(12);
        var flowLayout = new TableLayoutPanel
        {
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 28F));
        flowLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        flowLayout.Controls.Add(CreateFlowStep("1  가용시간 확인", UiTheme.SurfaceAlt, UiTheme.Text), 0, 0);
        flowLayout.Controls.Add(CreateFlowArrow(), 1, 0);
        flowLayout.Controls.Add(CreateFlowStep("2  고정 일정 제외", UiTheme.FixedSoft, UiTheme.Warning), 2, 0);
        flowLayout.Controls.Add(CreateFlowArrow(), 3, 0);
        flowLayout.Controls.Add(CreateFlowStep("3  자동 일정 배치", UiTheme.AutoSoft, UiTheme.Auto), 4, 0);
        flowLayout.Controls.Add(CreateFlowArrow(), 5, 0);
        flowLayout.Controls.Add(CreateFlowStep("4  결과 미리보기", UiTheme.BrandSoft, UiTheme.Brand), 6, 0);
        flowCard.Controls.Add(flowLayout);

        var summary = CreateSummaryStrip(new[]
        {
            ("배치 완료", "0시간", "배정 데이터 연결 전", UiTheme.Auto),
            ("고정 일정", "0시간", "일정 데이터 연결 전", UiTheme.Fixed),
            ("미배치 시간", "0시간", "배정 데이터 연결 전", UiTheme.Warning),
            ("마감 위험", "0개", "배정 데이터 연결 전", Color.FromArgb(196, 72, 72))
        });

        var previewGrid = CreateScheduleGrid(
            new[] { "날짜", "시간", "구분", "일정명", "배정 시간", "상태" },
            Array.Empty<string[]>());

        var previewSection = CreateGridSection(
            "날짜별 배치 결과",
            "배정 데이터가 연결되면 계산 결과가 표시됩니다",
            UiTheme.Brand,
            previewGrid);

        layout.Controls.Add(headingCard, 0, 0);
        layout.Controls.Add(flowCard, 0, 1);
        layout.Controls.Add(summary, 0, 2);
        layout.Controls.Add(previewSection, 0, 3);
        page.Controls.Add(layout);
        return page;
    }

    private static Panel CreatePagePanel(string name)
    {
        return new Panel
        {
            BackColor = UiTheme.Background,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Name = name,
            Visible = false
        };
    }

    private static Panel CreateCard()
    {
        return new Panel
        {
            BackColor = UiTheme.Surface,
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
    }

    private static TableLayoutPanel CreateSummaryStrip(
        (string Caption, string Value, string Hint, Color Accent)[] items)
    {
        var strip = new TableLayoutPanel
        {
            BackColor = UiTheme.Background,
            ColumnCount = items.Length,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Padding = new Padding(0, 0, 0, 14),
            RowCount = 1
        };
        strip.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        for (var index = 0; index < items.Length; index++)
        {
            strip.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / items.Length));
            var item = items[index];
            var card = CreateSummaryCard(item.Caption, item.Value, item.Hint, item.Accent);
            card.Margin = new Padding(index == 0 ? 0 : 7, 0, index == items.Length - 1 ? 0 : 7, 0);
            strip.Controls.Add(card, index, 0);
        }

        return strip;
    }

    private static Panel CreateSummaryCard(string caption, string value, string hint, Color accent)
    {
        return CreateSummaryCard(
            caption,
            value,
            hint,
            accent,
            out _,
            out _);
    }

    private static Panel CreateSummaryCard(
        string caption,
        string value,
        string hint,
        Color accent,
        out Label valueLabel,
        out Label hintLabel)
    {
        var card = CreateCard();
        card.Padding = new Padding(16, 11, 12, 8);

        var accentBar = new Panel
        {
            BackColor = accent,
            Dock = DockStyle.Left,
            Width = 4
        };
        var captionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(26, 10),
            Text = caption
        };
        Label createdValueLabel = new()
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(26, 32),
            Text = value
        };
        Label createdHintLabel = new()
        {
            AutoEllipsis = true,
            AutoSize = false,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(130, 31),
            Size = new Size(0, 24),
            Text = hint,
            TextAlign = ContentAlignment.MiddleRight
        };
        card.Controls.Add(createdHintLabel);
        card.Controls.Add(createdValueLabel);
        card.Controls.Add(captionLabel);
        card.Controls.Add(accentBar);
        void PositionHintLabel()
        {
            int left = createdValueLabel.Right + 12;
            int right = Math.Max(
                left,
                card.ClientSize.Width - card.Padding.Right);

            createdHintLabel.SetBounds(
                left,
                31,
                Math.Max(0, right - left),
                24);
        }

        card.Resize += (_, _) => PositionHintLabel();
        createdValueLabel.SizeChanged += (_, _) => PositionHintLabel();
        PositionHintLabel();

        valueLabel = createdValueLabel;
        hintLabel = createdHintLabel;
        return card;
    }

    private static DataGridView CreateScheduleGrid(string[] columns, string[][] rows)
    {
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0)
        };
        UiTheme.StyleGrid(grid);
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 35;

        for (var index = 0; index < columns.Length; index++)
        {
            grid.Columns.Add($"column{index}", columns[index]);
        }

        foreach (var row in rows)
        {
            grid.Rows.Add(row);
        }

        grid.ClearSelection();
        return grid;
    }

    private void ConfigureScheduleSelectionGrid(DataGridView grid)
    {
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.MultiSelect = false;
        grid.CellClick += ScheduleGrid_CellClick;
        grid.CellPainting += ScheduleGrid_CellPainting;
        grid.SelectionChanged += ScheduleGrid_SelectionChanged;
        grid.ClearSelection();
        grid.CurrentCell = null;
    }

    private void ScheduleGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0)
        {
            return;
        }

        selectedScheduleGrid = grid;
        var otherGrid = grid == automaticSchedulesGrid ? fixedSchedulesGrid : automaticSchedulesGrid;
        otherGrid.ClearSelection();
        otherGrid.CurrentCell = null;
        grid.ClearSelection();
        grid.Rows[e.RowIndex].Selected = true;
        grid.CurrentCell = grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
        UpdateScheduleActionButtons();
        grid.Invalidate();
        otherGrid.Invalidate();
    }

    private void ScheduleGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (sender is not DataGridView grid)
        {
            return;
        }

        if (grid.SelectedRows.Count == 0)
        {
            if (selectedScheduleGrid == grid)
            {
                selectedScheduleGrid = null;
            }

            UpdateScheduleActionButtons();
            return;
        }

        selectedScheduleGrid = grid;
        UpdateScheduleActionButtons();
        grid.Invalidate();
    }

    private static void ScheduleGrid_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0 || !grid.Rows[e.RowIndex].Selected)
        {
            return;
        }

        var graphics = e.Graphics;
        if (graphics is null)
        {
            return;
        }

        e.Paint(e.CellBounds, DataGridViewPaintParts.All);
        using var borderPen = new Pen(UiTheme.Brand, 2F);
        var top = e.CellBounds.Top + 1;
        var bottom = e.CellBounds.Bottom - 2;
        graphics.DrawLine(borderPen, e.CellBounds.Left, top, e.CellBounds.Right, top);
        graphics.DrawLine(borderPen, e.CellBounds.Left, bottom, e.CellBounds.Right, bottom);
        if (e.ColumnIndex == 0)
        {
            graphics.DrawLine(borderPen, e.CellBounds.Left + 1, top, e.CellBounds.Left + 1, bottom);
        }

        if (e.ColumnIndex == grid.ColumnCount - 1)
        {
            graphics.DrawLine(borderPen, e.CellBounds.Right - 2, top, e.CellBounds.Right - 2, bottom);
        }

        e.Handled = true;
    }

    private void UpdateScheduleActionButtons()
    {
        editScheduleButton.Enabled = false;
        deleteScheduleButton.Enabled = false;
    }

    private static Panel CreateGridSection(
        string title,
        string description,
        Color accent,
        DataGridView grid)
    {
        var card = CreateCard();
        card.Padding = new Padding(18, 12, 18, 16);
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 2
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        var heading = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0) };
        var accentDot = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = accent,
            Location = new Point(0, 0),
            Text = "●"
        };
        var titleLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(22, 0),
            Text = title
        };
        var descriptionLabel = new Label
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(23, 25),
            Text = description
        };
        heading.Controls.Add(descriptionLabel);
        heading.Controls.Add(titleLabel);
        heading.Controls.Add(accentDot);
        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private static Label CreateFlowStep(string text, Color background, Color foreground)
    {
        return new Label
        {
            BackColor = background,
            Dock = DockStyle.Fill,
            Font = UiTheme.BodyFont,
            ForeColor = foreground,
            Margin = new Padding(0),
            Text = text,
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private static Label CreateFlowArrow()
    {
        return new Label
        {
            Dock = DockStyle.Fill,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(0),
            Text = "→",
            TextAlign = ContentAlignment.MiddleCenter
        };
    }

    private async Task<TodayScheduleViewData?> RefreshHomeAsync(
        bool showErrorMessage)
    {
        await selectedDayScheduleControl.LoadDateAsync(
            selectedCalendarDate,
            showErrorMessage);
        await RefreshCalendarEntriesAsync(showErrorMessage);
        return await RefreshHomeSummaryAsync(showErrorMessage);
    }

    private async Task RefreshCalendarEntriesAsync(
        bool showErrorMessage = true)
    {
        if (calendarService is null)
        {
            calendarEntriesByDate.Clear();
            RenderCalendar();
            return;
        }

        DateTime targetMonth = displayedMonth;
        DateTime firstDay = new(
            displayedMonth.Year,
            displayedMonth.Month,
            1);
        DateTime firstVisibleDate = firstDay.AddDays(-(int)firstDay.DayOfWeek);
        DateTime lastVisibleDate = firstVisibleDate.AddDays(41);

        try
        {
            List<CalendarEntry> entries =
                await calendarService.GetBetweenAsync(
                    firstVisibleDate,
                    lastVisibleDate);

            if (displayedMonth != targetMonth)
            {
                return;
            }

            calendarEntriesByDate.Clear();
            foreach (IGrouping<DateTime, CalendarEntry> group in
                     entries.GroupBy(entry => entry.Date.Date))
            {
                calendarEntriesByDate[group.Key] = group.ToList();
            }
        }
        catch (MySqlConnector.MySqlException exception)
        {
            if (displayedMonth != targetMonth)
            {
                return;
            }

            calendarEntriesByDate.Clear();
            if (showErrorMessage)
            {
                ShowMainErrorMessage(
                    "달력 조회 실패",
                    exception.Message);
            }
        }
        catch (InvalidOperationException exception)
        {
            if (displayedMonth != targetMonth)
            {
                return;
            }

            calendarEntriesByDate.Clear();
            if (showErrorMessage)
            {
                ShowMainErrorMessage(
                    "달력 조회 실패",
                    exception.Message);
            }
        }

        RenderCalendar();
    }

    private async Task<TodayScheduleViewData?> RefreshHomeSummaryAsync(
        bool showErrorMessage = true)
    {
        if (calendarService is null)
        {
            ShowHomeSummaryUnavailable("Service 연결 전");
            return null;
        }

        try
        {
            TodayScheduleViewData todayData =
                await calendarService.GetTodayAsync();

            DateTime today = DateTime.Today;
            int mondayOffset = ((int)today.DayOfWeek + 6) % 7;
            DateTime weekStart = today.AddDays(-mondayOffset);
            DateTime weekEnd = weekStart.AddDays(6);
            List<CalendarEntry> weekEntries =
                await calendarService.GetBetweenAsync(
                    weekStart,
                    weekEnd);

            long weeklyAllocatedMinutes = weekEntries
                .Where(entry => !entry.IsFixedSchedule)
                .Sum(entry => (long)entry.AllocatedMinutes.GetValueOrDefault());

            int automaticCount = todayData.Items.Count(
                item => !item.IsFixedSchedule);
            int fixedCount = todayData.Items.Count(
                item => item.IsFixedSchedule);

            todayScheduleValueLabel.Text = $"{todayData.Items.Count}개";
            todayScheduleHintLabel.Text =
                $"자동 {automaticCount} · 고정 {fixedCount}";

            weeklyAllocationValueLabel.Text =
                FormatMinutes(weeklyAllocatedMinutes);
            weeklyAllocationHintLabel.Text = "자동일정 기준";

            overdueScheduleValueLabel.Text =
                $"{todayData.RecentlyOverdueScheduleCount}개";
            overdueScheduleHintLabel.Text =
                todayData.RecentlyOverdueScheduleCount == 0
                    ? "마감일 초과 없음"
                    : $"{FormatMinutes(todayData.RecentlyOverdueRemainingMinutes)} 남음";

            availableTimeValueLabel.Text =
                FormatMinutes(todayData.AvailableMinutes);
            availableTimeHintLabel.Text =
                $"자동 {FormatMinutes(todayData.AutoAllocatedMinutes)} · "
                + $"고정 {FormatMinutes(todayData.FixedScheduleMinutes)}";

            return todayData;
        }
        catch (MySqlConnector.MySqlException exception)
        {
            ShowHomeSummaryUnavailable("DB 조회 실패");
            if (showErrorMessage)
            {
                ShowMainErrorMessage(
                    "홈 요약 조회 실패",
                    exception.Message);
            }
        }
        catch (InvalidOperationException exception)
        {
            ShowHomeSummaryUnavailable("조회 실패");
            if (showErrorMessage)
            {
                ShowMainErrorMessage(
                    "홈 요약 조회 실패",
                    exception.Message);
            }
        }

        return null;
    }

    private void ShowHomeSummaryUnavailable(string hint)
    {
        todayScheduleValueLabel.Text = "-";
        weeklyAllocationValueLabel.Text = "-";
        overdueScheduleValueLabel.Text = "-";
        availableTimeValueLabel.Text = "-";

        todayScheduleHintLabel.Text = hint;
        weeklyAllocationHintLabel.Text = hint;
        overdueScheduleHintLabel.Text = hint;
        availableTimeHintLabel.Text = hint;
    }

    private static string FormatMinutes(long minutes)
    {
        long safeMinutes = Math.Max(0, minutes);
        long hours = safeMinutes / 60;
        long remainingMinutes = safeMinutes % 60;

        if (hours == 0)
        {
            return $"{remainingMinutes}분";
        }

        return remainingMinutes == 0
            ? $"{hours}시간"
            : $"{hours}시간 {remainingMinutes}분";
    }

    private static string GetKoreanDayName(DayOfWeek dayOfWeek)
    {
        return dayOfWeek switch
        {
            DayOfWeek.Sunday => "일",
            DayOfWeek.Monday => "월",
            DayOfWeek.Tuesday => "화",
            DayOfWeek.Wednesday => "수",
            DayOfWeek.Thursday => "목",
            DayOfWeek.Friday => "금",
            _ => "토"
        };
    }

    private void ShowPage(Panel page, Button selectedButton)
    {
        homePagePanel.Visible = page == homePagePanel;
        schedulesPagePanel.Visible = page == schedulesPagePanel;
        allocationPagePanel.Visible = page == allocationPagePanel;
        page.BringToFront();

        UiTheme.StyleTabButton(homeTabButton, selectedButton == homeTabButton);
        UiTheme.StyleTabButton(schedulesTabButton, selectedButton == schedulesTabButton);
        UiTheme.StyleTabButton(allocationTabButton, selectedButton == allocationTabButton);
    }

    private async Task OpenScheduleAddDialogAsync(DateTime initialDate)
    {
        if (scheduleService is null
            || fixedScheduleService is null
            || categoryService is null)
        {
            MessageBox.Show(
                this,
                "일정 추가 Service가 연결되지 않았습니다. dbsettings.json과 DB 연결을 확인해 주세요.",
                "일정 추가",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        using ScheduleAddForm form = new(
            scheduleService,
            fixedScheduleService,
            categoryService,
            ScheduleKind.Automatic,
            initialDate.Date);

        if (form.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (scheduleManagementControl is not null)
        {
            await scheduleManagementControl.ReloadAsync();
        }

        await RefreshHomeAsync(showErrorMessage: true);
    }

    private async void MainForm_Shown(object? sender, EventArgs e)
    {
        if (todayScheduleDisplayed)
        {
            return;
        }

        todayScheduleDisplayed = true;
        TodayScheduleViewData? viewData =
            await RefreshHomeAsync(showErrorMessage: false);

        using var form = viewData is null
            ? new TodayScheduleForm()
            : new TodayScheduleForm(viewData);
        form.ShowDialog(this);
    }

    private async void AvailabilityButton_Click(object? sender, EventArgs e)
    {
        using var form = availabilityService is null
            ? new AvailabilityForm()
            : new AvailabilityForm(availabilityService);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            if (scheduleAllocationService is not null)
            {
                try
                {
                    await RecalculateAndSaveAutomaticallyAsync();
                }
                catch (Exception exception) when (
                    exception is InvalidOperationException
                    or MySqlConnector.MySqlException)
                {
                    MessageBox.Show(
                        this,
                        "가용시간은 저장했지만 자동배치를 새 설정으로 갱신하지 못했습니다.\r\n"
                        + exception.Message,
                        "자동배치 갱신 실패",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            await RefreshHomeAsync(showErrorMessage: true);
        }
    }

    private async void CategoryColorButton_Click(object? sender, EventArgs e)
    {
        using var form = categoryService is null
            ? new CategoryColorForm()
            : new CategoryColorForm(categoryService);
        form.ShowDialog(this);

        if (categoryService is not null)
        {
            if (scheduleManagementControl is not null)
            {
                await scheduleManagementControl.ReloadAsync();
            }

            await RefreshHomeAsync(showErrorMessage: true);
        }
    }

    private void HomeTabButton_Click(object? sender, EventArgs e)
    {
        ShowPage(homePagePanel, homeTabButton);
    }

    private void TodayRefreshTimer_Tick(object? sender, EventArgs e)
    {
        DateTime today = DateTime.Today;
        if (today == lastObservedToday)
        {
            return;
        }

        lastObservedToday = today;
        currentDateLabel.Text =
            $"{today:yyyy년 M월 d일} {GetKoreanDayName(today.DayOfWeek)}요일";
        calendarGrid.Invalidate(invalidateChildren: true);
    }

    private void SchedulesTabButton_Click(object? sender, EventArgs e)
    {
        scheduleManagementControl?.SetInitialDate(selectedCalendarDate);
        ShowPage(schedulesPagePanel, schedulesTabButton);
    }

    private void AllocationTabButton_Click(object? sender, EventArgs e)
    {
        ShowPage(allocationPagePanel, allocationTabButton);
    }

    private async void CalendarDayButton_Click(object? sender, EventArgs e)
    {
        if (sender is Button { Tag: DateTime date })
        {
            selectedCalendarDate = date.Date;
            UpdateCalendarSelection();
            await selectedDayScheduleControl.LoadDateAsync(
                selectedCalendarDate);
        }
    }

    private async void CalendarDayButton_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left
            && e.Clicks >= 2
            && sender is Button { Tag: DateTime date })
        {
            selectedCalendarDate = date.Date;
            await OpenScheduleAddDialogAsync(selectedCalendarDate);
        }
    }

    private async void AddScheduleButton_Click(object? sender, EventArgs e)
    {
        await OpenScheduleAddDialogAsync(selectedCalendarDate);
    }

    private async void PreviousMonthButton_Click(object? sender, EventArgs e)
    {
        await ChangeDisplayedMonthAsync(displayedMonth.AddMonths(-1));
    }

    private async void NextMonthButton_Click(object? sender, EventArgs e)
    {
        await ChangeDisplayedMonthAsync(displayedMonth.AddMonths(1));
    }

    private async void CalendarSelector_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (updatingCalendarSelectors || calendarYearComboBox.SelectedItem is not int year || calendarMonthComboBox.SelectedIndex < 0)
        {
            return;
        }

        await ChangeDisplayedMonthAsync(
            new DateTime(
                year,
                calendarMonthComboBox.SelectedIndex + 1,
                1));
    }

    private async void SelectedDayScheduleControl_DataChanged(
        object? sender,
        EventArgs e)
    {
        if (scheduleManagementControl is not null)
        {
            await scheduleManagementControl.ReloadAsync();
        }

        // 자동 저장으로 allocation_id와 시간대가 바뀔 수 있으므로 선택일 상세까지 전부 다시 읽습니다.
        await RefreshHomeAsync(showErrorMessage: true);
    }

    /// <summary>
    /// 실행 결과 또는 가용시간이 바뀐 직후 현재 시각부터 자동배치를 다시 계산하고 저장합니다.
    /// 자동배치 탭에 남아 있던 수동 미리보기는 먼저 폐기해 오래된 결과의 재저장을 막습니다.
    /// </summary>
    private async Task RecalculateAndSaveAutomaticallyAsync()
    {
        if (scheduleAllocationService is null)
        {
            throw new InvalidOperationException(
                "자동배치 Service가 연결되지 않았습니다.");
        }

        autoAllocationControl?.BeginExternalRefresh();
        try
        {
            AutoSchedulePreview preview =
                await scheduleAllocationService.RecalculateAndSaveAsync(
                    DateTime.Now);
            autoAllocationControl?.ApplyExternallySavedPreview(preview);
        }
        catch
        {
            autoAllocationControl?.FailExternalRefresh();
            throw;
        }
    }

    private void SelectedDayScheduleControl_ScheduleManagementRequested(
        object? sender,
        EventArgs e)
    {
        scheduleManagementControl?.SetInitialDate(selectedCalendarDate);
        ShowPage(schedulesPagePanel, schedulesTabButton);
    }

    private async void SelectedDayScheduleControl_ScheduleAddRequested(
        object? sender,
        EventArgs e)
    {
        await OpenScheduleAddDialogAsync(selectedCalendarDate);
    }

    private async void ScheduleManagementControl_DataChanged(
        object? sender,
        EventArgs e)
    {
        await RefreshHomeAsync(showErrorMessage: true);
    }

    private async void AutoAllocationControl_DataChanged(
        object? sender,
        EventArgs e)
    {
        if (scheduleManagementControl is not null)
        {
            await scheduleManagementControl.ReloadAsync();
        }

        await RefreshHomeAsync(showErrorMessage: true);
    }

    private void ShowMainErrorMessage(string title, string message)
    {
        MessageBox.Show(
            this,
            message,
            title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private void NavigationPanel_Paint(object? sender, PaintEventArgs e)
    {
        using var pen = new Pen(UiTheme.Line);
        e.Graphics.DrawLine(pen, 0, navigationPanel.ClientSize.Height - 1, navigationPanel.ClientSize.Width, navigationPanel.ClientSize.Height - 1);
    }

    private sealed class CalendarDayButton : Button
    {
        private readonly bool isCurrentMonth;
        private readonly string? holidayName;
        private IReadOnlyList<CalendarEntry> automaticEntries = Array.Empty<CalendarEntry>();
        private IReadOnlyList<Color> fixedEntryColors = Array.Empty<Color>();
        private int hiddenEntryCount;
        private bool isSelected;

        public CalendarDayButton(
            DateTime date,
            bool isCurrentMonth,
            string? holidayName)
        {
            Date = date;
            this.isCurrentMonth = isCurrentMonth;
            this.holidayName = holidayName;
            DoubleBuffered = true;
            BackColor = isCurrentMonth ? UiTheme.Surface : UiTheme.SurfaceAlt;
            Cursor = Cursors.Hand;
            Dock = DockStyle.Fill;
            FlatStyle = FlatStyle.Flat;
            Font = UiTheme.SmallFont;
            ForeColor = !isCurrentMonth
                ? Color.FromArgb(162, 172, 189)
                : !string.IsNullOrWhiteSpace(holidayName)
                    || date.DayOfWeek == DayOfWeek.Sunday
                    ? Color.FromArgb(196, 72, 72)
                    : date.DayOfWeek == DayOfWeek.Saturday ? UiTheme.Brand : UiTheme.Text;
            Margin = new Padding(1);
            Padding = new Padding(6, 4, 4, 2);
            Text = isCurrentMonth ? date.Day.ToString() : $"{date.Month}/{date.Day}";
            TextAlign = ContentAlignment.TopLeft;
            UseVisualStyleBackColor = false;
            FlatAppearance.BorderColor = UiTheme.Line;
            FlatAppearance.BorderSize = 1;
            FlatAppearance.MouseDownBackColor = UiTheme.BrandSoft;
            FlatAppearance.MouseOverBackColor = isCurrentMonth
                ? Color.FromArgb(244, 247, 255)
                : UiTheme.SurfaceAlt;
        }

        public DateTime Date { get; }

        public void SetEntries(IReadOnlyList<CalendarEntry> entries)
        {
            CalendarEntry[] distinctAutomaticEntries = entries
                .Where(entry => !entry.IsFixedSchedule)
                .GroupBy(
                    entry => GetDisplayTitle(entry.Title),
                    StringComparer.OrdinalIgnoreCase)
                .Select(group => group
                    .OrderBy(entry => entry.StartTime)
                    .ThenBy(entry => entry.EntryId)
                    .First())
                .OrderBy(entry => entry.StartTime)
                .ThenBy(entry => entry.EntryId)
                .ToArray();

            automaticEntries = distinctAutomaticEntries
                .Take(3)
                .ToArray();

            CalendarEntry[] fixedEntries = entries
                .Where(entry => entry.IsFixedSchedule)
                .OrderBy(entry => entry.StartTime)
                .ThenBy(entry => entry.EntryId)
                .ToArray();

            fixedEntryColors = fixedEntries
                .Take(3)
                .Select(entry => ParseColor(
                    entry.CategoryColorKey,
                    UiTheme.Fixed))
                .ToArray();

            hiddenEntryCount = Math.Max(
                0,
                distinctAutomaticEntries.Length
                - automaticEntries.Count
                + fixedEntries.Length
                - fixedEntryColors.Count);
            Invalidate();
        }

        public bool IsSelected
        {
            get => isSelected;
            set
            {
                if (isSelected == value)
                {
                    return;
                }

                isSelected = value;
                BackColor = value ? UiTheme.BrandSoft : isCurrentMonth ? UiTheme.Surface : UiTheme.SurfaceAlt;
                FlatAppearance.BorderColor = value ? UiTheme.Brand : UiTheme.Line;
                FlatAppearance.BorderSize = value ? 3 : 1;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs paintEvent)
        {
            base.OnPaint(paintEvent);

            // 오늘은 선택 날짜와 별개로 날짜 숫자에 파란 배경을 표시합니다.
            if (Date.Date == DateTime.Today)
            {
                Size dateTextSize = TextRenderer.MeasureText(
                    Text,
                    Font,
                    Size.Empty,
                    TextFormatFlags.NoPadding);
                var todayBounds = new Rectangle(
                    4,
                    3,
                    Math.Max(22, dateTextSize.Width + 10),
                    Math.Max(19, dateTextSize.Height + 3));

                using var todayBrush = new SolidBrush(UiTheme.Brand);
                paintEvent.Graphics.FillRectangle(todayBrush, todayBounds);
                TextRenderer.DrawText(
                    paintEvent.Graphics,
                    Text,
                    Font,
                    todayBounds,
                    Color.White,
                    TextFormatFlags.HorizontalCenter
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.NoPadding);
            }

            if (!string.IsNullOrWhiteSpace(holidayName))
            {
                TextRenderer.DrawText(
                    paintEvent.Graphics,
                    holidayName,
                    UiTheme.SmallFont,
                    new Rectangle(6, 24, Math.Max(0, ClientSize.Width - 12), 18),
                    isCurrentMonth
                        ? Color.FromArgb(196, 72, 72)
                        : Color.FromArgb(185, 139, 139),
                    TextFormatFlags.Left
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis
                    | TextFormatFlags.NoPadding);
            }

            // 자동 일정은 카테고리 색상 막대 안에 일정명을 표시합니다.
            const int barHeight = 16;
            const int barGap = 2;
            int reservedTop = string.IsNullOrWhiteSpace(holidayName) ? 29 : 45;
            int maximumVisibleBars = Math.Clamp(
                (ClientSize.Height - reservedTop) / (barHeight + barGap),
                0,
                3);
            int visibleAutomaticCount = Math.Min(
                automaticEntries.Count,
                maximumVisibleBars);
            int effectiveHiddenEntryCount = hiddenEntryCount
                + automaticEntries.Count
                - visibleAutomaticCount;
            int rightReservedWidth = effectiveHiddenEntryCount > 0 ? 30 : 0;
            int barWidth = Math.Max(8, ClientSize.Width - 14 - rightReservedWidth);
            int firstBarTop = ClientSize.Height
                - 5
                - visibleAutomaticCount * (barHeight + barGap);
            for (int index = 0; index < visibleAutomaticCount; index++)
            {
                CalendarEntry entry = automaticEntries[index];
                Color categoryColor = ParseColor(
                    entry.CategoryColorKey,
                    UiTheme.Auto);
                var barBounds = new Rectangle(
                    7,
                    firstBarTop + index * (barHeight + barGap),
                    barWidth,
                    barHeight);
                using SolidBrush brush = new(Color.FromArgb(
                    118,
                    categoryColor.R,
                    categoryColor.G,
                    categoryColor.B));
                paintEvent.Graphics.FillRectangle(brush, barBounds);

                string title = GetDisplayTitle(entry.Title);
                var titleBounds = Rectangle.Inflate(barBounds, -4, 0);
                TextRenderer.DrawText(
                    paintEvent.Graphics,
                    title,
                    UiTheme.SmallFont,
                    titleBounds,
                    UiTheme.Text,
                    TextFormatFlags.Left
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.SingleLine
                    | TextFormatFlags.EndEllipsis
                    | TextFormatFlags.NoPadding);
            }

            // 고정 일정은 같은 카테고리 색상의 작은 점으로 구분합니다.
            for (int index = 0; index < fixedEntryColors.Count; index++)
            {
                using SolidBrush brush = new(fixedEntryColors[index]);
                paintEvent.Graphics.FillEllipse(
                    brush,
                    Math.Max(7, ClientSize.Width - 12 - index * 10),
                    8,
                    7,
                    7);
            }

            if (effectiveHiddenEntryCount > 0)
            {
                TextRenderer.DrawText(
                    paintEvent.Graphics,
                    $"+{effectiveHiddenEntryCount}",
                    UiTheme.SmallFont,
                    new Rectangle(
                        Math.Max(0, ClientSize.Width - 31),
                        Math.Max(22, ClientSize.Height - 21),
                        27,
                        16),
                    UiTheme.Muted,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

            if (!IsSelected)
            {
                return;
            }

            using var selectionPen = new Pen(UiTheme.Brand, 3F);
            paintEvent.Graphics.DrawRectangle(
                selectionPen,
                2,
                2,
                Math.Max(0, ClientSize.Width - 5),
                Math.Max(0, ClientSize.Height - 5));
        }

        private static Color ParseColor(string? colorKey, Color fallback)
        {
            if (string.IsNullOrWhiteSpace(colorKey))
            {
                return fallback;
            }

            try
            {
                return ColorTranslator.FromHtml(colorKey);
            }
            catch (Exception)
            {
                return fallback;
            }
        }

        private static string GetDisplayTitle(string? title)
        {
            return string.IsNullOrWhiteSpace(title)
                ? "(제목 없음)"
                : title.Trim();
        }
    }
}
