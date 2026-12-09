using System.Globalization;
using TimeBudget.Dtos;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public partial class AvailabilityForm : Form
{
    private readonly AvailabilityService? availabilityService;
    private readonly HashSet<DateTime> excludedDates = new();
    private bool hasLoaded;
    private bool isBusy;
    private bool loadFailed;

    public AvailabilityForm()
    {
        InitializeForm();
    }

    public AvailabilityForm(AvailabilityService availabilityService)
    {
        this.availabilityService = availabilityService
            ?? throw new ArgumentNullException(nameof(availabilityService));
        InitializeForm();
    }

    private void InitializeForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);

        dtpWeekdayStart.Value = CreateTime(19, 0);
        dtpWeekdayEnd.Value = CreateTime(22, 0);
        dtpWeekendStart.Value = CreateTime(10, 0);
        dtpWeekendEnd.Value = CreateTime(18, 0);

        RefreshExcludedDatesList();
        UpdateAvailabilityControls();
        Shown += AvailabilityForm_Shown;
    }

    private static DateTime CreateTime(int hour, int minute)
    {
        return DateTime.Today.AddHours(hour).AddMinutes(minute);
    }

    private void AvailabilityEnabled_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateAvailabilityControls();
    }

    private async void AvailabilityForm_Shown(object? sender, EventArgs e)
    {
        if (hasLoaded)
        {
            return;
        }

        hasLoaded = true;
        if (availabilityService is null)
        {
            lblFooterHint.Text = "가용시간 서비스를 연결해야 설정을 불러오고 저장할 수 있습니다.";
            return;
        }

        SetBusyState(true, "저장된 가용시간을 불러오는 중입니다.");
        try
        {
            SaveAvailabilityRequest request = await availabilityService.GetAsync();
            BindRequest(request);
            lblFooterHint.Text = "적용하면 가용시간과 제외 날짜를 함께 저장합니다.";
        }
        catch (Exception exception)
        {
            loadFailed = true;
            lblFooterHint.Text = "가용시간을 불러오지 못했습니다. 폼을 닫고 다시 시도해 주세요.";
            MessageBox.Show(
                this,
                $"가용시간 설정을 불러오지 못했습니다.\n\n{exception.Message}",
                "가용시간 불러오기 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private void UpdateAvailabilityControls()
    {
        dtpWeekdayStart.Enabled = !isBusy && chkWeekdayEnabled.Checked;
        dtpWeekdayEnd.Enabled = !isBusy && chkWeekdayEnabled.Checked;
        lblWeekdayArrow.Enabled = !isBusy && chkWeekdayEnabled.Checked;

        dtpWeekendStart.Enabled = !isBusy && chkWeekendEnabled.Checked;
        dtpWeekendEnd.Enabled = !isBusy && chkWeekendEnabled.Checked;
        lblWeekendArrow.Enabled = !isBusy && chkWeekendEnabled.Checked;
    }

    private void BtnSelectExcludedDates_Click(object? sender, EventArgs e)
    {
        using ExcludedDatesForm dialog = new(excludedDates);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        excludedDates.Clear();
        foreach (DateTime date in dialog.SelectedDates)
        {
            excludedDates.Add(date.Date);
        }

        RefreshExcludedDatesList();
    }

    private void RefreshExcludedDatesList()
    {
        listExcludedDates.BeginUpdate();
        listExcludedDates.Items.Clear();

        CultureInfo culture = CultureInfo.GetCultureInfo("ko-KR");
        foreach (DateTime date in excludedDates.OrderBy(date => date))
        {
            listExcludedDates.Items.Add(date.ToString("yyyy년 M월 d일 (ddd)", culture));
        }

        listExcludedDates.EndUpdate();
        lblExcludedCount.Text = $"선택됨 {excludedDates.Count}일";
        lblExcludedEmpty.Visible = excludedDates.Count == 0;
        if (lblExcludedEmpty.Visible)
        {
            lblExcludedEmpty.BringToFront();
        }
    }

    private void BindRequest(SaveAvailabilityRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.AllocationUnitMinutes != 30)
        {
            throw new InvalidOperationException("현재 화면에서는 30분 자동배치 단위만 사용할 수 있습니다.");
        }

        chkWeekdayEnabled.Checked = request.WeekdayEnabled;
        dtpWeekdayStart.Value = CreateTime(request.WeekdayStartTime.Hours, request.WeekdayStartTime.Minutes);
        dtpWeekdayEnd.Value = CreateTime(request.WeekdayEndTime.Hours, request.WeekdayEndTime.Minutes);
        chkWeekendEnabled.Checked = request.WeekendEnabled;
        dtpWeekendStart.Value = CreateTime(request.WeekendStartTime.Hours, request.WeekendStartTime.Minutes);
        dtpWeekendEnd.Value = CreateTime(request.WeekendEndTime.Hours, request.WeekendEndTime.Minutes);

        excludedDates.Clear();
        foreach (DateTime date in request.ExcludedDates ?? Enumerable.Empty<DateTime>())
        {
            excludedDates.Add(date.Date);
        }

        RefreshExcludedDatesList();
        UpdateAvailabilityControls();
    }

    private async void BtnApply_Click(object? sender, EventArgs e)
    {
        if (isBusy)
        {
            return;
        }

        if (availabilityService is null)
        {
            MessageBox.Show(
                this,
                "가용시간 서비스가 아직 연결되지 않았습니다.\nMainForm 담당자가 서비스를 전달한 뒤 저장할 수 있습니다.",
                "서비스 연결 필요",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        SaveAvailabilityRequest? request = CreateRequest();
        if (request is null)
        {
            return;
        }

        SetBusyState(true, "가용시간과 제외 날짜를 저장하는 중입니다.");
        try
        {
            await availabilityService.SaveAsync(request);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception exception)
        {
            lblFooterHint.Text = "저장하지 못했습니다. 입력값과 DB 연결 상태를 확인해 주세요.";
            MessageBox.Show(
                this,
                $"가용시간 설정을 저장하지 못했습니다.\n\n{exception.Message}",
                "가용시간 저장 실패",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusyState(false);
        }
    }

    private SaveAvailabilityRequest? CreateRequest()
    {
        TimeSpan weekdayStart = GetPickerTime(dtpWeekdayStart);
        TimeSpan weekdayEnd = GetPickerTime(dtpWeekdayEnd);
        TimeSpan weekendStart = GetPickerTime(dtpWeekendStart);
        TimeSpan weekendEnd = GetPickerTime(dtpWeekendEnd);

        if (!UsesThirtyMinuteUnit(weekdayStart)
            || !UsesThirtyMinuteUnit(weekdayEnd))
        {
            ShowTimeUnitError("평일", dtpWeekdayStart);
            return null;
        }

        if (!UsesThirtyMinuteUnit(weekendStart)
            || !UsesThirtyMinuteUnit(weekendEnd))
        {
            ShowTimeUnitError("주말", dtpWeekendStart);
            return null;
        }

        if (chkWeekdayEnabled.Checked && weekdayEnd <= weekdayStart)
        {
            ShowTimeRangeError("평일");
            dtpWeekdayEnd.Focus();
            return null;
        }

        if (chkWeekendEnabled.Checked && weekendEnd <= weekendStart)
        {
            ShowTimeRangeError("주말");
            dtpWeekendEnd.Focus();
            return null;
        }

        return new SaveAvailabilityRequest
        {
            WeekdayEnabled = chkWeekdayEnabled.Checked,
            WeekdayStartTime = weekdayStart,
            WeekdayEndTime = weekdayEnd,
            WeekendEnabled = chkWeekendEnabled.Checked,
            WeekendStartTime = weekendStart,
            WeekendEndTime = weekendEnd,
            AllocationUnitMinutes = 30,
            ExcludedDates = excludedDates.OrderBy(date => date).ToList()
        };
    }

    private static TimeSpan GetPickerTime(DateTimePicker picker)
    {
        return new TimeSpan(picker.Value.Hour, picker.Value.Minute, 0);
    }

    private static bool UsesThirtyMinuteUnit(TimeSpan time)
    {
        return time.Ticks % TimeSpan.FromMinutes(30).Ticks == 0;
    }

    private void ShowTimeUnitError(string label, Control controlToFocus)
    {
        MessageBox.Show(
            this,
            $"{label} 시작·종료 시각은 30분 단위(:00 또는 :30)로 입력해 주세요.",
            "입력 확인",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
        controlToFocus.Focus();
    }

    private void ShowTimeRangeError(string label)
    {
        MessageBox.Show(
            this,
            $"{label} 종료 시각은 시작 시각보다 늦어야 합니다.",
            "가용시간 확인",
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    private void SetBusyState(bool busy, string? statusText = null)
    {
        isBusy = busy;
        chkWeekdayEnabled.Enabled = !busy;
        chkWeekendEnabled.Enabled = !busy;
        btnSelectExcludedDates.Enabled = !busy;
        btnCancel.Enabled = !busy;
        btnApply.Enabled = !busy && !loadFailed;
        UseWaitCursor = busy;
        UpdateAvailabilityControls();

        if (!string.IsNullOrWhiteSpace(statusText))
        {
            lblFooterHint.Text = statusText;
        }
    }
}
