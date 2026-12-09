using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Service;
using TimeBudget.Ui;

namespace TimeBudget.Forms;

public enum ScheduleKind
{
    Automatic,
    Fixed
}

/// <summary>
/// 자동 일정과 고정 일정의 추가·수정을 함께 처리하는 입력 창입니다.
/// </summary>
public partial class ScheduleAddForm : Form
{
    // 실제 실행 시 MainForm 또는 ScheduleManagementControl에서 전달받는 Service입니다.
    // Form은 Repository나 SQL에 직접 접근하지 않고 이 Service들만 호출합니다.
    private ScheduleService? scheduleService;
    private FixedScheduleService? fixedScheduleService;
    private CategoryService? categoryService;

    // 수정 모드일 때 UpdateAsync()에 전달할 원본 ID입니다.
    // 두 종류 가운데 현재 수정하는 일정의 ID 하나만 값을 가집니다.
    private int? editingScheduleId;
    private int? editingFixedScheduleId;
    private int? editingOriginalCategoryId;

    // 카테고리 조회가 끝난 뒤 기존 일정의 카테고리를 다시 선택하기 위한 임시 값입니다.
    private int? pendingCategoryId;
    private string? pendingCategoryName;
    private bool categoriesLoaded;
    private bool saving;

    // [Designer용 기본 생성자]
    // Windows Forms Designer가 화면을 열기 위해 필요합니다.
    // Service를 받지 않으므로 실제 일정 조회·저장 경로에서는 아래 실행용 생성자를 사용해야 합니다.
    public ScheduleAddForm()
    {
        InitializeComponent();
        UiTheme.EnableDateTimePickerMouseWheel(this);
        ApplyTheme();

        SetInitialDate(DateTime.Today);
        dtpFixedStartTime.Value = DateTime.Today.AddHours(20);
        dtpFixedEndTime.Value = DateTime.Today.AddHours(21);
        nudExpectedHours.Value = 1;
        rdoAutomatic.Checked = true;
        UpdateScheduleTypeView();
    }

    // [실행용 생성자] 세 Service와 최초 일정 종류·날짜를 전달받아 실제 조회와 저장을 준비합니다.
    public ScheduleAddForm(
        ScheduleService scheduleService,
        FixedScheduleService fixedScheduleService,
        CategoryService categoryService,
        ScheduleKind initialKind,
        DateTime? initialDate = null)
        : this()
    {
        // 호출 화면이 조립한 Service를 전달받아 카테고리 조회와 일정 저장에 사용합니다.
        this.scheduleService = scheduleService
            ?? throw new ArgumentNullException(nameof(scheduleService));
        this.fixedScheduleService = fixedScheduleService
            ?? throw new ArgumentNullException(nameof(fixedScheduleService));
        this.categoryService = categoryService
            ?? throw new ArgumentNullException(nameof(categoryService));

        SetScheduleKind(initialKind);
        if (initialDate.HasValue)
        {
            SetInitialDate(initialDate.Value);
        }
    }

    // 화면에 입력된 공통값과 일정 종류를 외부 연결 코드가 읽을 때 사용하는 속성입니다.
    public string ScheduleTitle => txtTitle.Text;

    public string SelectedCategory => GetCategoryName(cboCategory.SelectedItem);

    public int? SelectedCategoryId =>
        (cboCategory.SelectedItem as Category)?.CategoryId;

    public string? SelectedCategoryColorKey =>
        (cboCategory.SelectedItem as Category)?.ColorKey;

    public bool IsFixedSchedule => rdoFixed.Checked;

    public DateTime SelectedDate => IsFixedSchedule
        ? dtpFixedDate.Value.Date
        : dtpAutoStartDate.Value.Date;

    public DateTime? SelectedEndDate => IsFixedSchedule
        ? null
        : dtpAutoDeadline.Value.Date;

    public DateTime? StartTime => IsFixedSchedule
        ? SelectedDate.Add(dtpFixedStartTime.Value.TimeOfDay)
        : null;

    public DateTime? EndTime => IsFixedSchedule
        ? SelectedDate.Add(dtpFixedEndTime.Value.TimeOfDay)
        : null;

