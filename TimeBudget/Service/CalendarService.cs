using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 달력과 오늘 일정 화면에 필요한 여러 테이블의 값을 화면용 DTO로 조합합니다.
/// 저장 기능은 담당하지 않으며 조회 결과를 합치고 정렬하는 역할만 수행합니다.
/// </summary>
public sealed class CalendarService
{
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly ScheduleRepository _scheduleRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly PlannerSettingsRepository _plannerSettingsRepository;
    private readonly ExcludedDateRepository _excludedDateRepository;

    /// <summary>달력과 오늘 일정 조합에 필요한 Repository를 전달받아 보관합니다.</summary>
    public CalendarService(
        DailyAllocationRepository dailyAllocationRepository,
        FixedScheduleRepository fixedScheduleRepository,
        ScheduleRepository scheduleRepository,
        CategoryRepository categoryRepository,
        PlannerSettingsRepository plannerSettingsRepository,
        ExcludedDateRepository excludedDateRepository)
    {
        _dailyAllocationRepository = dailyAllocationRepository;
        _fixedScheduleRepository = fixedScheduleRepository;
        _scheduleRepository = scheduleRepository;
        _categoryRepository = categoryRepository;
        _plannerSettingsRepository = plannerSettingsRepository;
        _excludedDateRepository = excludedDateRepository;
    }

    /// <summary>
    /// 선택한 날짜의 고정 일정과 자동배치 결과를 달력 표시용 목록으로 가져옵니다.
    /// 구현할 때 두 종류를 CalendarEntry로 변환하고 시작 시각 순서로 정렬합니다.
    /// </summary>
    /// <param name="date">조회할 날짜이며 시간 부분은 사용하지 않습니다.</param>
    /// <returns>해당 날짜의 CalendarEntry 목록입니다.</returns>
    public async Task<List<CalendarEntry>> GetByDateAsync(DateTime date)
    {
        // DateTime에 시간이 함께 들어와도 날짜 조회에는 연·월·일만 사용합니다.
        DateTime targetDate = date.Date;

        // 자동 일정의 시간대는 daily_allocations, 고정 일정은 fixed_schedules에서 가져옵니다.
        Task<List<DailyAllocation>> allocationsTask =
            _dailyAllocationRepository.GetByDateAsync(targetDate);
        Task<List<FixedSchedule>> fixedSchedulesTask =
            _fixedScheduleRepository.GetByDateAsync(targetDate);
        await Task.WhenAll(allocationsTask, fixedSchedulesTask);

        List<DailyAllocation> allocations = await allocationsTask;
        List<FixedSchedule> fixedSchedules = await fixedSchedulesTask;
        CalendarLookups lookups = await CreateLookupsAsync(
            allocations,
            fixedSchedules);

        // 서로 다른 테이블의 결과를 화면에서 같이 표시할 CalendarEntry 목록으로 합칩니다.
        List<CalendarEntry> entries = new();

        foreach (DailyAllocation allocation in allocations)
        {
            lookups.SchedulesById.TryGetValue(
                allocation.ScheduleId,
                out Schedule? schedule);

            // 원본이 없거나 취소된 일정의 배정 결과는 달력에 표시하지 않습니다.
            if (schedule is null || schedule.Status == ScheduleStatus.Cancelled)
            {
                continue;
            }

            lookups.CategoriesById.TryGetValue(
                schedule.CategoryId,
                out Category? category);

            if (category is null)
            {
                continue;
            }

            entries.Add(new CalendarEntry
            {
                EntryId = allocation.AllocationId,
                IsFixedSchedule = false,
                ScheduleId = schedule.ScheduleId,
                Title = schedule.Title,
                Memo = schedule.Memo,
                Date = allocation.AllocationDate.Date,
                StartTime = allocation.StartTime,
                EndTime = allocation.EndTime,
                CategoryId = schedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                AllocatedMinutes = allocation.AllocatedMinutes,
                CompletedMinutes = allocation.CompletedMinutes,
                Status = allocation.Status
            });
        }

        foreach (FixedSchedule fixedSchedule in fixedSchedules)
        {
            lookups.CategoriesById.TryGetValue(
                fixedSchedule.CategoryId,
                out Category? category);

            if (category is null)
            {
                continue;
            }

            entries.Add(new CalendarEntry
            {
                EntryId = fixedSchedule.FixedScheduleId,
                IsFixedSchedule = true,
                ScheduleId = null,
                Title = fixedSchedule.Title,
                Memo = fixedSchedule.Memo,
                Date = fixedSchedule.FixedDate.Date,
                StartTime = fixedSchedule.StartTime,
                EndTime = fixedSchedule.EndTime,
                CategoryId = fixedSchedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                AllocatedMinutes = null,
                CompletedMinutes = null,
                Status = null
            });
        }

        // 같은 날짜 안에서 시작 시각을 우선하고, 시각이 같으면 종류와 ID로 순서를 고정합니다.
        return entries
            .OrderBy(entry => entry.StartTime)
            .ThenBy(entry => entry.IsFixedSchedule)
            .ThenBy(entry => entry.EntryId)
            .ToList();
    }

