using System.Globalization;
using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class TodayScheduleForm : Form
{
    public TodayScheduleForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);

        Render(new TodayScheduleViewData
        {
            Date = DateTime.Today
        });
    }

    public TodayScheduleForm(TodayScheduleViewData viewData)
        : this()
    {
        ArgumentNullException.ThrowIfNull(viewData);

        Render(viewData);
    }

    private void Render(TodayScheduleViewData viewData)
    {
        DateTime date = viewData.Date == default
            ? DateTime.Today
            : viewData.Date.Date;

        List<TodayScheduleItem> items = viewData.Items
            .OrderBy(item => item.StartTime)
            .ThenBy(item => item.EndTime)
            .ThenBy(item => item.Title)
            .ToList();

        List<TodayScheduleItem> autoItems = items
            .Where(item => !item.IsFixedSchedule)
            .ToList();

        List<TodayScheduleItem> fixedItems = items
            .Where(item => item.IsFixedSchedule)
            .ToList();

        lblCurrentDate.Text = date.ToString(
            "yyyy년 M월 d일 dddd",
            CultureInfo.GetCultureInfo("ko-KR"));

        lblAvailableValue.Text = FormatMinutes(viewData.AvailableMinutes);
        lblAvailableHint.Text = "설정된 가용시간";

        lblAutoValue.Text = $"{autoItems.Count}개";
        lblAutoHint.Text =
            $"총 {FormatMinutes(viewData.AutoAllocatedMinutes)} 배정";

        lblFixedValue.Text = $"{fixedItems.Count}개";
        lblFixedHint.Text =
            $"총 {FormatMinutes(viewData.FixedScheduleMinutes)}";

        lblFooterHint.Text = GetFooterHint(viewData, items.Count);

        RebuildScheduleList(items);
    }

    private void RebuildScheduleList(
        IReadOnlyList<TodayScheduleItem> items)
    {
        scheduleList.SuspendLayout();

        while (scheduleList.Controls.Count > 0)
        {
            Control control = scheduleList.Controls[0];
            scheduleList.Controls.RemoveAt(0);
            control.Dispose();
        }

        scheduleList.RowStyles.Clear();

        bool hasItems = items.Count > 0;

        lblScheduleEmpty.Visible = !hasItems;
        scheduleList.Visible = hasItems;

        if (hasItems)
        {
            scheduleList.RowCount = items.Count;

            for (int row = 0; row < items.Count; row++)
            {
                scheduleList.RowStyles.Add(
                    new RowStyle(SizeType.Absolute, 128F));

                scheduleList.Controls.Add(
                    CreateScheduleRow(items[row]),
                    0,
                    row);
            }
        }
        else
        {
            scheduleList.RowCount = 0;
            lblScheduleEmpty.BringToFront();
        }

        scheduleList.ResumeLayout(true);
    }

    private Control CreateScheduleRow(TodayScheduleItem item)
    {
        Panel rowPanel = new()
        {
            BackColor = item.IsFixedSchedule
                ? UiTheme.FixedSoft
                : UiTheme.AutoSoft,
            BorderStyle = BorderStyle.FixedSingle,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(10, 8, 10, 8)
        };

        TableLayoutPanel rowLayout = new()
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 1
        };

        rowLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 6F));
        rowLayout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100F));

        Panel categoryColorPanel = new()
        {
            BackColor = ToColor(item.CategoryColorKey),
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 10, 0)
        };

        Label timeLabel = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.BodyFont,
            ForeColor = item.IsFixedSchedule
                ? UiTheme.Fixed
                : UiTheme.Auto,
            Margin = new Padding(0),
            Text = $"{FormatTime(item.StartTime)} ~ {FormatTime(item.EndTime)}",
            TextAlign = ContentAlignment.MiddleLeft
        };

        TableLayoutPanel contentLayout = new()
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            RowCount = 4
        };

        contentLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 20F));
        contentLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 32F));
        contentLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 26F));
        contentLayout.RowStyles.Add(
            new RowStyle(SizeType.Percent, 22F));

        Label titleLabel = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.HeadingFont,
            ForeColor = UiTheme.Text,
            Margin = new Padding(0),
            Text = item.Title,
            TextAlign = ContentAlignment.MiddleLeft
        };

        Label detailLabel = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(0),
            Text = GetDetailText(item),
            TextAlign = ContentAlignment.MiddleLeft
        };

        Label memoLabel = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoEllipsis = true,
            Font = UiTheme.SmallFont,
            ForeColor = UiTheme.Muted,
            Margin = new Padding(0),
            Text = string.IsNullOrWhiteSpace(item.Memo)
                ? string.Empty
                : item.Memo.Trim(),
            TextAlign = ContentAlignment.MiddleLeft
        };

        contentLayout.Controls.Add(timeLabel, 0, 0);
        contentLayout.Controls.Add(titleLabel, 0, 1);
        contentLayout.Controls.Add(detailLabel, 0, 2);
        contentLayout.Controls.Add(memoLabel, 0, 3);

        rowLayout.Controls.Add(categoryColorPanel, 0, 0);
        rowLayout.Controls.Add(contentLayout, 1, 0);

        rowPanel.Controls.Add(rowLayout);

        return rowPanel;
    }

    private static string GetDetailText(TodayScheduleItem item)
    {
        string categoryName = string.IsNullOrWhiteSpace(item.CategoryName)
            ? "카테고리 없음"
            : item.CategoryName;

        if (item.IsFixedSchedule)
        {
            return $"고정 일정 · {categoryName}";
        }

        int allocatedMinutes = item.AllocatedMinutes ?? 0;
        int completedMinutes = item.CompletedMinutes ?? 0;

        return $"{categoryName} · "
            + $"{FormatMinutes(allocatedMinutes)} 배정 · "
            + $"{FormatMinutes(completedMinutes)} 완료 · "
            + GetStatusText(item.Status);
    }

    private static string GetStatusText(AllocationStatus? status)
    {
        return status switch
        {
            AllocationStatus.Planned => "예정",
            AllocationStatus.Partial => "부분 완료",
            AllocationStatus.Completed => "완료",
            AllocationStatus.Incomplete => "미완료",
            _ => "예정"
        };
    }

    private static string GetFooterHint(
    TodayScheduleViewData viewData,
    int itemCount)
    {
        if (viewData.RecentlyOverdueScheduleCount > 0)
        {
            return $"마감 경고 · 마감일이 지난 미완료 일정 "
                + $"{viewData.RecentlyOverdueScheduleCount}건 · "
                + $"남은 작업시간 "
                + $"{viewData.RecentlyOverdueRemainingMinutes}분";
        }

        return itemCount == 0
            ? "오늘 등록된 일정이 없습니다."
            : $"오늘 일정 {itemCount}개";
    }

    private static string FormatTime(TimeSpan time)
    {
        return $"{(int)time.TotalHours:00}:{time.Minutes:00}";
    }

    private static string FormatMinutes(int minutes)
    {
        if (minutes <= 0)
        {
            return "0분";
        }

        int hours = minutes / 60;
        int remainingMinutes = minutes % 60;

        if (hours == 0)
        {
            return $"{remainingMinutes}분";
        }

        if (remainingMinutes == 0)
        {
            return $"{hours}시간";
        }

        return $"{hours}시간 {remainingMinutes}분";
    }

    private static Color ToColor(string colorKey)
    {
        try
        {
            return ColorTranslator.FromHtml(colorKey);
        }
        catch
        {
            return UiTheme.Brand;
        }
    }
}
