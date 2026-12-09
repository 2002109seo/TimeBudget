using MySqlConnector;
using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

/// <summary>
/// MainForm에서 선택한 날짜의 고정일정과 자동배치 결과를 보여줍니다.
/// 자동일정은 배정된 종료 시각이 지난 뒤 완료·부분완료·미완료 결과를 입력할 수 있습니다.
/// </summary>
public partial class SelectedDayScheduleControl : UserControl
{
    private readonly CalendarService? calendarService;
    private readonly DailyAllocationService? dailyAllocationService;

    private DateTime selectedDate = DateTime.Today;
    private int busyOperationCount;
    private int loadRequestVersion;

    /// <summary>
    /// 완료 상태가 저장되어 MainForm의 달력과 요약을 다시 조회해야 할 때 발생합니다.
    /// </summary>
    public event EventHandler? DataChanged;

    /// <summary>
    /// 완료·부분완료·미완료 저장 직후 미래 자동배치를 다시 계산하고 저장하는 작업입니다.
    /// await 가능한 콜백으로 받아 결과 버튼의 중복 클릭을 재계산이 끝날 때까지 막습니다.
    /// </summary>
    public Func<Task>? AutomaticRecalculationRequestedAsync { get; set; }

    /// <summary>
    /// 고정일정의 수정·취소 화면으로 이동해야 할 때 MainForm에 알립니다.
    /// 실제 수정과 취소는 일정 관리 담당 Control에서 처리합니다.
    /// </summary>
    public event EventHandler? ScheduleManagementRequested;

    /// <summary>
    /// 선택 날짜를 기본값으로 새 일정을 추가해야 할 때 MainForm에 알립니다.
    /// 실제 일정 추가 Form 연결은 다른 조원 화면이 병합된 뒤 MainForm에서 담당합니다.
    /// </summary>
    public event EventHandler? ScheduleAddRequested;

    /// <summary>Windows Forms Designer가 사용하는 기본 생성자입니다.</summary>
    public SelectedDayScheduleControl()
    {
        InitializeComponent();
        ApplyTheme();
        scheduleListPanel.Resize += ScheduleListPanel_Resize;
        ShowEmptyMessage("날짜를 선택해 주세요.");
    }

    /// <summary>날짜 조회와 자동일정 결과 처리에 필요한 Service를 전달받습니다.</summary>
    public SelectedDayScheduleControl(
        CalendarService? calendarService,
        DailyAllocationService? dailyAllocationService)
        : this()
    {
        this.calendarService = calendarService;
        this.dailyAllocationService = dailyAllocationService;
    }

