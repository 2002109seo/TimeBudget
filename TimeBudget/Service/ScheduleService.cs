using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 사용자가 입력한 자동 일정의 조회·등록·수정·취소 기능을 담당합니다.
/// 자동배치 시간 계산은 이 클래스가 아니라 ScheduleAllocationService가 담당합니다.
/// </summary>
public sealed class ScheduleService
{
    private readonly ScheduleRepository _scheduleRepository;
    private readonly CategoryRepository _categoryRepository;

    public enum ScheduleValidationResult {
        /// <summary>모든 입력 조건을 통과했습니다.</summary>
        Success,

        /// <summary>일정 제목이 비어 있습니다.</summary>
        InvalidTitleEmpty,
        /// <summary>일정 제목이 최대 길이인 100자를 초과했습니다.</summary>
        InvalidTitleLength,
        /// <summary>일정 메모가 저장 가능한 길이를 초과했습니다.</summary>
        InvalidMemoLength,
        /// <summary>유효한 카테고리를 선택하지 않았습니다.</summary>
        InvalidCategory,

        /// <summary>자동 일정의 마감일이 시작 가능일보다 빠릅니다.</summary>
        InvalidDeadline,
        /// <summary>새 자동 일정의 마감일이 오늘보다 과거입니다.</summary>
        InvalidPastDeadline,
        /// <summary>자동 일정의 우선순위 값이 정의되어 있지 않습니다.</summary>
        InvalidPriority,
        /// <summary>자동 일정의 예상 작업시간이 0분 이하입니다.</summary>
        InvalidEstimatedMinutes,
        /// <summary>자동 일정의 평일·주말 배치를 모두 허용하지 않았습니다.</summary>
        InvalidAllowedDays
    }

    /// <summary>자동 일정과 카테고리 Repository를 전달받아 보관합니다.</summary>
    public ScheduleService(
        ScheduleRepository scheduleRepository,
        CategoryRepository categoryRepository)
    {
        _scheduleRepository = scheduleRepository;
        _categoryRepository = categoryRepository;
    }

/// <summary>
/// 메인 화면에 표시할 자동 일정 목록을 가져옵니다.
/// Schedule과 Category를 조합해 ScheduleListItem으로 변환합니다.
/// </summary>
/// <param name="searchText">
/// 제목 또는 메모 검색어이며 전체 조회는 null입니다.
/// </param>
/// <returns>
/// 화면 표시용 ScheduleListItem 목록입니다.
/// 조회 결과가 없으면 빈 목록을 반환합니다.
/// </returns>
public async Task<List<ScheduleListItem>> GetAllAsync(
    string? searchText = null)
{
    // ScheduleRepository는 제목 검색만 지원하므로,
    // 제목과 메모를 모두 검색하기 위해 전체 일정을 조회합니다.
    List<Schedule> schedules =
        await _scheduleRepository.GetAllAsync();

    // null, 빈 문자열과 공백만 있는 검색어는 전체 조회로 처리합니다.
    string? normalizedSearchText =
        string.IsNullOrWhiteSpace(searchText)
            ? null
            : searchText.Trim();

    // 검색어가 있으면 제목 또는 메모에 포함된 일정만 남깁니다.
    if (normalizedSearchText is not null)
    {
        schedules = schedules
            .Where(schedule =>
                schedule.Title.Contains(
                    normalizedSearchText,
                    StringComparison.OrdinalIgnoreCase)
                || (schedule.Memo?.Contains(
                        normalizedSearchText,
                        StringComparison.OrdinalIgnoreCase)
                    ?? false))
            .ToList();
    }

    // 일정이 없으면 카테고리를 추가로 조회하지 않고 빈 목록을 반환합니다.
    if (schedules.Count == 0)
    {
        return new List<ScheduleListItem>();
    }

    // 활성 카테고리를 한 번에 조회하여 일정마다 카테고리를
    // 반복 조회하는 문제를 줄입니다.
    List<Category> activeCategories =
        await _categoryRepository.GetActiveAsync();

    Dictionary<int, Category> categoriesById =
        activeCategories.ToDictionary(
            category => category.CategoryId);

    // 일정 생성 후 카테고리가 비활성화됐을 수 있으므로,
    // 활성 카테고리 목록에 없는 ID만 찾습니다.
    List<int> missingCategoryIds = schedules
        .Select(schedule => schedule.CategoryId)
        .Distinct()
        .Where(categoryId =>
            !categoriesById.ContainsKey(categoryId))
        .ToList();

    // GetByIdAsync는 비활성 카테고리도 조회할 수 있으므로
    // 기존 일정에 연결된 비활성 카테고리 표시값을 보완합니다.
    foreach (int categoryId in missingCategoryIds)
    {
        Category? category =
            await _categoryRepository.GetByIdAsync(categoryId);

        if (category is null)
        {
            throw new InvalidOperationException(
                "자동 일정이 참조하는 카테고리를 " +
                $"찾을 수 없습니다. CategoryId: {categoryId}");
        }

        categoriesById.Add(categoryId, category);
    }

    // Schedule과 Category를 화면 표시용 DTO로 변환합니다.
    // 날짜가 같을 경우 생성 시각과 ID로 정렬해 결과 순서를 일정하게 유지합니다.
    return schedules
        .OrderBy(schedule => schedule.StartDate)
        .ThenBy(schedule => schedule.Deadline)
        .ThenBy(schedule => schedule.CreatedAt)
        .ThenBy(schedule => schedule.ScheduleId)
        .Select(schedule =>
        {
            Category category =
                categoriesById[schedule.CategoryId];

            return new ScheduleListItem
            {
                ScheduleId = schedule.ScheduleId,
                CategoryId = schedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                Title = schedule.Title,
                Memo = schedule.Memo,
                StartDate = schedule.StartDate.Date,
                Deadline = schedule.Deadline.Date,
                Priority = schedule.Priority,
                EstimatedMinutes = schedule.EstimatedMinutes,
                CompletedMinutes = schedule.CompletedMinutes,
                AllowWeekday = schedule.AllowWeekday,
                AllowWeekend = schedule.AllowWeekend,
                Status = schedule.Status
            };
        })
        .ToList();
}