    /// <summary>
    /// MainForm 등 외부 화면이 선택한 날짜를 자동 일정 시작일·마감일과
    /// 고정 일정 날짜의 기본값으로 지정합니다.
    /// </summary>
    public void SetInitialDate(DateTime date)
    {
        DateTime initialDate = date.Date;
        dtpAutoStartDate.Value = ClampToPickerRange(dtpAutoStartDate, initialDate);
        dtpAutoDeadline.Value = ClampToPickerRange(dtpAutoDeadline, initialDate);
        dtpFixedDate.Value = ClampToPickerRange(dtpFixedDate, initialDate);
    }

    // 역할: 외부에서 지정한 일정 종류에 맞게 자동/고정 라디오 버튼과 입력 영역을 전환합니다.
    public void SetScheduleKind(ScheduleKind kind)
    {
        bool isFixed = kind == ScheduleKind.Fixed;
        rdoFixed.Checked = isFixed;
        rdoAutomatic.Checked = !isFixed;
        UpdateScheduleTypeView();
    }

    /// <summary>
    /// 활성 카테고리 Service 결과를 ComboBox에 표시합니다.
    /// </summary>
    public void SetCategories(
        IEnumerable<Category> categories,
        int? selectedCategoryId = null)
    {
        ArgumentNullException.ThrowIfNull(categories);

        // CategoryService.GetActiveAsync()가 반환한 실제 Category 객체를 ComboBox에 넣습니다.
        // 화면에 카테고리 이름을 하드코딩하지 않고 반환 객체의 Name과 CategoryId를 사용합니다.
        int? categoryIdToKeep = selectedCategoryId
            ?? pendingCategoryId
            ?? SelectedCategoryId;

        cboCategory.BeginUpdate();
        try
        {
            cboCategory.Items.Clear();
            cboCategory.DisplayMember = nameof(Category.Name);
            cboCategory.ValueMember = nameof(Category.CategoryId);

            foreach (Category category in categories)
            {
                // 새 일정에는 활성 카테고리만 표시합니다. 다만 수정 중인 일정이
                // 이미 사용 중지된 카테고리를 참조한다면 그 원본 한 건은 보존합니다.
                if (category.IsActive || category.CategoryId == categoryIdToKeep)
                {
                    cboCategory.Items.Add(category);
                }
            }
        }
        finally
        {
            cboCategory.EndUpdate();
        }

        int matchingIndex = FindCategoryIndex(categoryIdToKeep, pendingCategoryName);
        cboCategory.SelectedIndex = matchingIndex >= 0
            ? matchingIndex
            : (cboCategory.Items.Count > 0 ? 0 : -1);

        pendingCategoryId = null;
        pendingCategoryName = null;
    }

    /// <summary>
    /// ScheduleService.GetByIdAsync()로 다시 조회한 최신 자동 일정 원본을 채웁니다.
    /// </summary>
    public void PrepareForEdit(Schedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        // ScheduleService.GetByIdAsync()가 반환한 최신 Schedule 원본으로 수정 화면을 채웁니다.
        editingScheduleId = schedule.ScheduleId;
        editingFixedScheduleId = null;
        editingOriginalCategoryId = schedule.CategoryId;
        pendingCategoryId = schedule.CategoryId;
        txtTitle.Text = schedule.Title;
        txtMemo.Text = schedule.Memo ?? string.Empty;
        dtpAutoStartDate.Value = ClampToPickerRange(
            dtpAutoStartDate,
            schedule.StartDate.Date);
        dtpAutoDeadline.Value = ClampToPickerRange(
            dtpAutoDeadline,
            schedule.Deadline.Date);
        nudExpectedHours.Value = Math.Min(
            nudExpectedHours.Maximum,
            schedule.EstimatedMinutes / 60);
        nudExpectedMinutes.Value = schedule.EstimatedMinutes % 60;
        cboPriority.SelectedIndex = schedule.Priority switch
        {
            SchedulePriority.Low => 0,
            SchedulePriority.Normal => 1,
            SchedulePriority.High => 2,
            _ => 1
        };
        chkWeekdayAllowed.Checked = schedule.AllowWeekday;
        chkWeekendAllowed.Checked = schedule.AllowWeekend;
        SetScheduleKind(ScheduleKind.Automatic);
        ConfigureEditMode();
        SelectPendingCategoryIfAvailable();
    }