    /// <summary>
    /// 선택한 날짜의 자동일정과 고정일정을 조회해 시간순으로 표시합니다.
    /// </summary>
    public async Task LoadDateAsync(
        DateTime date,
        bool showErrorMessage = true)
    {
        int requestVersion = ++loadRequestVersion;
        selectedDate = date.Date;
        selectedDateLabel.Text =
            $"{selectedDate:yyyy년 M월 d일} ({GetKoreanDayName(selectedDate.DayOfWeek)})";

        if (calendarService is null)
        {
            ShowEmptyMessage("일정 조회 Service가 연결되지 않았습니다.");
            return;
        }

        SetBusyState(true);
        ShowEmptyMessage("일정을 불러오는 중입니다.");

        try
        {
            List<CalendarEntry> entries =
                await calendarService.GetByDateAsync(selectedDate);

            if (requestVersion != loadRequestVersion)
            {
                return;
            }

            if (entries.Count == 0)
            {
                ShowEmptyMessage("이 날짜에는 표시할 일정이 없습니다.");
                return;
            }

            RenderEntries(entries);
        }
        catch (MySqlException exception)
        {
            if (requestVersion != loadRequestVersion)
            {
                return;
            }

            ShowEmptyMessage("DB에서 일정을 불러오지 못했습니다.");
            if (showErrorMessage)
            {
                ShowErrorMessage("일정 조회 실패", exception.Message);
            }
        }
        catch (InvalidOperationException exception)
        {
            if (requestVersion != loadRequestVersion)
            {
                return;
            }

            ShowEmptyMessage("일정을 불러오지 못했습니다.");
            if (showErrorMessage)
            {
                ShowErrorMessage("일정 조회 실패", exception.Message);
            }
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void ApplyTheme()
    {
        BackColor = UiTheme.Surface;
        selectedDateLabel.Font = UiTheme.HeadingFont;
        selectedDateLabel.ForeColor = UiTheme.Text;
        dateHintLabel.Font = UiTheme.SmallFont;
        dateHintLabel.ForeColor = UiTheme.Muted;
        UiTheme.StylePrimaryButton(addScheduleButton);
        timelineTitleLabel.Font = UiTheme.HeadingFont;
        timelineTitleLabel.ForeColor = UiTheme.Text;
    }

    private void AddScheduleButton_Click(object? sender, EventArgs e)
    {
        ScheduleAddRequested?.Invoke(this, EventArgs.Empty);
    }

    private void ShowEmptyMessage(string message)
    {
        scheduleListPanel.Controls.Clear();
        Label emptyLabel = new()
        {
            AutoSize = false,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Muted,
            Height = 70,
            Margin = new Padding(0),
            Name = "emptyScheduleLabel",
            Text = message,
            TextAlign = ContentAlignment.MiddleCenter,
            Width = GetEntryWidth()
        };
        scheduleListPanel.Controls.Add(emptyLabel);
    }

    private void RenderEntries(IReadOnlyList<CalendarEntry> entries)
    {
        scheduleListPanel.SuspendLayout();
        try
        {
            scheduleListPanel.Controls.Clear();

            foreach (CalendarEntry entry in entries)
            {
                scheduleListPanel.Controls.Add(CreateEntryCard(entry));
            }
        }
        finally
        {
            scheduleListPanel.ResumeLayout(true);
        }

        // 세로 스크롤바가 생긴 뒤의 실제 너비로 카드를 다시 맞춥니다.
        // 그렇지 않으면 오른쪽 끝의 상태 표시나 버튼이 스크롤바 아래로 가려질 수 있습니다.
        ScheduleListPanel_Resize(scheduleListPanel, EventArgs.Empty);
    }

    private Control CreateEntryCard(CalendarEntry entry)
    {
        bool isAutomatic = !entry.IsFixedSchedule;
        DateTime currentTime = DateTime.Now;
        DateTime allocationEnd = entry.Date.Date + entry.EndTime;
        bool canEnterResult = isAutomatic && allocationEnd <= currentTime;
        int cardHeight = isAutomatic ? 192 : 166;
        Color accentColor = GetCategoryColor(
            entry.CategoryColorKey,
            entry.IsFixedSchedule ? UiTheme.Fixed : UiTheme.Auto);

        Panel card = new()
        {
            BackColor = entry.IsFixedSchedule
                ? UiTheme.FixedSoft
                : UiTheme.AutoSoft,
            Height = cardHeight,
            Margin = new Padding(0, 0, 0, 10),
            Name = $"scheduleCard{entry.EntryId}",
            Padding = new Padding(20, 10, 12, 10),
            Tag = entry,
            Width = GetEntryWidth()
        };

        Panel accentBar = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
            BackColor = accentColor,
            Height = cardHeight,
            Location = Point.Empty,
            Width = 5
        };

        Label timeLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            AutoSize = false,
            Font = new Font(UiTheme.BodyFont, FontStyle.Bold),
            ForeColor = UiTheme.Text,
            Location = new Point(20, 10),
            Size = new Size(Math.Max(100, card.Width - 118), 24),
            Text = $"{entry.StartTime:hh\\:mm}  ~  {entry.EndTime:hh\\:mm}",
            TextAlign = ContentAlignment.MiddleLeft
        };

        Label kindLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            AutoSize = true,
            BackColor = entry.IsFixedSchedule ? UiTheme.Fixed : UiTheme.Auto,
            Font = UiTheme.SmallFont,
            ForeColor = Color.White,
            Location = new Point(Math.Max(180, card.Width - 76), 9),
            Padding = new Padding(7, 3, 7, 3),
            Text = entry.IsFixedSchedule ? "고정" : GetStatusText(entry.Status)
        };

