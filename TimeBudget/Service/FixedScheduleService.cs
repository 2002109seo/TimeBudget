using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 고정 일정 조회와 변경에 필요한 업무 규칙을 처리합니다.
/// </summary>
public sealed class FixedScheduleService
{
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly CategoryRepository _categoryRepository;


    /// <summary>
    /// 일정 입력값을 검사한 결과입니다.
    /// Success가 아니면 해당 값으로 어떤 입력 조건을 통과하지 못했는지 알 수 있습니다.
    /// </summary>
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

        /// <summary>고정 일정 시각이 하루 범위를 벗어났습니다.</summary>
        InvalidFixedTimeOutsideDay,

        /// <summary>고정 일정 종료 시각이 시작 시각보다 늦지 않습니다.</summary>
        InvalidFixedTimeOrder,

        /// <summary>고정 일정 시각이 30분 단위가 아닙니다.</summary>
        InvalidFixedTimePrecision
    }

    /// <summary>
    /// 고정 일정과 카테고리 Repository를 전달받아 보관합니다.
    /// </summary>
    public FixedScheduleService(
        FixedScheduleRepository fixedScheduleRepository,
        CategoryRepository categoryRepository)
    {
        _fixedScheduleRepository = fixedScheduleRepository;
        _categoryRepository = categoryRepository;
    }

    /// <summary>
    /// 고정 일정 관리 목록을 가져옵니다.
    /// FixedSchedule과 Category를 FixedScheduleListItem으로 조합합니다.
    /// </summary>
    /// <param name="searchText">
    /// 제목, 메모 또는 카테고리 이름 검색어이며 전체 조회는 null입니다.
    /// </param>
    /// <returns>화면 표시용 FixedScheduleListItem 목록입니다.</returns>
    public async Task<List<FixedScheduleListItem>> GetAllAsync(
        string? searchText = null)
    {
        List<FixedSchedule> fixedSchedules =
            await _fixedScheduleRepository.GetAllAsync();

        List<FixedScheduleListItem> items =
            await CreateListItemsAsync(fixedSchedules);

        string? normalizedSearchText =
            string.IsNullOrWhiteSpace(searchText)
                ? null
                : searchText.Trim();

        if (normalizedSearchText is not null)
        {
            items = items
                .Where(item =>
                    item.Title.Contains(
                        normalizedSearchText,
                        StringComparison.OrdinalIgnoreCase)
                    || (item.Memo?.Contains(
                            normalizedSearchText,
                            StringComparison.OrdinalIgnoreCase)
                        ?? false)
                    || item.CategoryName.Contains(
                        normalizedSearchText,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // 여러 날짜를 함께 조회할 때 Repository의 날짜·시각 순서를 유지합니다.
        return items
            .OrderBy(item => item.FixedDate)
            .ThenBy(item => item.StartTime)
            .ThenBy(item => item.FixedScheduleId)
            .ToList();
    }

    /// <summary>
    /// 수정 화면에 기존 값을 채우기 위해 고정 일정 한 건을 조회합니다.
    /// 구현할 때 FixedScheduleRepository.GetByIdAsync()를 호출합니다.
    /// </summary>
    /// <param name="fixedScheduleId">조회할 fixed_schedules.fixed_schedule_id입니다.</param>
    /// <returns>찾은 FixedSchedule이며 대상이 없으면 null입니다.</returns>
    public Task<FixedSchedule?> GetByIdAsync(int fixedScheduleId)
    {
        // DB 기본키는 1부터 시작하므로 잘못된 ID를 Repository에 전달하지 않습니다.
        if (fixedScheduleId <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(fixedScheduleId),
                fixedScheduleId,
                "고정 일정 ID는 1 이상이어야 합니다.");
        }

        // 실제 DB 조회는 Repository에 맡기고 조회 결과 또는 null을 그대로 반환합니다.
        return _fixedScheduleRepository.GetByIdAsync(fixedScheduleId);
    }

    /// <summary>
    /// 선택한 날짜의 활성 고정 일정 목록을 가져옵니다.
    /// 구현할 때 시작 시각 순서로 정렬하고 카테고리 표시값을 함께 채웁니다.
    /// </summary>
    /// <param name="date">
    /// 조회할 날짜이며 시간 부분은 사용하지 않습니다.
    /// </param>
    /// <returns>
    /// 해당 날짜의 FixedScheduleListItem 목록입니다.
    /// 일정이 없으면 빈 목록을 반환합니다.
    /// </returns>
    public async Task<List<FixedScheduleListItem>> GetByDateAsync(DateTime date) {
        // 조회 조건에서는 전달받은 값의 시간 부분을 제거하고 날짜만 사용합니다.
        DateTime targetDate = date.Date;

        // Repository 계약에 따라 현재 사용자의 해당 날짜 활성 고정 일정을 조회합니다.
        List<FixedSchedule> fixedSchedules =
            await _fixedScheduleRepository.GetByDateAsync(targetDate);

        List<FixedScheduleListItem> items =
            await CreateListItemsAsync(fixedSchedules);

        // 날짜별 조회는 날짜가 같으므로 시각과 ID 순으로 정렬합니다.
        return items
            .OrderBy(item => item.StartTime)
            .ThenBy(item => item.FixedScheduleId)
            .ToList();
    }

    /// <summary>
    /// 고정 일정과 카테고리 표시값을 목록 DTO로 조합합니다.
    /// 비활성화된 카테고리도 기존 일정에서는 표시될 수 있도록 보완 조회합니다.
    /// </summary>
    private async Task<List<FixedScheduleListItem>> CreateListItemsAsync(
        List<FixedSchedule> fixedSchedules)
    {
        ArgumentNullException.ThrowIfNull(fixedSchedules);

        // 조회된 일정이 없으면 카테고리를 추가로 조회하지 않고 빈 목록을 반환합니다.
        if (fixedSchedules.Count == 0) {
            return new List<FixedScheduleListItem>();
        }

        // 활성 카테고리를 한 번에 조회하여 일정마다 같은 카테고리를
        // 반복 조회하는 문제를 줄입니다.
        List<Category> activeCategories =
            await _categoryRepository.GetActiveAsync();

        Dictionary<int, Category> categoriesById =
            activeCategories.ToDictionary(
                category => category.CategoryId);

        // 고정 일정이 참조하지만 활성 카테고리 목록에는 없는 ID를 찾습니다.
        // 사용자가 카테고리를 비활성화해도 기존 일정에는 해당 카테고리의
        // 이름과 색상이 계속 표시되어야 합니다.
        List<int> missingCategoryIds = fixedSchedules
            .Select(fixedSchedule => fixedSchedule.CategoryId)
            .Distinct()
            .Where(categoryId => !categoriesById.ContainsKey(categoryId))
            .ToList();

        // GetByIdAsync는 비활성 카테고리도 조회할 수 있으므로
        // 활성 목록에 없는 카테고리만 추가로 조회합니다.
        foreach (int categoryId in missingCategoryIds) {
            Category? category =
                await _categoryRepository.GetByIdAsync(categoryId);

            // 고정 일정이 참조하는 카테고리 행 자체가 없으면
            // 잘못된 DB 관계를 빈 표시값으로 숨기지 않고 오류로 알립니다.
            if (category is null) {
                throw new InvalidOperationException(
                    $"고정 일정이 참조하는 카테고리를 찾을 수 없습니다. " +
                    $"CategoryId: {categoryId}");
            }

            categoriesById.Add(categoryId, category);
        }

        // 고정 일정과 카테고리 표시값을 FixedScheduleListItem으로 조합합니다.
        // 조회 목적에 따른 정렬은 각 공개 조회 메서드에서 적용합니다.
        return fixedSchedules
            .Select(fixedSchedule =>
            {
                Category category =
                    categoriesById[fixedSchedule.CategoryId];

                return new FixedScheduleListItem
                {
                    FixedScheduleId = fixedSchedule.FixedScheduleId,
                    CategoryId = fixedSchedule.CategoryId,
                    CategoryName = category.Name,
                    CategoryColorKey = category.ColorKey,
                    Title = fixedSchedule.Title,
                    Memo = fixedSchedule.Memo,
                    FixedDate = fixedSchedule.FixedDate.Date,
                    StartTime = fixedSchedule.StartTime,
                    EndTime = fixedSchedule.EndTime,
                    Status = fixedSchedule.Status
                };
            })
            .ToList();
    }

    /// <summary>
    /// 고정 일정을 새로 등록합니다.
    /// 제목, 카테고리, 날짜, 시간 순서와 30분 단위를 검사한 뒤 Repository에 전달합니다.
    /// Service의 겹침 검사는 빠른 안내용이며 Repository의 Transaction 검사를 제거하면 안 됩니다.
    /// </summary>
    /// <param name="request">
    /// ScheduleAddForm에서 만든 고정 일정 입력 DTO입니다.
    /// </param>
    /// <returns>
    /// DB에서 새로 생성된 fixed_schedule_id입니다.
    /// </returns>
    public async Task<int> AddAsync(
        CreateFixedScheduleRequest request) {
        // 요청 객체 자체가 없으면 이후 속성에 접근할 수 없으므로 즉시 예외를 발생시킵니다.
        ArgumentNullException.ThrowIfNull(request);

        ScheduleValidationResult validationResult =
            await ValidateCreateFixedSchedule(request);
        ThrowIfInvalid(validationResult, nameof(request));

        // Service에서 제목의 앞뒤 공백을 제거한 값을 최종 저장값으로 사용합니다.
        string normalizedTitle = request.Title!.Trim();

        // 날짜와 시각을 분리해서 저장하므로 날짜의 시간 부분은 제거합니다.
        DateTime fixedDate = request.FixedDate.Date;

        // 같은 날짜의 활성 고정 일정과 시간이 겹치는지 미리 확인합니다.
        // 이 검사는 사용자에게 빠르게 오류를 안내하기 위한 검사입니다.
        bool hasOverlap =
            await _fixedScheduleRepository.HasOverlapAsync(
                fixedDate,
                request.StartTime,
                request.EndTime);

        if (hasOverlap) {
            throw new InvalidOperationException(
                "같은 날짜에 시간이 겹치는 고정 일정이 있습니다.");
        }

        // 빈 문자열이나 공백만 있는 메모는 null로 통일합니다.
        string? normalizedMemo =
            string.IsNullOrWhiteSpace(request.Memo)
                ? null
                : request.Memo.Trim();

        // 검증과 정규화가 끝난 DTO 값을 DB 저장용 Model로 변환합니다.
        FixedSchedule fixedSchedule = new()
        {
            CategoryId = request.CategoryId,
            Title = normalizedTitle,
            Memo = normalizedMemo,
            FixedDate = fixedDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = FixedScheduleStatus.Active
        };

        // Repository는 현재 사용자 ID를 채워 저장해야 합니다.
        // 또한 동시 요청에 의한 일정 겹침을 막기 위해 같은 Transaction 안에서
        // 겹침을 다시 검사하고, 해당 날짜의 미래 PLANNED 배정을 무효화해야 합니다.
        return await _fixedScheduleRepository.AddAsync(fixedSchedule);
    }

    /// <summary>
    /// 기존 고정 일정을 수정합니다.
    /// 겹침 검사에서는 현재 수정 중인 fixedScheduleId를 제외해야 합니다.
    /// </summary>
    /// <param name="fixedScheduleId">
    /// 수정할 fixed_schedules.fixed_schedule_id입니다.
    /// </param>
    /// <param name="request">
    /// 수정 화면에서 입력한 값입니다.
    /// </param>
    /// <returns>
    /// 수정된 일정이 있으면 true, 대상이 없거나 수정할 수 없는 상태이면 false입니다.
    /// </returns>
    public async Task<bool> UpdateAsync(
        int fixedScheduleId,
        CreateFixedScheduleRequest request) {
        // DB 기본키는 1부터 시작하므로 잘못된 ID는 Repository에 전달하지 않습니다.
        if (fixedScheduleId <= 0) {
            throw new ArgumentOutOfRangeException(
                nameof(fixedScheduleId),
                fixedScheduleId,
                "고정 일정 ID는 1 이상이어야 합니다.");
        }

        // 수정 요청 객체가 없으면 이후 속성에 접근할 수 없으므로 즉시 예외를 발생시킵니다.
        ArgumentNullException.ThrowIfNull(request);

        // 현재 사용자가 소유한 기존 고정 일정을 조회합니다.
        // 대상이 없거나 다른 사용자의 일정이면 Repository가 null을 반환합니다.
        FixedSchedule? existingSchedule =
            await _fixedScheduleRepository.GetByIdAsync(fixedScheduleId);

        if (existingSchedule is null) {
            return false;
        }

        // 취소된 고정 일정은 다시 수정하지 않습니다.
        // Repository의 UPDATE도 ACTIVE 상태만 수정하도록 최종 방어해야 합니다.
        if (existingSchedule.Status != FixedScheduleStatus.Active) {
            return false;
        }

        ScheduleValidationResult validationResult =
            await ValidateCreateFixedSchedule(
                request,
                allowedInactiveCategoryId: existingSchedule.CategoryId);

        ThrowIfInvalid(validationResult, nameof(request));

        // 제목 앞뒤의 불필요한 공백을 제거하고 정규화된 값을 저장합니다.
        string normalizedTitle = request.Title!.Trim();

        // 날짜와 시각을 분리해서 저장하므로 시간 부분을 제거합니다.
        DateTime fixedDate = request.FixedDate.Date;

        // 수정하려는 일정 자신은 겹침 검사에서 제외합니다.
        // 이 검사는 사용자에게 빠르게 오류를 안내하기 위한 사전 검사입니다.
        bool hasOverlap =
            await _fixedScheduleRepository.HasOverlapAsync(
                fixedDate,
                request.StartTime,
                request.EndTime,
                fixedScheduleId);

        if (hasOverlap) {
            throw new InvalidOperationException(
                "같은 날짜에 시간이 겹치는 고정 일정이 있습니다.");
        }

        // 빈 문자열이나 공백만 있는 메모는 null로 통일합니다.
        string? normalizedMemo =
            string.IsNullOrWhiteSpace(request.Memo)
                ? null
                : request.Memo.Trim();

        // 수정할 값으로 Model을 구성합니다.
        // 소유자, 상태와 생성 시각은 기존 값을 보존합니다.
        FixedSchedule fixedSchedule = new()
        {
            FixedScheduleId = fixedScheduleId,
            UserId = existingSchedule.UserId,
            CategoryId = request.CategoryId,
            Title = normalizedTitle,
            Memo = normalizedMemo,
            FixedDate = fixedDate,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Status = existingSchedule.Status,
            CreatedAt = existingSchedule.CreatedAt,
            UpdatedAt = existingSchedule.UpdatedAt
        };

        // Repository는 현재 사용자와 ACTIVE 상태를 조건으로 수정해야 합니다.
        // 또한 같은 Serializable Transaction 안에서 현재 일정 ID를 제외한 겹침 검사를
        // 다시 수행하고, 이전 날짜와 새 날짜의 미래 PLANNED 배정을 무효화해야 합니다.
        return await _fixedScheduleRepository.UpdateAsync(fixedSchedule);
    }

    /// <summary>
    /// 고정 일정을 실제 삭제하지 않고 CANCELLED 상태로 변경합니다.
    /// 구현할 때 FixedScheduleRepository.CancelAsync()를 호출합니다.
    /// </summary>
    /// <param name="fixedScheduleId">
    /// 취소할 fixed_schedules.fixed_schedule_id입니다.
    /// </param>
    /// <returns>
    /// 취소된 일정이 있으면 true를 반환합니다.
    /// 대상이 없거나 이미 취소된 일정이면 false를 반환합니다.
    /// </returns>
    public Task<bool> CancelAsync(int fixedScheduleId) {
        // DB 기본키는 1부터 시작하므로 잘못된 ID를 Repository에 전달하지 않습니다.
        if (fixedScheduleId <= 0) {
            throw new ArgumentOutOfRangeException(
                nameof(fixedScheduleId),
                fixedScheduleId,
                "고정 일정 ID는 1 이상이어야 합니다.");
        }

        // Repository에서 현재 사용자의 ACTIVE 일정만 CANCELLED로 변경하고 해당 날짜의
        // 미래 PLANNED 배정을 같은 Transaction에서 삭제합니다.
        return _fixedScheduleRepository.CancelAsync(fixedScheduleId);
    }

    private static ScheduleValidationResult ValidateCommonScheduleInfo(
        string? title,
        int categoryId) {
        // null, 빈 문자열과 공백만 있는 제목을 같은 입력 오류로 처리합니다.
        if (string.IsNullOrWhiteSpace(title)) {
            return ScheduleValidationResult.InvalidTitleEmpty;
        }

        // 실제 저장과 동일하게 앞뒤 공백을 제거한 제목의 길이를 검사합니다.
        if (title.Trim().Length > 100) {
            return ScheduleValidationResult.InvalidTitleLength;
        }

        // 카테고리를 선택하지 않았거나 올바른 ID가 아닌 경우
        if (categoryId <= 0) {
            return ScheduleValidationResult.InvalidCategory;
        }

        // 제목과 카테고리 조건을 모두 통과
        return ScheduleValidationResult.Success;
    }

    /// <summary>
    /// 고정 일정에서만 사용하는 시작 시각과 종료 시각의 순서를 검사합니다.
    /// </summary>
    /// <param name="request">
    /// Form에서 입력한 고정 일정 생성 요청 DTO입니다.
    /// </param>
    /// <returns>
    /// 모든 시각 조건을 통과하면 Success를 반환합니다.
    /// 하루 범위를 벗어나면 InvalidFixedTimeOutsideDay,
    /// 종료 시각이 시작 시각보다 늦지 않으면 InvalidFixedTimeOrder,
    /// 30분 단위가 아니면 InvalidFixedTimePrecision을 반환합니다.
    /// </returns>
    private static ScheduleValidationResult ValidateFixedSchedule(
        CreateFixedScheduleRequest request) {
        string? normalizedMemo =
            string.IsNullOrWhiteSpace(request.Memo)
                ? null
                : request.Memo.Trim();

        // MySQL TEXT가 저장할 수 있는 최대 크기를 UTF-8 바이트 기준으로 검사합니다.
        if (normalizedMemo is not null
            && System.Text.Encoding.UTF8.GetByteCount(normalizedMemo) > 65_535) {
            return ScheduleValidationResult.InvalidMemoLength;
        }

        TimeSpan endOfDay = TimeSpan.FromDays(1);

        // 시각은 하루 안의 값이어야 함
        if (request.StartTime < TimeSpan.Zero ||
            request.StartTime >= endOfDay ||
            request.EndTime < TimeSpan.Zero ||
            request.EndTime >= endOfDay) {
            return ScheduleValidationResult.InvalidFixedTimeOutsideDay;
        }

        // 시작 시각은 종료 시각보다 반드시 빨라야 함
        if (request.StartTime >= request.EndTime) {
            return ScheduleValidationResult.InvalidFixedTimeOrder;
        }

        // 실제 등록·수정과 동일하게 시작·종료 시각 모두 30분 단위여야 합니다.
        long allocationUnitTicks = TimeSpan.FromMinutes(30).Ticks;

        if (request.StartTime.Ticks % allocationUnitTicks != 0 ||
            request.EndTime.Ticks % allocationUnitTicks != 0) {
            return ScheduleValidationResult.InvalidFixedTimePrecision;
        }

        // 고정 일정의 모든 입력 조건을 통과
        return ScheduleValidationResult.Success;
    }

    /// <summary>
    /// 고정 일정 생성 요청의 공통조건과 고정 일정 전용조건을 순서대로 검사합니다.
    /// 외부에서는 이 메서드 하나만 호출하면 전체 입력 검사를 수행할 수 있습니다.
    /// </summary>
    /// <param name="request">
    /// 검사할 고정 일정 생성 요청 DTO입니다.
    /// </param>
    /// <returns>
    /// 공통조건 또는 고정 일정 전용조건에서 처음 발견한 오류 결과를 반환합니다.
    /// 모든 조건을 통과하면 Success를 반환합니다.
    /// </returns>
    public async Task<ScheduleValidationResult> ValidateCreateFixedSchedule(
        CreateFixedScheduleRequest request,
        int? allowedInactiveCategoryId = null) {
        // request가 null이면 ArgumentNullException이 발생합니다.
        ArgumentNullException.ThrowIfNull(request);

        // 자동 일정과 고정 일정이 함께 사용하는 제목·카테고리 조건을 먼저 검사
        ScheduleValidationResult commonResult =
            ValidateCommonScheduleInfo(
                request.Title,
                request.CategoryId);

        // 공통조건에서 오류를 발견하면 전용조건을 검사하지 않고 바로 반환
        if (commonResult != ScheduleValidationResult.Success) {
            return commonResult;
        }

        ScheduleValidationResult fixedResult =
            ValidateFixedSchedule(request);

        if (fixedResult != ScheduleValidationResult.Success) {
            return fixedResult;
        }

        // 실제 등록·수정과 동일하게 현재 사용자의 활성 카테고리인지 확인합니다.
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
        string parameterName) {
        switch (validationResult) {
            case ScheduleValidationResult.Success:
                return;
            case ScheduleValidationResult.InvalidTitleEmpty:
                throw new ArgumentException(
                    "고정 일정 제목을 입력해야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidTitleLength:
                throw new ArgumentException(
                    "고정 일정 제목은 100자 이하여야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidMemoLength:
                throw new ArgumentException(
                    "고정 일정 메모가 저장 가능한 길이를 초과했습니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidCategory:
                throw new ArgumentException(
                    "현재 사용자의 활성 카테고리를 선택해야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidFixedTimeOutsideDay:
                throw new ArgumentOutOfRangeException(
                    parameterName,
                    "고정 일정의 시작 시각과 종료 시각은 하루 범위 안에 있어야 합니다.");
            case ScheduleValidationResult.InvalidFixedTimeOrder:
                throw new ArgumentException(
                    "고정 일정 종료 시각은 시작 시각보다 뒤여야 합니다.",
                    parameterName);
            case ScheduleValidationResult.InvalidFixedTimePrecision:
                throw new ArgumentException(
                    "고정 일정의 시작 시각과 종료 시각은 30분 단위여야 합니다.",
                    parameterName);
            default:
                throw new ArgumentOutOfRangeException(
                    nameof(validationResult),
                    validationResult,
                    "알 수 없는 고정 일정 입력 검사 결과입니다.");
        }
    }

}
