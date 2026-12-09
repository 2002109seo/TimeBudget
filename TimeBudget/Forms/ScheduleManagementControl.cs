using System.Globalization;
using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

/// <summary>
/// 자동 일정과 고정 일정을 조회하고 추가·수정·취소하는 일정 관리 화면입니다.
/// DB 접근은 주입받은 Service를 통해서만 수행합니다.
/// </summary>
public partial class ScheduleManagementControl : UserControl
{
    // MainForm/Program에서 조립해 전달하는 일정 관리용 Service입니다.
    // 이 Control은 Repository나 SQL을 직접 사용하지 않습니다.
    private ScheduleService? scheduleService;
    private FixedScheduleService? fixedScheduleService;
    private CategoryService? categoryService;
    private DateTime initialDate = DateTime.Today;
    private bool initialized;
    private bool busy;

    public event EventHandler? DataChanged;

    // [Designer용 기본 생성자]
    // 화면 설계기에서 Control을 표시하기 위한 생성자이며 실제 DB Service는 연결하지 않습니다.
    public ScheduleManagementControl()
    {
        InitializeComponent();
        ApplyTheme();
        ConfigureGrids();
        UpdateActionButtons();
    }

    // [실행용 생성자] 목록 조회와 추가·수정·취소에 필요한 세 Service를 전달받습니다.
    public ScheduleManagementControl(
        ScheduleService scheduleService,
        FixedScheduleService fixedScheduleService,
        CategoryService categoryService)
        : this()
    {
        // 목록 조회와 추가·수정·취소에 사용할 Service를 외부에서 전달받습니다.
        this.scheduleService = scheduleService
            ?? throw new ArgumentNullException(nameof(scheduleService));
        this.fixedScheduleService = fixedScheduleService
            ?? throw new ArgumentNullException(nameof(fixedScheduleService));
        this.categoryService = categoryService
            ?? throw new ArgumentNullException(nameof(categoryService));
    }

    /// <summary>
    /// 달력에서 선택한 날짜를 이후에 여는 일정 추가 창의 기본 날짜로 사용합니다.
    /// </summary>
    public void SetInitialDate(DateTime date)
    {
        initialDate = date.Date;
    }

    /// <summary>
    /// 외부 연결 코드가 일정 데이터를 다시 표시해야 할 때 호출할 수 있습니다.
    /// </summary>
    public async Task ReloadAsync()
    {
        await ReloadSchedulesAsync(showError: true);
    }

    // 역할: Control 최초 표시 시 일정 목록을 한 번 조회하는 비동기 Load 이벤트입니다.
    private async void ScheduleManagementControl_Load(object? sender, EventArgs e)
    {
        // Control이 실제 화면에 올라온 뒤 자동일정과 고정일정을 최초 한 번 조회합니다.
        if (initialized || DesignMode)
        {
            return;
        }

        initialized = true;
        await ReloadSchedulesAsync(showError: true);
    }

    // 역할: 자동·고정일정 Service 반환 목록을 다시 받아 두 Grid를 모두 갱신합니다.
    private async Task<bool> ReloadSchedulesAsync(bool showError)
    {
        if (!TryGetServices(out ScheduleService schedules,
                out FixedScheduleService fixedSchedules,
                out _))
        {
            if (showError)
            {
                ShowServiceConnectionMessage();
            }

            return false;
        }

        SetBusy(true);
        try
        {
            // 두 Service의 반환값을 동시에 기다린 뒤 각각 실제 목록 DTO로 받습니다.
            Task<List<ScheduleListItem>> automaticTask = schedules.GetAllAsync();
            Task<List<FixedScheduleListItem>> fixedTask = fixedSchedules.GetAllAsync();

            await Task.WhenAll(automaticTask, fixedTask);
            PopulateAutomaticSchedules(await automaticTask);
            PopulateFixedSchedules(await fixedTask);
            lblLastUpdated.Text = $"마지막 조회 {DateTime.Now:HH:mm:ss}";
            return true;
        }
        catch (Exception exception)
        {
            if (showError)
            {
                ShowError(
                    "일정 목록을 불러오지 못했습니다.",
                    exception,
                    "일정 조회");
            }

            return false;
        }
        finally
        {
            SetBusy(false);
        }
    }