        Label titleLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Location = new Point(20, 39),
            Size = new Size(Math.Max(160, card.Width - 40), 27),
            Text = entry.Title
        };

        Label categoryLabel = new()
        {
            AutoSize = true,
            Font = UiTheme.SmallFont,
            ForeColor = accentColor,
            Location = new Point(20, 69),
            Text = $"● {entry.CategoryName}"
        };

        string memoText = string.IsNullOrWhiteSpace(entry.Memo)
            ? "메모 없음"
            : entry.Memo.Trim();
        Label memoLabel = new()
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(20, 94),
            Size = new Size(Math.Max(160, card.Width - 40), 22),
            Text = memoText
        };

        card.Controls.Add(kindLabel);
        card.Controls.Add(timeLabel);
        card.Controls.Add(titleLabel);
        card.Controls.Add(categoryLabel);
        card.Controls.Add(memoLabel);
        card.Controls.Add(accentBar);

        if (isAutomatic)
        {
            Label progressLabel = new()
            {
                AutoSize = true,
                Font = UiTheme.SmallFont,
                ForeColor = UiTheme.Muted,
                Location = new Point(20, 119),
                Text = GetProgressText(entry)
            };
            card.Controls.Add(progressLabel);

            if (canEnterResult)
            {
                FlowLayoutPanel actionPanel = CreateResultActionPanel(entry);
                actionPanel.Anchor =
                    AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                actionPanel.Location = new Point(16, 151);
                actionPanel.Width = Math.Max(240, card.Width - 28);
                card.Controls.Add(actionPanel);
            }
            else
            {
                Label futureHintLabel = new()
                {
                    AutoSize = true,
                    Font = UiTheme.SmallFont,
                    ForeColor = UiTheme.Muted,
                    Location = new Point(20, 151),
                    Text = entry.Date.Date > currentTime.Date
                        ? "미래 일정은 결과를 입력할 수 없습니다."
                        : $"{allocationEnd:HH:mm} 종료 후 결과를 입력할 수 있습니다."
                };
                card.Controls.Add(futureHintLabel);
            }
        }
        else
        {
            Button managementButton = CreateSmallButton(
                "수정·취소",
                primary: false);
            managementButton.Location = new Point(16, 127);
            managementButton.Click += (_, _) =>
                ScheduleManagementRequested?.Invoke(this, EventArgs.Empty);
            card.Controls.Add(managementButton);
        }

        return card;
    }

    private FlowLayoutPanel CreateResultActionPanel(CalendarEntry entry)
    {
        FlowLayoutPanel panel = new()
        {
            AutoSize = false,
            FlowDirection = FlowDirection.LeftToRight,
            Height = 34,
            Margin = new Padding(0),
            WrapContents = false
        };

        Button completeButton = CreateSmallButton("완료", primary: true);
        completeButton.Enabled = entry.Status != AllocationStatus.Completed;
        completeButton.Click += async (_, _) =>
            await UpdateExecutionAsync(entry, ExecutionAction.Complete);

        Button partialButton = CreateSmallButton("부분완료", primary: false);
        partialButton.Enabled =
            entry.Status != AllocationStatus.Partial
            && entry.AllocatedMinutes.GetValueOrDefault() > 1;
        partialButton.Click += async (_, _) =>
            await UpdateExecutionAsync(entry, ExecutionAction.Partial);

        Button incompleteButton = CreateSmallButton("미완료", primary: false);
        incompleteButton.Enabled = entry.Status != AllocationStatus.Incomplete;
        incompleteButton.Click += async (_, _) =>
            await UpdateExecutionAsync(entry, ExecutionAction.Incomplete);

        panel.Controls.Add(completeButton);
        panel.Controls.Add(partialButton);
        panel.Controls.Add(incompleteButton);
        return panel;
    }

    private async Task UpdateExecutionAsync(
        CalendarEntry entry,
        ExecutionAction action)
    {
        if (dailyAllocationService is null || busyOperationCount > 0)
        {
            if (dailyAllocationService is null)
            {
                ShowErrorMessage(
                    "결과 처리 불가",
                    "자동일정 결과 처리 Service가 연결되지 않았습니다.");
            }
            return;
        }

        DateTime currentTime = DateTime.Now;
        DateTime allocationEnd = entry.Date.Date + entry.EndTime;
        if (allocationEnd > currentTime)
        {
            ShowErrorMessage(
                "결과 처리 불가",
                $"{allocationEnd:yyyy-MM-dd HH:mm} 종료 후 결과를 입력할 수 있습니다.");
            return;
        }

        int? partialMinutes = null;
        if (action == ExecutionAction.Partial)
        {
            partialMinutes = ShowPartialCompletionDialog(entry);
            if (!partialMinutes.HasValue)
            {
                return;
            }
        }

        if (action == ExecutionAction.Incomplete)
        {
            DialogResult confirmation = MessageBox.Show(
                this,
                "선택한 자동일정을 미완료로 처리하시겠습니까?",
                "미완료 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes)
            {
                return;
            }
        }

        SetBusyState(true);
        try
        {
            bool updated;
            try
            {
                updated = action switch
                {
                    ExecutionAction.Complete =>
                        await dailyAllocationService.CompleteAsync(entry.EntryId),
                    ExecutionAction.Partial =>
                        await dailyAllocationService.CompletePartiallyAsync(
                            entry.EntryId,
                            partialMinutes!.Value),
                    _ =>
                        await dailyAllocationService.MarkIncompleteAsync(entry.EntryId)
                };
            }
            catch (ArgumentException exception)
            {
                ShowErrorMessage("입력값 확인", exception.Message);
                return;
            }
            catch (InvalidOperationException exception)
            {
                ShowErrorMessage("결과 처리 실패", exception.Message);
                return;
            }
            catch (MySqlException exception)
            {
                ShowErrorMessage("DB 저장 실패", exception.Message);
                return;
            }

            if (!updated)
            {
                ShowErrorMessage(
                    "결과 처리 실패",
                    "처리할 자동일정을 찾지 못했습니다. 화면을 새로 조회해 주세요.");
                return;
            }

            // 실행 결과는 위 Transaction에서 이미 저장되었습니다.
            // 이후 자동배치 갱신만 실패하면 결과를 되돌리지 않고 서로 다른 실패로 안내합니다.
            if (AutomaticRecalculationRequestedAsync is null)
            {
                ShowAutomaticRecalculationWarning(
                    "자동배치 갱신 기능이 연결되지 않았습니다.");
            }
            else
            {
                try
                {
                    await AutomaticRecalculationRequestedAsync();
                }
                catch (Exception exception) when (
                    exception is ArgumentException
                    or InvalidOperationException
                    or MySqlException)
                {
                    ShowAutomaticRecalculationWarning(exception.Message);
                }
                catch (Exception)
                {
                    // 실행 결과는 이미 커밋되었으므로 예상하지 못한 갱신 오류도 화면 종료로 번지지 않게 합니다.
                    ShowAutomaticRecalculationWarning(
                        "예상하지 못한 오류로 자동배치를 갱신하지 못했습니다.");
                }
            }
        }
        finally
        {
            SetBusyState(false);
        }

        await LoadDateAsync(selectedDate);
        DataChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>실행 결과 저장 성공과 자동배치 후속 갱신 실패를 구분해 안내합니다.</summary>
    private void ShowAutomaticRecalculationWarning(string detail)
    {
        MessageBox.Show(
            this,
            "완료 상태는 저장됐지만 자동배치를 다시 계산해 저장하지 못했습니다.\r\n\r\n"
            + detail,
            "자동배치 갱신 실패",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private int? ShowPartialCompletionDialog(CalendarEntry entry)
    {
        int maximumMinutes = Math.Max(
            1,
            entry.AllocatedMinutes.GetValueOrDefault() - 1);
        int currentMinutes = entry.CompletedMinutes.GetValueOrDefault();
        int initialMinutes = currentMinutes > 0
            ? Math.Min(currentMinutes, maximumMinutes)
            : Math.Min(30, maximumMinutes);

        using Form dialog = new()
        {
            AcceptButton = null,
            AutoScaleMode = AutoScaleMode.Font,
            ClientSize = new Size(360, 165),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ShowInTaskbar = false,
            StartPosition = FormStartPosition.CenterParent,
            Text = "부분완료 시간 입력"
        };

        Label descriptionLabel = new()
        {
            AutoSize = false,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Text,
            Location = new Point(20, 18),
            Size = new Size(320, 42),
            Text =
                $"'{entry.Title}'에서 실제 완료한 시간을 분 단위로 입력하세요.\r\n"
                + $"배정시간: {entry.AllocatedMinutes.GetValueOrDefault()}분"
        };

        NumericUpDown minutesInput = new()
        {
            Font = UiTheme.BodyFont,
            Increment = 30,
            Location = new Point(20, 70),
            Maximum = maximumMinutes,
            Minimum = 1,
            Size = new Size(130, 30),
            TextAlign = HorizontalAlignment.Right,
            Value = initialMinutes
        };

        Label unitLabel = new()
        {
            AutoSize = true,
            Font = UiTheme.BodyFont,
            ForeColor = UiTheme.Muted,
            Location = new Point(158, 75),
            Text = "분"
        };

        Button okButton = new()
        {
            DialogResult = DialogResult.OK,
            Location = new Point(166, 116),
            Size = new Size(82, 34),
            Text = "적용"
        };
        UiTheme.StylePrimaryButton(okButton);

        Button cancelButton = new()
        {
            DialogResult = DialogResult.Cancel,
            Location = new Point(258, 116),
            Size = new Size(82, 34),
            Text = "취소"
        };
        UiTheme.StyleSecondaryButton(cancelButton);

        dialog.AcceptButton = okButton;
        dialog.CancelButton = cancelButton;
        dialog.Controls.Add(descriptionLabel);
        dialog.Controls.Add(minutesInput);
        dialog.Controls.Add(unitLabel);
        dialog.Controls.Add(okButton);
        dialog.Controls.Add(cancelButton);

        return dialog.ShowDialog(this) == DialogResult.OK
            ? Decimal.ToInt32(minutesInput.Value)
            : null;
    }

    private static Button CreateSmallButton(string text, bool primary)
    {
        Button button = new()
        {
            AutoSize = false,
            Height = 30,
            Margin = new Padding(4, 0, 0, 0),
            Text = text,
            UseVisualStyleBackColor = false
        };

        if (primary)
        {
            UiTheme.StylePrimaryButton(button);
        }
        else
        {
            UiTheme.StyleSecondaryButton(button);
        }

        int renderedTextWidth = TextRenderer.MeasureText(text, button.Font).Width;
        button.Width = Math.Max(
            72,
            renderedTextWidth + button.Padding.Horizontal + 12);

        return button;
    }

    private void ScheduleListPanel_Resize(object? sender, EventArgs e)
    {
        int width = GetEntryWidth();
        foreach (Control control in scheduleListPanel.Controls)
        {
            control.Width = width;
        }
    }

    private int GetEntryWidth()
    {
        int scrollBarWidth = scheduleListPanel.VerticalScroll.Visible
            ? SystemInformation.VerticalScrollBarWidth
            : 0;
        return Math.Max(
            200,
            scheduleListPanel.ClientSize.Width - scrollBarWidth - 2);
    }

    private void SetBusyState(bool busy)
    {
        if (busy)
        {
            busyOperationCount++;
        }
        else
        {
            busyOperationCount = Math.Max(0, busyOperationCount - 1);
        }

        // 날짜 조회가 끝나도 실행 결과 저장·자동 재계산이 남아 있으면 계속 잠금 상태를 유지합니다.
        UseWaitCursor = busyOperationCount > 0;
    }

    private static string GetProgressText(CalendarEntry entry)
    {
        int allocatedMinutes = entry.AllocatedMinutes.GetValueOrDefault();
        int completedMinutes = entry.CompletedMinutes.GetValueOrDefault();
        return $"배정 {FormatMinutes(allocatedMinutes)} · 완료 {FormatMinutes(completedMinutes)}";
    }

    private static string GetStatusText(AllocationStatus? status)
    {
        return status switch
        {
            AllocationStatus.Partial => "부분완료",
            AllocationStatus.Completed => "완료",
            AllocationStatus.Incomplete => "미완료",
            _ => "예정"
        };
    }

    private static string FormatMinutes(int minutes)
    {
        int safeMinutes = Math.Max(0, minutes);
        int hours = safeMinutes / 60;
        int remainingMinutes = safeMinutes % 60;

        if (hours == 0)
        {
            return $"{remainingMinutes}분";
        }

        return remainingMinutes == 0
            ? $"{hours}시간"
            : $"{hours}시간 {remainingMinutes}분";
    }

    private static Color GetCategoryColor(string? colorKey, Color fallback)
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

    private void ShowErrorMessage(string title, string message)
    {
        MessageBox.Show(
            this,
            message,
            title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private enum ExecutionAction
    {
        Complete,
        Partial,
        Incomplete
    }
}