    /// <summary>
    /// 월간 달력 등에 표시할 기간 내 고정 일정과 자동배치 결과를 가져옵니다.
    /// fromDate와 throughDate가 포함되는 범위로 조회하고 날짜·시각 순서로 정렬합니다.
    /// </summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 내 CalendarEntry 목록입니다.</returns>
    public async Task<List<CalendarEntry>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        DateTime startDate = fromDate.Date;
        DateTime endDate = throughDate.Date;

        if (startDate > endDate)
        {
            throw new ArgumentException("조회 시작일은 종료일보다 늦을 수 없습니다.");
        }

        Task<List<DailyAllocation>> allocationsTask =
            _dailyAllocationRepository.GetBetweenAsync(
                startDate,
                endDate);
        Task<List<FixedSchedule>> fixedSchedulesTask =
            _fixedScheduleRepository.GetBetweenAsync(
                startDate,
                endDate);
        await Task.WhenAll(allocationsTask, fixedSchedulesTask);

        List<DailyAllocation> allocations = await allocationsTask;
        List<FixedSchedule> fixedSchedules = await fixedSchedulesTask;
        CalendarLookups lookups = await CreateLookupsAsync(
            allocations,
            fixedSchedules);

        List<CalendarEntry> entries = new();

        foreach (DailyAllocation allocation in allocations)
        {
            lookups.SchedulesById.TryGetValue(
                allocation.ScheduleId,
                out Schedule? schedule);

            // 원본이 없거나 취소된 일정의 배정 결과는 달력에 표시하지 않습니다.
            if (schedule is null || schedule.Status == ScheduleStatus.Cancelled)
            {
                continue;
            }

            lookups.CategoriesById.TryGetValue(
                schedule.CategoryId,
                out Category? category);

            if (category is null)
            {
                continue;
            }

            entries.Add(new CalendarEntry
            {
                EntryId = allocation.AllocationId,
                IsFixedSchedule = false,
                ScheduleId = schedule.ScheduleId,
                Title = schedule.Title,
                Memo = schedule.Memo,
                Date = allocation.AllocationDate.Date,
                StartTime = allocation.StartTime,
                EndTime = allocation.EndTime,
                CategoryId = schedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                AllocatedMinutes = allocation.AllocatedMinutes,
                CompletedMinutes = allocation.CompletedMinutes,
                Status = allocation.Status
            });
        }