    /// <summary>
    /// 수정 화면에 기존 값을 채우기 위해 자동 일정 한 건을 조회합니다.
    /// ScheduleRepository.GetByIdAsync()를 호출합니다.
    /// </summary>
    /// <param name="scheduleId">
    /// 조회할 schedules.schedule_id입니다.
    /// </param>
    /// <returns>
    /// 현재 사용자의 Schedule을 찾으면 반환하고,
    /// 대상이 없거나 다른 사용자의 일정이면 null을 반환합니다.
    /// </returns>
    public Task<Schedule?> GetByIdAsync(int scheduleId) {
        // DB 기본키는 1부터 시작하므로 잘못된 ID를 Repository에 전달하지 않습니다.
        if (scheduleId <= 0) {
            throw new ArgumentOutOfRangeException(
                nameof(scheduleId),
                scheduleId,
                "자동 일정 ID는 1 이상이어야 합니다.");
        }

        // Repository가 schedule_id와 현재 user_id를 함께 조건으로 조회합니다.
        // 대상이 없거나 다른 사용자의 일정이면 null을 반환합니다.
        return _scheduleRepository.GetByIdAsync(scheduleId);
    }

    /// <summary>
    /// 자동 일정을 새로 등록합니다.
    /// 제목, 카테고리, 날짜 순서, 예상시간, 우선순위와 허용 요일을 검사한 뒤
    /// CreateScheduleRequest를 Schedule Model로 변환하고 Repository에 전달합니다.
    /// </summary>
    /// <param name="request">
    /// ScheduleAddForm에서 만든 자동 일정 입력 DTO입니다.
    /// </param>
    /// <returns>
    /// DB에서 새로 생성된 schedule_id입니다.
    /// </returns>
    public async Task<int> AddAsync(
        CreateScheduleRequest request) {
        // 요청 객체가 없으면 이후 속성에 접근할 수 없으므로 즉시 예외를 발생시킵니다.
        ArgumentNullException.ThrowIfNull(request);

        ScheduleValidationResult validationResult =
            await ValidateCreateSchedule(request, allowPastDeadline: false);
        ThrowIfInvalid(validationResult, nameof(request));

        // 제목의 앞뒤 공백을 제거하고 DB에 저장할 값으로 정규화합니다.
        string normalizedTitle = request.Title!.Trim();

        // 빈 문자열이나 공백만 있는 메모는 null로 통일합니다.
        string? normalizedMemo =
            string.IsNullOrWhiteSpace(request.Memo)
                ? null
                : request.Memo.Trim();

        // DB에는 시간 부분을 제외한 날짜만 저장합니다.
        DateTime startDate = request.StartDate.Date;
        DateTime deadline = request.Deadline.Date;

        // 검증과 정규화가 끝난 DTO를 DB 저장용 Schedule Model로 변환합니다.
        Schedule schedule = new()
        {
            CategoryId = request.CategoryId,
            Title = normalizedTitle,
            Memo = normalizedMemo,
            StartDate = startDate,
            Deadline = deadline,
            Priority = request.Priority,
            EstimatedMinutes = request.EstimatedMinutes,
            CompletedMinutes = 0,
            AllowWeekday = request.AllowWeekday,
            AllowWeekend = request.AllowWeekend,
            Status = ScheduleStatus.Active
        };

        // Repository가 현재 사용자 ID를 적용하여 저장하고 생성된 ID를 반환합니다.
        return await _scheduleRepository.AddAsync(schedule);
    }