    // 역할: ScheduleListItem 반환 목록을 자동일정 Grid의 행과 Tag에 표시합니다.
    private void PopulateAutomaticSchedules(IEnumerable<ScheduleListItem> schedules)
    {
        automaticSchedulesGrid.Rows.Clear();

        foreach (ScheduleListItem schedule in schedules)
        {
            int rowIndex = automaticSchedulesGrid.Rows.Add(
                schedule.Title,
                schedule.CategoryName,
                schedule.StartDate.ToString("yyyy-MM-dd"),
                schedule.Deadline.ToString("yyyy-MM-dd"),
                FormatMinutes(schedule.EstimatedMinutes),
                GetPriorityText(schedule.Priority),
                GetScheduleStatusText(schedule.Status));

            DataGridViewRow row = automaticSchedulesGrid.Rows[rowIndex];
            row.Tag = schedule;
            ApplyCategoryColor(row, schedule.CategoryColorKey);
        }

        lblAutomaticCount.Text = $"{automaticSchedulesGrid.Rows.Count}개";
        ClearGridSelection(automaticSchedulesGrid);
    }

    // 역할: FixedScheduleListItem 반환 목록을 고정일정 Grid의 행과 Tag에 표시합니다.
    private void PopulateFixedSchedules(IEnumerable<FixedScheduleListItem> schedules)
    {
        fixedSchedulesGrid.Rows.Clear();

        foreach (FixedScheduleListItem schedule in schedules)
        {
            int rowIndex = fixedSchedulesGrid.Rows.Add(
                schedule.Title,
                schedule.CategoryName,
                schedule.FixedDate.ToString("yyyy-MM-dd"),
                $"{schedule.StartTime:hh\\:mm} ~ {schedule.EndTime:hh\\:mm}",
                schedule.Memo ?? string.Empty,
                GetFixedScheduleStatusText(schedule.Status));

            DataGridViewRow row = fixedSchedulesGrid.Rows[rowIndex];
            row.Tag = schedule;
            ApplyCategoryColor(row, schedule.CategoryColorKey);
        }

        lblFixedCount.Text = $"{fixedSchedulesGrid.Rows.Count}개";
        ClearGridSelection(fixedSchedulesGrid);
    }

    // 역할: 사용자의 새로고침 요청으로 두 일정 목록을 Service에서 다시 조회합니다.
    private async void BtnRefresh_Click(object? sender, EventArgs e)
    {
        await ReloadSchedulesAsync(showError: true);
    }

    // 역할: 자동일정 추가 모드로 ScheduleAddForm을 엽니다.
    private async void BtnAddAutomatic_Click(object? sender, EventArgs e)
    {
        await OpenAddFormAsync(ScheduleKind.Automatic);
    }

    // 역할: 고정일정 추가 모드로 ScheduleAddForm을 엽니다.
    private async void BtnAddFixed_Click(object? sender, EventArgs e)
    {
        await OpenAddFormAsync(ScheduleKind.Fixed);
    }

    // 역할: 세 Service와 선택 날짜를 전달해 실행 가능한 일정 입력 Form을 엽니다.
    private async Task OpenAddFormAsync(ScheduleKind kind)
    {
        if (!TryGetServices(out ScheduleService schedules,
                out FixedScheduleService fixedSchedules,
                out CategoryService categories))
        {
            ShowServiceConnectionMessage();
            return;
        }

        // 기본 생성자가 아니라 Service를 받는 실행용 생성자로 Form을 엽니다.
        // 따라서 이 경로에서는 카테고리 조회와 일정 저장 Service가 null이 아닙니다.
        using ScheduleAddForm form = new(
            schedules,
            fixedSchedules,
            categories,
            kind,
            initialDate);

        if (form.ShowDialog(this) == DialogResult.OK)
        {
            await RefreshAfterChangeAsync();
        }
    }