    /// <summary>
    /// FixedScheduleService.GetByIdAsync()로 다시 조회한 최신 고정 일정 원본을 채웁니다.
    /// </summary>
    public void PrepareForEdit(FixedSchedule schedule)
    {
        ArgumentNullException.ThrowIfNull(schedule);

        // FixedScheduleService.GetByIdAsync()가 반환한 최신 FixedSchedule 원본으로 화면을 채웁니다.
        editingScheduleId = null;
        editingFixedScheduleId = schedule.FixedScheduleId;
        editingOriginalCategoryId = schedule.CategoryId;
        pendingCategoryId = schedule.CategoryId;
        txtTitle.Text = schedule.Title;
        txtMemo.Text = schedule.Memo ?? string.Empty;
        dtpFixedDate.Value = ClampToPickerRange(
            dtpFixedDate,
            schedule.FixedDate.Date);
        dtpFixedStartTime.Value = dtpFixedStartTime.Value.Date.Add(schedule.StartTime);
        dtpFixedEndTime.Value = dtpFixedEndTime.Value.Date.Add(schedule.EndTime);
        SetScheduleKind(ScheduleKind.Fixed);
        ConfigureEditMode();
        SelectPendingCategoryIfAvailable();
    }

    /// <summary>
    /// 기존 화면 연결 코드와의 호환을 위한 입력값 채우기 메서드입니다.
    /// 실제 수정 저장에는 ID가 포함된 Schedule 또는 FixedSchedule 오버로드를 사용합니다.
    /// </summary>
    public void PrepareForEdit(
        string title,
        bool isFixed,
        string category,
        DateTime date,
        DateTime? endDate = null,
        DateTime? startTime = null,
        DateTime? endTime = null)
    {
        txtTitle.Text = title ?? string.Empty;
        pendingCategoryName = category;

        if (isFixed)
        {
            dtpFixedDate.Value = ClampToPickerRange(dtpFixedDate, date.Date);
            if (startTime.HasValue)
            {
                dtpFixedStartTime.Value =
                    dtpFixedStartTime.Value.Date.Add(startTime.Value.TimeOfDay);
            }

            if (endTime.HasValue)
            {
                dtpFixedEndTime.Value =
                    dtpFixedEndTime.Value.Date.Add(endTime.Value.TimeOfDay);
            }
        }
        else
        {
            dtpAutoStartDate.Value = ClampToPickerRange(dtpAutoStartDate, date.Date);
            dtpAutoDeadline.Value = ClampToPickerRange(
                dtpAutoDeadline,
                (endDate ?? date).Date);
        }

        SetScheduleKind(isFixed ? ScheduleKind.Fixed : ScheduleKind.Automatic);
        ConfigureEditMode();
        SelectPendingCategoryIfAvailable();
    }

    // 역할: 카테고리 추가·비활성화 등 외부 변경 후 활성 카테고리 목록을 다시 조회합니다.
    public async Task ReloadCategoriesAsync()
    {
        await LoadCategoriesAsync(showError: true);
    }

    // 역할: Form이 처음 표시될 때 카테고리 조회를 시작하는 비동기 화면 이벤트입니다.
    private async void ScheduleAddForm_Shown(object? sender, EventArgs e)
    {
        // 생성자에서 DB를 조회하지 않고, Form이 실제로 표시된 뒤 한 번만 조회합니다.
        if (!categoriesLoaded)
        {
            await LoadCategoriesAsync(showError: true);
        }
    }