    /// <summary>
    /// 기존 자동 일정의 입력 정보를 수정합니다.
    /// 기존 완료시간과 상태를 임의로 초기화하지 않고 유지합니다.
    /// </summary>
    /// <param name="scheduleId">
    /// 수정할 schedules.schedule_id입니다.
    /// </param>
    /// <param name="request">
    /// 수정 화면에서 입력한 값입니다.
    /// </param>
    /// <returns>
    /// 수정된 일정이 있으면 true를 반환합니다.
    /// 대상이 없거나 취소된 일정이면 false를 반환합니다.
    /// </returns>
    public async Task<bool> UpdateAsync(
        int scheduleId,
        CreateScheduleRequest request) {
        // DB 기본키는 1부터 시작하므로 잘못된 ID를 Repository에 전달하지 않습니다.
        if (scheduleId <= 0) {
            throw new ArgumentOutOfRangeException(
                nameof(scheduleId),
                scheduleId,
                "자동 일정 ID는 1 이상이어야 합니다.");
        }

        ArgumentNullException.ThrowIfNull(request);

        // 현재 사용자가 소유한 기존 일정을 조회합니다.
        Schedule? existingSchedule =
            await _scheduleRepository.GetByIdAsync(scheduleId);

        if (existingSchedule is null) {
            return false;
        }

        // 취소된 일정은 다시 수정하지 않습니다.
        if (existingSchedule.Status == ScheduleStatus.Cancelled) {
            return false;
        }

        ScheduleValidationResult validationResult =
            await ValidateCreateSchedule(
                request,
                allowPastDeadline: true,
                allowedInactiveCategoryId: existingSchedule.CategoryId);

        ThrowIfInvalid(validationResult, nameof(request));

        // 제목의 앞뒤 공백을 제거하고 저장값으로 정규화합니다.
        string normalizedTitle = request.Title!.Trim();

        // 공백만 있는 메모는 null로 통일합니다.
        string? normalizedMemo =
            string.IsNullOrWhiteSpace(request.Memo)
                ? null
                : request.Memo.Trim();

        // 날짜에서 시간 부분을 제거합니다.
        DateTime startDate = request.StartDate.Date;
        DateTime deadline = request.Deadline.Date;

        // 완료시간은 기존 값을 유지하므로 예상시간을 그보다 작게 변경할 수 없습니다.
        if (request.EstimatedMinutes
            < existingSchedule.CompletedMinutes) {
            throw new ArgumentException(
                "예상 작업시간은 이미 완료한 시간보다 작을 수 없습니다.",
                nameof(request));
        }

        // 수정 가능한 입력값은 request에서 가져오고,
        // 진행 정보와 DB 관리값은 기존 Schedule에서 보존합니다.
        Schedule updatedSchedule = new()
        {
            ScheduleId = scheduleId,
            UserId = existingSchedule.UserId,
            CategoryId = request.CategoryId,
            Title = normalizedTitle,
            Memo = normalizedMemo,
            StartDate = startDate,
            Deadline = deadline,
            Priority = request.Priority,
            EstimatedMinutes = request.EstimatedMinutes,

            // 기존 완료시간은 유지하되, 예상시간을 늘려 남은 작업이 다시 생기면
            // 완료 상태를 ACTIVE로 되돌립니다. Repository가 Transaction 안의 최신
            // completed_minutes로 같은 상태를 다시 계산해 동시 변경도 최종 방어합니다.
            CompletedMinutes = existingSchedule.CompletedMinutes,
            Status = request.EstimatedMinutes == existingSchedule.CompletedMinutes
                ? ScheduleStatus.Completed
                : ScheduleStatus.Active,

            AllowWeekday = request.AllowWeekday,
            AllowWeekend = request.AllowWeekend,

            // 기존 DB 관리값을 보존합니다.
            CreatedAt = existingSchedule.CreatedAt,
            UpdatedAt = existingSchedule.UpdatedAt
        };

        // Repository는 일정 수정과 기존 미래 PLANNED 배정 삭제를 같은 Transaction으로 처리합니다.
        // true가 반환되면 호출 화면은 새 조건으로 자동배치를 다시 실행할 수 있습니다.
        return await _scheduleRepository.UpdateAsync(
            updatedSchedule);
    }