    // 역할: 선택 자동일정의 최신 원본을 조회해 수정 Form을 열고 성공 후 목록을 갱신합니다.
    private async void BtnEditAutomatic_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedAutomaticSchedule(out ScheduleListItem selected)
            || !TryGetServices(out ScheduleService schedules,
                out FixedScheduleService fixedSchedules,
                out CategoryService categories))
        {
            return;
        }

        SetBusy(true);
        try
        {
            // 목록 행의 표시값만 믿지 않고 선택 ID로 최신 Schedule 원본을 다시 조회합니다.
            Schedule? latest = await schedules.GetByIdAsync(selected.ScheduleId);
            if (latest is null || latest.Status == ScheduleStatus.Cancelled)
            {
                MessageBox.Show(
                    this,
                    "선택한 자동 일정을 찾을 수 없거나 더 이상 수정할 수 없습니다. 목록을 다시 조회합니다.",
                    "일정 수정",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await ReloadSchedulesAsync(showError: true);
                return;
            }

            using ScheduleAddForm form = new(
                schedules,
                fixedSchedules,
                categories,
                ScheduleKind.Automatic,
                latest.StartDate);
            form.PrepareForEdit(latest);

            SetBusy(false);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                await RefreshAfterChangeAsync();
            }
        }
        catch (Exception exception)
        {
            ShowError(
                "자동 일정 원본을 불러오지 못했습니다.",
                exception,
                "일정 수정");
        }
        finally
        {
            SetBusy(false);
        }
    }

    // 역할: 선택 고정일정의 최신 원본을 조회해 수정 Form을 열고 성공 후 목록을 갱신합니다.
    private async void BtnEditFixed_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedFixedSchedule(out FixedScheduleListItem selected)
            || !TryGetServices(out ScheduleService schedules,
                out FixedScheduleService fixedSchedules,
                out CategoryService categories))
        {
            return;
        }

        SetBusy(true);
        try
        {
            // 목록 행의 표시값만 믿지 않고 선택 ID로 최신 FixedSchedule 원본을 다시 조회합니다.
            FixedSchedule? latest =
                await fixedSchedules.GetByIdAsync(selected.FixedScheduleId);
            if (latest is null || latest.Status != FixedScheduleStatus.Active)
            {
                MessageBox.Show(
                    this,
                    "선택한 고정 일정을 찾을 수 없거나 더 이상 수정할 수 없습니다. 목록을 다시 조회합니다.",
                    "일정 수정",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await ReloadSchedulesAsync(showError: true);
                return;
            }

            using ScheduleAddForm form = new(
                schedules,
                fixedSchedules,
                categories,
                ScheduleKind.Fixed,
                latest.FixedDate);
            form.PrepareForEdit(latest);

            SetBusy(false);
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                await RefreshAfterChangeAsync();
            }
        }
        catch (Exception exception)
        {
            ShowError(
                "고정 일정 원본을 불러오지 못했습니다.",
                exception,
                "일정 수정");
        }
        finally
        {
            SetBusy(false);
        }
    }

    // 역할: 선택 자동일정을 확인받은 뒤 ScheduleService.CancelAsync()로 취소합니다.
    private async void BtnCancelAutomatic_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedAutomaticSchedule(out ScheduleListItem selected)
            || scheduleService is null)
        {
            return;
        }

        DialogResult confirmation = MessageBox.Show(
            this,
            $"'{selected.Title}' 자동 일정을 취소하시겠습니까?",
            "자동 일정 취소",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        SetBusy(true);
        try
        {
            // DB 행을 직접 삭제하지 않고 Service의 CancelAsync()로 취소 상태를 적용합니다.
            bool cancelled = await scheduleService.CancelAsync(selected.ScheduleId);
            if (!cancelled)
            {
                MessageBox.Show(
                    this,
                    "일정이 이미 취소되었거나 찾을 수 없습니다. 목록을 다시 조회합니다.",
                    "자동 일정 취소",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await ReloadSchedulesAsync(showError: true);
                return;
            }

            await RefreshAfterChangeAsync();
        }
        catch (Exception exception)
        {
            ShowError(
                "자동 일정 취소 중 오류가 발생했습니다.",
                exception,
                "자동 일정 취소");
        }
        finally
        {
            SetBusy(false);
        }
    }

    // 역할: 선택 고정일정을 확인받은 뒤 FixedScheduleService.CancelAsync()로 취소합니다.
    private async void BtnCancelFixed_Click(object? sender, EventArgs e)
    {
        if (!TryGetSelectedFixedSchedule(out FixedScheduleListItem selected)
            || fixedScheduleService is null)
        {
            return;
        }

        DialogResult confirmation = MessageBox.Show(
            this,
            $"'{selected.Title}' 고정 일정을 취소하시겠습니까?",
            "고정 일정 취소",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (confirmation != DialogResult.Yes)
        {
            return;
        }

        SetBusy(true);
        try
        {
            // DB 행을 직접 삭제하지 않고 Service의 CancelAsync()를 호출합니다.
            bool cancelled =
                await fixedScheduleService.CancelAsync(selected.FixedScheduleId);
            if (!cancelled)
            {
                MessageBox.Show(
                    this,
                    "일정이 이미 취소되었거나 찾을 수 없습니다. 목록을 다시 조회합니다.",
                    "고정 일정 취소",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                await ReloadSchedulesAsync(showError: true);
                return;
            }

            await RefreshAfterChangeAsync();
        }
        catch (Exception exception)
        {
            ShowError(
                "고정 일정 취소 중 오류가 발생했습니다.",
                exception,
                "고정 일정 취소");
        }
        finally
        {
            SetBusy(false);
        }
    }

    // 역할: 데이터 변경 후 목록 재조회가 끝나면 MainForm용 DataChanged 이벤트를 발생시킵니다.
    private async Task RefreshAfterChangeAsync()
    {
        // 추가·수정·취소 성공 후 Service에서 DB 목록을 다시 조회한 다음 MainForm에 알립니다.
        if (await ReloadSchedulesAsync(showError: true))
        {
            DataChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    // 역할: 클릭한 Grid 행만 선택하고 다른 일정 종류 Grid의 선택을 해제합니다.
    private void ScheduleGrid_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (sender is not DataGridView grid || e.RowIndex < 0)
        {
            return;
        }

        DataGridView otherGrid = grid == automaticSchedulesGrid
            ? fixedSchedulesGrid
            : automaticSchedulesGrid;
        ClearGridSelection(otherGrid);
        grid.Rows[e.RowIndex].Selected = true;
        grid.CurrentCell = grid.Rows[e.RowIndex].Cells[Math.Max(0, e.ColumnIndex)];
        UpdateActionButtons();
    }

    // 역할: Grid 선택 변경에 따라 수정·취소 버튼 활성 상태를 다시 계산합니다.
    private void ScheduleGrid_SelectionChanged(object? sender, EventArgs e)
    {
        UpdateActionButtons();
    }

    // 역할: 자동일정 행을 더블클릭하면 수정 버튼과 동일한 동작을 실행합니다.
    private void AutomaticSchedulesGrid_CellDoubleClick(
        object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && btnEditAutomatic.Enabled)
        {
            BtnEditAutomatic_Click(sender, EventArgs.Empty);
        }
    }

    // 역할: 고정일정 행을 더블클릭하면 수정 버튼과 동일한 동작을 실행합니다.
    private void FixedSchedulesGrid_CellDoubleClick(
        object? sender,
        DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && btnEditFixed.Enabled)
        {
            BtnEditFixed_Click(sender, EventArgs.Empty);
        }
    }

    // 역할: 선택된 자동일정 DTO를 행의 Tag에서 꺼내고 선택되지 않았으면 안내합니다.
    private bool TryGetSelectedAutomaticSchedule(out ScheduleListItem schedule)
    {
        schedule = null!;
        if (automaticSchedulesGrid.SelectedRows.Count == 0
            || automaticSchedulesGrid.SelectedRows[0].Tag is not ScheduleListItem selected)
        {
            MessageBox.Show(
                this,
                "자동 일정 목록에서 대상을 선택하세요.",
                "일정 선택",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return false;
        }

        schedule = selected;
        return true;
    }

    // 역할: 선택된 고정일정 DTO를 행의 Tag에서 꺼내고 선택되지 않았으면 안내합니다.
    private bool TryGetSelectedFixedSchedule(out FixedScheduleListItem schedule)
    {
        schedule = null!;
        if (fixedSchedulesGrid.SelectedRows.Count == 0
            || fixedSchedulesGrid.SelectedRows[0].Tag is not FixedScheduleListItem selected)
        {
            MessageBox.Show(
                this,
                "고정 일정 목록에서 대상을 선택하세요.",
                "일정 선택",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return false;
        }

        schedule = selected;
        return true;
    }

    // 역할: 실행에 필요한 세 Service가 모두 주입되었는지 한 번에 확인합니다.
    private bool TryGetServices(
        out ScheduleService schedules,
        out FixedScheduleService fixedSchedules,
        out CategoryService categories)
    {
        schedules = scheduleService!;
        fixedSchedules = fixedScheduleService!;
        categories = categoryService!;
        return scheduleService is not null
            && fixedScheduleService is not null
            && categoryService is not null;
    }

    // 역할: 자동·고정일정 Grid에 공통 표시 설정을 적용합니다.
    private void ConfigureGrids()
    {
        ConfigureGrid(automaticSchedulesGrid);
        ConfigureGrid(fixedSchedulesGrid);
    }

    // 역할: 한 Grid의 읽기 전용 표시 방식, 헤더 높이, 행 높이를 설정합니다.
    private static void ConfigureGrid(DataGridView grid)
    {
        UiTheme.StyleGrid(grid);
        grid.AutoGenerateColumns = false;
        grid.ColumnHeadersHeight = 36;
        grid.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 35;
    }

    // 역할: 선택 일정 상태와 현재 작업 중 여부를 기준으로 수정·취소 버튼을 제어합니다.
    private void UpdateActionButtons()
    {
        bool hasAutomaticSelection =
            automaticSchedulesGrid.SelectedRows.Count > 0
            && automaticSchedulesGrid.SelectedRows[0].Tag is ScheduleListItem automatic
            && automatic.Status != ScheduleStatus.Cancelled;
        bool hasFixedSelection =
            fixedSchedulesGrid.SelectedRows.Count > 0
            && fixedSchedulesGrid.SelectedRows[0].Tag is FixedScheduleListItem fixedSchedule
            && fixedSchedule.Status == FixedScheduleStatus.Active;

        btnEditAutomatic.Enabled = !busy && hasAutomaticSelection;
        btnCancelAutomatic.Enabled = !busy && hasAutomaticSelection;
        btnEditFixed.Enabled = !busy && hasFixedSelection;
        btnCancelFixed.Enabled = !busy && hasFixedSelection;
    }

    // 역할: 조회·취소 처리 중 중복 작업을 막도록 커서와 주요 컨트롤을 잠급니다.
    private void SetBusy(bool value)
    {
        busy = value;
        UseWaitCursor = value;
        btnRefresh.Enabled = !value;
        btnAddAutomatic.Enabled = !value;
        btnAddFixed.Enabled = !value;
        automaticSchedulesGrid.Enabled = !value;
        fixedSchedulesGrid.Enabled = !value;
        UpdateActionButtons();
    }

    // 역할: Control의 Panel, 버튼, 배경에 프로젝트 공통 UiTheme을 적용합니다.
    private void ApplyTheme()
    {
        BackColor = UiTheme.Background;
        rootLayout.BackColor = UiTheme.Background;
        headerPanel.BackColor = UiTheme.Surface;
        automaticPanel.BackColor = UiTheme.Surface;
        fixedPanel.BackColor = UiTheme.Surface;

        UiTheme.StyleSecondaryButton(btnRefresh);
        UiTheme.StylePrimaryButton(btnAddAutomatic);
        UiTheme.StyleSecondaryButton(btnEditAutomatic);
        UiTheme.StyleSecondaryButton(btnCancelAutomatic);
        UiTheme.StylePrimaryButton(btnAddFixed);
        UiTheme.StyleSecondaryButton(btnEditFixed);
        UiTheme.StyleSecondaryButton(btnCancelFixed);

        Color danger = Color.FromArgb(184, 57, 57);
        btnCancelAutomatic.ForeColor = danger;
        btnCancelFixed.ForeColor = danger;
    }

    // 역할: Grid의 선택 행과 현재 셀을 모두 해제합니다.
    private static void ClearGridSelection(DataGridView grid)
    {
        grid.ClearSelection();
        grid.CurrentCell = null;
    }

    // 역할: Service DTO의 색상 키를 안전하게 변환하여 카테고리 셀에 표시합니다.
    private static void ApplyCategoryColor(DataGridViewRow row, string? colorKey)
    {
        Color color = TryParseCategoryColor(colorKey, out Color parsedColor)
            ? parsedColor
            : UiTheme.Muted;

        row.Cells[1].Style.ForeColor = color;
        row.Cells[1].Style.Font = new Font(UiTheme.BodyFont, FontStyle.Bold);
    }

    // 역할: #RRGGBB 또는 알려진 색상 이름을 검사하고 안전하게 Color로 변환합니다.
    private static bool TryParseCategoryColor(string? colorKey, out Color color)
    {
        color = UiTheme.Muted;

        if (string.IsNullOrWhiteSpace(colorKey))
        {
            return false;
        }

        string normalizedColorKey = colorKey.Trim();

        if (normalizedColorKey.Length == 7
            && normalizedColorKey[0] == '#'
            && int.TryParse(
                normalizedColorKey.AsSpan(1),
                NumberStyles.HexNumber,
                CultureInfo.InvariantCulture,
                out int rgb))
        {
            color = Color.FromArgb(
                (rgb >> 16) & 0xFF,
                (rgb >> 8) & 0xFF,
                rgb & 0xFF);

            return true;
        }

        Color namedColor = Color.FromName(normalizedColorKey);

        if (!namedColor.IsKnownColor || namedColor.A == 0)
        {
            return false;
        }

        color = namedColor;
        return true;
    }

    // 역할: 분 단위 예상시간을 사용자가 읽기 쉬운 시간·분 문자열로 변환합니다.
    private static string FormatMinutes(int totalMinutes)
    {
        int hours = totalMinutes / 60;
        int minutes = totalMinutes % 60;
        return hours > 0 && minutes > 0
            ? $"{hours}시간 {minutes}분"
            : hours > 0
                ? $"{hours}시간"
                : $"{minutes}분";
    }

    // 역할: 우선순위 enum 값을 화면용 한글 문구로 변환합니다.
    private static string GetPriorityText(SchedulePriority priority)
    {
        return priority switch
        {
            SchedulePriority.Low => "낮음",
            SchedulePriority.Normal => "보통",
            SchedulePriority.High => "높음",
            _ => priority.ToString()
        };
    }

    // 역할: 자동일정 상태 enum 값을 화면용 한글 문구로 변환합니다.
    private static string GetScheduleStatusText(ScheduleStatus status)
    {
        return status switch
        {
            ScheduleStatus.Active => "진행 중",
            ScheduleStatus.Completed => "완료",
            ScheduleStatus.Cancelled => "취소",
            _ => status.ToString()
        };
    }

    // 역할: 고정일정 상태 enum 값을 화면용 한글 문구로 변환합니다.
    private static string GetFixedScheduleStatusText(FixedScheduleStatus status)
    {
        return status switch
        {
            FixedScheduleStatus.Active => "진행 중",
            FixedScheduleStatus.Cancelled => "취소",
            _ => status.ToString()
        };
    }

    // 역할: 기본 생성자로 열려 Service가 없을 때 필요한 연결 작업을 안내합니다.
    private void ShowServiceConnectionMessage()
    {
        MessageBox.Show(
            this,
            "일정 관리 Service가 연결되지 않았습니다. MainForm에서 Service를 전달해 주세요.",
            "일정 관리",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    // 역할: 일정 관리 Service 또는 DB 예외를 기능별 문구와 함께 표시합니다.
    private void ShowError(string message, Exception exception, string caption)
    {
        MessageBox.Show(
            this,
            $"{message}{Environment.NewLine}{exception.Message}",
            caption,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }
}