        foreach (FixedSchedule fixedSchedule in fixedSchedules)
        {
            lookups.CategoriesById.TryGetValue(
                fixedSchedule.CategoryId,
                out Category? category);

            if (category is null)
            {
                continue;
            }

            entries.Add(new CalendarEntry
            {
                EntryId = fixedSchedule.FixedScheduleId,
                IsFixedSchedule = true,
                ScheduleId = null,
                Title = fixedSchedule.Title,
                Memo = fixedSchedule.Memo,
                Date = fixedSchedule.FixedDate.Date,
                StartTime = fixedSchedule.StartTime,
                EndTime = fixedSchedule.EndTime,
                CategoryId = fixedSchedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                AllocatedMinutes = null,
                CompletedMinutes = null,
                Status = null
            });
        }
        return entries
            .OrderBy(entry => entry.Date)
            .ThenBy(entry => entry.StartTime)
            .ThenBy(entry => entry.IsFixedSchedule)
            .ThenBy(entry => entry.EntryId)
            .ToList();
    }

    /// <summary>
    /// TodayScheduleForm의 요약 카드와 시간표를 채울 전체 자료를 가져옵니다.
    /// 자동 일정과 고정 일정을 TodayScheduleItem으로 조합하되 완료 상태는 자동 일정에만 채웁니다.
    /// </summary>
    /// <returns>오늘 날짜의 요약값과 시간순 일정 목록입니다.</returns>
    public async Task<TodayScheduleViewData> GetTodayAsync()
    {
        DateTime today = DateTime.Today;

        // 오늘 표시할 자동 일정·고정 일정과 가용시간 설정을 각 Repository에서 가져옵니다.
        List<DailyAllocation> allocations =
            await _dailyAllocationRepository.GetByDateAsync(today);
        List<FixedSchedule> fixedSchedules =
            await _fixedScheduleRepository.GetByDateAsync(today);
        PlannerSettings plannerSettings =
            await _plannerSettingsRepository.GetOrCreateDefaultAsync();
        List<Schedule> schedules =
            await _scheduleRepository.GetAllAsync();
        CalendarLookups lookups = await CreateLookupsAsync(
            allocations,
            fixedSchedules,
            schedules);

        // 오늘보다 전에 마감됐고 아직 끝나지 않은 모든 활성 일정을 안내합니다.
        (int recentlyOverdueScheduleCount,
         long recentlyOverdueRemainingMinutes) =
            CalculateRecentlyOverdueSummary(
                schedules,
                today);

        // 오늘이 제외 날짜이면 일정은 계속 표시하지만 자동배치 가용시간은 0분입니다.
        bool isExcludedDate =
            await _excludedDateRepository.ExistsAsync(today);

        List<TodayScheduleItem> items = new();

        foreach (DailyAllocation allocation in allocations)
        {
            lookups.SchedulesById.TryGetValue(
                allocation.ScheduleId,
                out Schedule? schedule);

            if (schedule is null || schedule.Status == ScheduleStatus.Cancelled)
            {
                continue;
            }

            lookups.CategoriesById.TryGetValue(
                schedule.CategoryId,
                out Category? category);

            if (category is null)
            {
                continue;
            }

            items.Add(new TodayScheduleItem
            {
                IsFixedSchedule = false,
                AllocationId = allocation.AllocationId,
                FixedScheduleId = null,
                ScheduleId = schedule.ScheduleId,
                Date = allocation.AllocationDate.Date,
                Title = schedule.Title,
                Memo = schedule.Memo,
                StartTime = allocation.StartTime,
                EndTime = allocation.EndTime,
                CategoryId = schedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                AllocatedMinutes = allocation.AllocatedMinutes,
                CompletedMinutes = allocation.CompletedMinutes,
                Status = allocation.Status
            });
        }

        foreach (FixedSchedule fixedSchedule in fixedSchedules)
        {
            lookups.CategoriesById.TryGetValue(
                fixedSchedule.CategoryId,
                out Category? category);

            if (category is null)
            {
                continue;
            }

            items.Add(new TodayScheduleItem
            {
                IsFixedSchedule = true,
                AllocationId = null,
                FixedScheduleId = fixedSchedule.FixedScheduleId,
                ScheduleId = null,
                Date = fixedSchedule.FixedDate.Date,
                Title = fixedSchedule.Title,
                Memo = fixedSchedule.Memo,
                StartTime = fixedSchedule.StartTime,
                EndTime = fixedSchedule.EndTime,
                CategoryId = fixedSchedule.CategoryId,
                CategoryName = category.Name,
                CategoryColorKey = category.ColorKey,
                AllocatedMinutes = null,
                CompletedMinutes = null,
                Status = null
            });
        }

        // 평일·주말 설정과 제외 날짜 여부를 적용해 오늘의 전체 가용시간을 계산합니다.
        int availableMinutes = CalculateAvailableMinutes(
            today,
            plannerSettings,
            isExcludedDate);

        // 고정 일정은 시작·종료 시각의 차이를 분 단위로 더합니다.
        int fixedScheduleMinutes = fixedSchedules.Sum(
            fixedSchedule => (int)(fixedSchedule.EndTime - fixedSchedule.StartTime).TotalMinutes);

        return new TodayScheduleViewData
        {
            Date = today,
            AvailableMinutes = availableMinutes,
            AutoAllocatedMinutes = allocations.Sum(
                allocation => allocation.AllocatedMinutes),
            FixedScheduleMinutes = fixedScheduleMinutes,
            RecentlyOverdueScheduleCount = recentlyOverdueScheduleCount,
            RecentlyOverdueRemainingMinutes =
                recentlyOverdueRemainingMinutes,
            Items = items
                .OrderBy(item => item.StartTime)
                .ThenBy(item => item.IsFixedSchedule)
                .ThenBy(item => item.AllocationId ?? item.FixedScheduleId ?? 0)
                .ToList()
        };
    }

    /// <summary>
    /// 화면에 필요한 일정과 카테고리를 한 번씩 조회해 ID별 사전으로 만듭니다.
    /// 같은 일정이나 카테고리를 여러 배정이 참조해도 반복 조회하지 않습니다.
    /// </summary>
    private async Task<CalendarLookups> CreateLookupsAsync(
        IReadOnlyCollection<DailyAllocation> allocations,
        IReadOnlyCollection<FixedSchedule> fixedSchedules,
        IReadOnlyCollection<Schedule>? loadedSchedules = null)
    {
        HashSet<int> requiredScheduleIds = allocations
            .Select(allocation => allocation.ScheduleId)
            .ToHashSet();

        IReadOnlyCollection<Schedule> schedules = loadedSchedules
            ?? (requiredScheduleIds.Count == 0
                ? Array.Empty<Schedule>()
                : await _scheduleRepository.GetAllAsync());

        Dictionary<int, Schedule> schedulesById = schedules
            .Where(schedule => requiredScheduleIds.Contains(schedule.ScheduleId))
            .GroupBy(schedule => schedule.ScheduleId)
            .ToDictionary(group => group.Key, group => group.First());

        HashSet<int> requiredCategoryIds = schedulesById.Values
            .Select(schedule => schedule.CategoryId)
            .Concat(fixedSchedules.Select(schedule => schedule.CategoryId))
            .ToHashSet();

        Dictionary<int, Category> categoriesById = new();
        if (requiredCategoryIds.Count > 0)
        {
            List<Category> activeCategories =
                await _categoryRepository.GetActiveAsync();

            foreach (Category category in activeCategories)
            {
                if (requiredCategoryIds.Contains(category.CategoryId))
                {
                    categoriesById[category.CategoryId] = category;
                }
            }

            // 비활성 카테고리도 과거 일정에는 남아 있을 수 있습니다.
            // 누락된 서로 다른 ID만 병렬 조회해 기존 표시 동작을 보존합니다.
            List<int> missingCategoryIds = requiredCategoryIds
                .Where(categoryId => !categoriesById.ContainsKey(categoryId))
                .OrderBy(categoryId => categoryId)
                .ToList();

            Category?[] missingCategories = await Task.WhenAll(
                missingCategoryIds.Select(
                    categoryId => _categoryRepository.GetByIdAsync(categoryId)));

            foreach (Category? category in missingCategories)
            {
                if (category is not null)
                {
                    categoriesById[category.CategoryId] = category;
                }
            }
        }

        return new CalendarLookups(schedulesById, categoriesById);
    }

    /// <summary>달력 조합 중 반복 조회를 막는 ID별 원본 사전입니다.</summary>
    private sealed record CalendarLookups(
        IReadOnlyDictionary<int, Schedule> SchedulesById,
        IReadOnlyDictionary<int, Category> CategoriesById);

    /// <summary>
    /// 기준 날짜보다 전에 마감됐고 아직 남은 시간이 있는 진행 중 일정의 건수와 남은 시간을 계산합니다.
    /// </summary>
    private static (int ScheduleCount, long RemainingMinutes)
        CalculateRecentlyOverdueSummary(
            IReadOnlyCollection<Schedule> schedules,
            DateTime today)
    {
        List<Schedule> recentlyOverdueSchedules = schedules
            .Where(schedule =>
                schedule.Status == ScheduleStatus.Active &&
                schedule.Deadline.Date < today.Date &&
                GetRemainingMinutes(schedule) > 0)
            .ToList();

        return (
            recentlyOverdueSchedules.Count,
            recentlyOverdueSchedules.Sum(
                schedule => (long)GetRemainingMinutes(schedule)));
    }

    /// <summary>자동 일정의 전체 예상시간에서 실제 완료시간을 뺀 남은 작업시간을 반환합니다.</summary>
    private static int GetRemainingMinutes(Schedule schedule)
    {
        return Math.Max(
            0,
            schedule.EstimatedMinutes - schedule.CompletedMinutes);
    }

    /// <summary>선택한 날짜의 평일·주말 설정을 적용해 가용시간을 분 단위로 계산합니다.</summary>
    private static int CalculateAvailableMinutes(
        DateTime date,
        PlannerSettings settings,
        bool isExcludedDate)
    {
        if (isExcludedDate)
        {
            return 0;
        }

        bool isWeekend =
            date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;

        if (isWeekend)
        {
            if (!settings.WeekendEnabled)
            {
                return 0;
            }

            return (int)(settings.WeekendEndTime - settings.WeekendStartTime)
                .TotalMinutes;
        }

        if (!settings.WeekdayEnabled)
        {
            return 0;
        }

        return (int)(settings.WeekdayEndTime - settings.WeekdayStartTime)
            .TotalMinutes;
    }
}