    /// <summary>
    /// 자동 일정을 실제 삭제하지 않고 CANCELLED 상태로 변경합니다.
    /// ScheduleRepository.CancelAsync()를 호출해 모든 PLANNED 배정을 함께 삭제하고
    /// 부분완료·완료·미완료 실행 결과는 보존합니다.
    /// </summary>
    /// <param name="scheduleId">
    /// 취소할 schedules.schedule_id입니다.
    /// </param>
    /// <returns>
    /// 취소된 일정이 있으면 true를 반환합니다.
    /// 대상이 없거나 다른 사용자의 일정이거나 이미 취소된 일정이면 false를 반환합니다.
    /// </returns>
    public Task<bool> CancelAsync(int scheduleId) {
        // DB 기본키는 1부터 시작하므로 잘못된 ID를 Repository에 전달하지 않습니다.
        if (scheduleId <= 0) {
            throw new ArgumentOutOfRangeException(
                nameof(scheduleId),
                scheduleId,
                "자동 일정 ID는 1 이상이어야 합니다.");
        }

        // Repository가 schedule_id와 현재 user_id를 조건으로 실제 행을 삭제하지 않고
        // status를 CANCELLED로 변경하며, 실행 결과가 없는 모든 PLANNED 배정도
        // 같은 Transaction에서 삭제합니다. 부분완료·완료·미완료 기록은 보존합니다.
        //
        // 대상이 없거나 다른 사용자의 일정이거나
        // 이미 CANCELLED 상태인 경우에는 false를 반환합니다.
        return _scheduleRepository.CancelAsync(scheduleId);
    }

    /// <summary>
    /// 자동 일정과 고정 일정에서 함께 사용하는 제목과 카테고리를 검사합니다.
    /// </summary>
    /// <param name="title">
    /// Form에서 앞뒤 공백을 제거한 뒤 DTO에 담아 전달한 일정 제목입니다.
    /// </param>
    /// <param name="categoryId">Form에서 사용자가 선택한 카테고리의 ID입니다.</param>
    /// <returns>
    /// 처음 발견한 입력 오류에 해당하는 결과를 반환합니다.
    /// 제목과 카테고리가 모두 올바르면 Success를 반환합니다.
    /// </returns>
    private static ScheduleValidationResult ValidateCommonScheduleInfo(
        string? title,
        int categoryId) {
        // null, 빈 문자열과 공백만 있는 제목을 같은 입력 오류로 처리합니다.
        if (string.IsNullOrWhiteSpace(title))
            return ScheduleValidationResult.InvalidTitleEmpty;

        // 실제 저장과 동일하게 앞뒤 공백을 제거한 제목의 길이를 검사합니다.
        if (title.Trim().Length > 100)
            return ScheduleValidationResult.InvalidTitleLength;

        // 카테고리를 선택하지 않았거나 올바른 ID가 아닌 경우
        if (categoryId <= 0)
            return ScheduleValidationResult.InvalidCategory;

        // 제목과 카테고리 조건을 모두 통과
        return ScheduleValidationResult.Success;
    }