    // 역할: CategoryService의 반환 목록을 ComboBox에 반영하고 성공 여부를 반환합니다.
    private async Task<bool> LoadCategoriesAsync(bool showError)
    {
        // 이 null 검사는 기본 생성자가 실행 경로에서 잘못 사용됐을 때의 방어 코드입니다.
        // 실행용 생성자로 열었다면 categoryService는 위 생성자에서 이미 할당되어 있습니다.
        if (categoryService is null)
        {
            if (showError)
            {
                MessageBox.Show(
                    this,
                    "카테고리 Service가 연결되지 않았습니다.",
                    "카테고리 조회",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            return false;
        }

        try
        {
            // GetActiveAsync()의 비동기 반환형 Task<List<Category>>를 await하여
            // 실제 반환값인 List<Category>를 받은 뒤 ComboBox에 표시합니다.
            List<Category> categories = await categoryService.GetActiveAsync();

            if (pendingCategoryId.HasValue &&
                categories.All(category =>
                    category.CategoryId != pendingCategoryId.Value))
            {
                Category? existingCategory =
                    await categoryService.GetByIdAsync(pendingCategoryId.Value);
                if (existingCategory is not null)
                {
                    categories.Add(existingCategory);
                }
            }

            SetCategories(categories, pendingCategoryId);
            categoriesLoaded = true;
            return true;
        }
        catch (Exception exception)
        {
            if (showError)
            {
                ShowError(
                    "카테고리를 불러오지 못했습니다.",
                    exception,
                    "카테고리 조회");
            }

            return false;
        }
    }

    // 역할: 저장 버튼 클릭을 받아 입력 종류에 맞는 저장 메서드를 호출하고 성공 시 창을 닫습니다.
    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (saving)
        {
            return;
        }

        if (scheduleService is null || fixedScheduleService is null)
        {
            MessageBox.Show(
                this,
                "일정 Service가 연결되지 않았습니다. MainForm에서 Service를 전달해 주세요.",
                "일정 저장",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        SetSaving(true);
        try
        {
            // 사용자가 선택한 일정 종류에 따라 해당 DTO와 Service 저장 흐름으로 분기합니다.
            bool saved = IsFixedSchedule
                ? await SaveFixedScheduleAsync()
                : await SaveAutomaticScheduleAsync();

            if (saved)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        catch (Exception exception)
        {
            ShowError(
                "일정 저장 중 오류가 발생했습니다.",
                exception,
                "일정 저장");
        }
        finally
        {
            SetSaving(false);
        }
    }

    // 역할: 자동일정 DTO 검증 후 추가 또는 수정 Service를 호출합니다.
    private async Task<bool> SaveAutomaticScheduleAsync()
    {
        // 화면 입력을 실제 CreateScheduleRequest DTO로 변환합니다.
        if (scheduleService is null
            || !TryCreateAutomaticRequest(out CreateScheduleRequest request))
        {
            return false;
        }

        if (editingFixedScheduleId.HasValue)
        {
            ShowValidationMessage("수정 중에는 일정 종류를 변경할 수 없습니다.", rdoFixed);
            return false;
        }

        ScheduleService.ScheduleValidationResult validationResult =
            await scheduleService.ValidateCreateSchedule(
                request,
                allowPastDeadline: editingScheduleId.HasValue,
                allowedInactiveCategoryId: editingOriginalCategoryId);

        // Service가 반환한 검증 열거형을 해석해 사용자에게 정확한 입력 오류를 안내합니다.
        if (!HandleAutomaticValidationResult(validationResult))
        {
            return false;
        }

        if (editingScheduleId.HasValue)
        {
            // 수정 모드에서는 원본 ID와 DTO를 UpdateAsync()에 전달합니다.
            bool updated =
                await scheduleService.UpdateAsync(editingScheduleId.Value, request);
            if (!updated)
            {
                MessageBox.Show(
                    this,
                    "자동 일정이 이미 취소되었거나 찾을 수 없습니다.",
                    "일정 수정",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            return updated;
        }

        // 수정 ID가 없으면 새 자동일정을 추가하고 생성된 ID를 Service에서 반환받습니다.
        _ = await scheduleService.AddAsync(request);
        return true;
    }

    // 역할: 고정일정 DTO 검증 후 추가 또는 수정 Service를 호출합니다.
    private async Task<bool> SaveFixedScheduleAsync()
    {
        // 화면 입력을 실제 CreateFixedScheduleRequest DTO로 변환합니다.
        if (fixedScheduleService is null
            || !TryCreateFixedScheduleRequest(out CreateFixedScheduleRequest request))
        {
            return false;
        }

        if (editingScheduleId.HasValue)
        {
            ShowValidationMessage("수정 중에는 일정 종류를 변경할 수 없습니다.", rdoAutomatic);
            return false;
        }

        FixedScheduleService.ScheduleValidationResult validationResult =
            await fixedScheduleService.ValidateCreateFixedSchedule(
                request,
                allowedInactiveCategoryId: editingOriginalCategoryId);

        // 고정일정 Service가 반환한 검증 열거형을 화면 안내로 변환합니다.
        if (!HandleFixedValidationResult(validationResult))
        {
            return false;
        }

        if (editingFixedScheduleId.HasValue)
        {
            // 수정 모드에서는 최신 원본의 ID와 DTO를 UpdateAsync()에 전달합니다.
            bool updated = await fixedScheduleService.UpdateAsync(
                editingFixedScheduleId.Value,
                request);
            if (!updated)
            {
                MessageBox.Show(
                    this,
                    "고정 일정이 이미 취소되었거나 찾을 수 없습니다.",
                    "일정 수정",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }

            return updated;
        }

        // 수정 ID가 없으면 새 고정일정을 추가하고 생성된 ID를 Service에서 반환받습니다.
        _ = await fixedScheduleService.AddAsync(request);
        return true;
    }

    // 역할: 자동일정 Service의 검증 열거형을 사용자 안내와 포커스 이동으로 변환합니다.
    private bool HandleAutomaticValidationResult(
        ScheduleService.ScheduleValidationResult validationResult)
    {
        // 자동일정 Service의 모든 검증 결과를 해당 입력 컨트롤과 안내 문구에 연결합니다.
        switch (validationResult)
        {
            case ScheduleService.ScheduleValidationResult.Success:
                return true;
            case ScheduleService.ScheduleValidationResult.InvalidTitleEmpty:
                ShowValidationMessage("일정 제목을 입력하세요.", txtTitle);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidTitleLength:
                ShowValidationMessage("일정 제목은 100자 이내로 입력하세요.", txtTitle);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidMemoLength:
                ShowValidationMessage(
                    "일정 메모가 저장 가능한 길이를 초과했습니다.",
                    txtMemo);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidCategory:
                ShowValidationMessage(
                    "현재 사용할 수 있는 카테고리를 선택하세요.",
                    cboCategory);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidDeadline:
                ShowValidationMessage(
                    "마감일은 시작 가능일보다 빠를 수 없습니다.",
                    dtpAutoDeadline);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidPastDeadline:
                ShowValidationMessage(
                    "새 자동 일정의 마감일은 오늘보다 과거일 수 없습니다.",
                    dtpAutoDeadline);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidPriority:
                ShowValidationMessage("올바른 우선순위를 선택하세요.", cboPriority);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidEstimatedMinutes:
                ShowValidationMessage(
                    "예상 작업 시간을 1분 이상 입력하세요.",
                    nudExpectedHours);
                break;
            case ScheduleService.ScheduleValidationResult.InvalidAllowedDays:
                ShowValidationMessage(
                    "평일 또는 주말 중 하나 이상을 허용하세요.",
                    chkWeekdayAllowed);
                break;
            default:
                MessageBox.Show(
                    this,
                    "알 수 없는 자동 일정 입력 검증 결과입니다.",
                    "입력 확인",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                break;
        }

        return false;
    }

    // 역할: 고정일정 Service의 검증 열거형을 사용자 안내와 포커스 이동으로 변환합니다.
    private bool HandleFixedValidationResult(
        FixedScheduleService.ScheduleValidationResult validationResult)
    {
        // 고정일정 Service의 모든 검증 결과를 해당 입력 컨트롤과 안내 문구에 연결합니다.
        switch (validationResult)
        {
            case FixedScheduleService.ScheduleValidationResult.Success:
                return true;
            case FixedScheduleService.ScheduleValidationResult.InvalidTitleEmpty:
                ShowValidationMessage("일정 제목을 입력하세요.", txtTitle);
                break;
            case FixedScheduleService.ScheduleValidationResult.InvalidTitleLength:
                ShowValidationMessage("일정 제목은 100자 이내로 입력하세요.", txtTitle);
                break;
            case FixedScheduleService.ScheduleValidationResult.InvalidMemoLength:
                ShowValidationMessage(
                    "일정 메모가 저장 가능한 길이를 초과했습니다.",
                    txtMemo);
                break;
            case FixedScheduleService.ScheduleValidationResult.InvalidCategory:
                ShowValidationMessage(
                    "현재 사용할 수 있는 카테고리를 선택하세요.",
                    cboCategory);
                break;
            case FixedScheduleService.ScheduleValidationResult.InvalidFixedTimeOutsideDay:
                ShowValidationMessage(
                    "시작 시간과 종료 시간은 하루 범위 안이어야 합니다.",
                    dtpFixedStartTime);
                break;
            case FixedScheduleService.ScheduleValidationResult.InvalidFixedTimeOrder:
                ShowValidationMessage(
                    "고정 일정의 종료 시간은 시작 시간보다 뒤여야 합니다.",
                    dtpFixedEndTime);
                break;
            case FixedScheduleService.ScheduleValidationResult.InvalidFixedTimePrecision:
                ShowValidationMessage(
                    "고정 일정의 시작 시간과 종료 시간은 30분 단위로 입력하세요.",
                    dtpFixedStartTime);
                break;
            default:
                MessageBox.Show(
                    this,
                    "알 수 없는 고정 일정 입력 검증 결과입니다.",
                    "입력 확인",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                break;
        }

        return false;
    }

    // 역할: 자동일정 입력 컨트롤 값을 CreateScheduleRequest DTO로 조립합니다.
    private bool TryCreateAutomaticRequest(out CreateScheduleRequest request)
    {
        request = null!;
        if (!TryGetCommonInput(out int categoryId, out string title, out string? memo))
        {
            return false;
        }

        DateTime startDate = dtpAutoStartDate.Value.Date;
        DateTime deadline = dtpAutoDeadline.Value.Date;
        if (deadline < startDate)
        {
            ShowValidationMessage(
                "마감일은 시작 가능일보다 빠를 수 없습니다.",
                dtpAutoDeadline);
            return false;
        }

        int estimatedMinutes = checked(
            (int)nudExpectedHours.Value * 60 + (int)nudExpectedMinutes.Value);
        if (estimatedMinutes <= 0)
        {
            ShowValidationMessage(
                "예상 작업 시간을 1분 이상 입력하세요.",
                nudExpectedHours);
            return false;
        }

        if (!chkWeekdayAllowed.Checked && !chkWeekendAllowed.Checked)
        {
            ShowValidationMessage(
                "평일 또는 주말 중 하나 이상을 허용하세요.",
                chkWeekdayAllowed);
            return false;
        }

        SchedulePriority priority = cboPriority.SelectedIndex switch
        {
            0 => SchedulePriority.Low,
            1 => SchedulePriority.Normal,
            2 => SchedulePriority.High,
            _ => SchedulePriority.Normal
        };

        request = new CreateScheduleRequest
        {
            CategoryId = categoryId,
            Title = title,
            Memo = memo,
            StartDate = startDate,
            Deadline = deadline,
            Priority = priority,
            EstimatedMinutes = estimatedMinutes,
            AllowWeekday = chkWeekdayAllowed.Checked,
            AllowWeekend = chkWeekendAllowed.Checked
        };
        return true;
    }

    // 역할: 고정일정 입력 컨트롤 값을 CreateFixedScheduleRequest DTO로 조립합니다.
    private bool TryCreateFixedScheduleRequest(out CreateFixedScheduleRequest request)
    {
        request = null!;
        if (!TryGetCommonInput(out int categoryId, out string title, out string? memo))
        {
            return false;
        }

        TimeSpan startTime = dtpFixedStartTime.Value.TimeOfDay;
        TimeSpan endTime = dtpFixedEndTime.Value.TimeOfDay;
        if (startTime >= endTime)
        {
            ShowValidationMessage(
                "고정 일정의 종료 시간은 시작 시간보다 뒤여야 합니다.",
                dtpFixedEndTime);
            return false;
        }

        long thirtyMinuteTicks = TimeSpan.FromMinutes(30).Ticks;
        if (startTime.Ticks % thirtyMinuteTicks != 0
            || endTime.Ticks % thirtyMinuteTicks != 0)
        {
            ShowValidationMessage(
                "고정 일정의 시작 시간과 종료 시간은 30분 단위로 입력하세요.",
                dtpFixedStartTime);
            return false;
        }

        request = new CreateFixedScheduleRequest
        {
            CategoryId = categoryId,
            Title = title,
            Memo = memo,
            FixedDate = dtpFixedDate.Value.Date,
            StartTime = startTime,
            EndTime = endTime
        };
        return true;
    }

    // 역할: 두 일정에서 공통으로 사용하는 제목·카테고리·메모를 읽고 기본 입력을 확인합니다.
    private bool TryGetCommonInput(
        out int categoryId,
        out string title,
        out string? memo)
    {
        categoryId = 0;
        title = txtTitle.Text.Trim();
        memo = string.IsNullOrWhiteSpace(txtMemo.Text)
            ? null
            : txtMemo.Text.Trim();

        if (title.Length == 0)
        {
            ShowValidationMessage("일정 제목을 입력하세요.", txtTitle);
            return false;
        }

        if (title.Length > 100)
        {
            ShowValidationMessage("일정 제목은 100자 이내로 입력하세요.", txtTitle);
            return false;
        }

        if (cboCategory.SelectedItem is not Category category)
        {
            ShowValidationMessage("카테고리를 선택하세요.", cboCategory);
            return false;
        }

        categoryId = category.CategoryId;
        return true;
    }

    // 역할: 일정 종류 변경을 막고 제목과 저장 버튼을 수정 모드 표시로 바꿉니다.
    private void ConfigureEditMode()
    {
        rdoAutomatic.Enabled = false;
        rdoFixed.Enabled = false;
        Text = "일정 수정";
        lblTitle.Text = "일정 수정";
        lblSubtitle.Text = "최신 일정 정보를 확인하고 변경할 내용을 입력하세요.";
        btnAdd.Text = "수정 완료";
    }

    // 역할: 카테고리 조회가 끝난 뒤 수정 원본의 카테고리를 다시 선택합니다.
    private void SelectPendingCategoryIfAvailable()
    {
        if (!categoriesLoaded)
        {
            return;
        }

        int matchingIndex = FindCategoryIndex(pendingCategoryId, pendingCategoryName);
        if (matchingIndex >= 0)
        {
            cboCategory.SelectedIndex = matchingIndex;
            pendingCategoryId = null;
            pendingCategoryName = null;
        }
    }

    // 역할: Category ID를 우선 사용하고 필요한 경우 이름을 사용해 ComboBox 항목 위치를 찾습니다.
    private int FindCategoryIndex(int? categoryId, string? categoryName)
    {
        for (int index = 0; index < cboCategory.Items.Count; index++)
        {
            if (cboCategory.Items[index] is not Category category)
            {
                continue;
            }

            if ((categoryId.HasValue && category.CategoryId == categoryId.Value)
                || (!string.IsNullOrWhiteSpace(categoryName)
                    && string.Equals(
                        category.Name,
                        categoryName,
                        StringComparison.OrdinalIgnoreCase)))
            {
                return index;
            }
        }

        return -1;
    }

    // 역할: 외부 날짜가 DateTimePicker 허용 범위를 벗어나지 않도록 최소·최대값으로 제한합니다.
    private static DateTime ClampToPickerRange(DateTimePicker picker, DateTime value)
    {
        if (value < picker.MinDate)
        {
            return picker.MinDate;
        }

        if (value > picker.MaxDate)
        {
            return picker.MaxDate;
        }

        return value;
    }

    // 역할: 자동/고정 라디오 버튼 선택이 바뀌면 해당 입력 영역을 갱신합니다.
    private void ScheduleType_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton radioButton && radioButton.Checked)
        {
            UpdateScheduleTypeView();
        }
    }

    // 역할: 별도의 카테고리 설정 창을 열고, 닫힌 뒤 ComboBox 목록을 다시 불러옵니다.
    private async void BtnCategorySettings_Click(object? sender, EventArgs e)
    {
        if (categoryService is null)
        {
            MessageBox.Show(
                this,
                "카테고리 Service가 연결되지 않았습니다.",
                "카테고리 설정",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        // 설정 창에서 색상 변경·추가·삭제 후에도 기존 선택을 가능한 한 유지합니다.
        pendingCategoryId = SelectedCategoryId;

        using CategoryColorForm categoryForm = new(categoryService);
        categoryForm.ShowDialog(this);

        await LoadCategoriesAsync(showError: true);
    }

    // 역할: ComboBox 항목에서 화면 표시용 카테고리 이름을 안전하게 꺼냅니다.
    private static string GetCategoryName(object? categoryItem)
    {
        return categoryItem switch
        {
            Category category => category.Name,
            null => string.Empty,
            _ => categoryItem.ToString() ?? string.Empty
        };
    }

    // 역할: 선택한 일정 종류에 맞는 Panel, 설명 문구, 강조 색상을 표시합니다.
    private void UpdateScheduleTypeView()
    {
        bool isAutomatic = rdoAutomatic.Checked;

        pnlAutomaticFields.Visible = isAutomatic;
        pnlFixedFields.Visible = !isAutomatic;
        lblTypeDescription.Text = isAutomatic
            ? "할 일과 조건을 입력하면 이후 자동배치 기능에서 시간을 계산합니다."
            : "날짜와 30분 단위 시작·종료 시간을 직접 지정하는 일정입니다.";
        lblTypeDescription.ForeColor = isAutomatic ? UiTheme.Auto : UiTheme.Warning;

        StyleTypeOption(rdoAutomatic, isAutomatic, UiTheme.Auto, UiTheme.AutoSoft);
        StyleTypeOption(rdoFixed, !isAutomatic, UiTheme.Fixed, UiTheme.FixedSoft);
    }

    // 역할: 중복 저장을 막기 위해 저장 중 커서와 입력 컨트롤 활성 상태를 관리합니다.
    private void SetSaving(bool value)
    {
        saving = value;
        UseWaitCursor = value;
        scrollPanel.Enabled = !value;
        btnAdd.Enabled = !value;
        btnCancel.Enabled = !value;
    }

    // 역할: 입력 오류를 안내하고 사용자가 수정해야 할 컨트롤로 포커스를 이동합니다.
    private void ShowValidationMessage(string message, Control focusControl)
    {
        MessageBox.Show(
            this,
            message,
            "입력 확인",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
        focusControl.Focus();
    }

    // 역할: Service 또는 DB 호출 예외를 기능별 문구와 함께 사용자에게 표시합니다.
    private void ShowError(string message, Exception exception, string caption)
    {
        MessageBox.Show(
            this,
            $"{message}{Environment.NewLine}{exception.Message}",
            caption,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    // 역할: 프로젝트 공통 UiTheme을 Form과 주요 입력 컨트롤에 적용합니다.
    private void ApplyTheme()
    {
        BackColor = UiTheme.Background;
        rootLayout.BackColor = UiTheme.Background;
        scrollPanel.BackColor = UiTheme.Background;
        contentLayout.BackColor = UiTheme.Background;
        footerPanel.BackColor = UiTheme.Surface;

        UiTheme.StylePrimaryButton(btnAdd);
        UiTheme.StyleSecondaryButton(btnCancel);
        UiTheme.StyleSecondaryButton(btnCategorySettings);

        StyleTextInput(txtTitle);
        StyleTextInput(txtMemo);
        StyleComboBox(cboCategory);
        StyleComboBox(cboPriority);
    }

    // 역할: 선택 여부에 따라 일정 종류 라디오 버튼의 색상과 테두리를 설정합니다.
    private static void StyleTypeOption(
        RadioButton option,
        bool selected,
        Color accent,
        Color selectedBackground)
    {
        option.BackColor = selected ? selectedBackground : UiTheme.SurfaceAlt;
        option.ForeColor = selected ? accent : UiTheme.Muted;
        option.FlatAppearance.BorderColor = selected ? accent : UiTheme.Line;
        option.FlatAppearance.BorderSize = 1;
    }

    // 역할: TextBox에 프로젝트 공통 입력 스타일을 적용합니다.
    private static void StyleTextInput(TextBox textBox)
    {
        textBox.BackColor = UiTheme.Surface;
        textBox.ForeColor = UiTheme.Text;
        textBox.BorderStyle = BorderStyle.FixedSingle;
        textBox.Font = UiTheme.BodyFont;
    }

    // 역할: ComboBox에 프로젝트 공통 입력 스타일을 적용합니다.
    private static void StyleComboBox(ComboBox comboBox)
    {
        comboBox.BackColor = UiTheme.Surface;
        comboBox.ForeColor = UiTheme.Text;
        comboBox.FlatStyle = FlatStyle.Flat;
        comboBox.Font = UiTheme.BodyFont;
    }
}