    /// <summary>
    /// 자동 일정에서만 사용하는 날짜, 예상 작업시간과 배치 허용 요일을 검사합니다.
    /// </summary>
    /// <param name="request">Form에서 입력한 자동 일정 생성 요청 DTO입니다.</param>
    /// <returns>
    /// 처음 발견한 자동 일정 입력 오류에 해당하는 결과를 반환합니다.
    /// 모든 자동 일정 전용조건이 올바르면 Success를 반환합니다.
    /// </returns>
    private static ScheduleValidationResult ValidateAutoSchedule(
        CreateScheduleRequest request,
        bool allowPastDeadline) {
        string? normalizedMemo =
            string.IsNullOrWhiteSpace(request.Memo)
                ? null
                : request.Memo.Trim();

        if (normalizedMemo is not null
            && System.Text.Encoding.UTF8.GetByteCount(normalizedMemo) > 65_535)
            return ScheduleValidationResult.InvalidMemoLength;

        // 마감일은 자동배치를 시작할 수 있는 날짜보다 빠를 수 없음
        if (request.Deadline.Date < request.StartDate.Date)
            return ScheduleValidationResult.InvalidDeadline;

        // 과거 자료 수정은 허용하지만 새 자동 일정은 이미 지난 마감일로 등록하지 않습니다.
        if (!allowPastDeadline && request.Deadline.Date < DateTime.Today)
            return ScheduleValidationResult.InvalidPastDeadline;

        // enum에 정의된 낮음, 보통, 높음 값만 허용
        if (!Enum.IsDefined(request.Priority))
            return ScheduleValidationResult.InvalidPriority;

        // 예상 작업시간은 1분 이상이어야 함
        if (request.EstimatedMinutes <= 0)
            return ScheduleValidationResult.InvalidEstimatedMinutes;

        // 평일과 주말 중 적어도 하나에는 자동배치를 허용해야 함
        if (request.AllowWeekday == false && request.AllowWeekend == false)
            return ScheduleValidationResult.InvalidAllowedDays;

        // 자동 일정 전용조건을 모두 통과
        return ScheduleValidationResult.Success;
    }

    /// <summary>
    /// 자동 일정 생성 요청의 공통조건과 자동 일정 전용조건을 순서대로 검사합니다.
    /// 실제 등록·수정과 동일하게 현재 사용자의 활성 카테고리인지도 확인합니다.
    /// </summary>
    /// <param name="request">검사할 자동 일정 생성 요청 DTO입니다.</param>
    /// <returns>
    /// 공통조건 또는 자동 일정 전용조건에서 처음 발견한 오류 결과를 반환합니다.
    /// 모든 조건을 통과하면 Success를 반환합니다.
    /// </returns>
    public async Task<ScheduleValidationResult> ValidateCreateSchedule(
        CreateScheduleRequest request,
        bool allowPastDeadline = false,
        int? allowedInactiveCategoryId = null)
    {
        ArgumentNullException.ThrowIfNull(request);

        ScheduleValidationResult commonResult =
            ValidateCommonScheduleInfo(request.Title, request.CategoryId);

        if (commonResult != ScheduleValidationResult.Success)
        {
            return commonResult;
        }

        ScheduleValidationResult autoResult =
            ValidateAutoSchedule(request, allowPastDeadline);

        if (autoResult != ScheduleValidationResult.Success)
        {
            return autoResult;
        }

        Category? category =
            await _categoryRepository.GetByIdAsync(request.CategoryId);

        return category is not null &&
               (category.IsActive || category.CategoryId == allowedInactiveCategoryId)
            ? ScheduleValidationResult.Success
            : ScheduleValidationResult.InvalidCategory;
    }

    /// <summary>
    /// 입력 검사 결과를 등록·수정 계약에 맞는 예외로 변환합니다.
    /// AddAsync와 UpdateAsync가 같은 검증 경로를 사용하도록 한곳에서 처리합니다.
    /// </summary>
    private static void ThrowIfInvalid(
        ScheduleValidationResult validationResult,
        string parameterName)
    {
        switch (validationResult)
        {
            case ScheduleValidationResult.Success:
                return;
            case ScheduleValidationResult.InvalidTitleEmpty:
                throw new ArgumentException(
                    "자동 일정 제목을 입력해야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidTitleLength:
                throw new ArgumentException(
                    "자동 일정 제목은 100자 이하여야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidMemoLength:
                throw new ArgumentException(
                    "자동 일정 메모가 저장 가능한 길이를 초과했습니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidCategory:
                throw new ArgumentException(
                    "현재 사용자의 활성 카테고리를 선택해야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidDeadline:
                throw new ArgumentException(
                    "마감일은 시작 가능일보다 빠를 수 없습니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidPastDeadline:
                throw new ArgumentException(
                    "새 자동 일정의 마감일은 오늘보다 과거일 수 없습니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidPriority:
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "우선순위는 낮음, 보통, 높음 중 하나여야 합니다.");
            case ScheduleValidationResult.InvalidEstimatedMinutes:
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "예상 작업시간은 1분 이상이어야 합니다.");
            case ScheduleValidationResult.InvalidAllowedDays:
                throw new ArgumentException(
                    "평일과 주말 중 적어도 하나에는 자동배치를 허용해야 합니다.",
                    parameterName);
            default:
                throw new ArgumentOutOfRangeException(
                    nameof(validationResult),
                    validationResult,
                    "알 수 없는 자동 일정 입력 검사 결과입니다.");
        }
    }

}
