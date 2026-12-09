using TimeBudget.Dtos;
using TimeBudget.Exceptions;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 자동배치에 필요한 DB 자료를 모아 Calculator에 전달하고 미리보기와 저장 흐름을 조정합니다.
/// 실제 날짜별 시간 계산은 ScheduleAllocationCalculator가 담당합니다.
/// </summary>
public sealed class ScheduleAllocationService
{
    private readonly ScheduleRepository _scheduleRepository;
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly FixedScheduleRepository _fixedScheduleRepository;
    private readonly PlannerSettingsRepository _plannerSettingsRepository;
    private readonly ExcludedDateRepository _excludedDateRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly ScheduleAllocationCalculator _calculator;
    private readonly SemaphoreSlim _saveGate = new(1, 1);

    /// <summary>자동배치 조회·저장 Repository와 순수 계산 클래스를 전달받아 보관합니다.</summary>
    public ScheduleAllocationService(
        ScheduleRepository scheduleRepository,
        DailyAllocationRepository dailyAllocationRepository,
        FixedScheduleRepository fixedScheduleRepository,
        PlannerSettingsRepository plannerSettingsRepository,
        ExcludedDateRepository excludedDateRepository,
        CategoryRepository categoryRepository,
        ScheduleAllocationCalculator calculator)
    {
        _scheduleRepository = scheduleRepository;
        _dailyAllocationRepository = dailyAllocationRepository;
        _fixedScheduleRepository = fixedScheduleRepository;
        _plannerSettingsRepository = plannerSettingsRepository;
        _excludedDateRepository = excludedDateRepository;
        _categoryRepository = categoryRepository;
        _calculator = calculator;
    }

    /// <summary>
    /// 재계산 기준 이후의 모든 활성 일정을 최대 자동배치 기간 안에서 다시 계산합니다.
    /// 계산 결과는 미리보기로만 반환하며 DailyAllocation은 아직 저장하지 않습니다.
    /// </summary>
    /// <param name="recalculationBoundary">기존 예정 결과를 다시 계산하기 시작할 기준 시각입니다.</param>
    /// <returns>화면에서 먼저 확인할 자동배치 미리보기입니다.</returns>
    public async Task<AutoSchedulePreview> PreviewAsync(
        DateTime recalculationBoundary)
    {
        // 연체 일정도 미배정 요약에서 빠지지 않도록 모든 활성 일정을 먼저 가져옵니다.
        List<Schedule> schedules = (await _scheduleRepository.GetAllAsync())
            .Where(schedule => schedule.Status == ScheduleStatus.Active)
            .ToList();

        // Form에서 종료일을 따로 입력받지 않습니다.
        // 활성 일정 중 가장 늦은 마감일을 기준으로 미리보기 범위를 자동 결정합니다.
        DateTime throughDate = GetAutomaticThroughDate(
            recalculationBoundary,
            schedules);

        ScheduleAllocationCalculator.ValidatePlanningRange(
            recalculationBoundary,
            throughDate,
            nameof(recalculationBoundary));

        PreviewBuildResult result = await CreatePreviewAsync(
            recalculationBoundary,
            throughDate,
            schedules);

        return result.Preview;
    }

    /// <summary>
    /// 활성 일정 중 가장 늦은 마감일을 미리보기 종료일로 정합니다.
    /// 일정이 없거나 모든 마감일이 재계산 기준보다 과거이면 기준일까지만 표시합니다.
    /// 한 번의 계산은 Alpha 3.0의 안전 제한인 최대 366일을 유지합니다.
    /// </summary>
    private static DateTime GetAutomaticThroughDate(
        DateTime recalculationBoundary,
        IReadOnlyCollection<Schedule> schedules)
    {
        DateTime boundaryDate = recalculationBoundary.Date;
        DateTime requestedThroughDate = schedules.Count > 0
            ? schedules.Max(schedule => schedule.Deadline.Date)
            : boundaryDate;

        if (requestedThroughDate < boundaryDate)
        {
            requestedThroughDate = boundaryDate;
        }

        int maximumAdditionalDays =
            ScheduleAllocationCalculator.MaximumPlanningHorizonDays - 1;
        DateTime latestSafeBoundary =
            DateTime.MaxValue.Date.AddDays(-maximumAdditionalDays);
        DateTime maximumThroughDate = boundaryDate > latestSafeBoundary
            ? DateTime.MaxValue.Date
            : boundaryDate.AddDays(maximumAdditionalDays);

        return requestedThroughDate > maximumThroughDate
            ? maximumThroughDate
            : requestedThroughDate;
    }

    /// <summary>조회한 활성 일정과 지정 범위를 Calculator 입력으로 구성합니다.</summary>
    private async Task<PreviewBuildResult> CreatePreviewAsync(
        DateTime recalculationBoundary,
        DateTime throughDate,
        List<Schedule> schedules)
    {
        DateTime fromDate = recalculationBoundary.Date;
        // 범위 제한 미리보기를 사용하지 않으므로 재계산 기준 이후의 기존 배정을 모두 확인합니다.
        // 그래야 마지막 마감일 뒤에 남은 오래된 PLANNED도 저장할 때 함께 정리할 수 있습니다.
        DateTime existingAllocationThroughDate = DateTime.MaxValue.Date;

        // Calculator는 DB를 직접 조회하지 않으므로 계산에 필요한 자료를 Service에서 모읍니다.
        PlannerSettings settings =
            await _plannerSettingsRepository.GetOrCreateDefaultAsync();
        List<FixedSchedule> fixedSchedules =
            await _fixedScheduleRepository.GetBetweenAsync(
                fromDate,
                throughDate);
        List<ExcludedDate> excludedDates =
            await _excludedDateRepository.GetBetweenAsync(
                fromDate,
                throughDate);
        List<DailyAllocation> existingAllocations =
            await _dailyAllocationRepository.GetBetweenAsync(
                fromDate,
                existingAllocationThroughDate);

        // 미래 Planned는 새 계산으로 교체하지만 과거 Planned와 실행 기록은 그대로 보존합니다.
        List<DailyAllocation> preservedAllocations =
            GetPreservedAllocations(
                existingAllocations,
                recalculationBoundary);

        // 조회한 Model들을 Calculator가 요구하는 하나의 입력 DTO로 묶습니다.
        AllocationCalculationInput input = new()
        {
            RecalculationBoundary = recalculationBoundary,
            ThroughDate = throughDate,
            Settings = settings,
            Schedules = schedules,
            FixedSchedules = fixedSchedules,
            ExcludedDates = excludedDates,
            PreservedAllocations = preservedAllocations
        };

        // 이 호출은 계산만 수행하므로 아직 DailyAllocation 저장 결과는 바뀌지 않습니다.
        AutoSchedulePreview preview = _calculator.Calculate(input);
        preview.FixedSchedules = CreateFixedScheduleListItems(fixedSchedules);

        // Calculator가 채운 CategoryId를 이용해 화면에 표시할 이름과 색상을 덧붙입니다.
        await FillCategoryDisplayInfoAsync(preview.Allocations);

        AllocationSourceSnapshot sourceSnapshot =
            AllocationSourceSnapshot.Create(
                fromDate,
                throughDate,
                existingAllocationThroughDate,
                settings,
                schedules,
                fixedSchedules,
                excludedDates,
                existingAllocations);

        return new PreviewBuildResult(preview, sourceSnapshot);
    }

    /// <summary>
    /// 계산에 사용한 고정 일정 Model을 화면 전달용 목록 DTO로 바꿉니다.
    /// 고정 일정 한 건의 시간은 FixedScheduleListItem.DurationMinutes가 계산합니다.
    /// </summary>
    private static List<FixedScheduleListItem> CreateFixedScheduleListItems(
        IEnumerable<FixedSchedule> fixedSchedules)
    {
        return fixedSchedules
            .OrderBy(fixedSchedule => fixedSchedule.FixedDate.Date)
            .ThenBy(fixedSchedule => fixedSchedule.StartTime)
            .ThenBy(fixedSchedule => fixedSchedule.FixedScheduleId)
            .Select(fixedSchedule => new FixedScheduleListItem
            {
                FixedScheduleId = fixedSchedule.FixedScheduleId,
                CategoryId = fixedSchedule.CategoryId,
                Title = fixedSchedule.Title,
                Memo = fixedSchedule.Memo,
                FixedDate = fixedSchedule.FixedDate.Date,
                StartTime = fixedSchedule.StartTime,
                EndTime = fixedSchedule.EndTime,
                Status = fixedSchedule.Status
            })
            .ToList();
    }

    /// <summary>
    /// 실행 결과가 바뀐 현재 시점부터 자동배치를 다시 계산하고 곧바로 DB에 저장합니다.
    /// 완료·부분완료·미완료 처리처럼 별도의 미리보기 확인 화면이 필요 없는 흐름에서 사용합니다.
    /// </summary>
    /// <param name="recalculationBoundary">새 자동배치를 시작할 실제 기준 시각입니다.</param>
    /// <returns>계산과 저장을 모두 마친 자동배치 결과입니다.</returns>
    public async Task<AutoSchedulePreview> RecalculateAndSaveAsync(
        DateTime recalculationBoundary)
    {
        await _saveGate.WaitAsync();
        try
        {
            DateTime currentBoundary = recalculationBoundary;
            for (int attempt = 0; attempt < 2; attempt++)
            {
                try
                {
                    // 같은 기준 시각으로 만든 미리보기를 그대로 저장 검증에 넘깁니다.
                    AutoSchedulePreview preview =
                        await PreviewAsync(currentBoundary);
                    await SaveCoreAsync(preview);
                    return preview;
                }
                catch (AllocationPreviewExpiredException) when (attempt == 0)
                {
                    // 분 경계 직전에 계산하면 첫 배정 시작 시각이 저장 검증 전에 지날 수 있습니다.
                    // 자동 흐름에서는 1분의 저장 여유를 둔 최신 시각으로 한 번 다시 계산합니다.
                    currentBoundary = DateTime.Now.AddMinutes(1);
                }
                catch (InvalidOperationException) when (attempt == 0)
                {
                    // 원본 자료가 동시에 변경된 경우의 기존 1회 재검사 정책은 그대로 유지합니다.
                    currentBoundary = DateTime.Now;
                }
            }

            throw new InvalidOperationException(
                "자동배치를 현재 시각 기준으로 다시 계산해 저장하지 못했습니다.");
        }
        finally
        {
            _saveGate.Release();
        }
    }

    /// <summary>
    /// 사용자가 확인한 자동배치 미리보기를 DB에 저장합니다.
    /// 수동 저장과 실행 결과 뒤 자동 저장이 동시에 미래 배정을 바꾸지 않도록 차례로 처리합니다.
    /// </summary>
    /// <param name="preview">사용자가 확인한 자동배치 미리보기입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public async Task SaveAsync(AutoSchedulePreview preview)
    {
        await _saveGate.WaitAsync();
        try
        {
            await SaveCoreAsync(preview);
        }
        finally
        {
            _saveGate.Release();
        }
    }

    /// <summary>검증과 미래 PLANNED 교체를 수행하는 실제 저장 본문입니다.</summary>
    private async Task SaveCoreAsync(AutoSchedulePreview preview)
    {
        ArgumentNullException.ThrowIfNull(preview);
        ArgumentNullException.ThrowIfNull(preview.Allocations);
        ArgumentNullException.ThrowIfNull(preview.ScheduleSummaries);

        ScheduleAllocationCalculator.ValidatePlanningRange(
            preview.RecalculationBoundary,
            preview.ThroughDate,
            nameof(preview));

        // 화면에서 전달된 항목끼리 시간이 겹치거나 값이 잘못된 경우 저장을 중단합니다.
        _ = ConvertToDailyAllocations(preview);
        ThrowIfPreviewContainsElapsedAllocations(preview, DateTime.Now);

        // 미리보기 뒤에 일정·가용시간·고정 일정 등이 바뀌었으면 현재 DB 기준 결과와 달라집니다.
        // 사용자가 확인하지 않은 다른 결과를 저장하지 않도록 다시 미리보기를 요청하게 합니다.
        List<Schedule> schedules = (await _scheduleRepository.GetAllAsync())
            .Where(schedule => schedule.Status == ScheduleStatus.Active)
            .ToList();
        DateTime automaticThroughDate = GetAutomaticThroughDate(
            preview.RecalculationBoundary,
            schedules);
        PreviewBuildResult currentResult = await CreatePreviewAsync(
            preview.RecalculationBoundary,
            automaticThroughDate,
            schedules);
        AutoSchedulePreview currentPreview = currentResult.Preview;

        if (!HasSameAllocationResult(preview, currentPreview))
        {
            throw new InvalidOperationException(
                "자동배치 자료가 변경되었습니다. 미리보기를 다시 생성한 뒤 저장해 주세요.");
        }


        // 미리보기를 다시 계산하는 동안 첫 배정 시각이 지나갈 수도 있으므로
        // Repository에 전달하기 직전에 한 번 더 현재 시각을 확인합니다.
        ThrowIfPreviewContainsElapsedAllocations(currentPreview, DateTime.Now);

        List<DailyAllocation> newAllocations =
            ConvertToDailyAllocations(currentPreview);

        // Repository에서 재계산 기준 이후의 기존 Planned 전체를 새 결과로 교체합니다.
        // 삭제와 추가는 Repository의 하나의 Transaction 안에서 함께 성공하거나 함께 취소됩니다.
        await _dailyAllocationRepository.ReplaceFuturePlannedAsync(
            preview.RecalculationBoundary,
            newAllocations,
            currentResult.SourceSnapshot);
    }

    /// <summary>
    /// 사용자가 확인하는 동안 시작 시각이 지나간 미리보기는 저장하지 않습니다.
    /// DB Transaction 안에서는 Repository가 서버 시각으로 같은 조건을 최종 확인합니다.
    /// </summary>
    private static void ThrowIfPreviewContainsElapsedAllocations(
        AutoSchedulePreview preview,
        DateTime currentTime)
    {
        bool hasElapsedAllocation = preview.Allocations.Any(item =>
            item.AllocationDate.Date + item.StartTime <= currentTime);

        if (hasElapsedAllocation)
        {
            throw new AllocationPreviewExpiredException(
                "자동배치 미리보기의 시작 시각이 지났습니다. 현재 시각으로 미리보기를 다시 생성해 주세요.");
        }
    }

    /// <summary>
    /// 새 계산으로 지우면 안 되는 과거 예정 구간과 실행 기록만 골라냅니다.
    /// </summary>
    private static List<DailyAllocation> GetPreservedAllocations(
        IReadOnlyCollection<DailyAllocation> existingAllocations,
        DateTime recalculationBoundary)
    {
        return existingAllocations
            .Where(allocation =>
            {
                DateTime allocationStart =
                    allocation.AllocationDate.Date + allocation.StartTime;

                // Planned가 아니면 완료·부분 완료·미완료 같은 실행 기록이므로 항상 보존합니다.
                // Planned라면 재계산 기준보다 먼저 시작한 구간만 보존합니다.
                // 종료일 입력 기능을 사용하지 않으므로 기준 이후의 Planned는 날짜와 관계없이 다시 계산합니다.
                return allocation.Status != AllocationStatus.Planned ||
                       allocationStart < recalculationBoundary;
            })
            .OrderBy(allocation => allocation.AllocationDate.Date)
            .ThenBy(allocation => allocation.StartTime)
            .ThenBy(allocation => allocation.AllocationId)
            .ToList();
    }

    /// <summary>미리보기와 그 계산에 사용한 원본 자료 지문을 함께 보관합니다.</summary>
    private sealed record PreviewBuildResult(
        AutoSchedulePreview Preview,
        AllocationSourceSnapshot SourceSnapshot);

    /// <summary>
    /// 미리보기의 CategoryId에 해당하는 실제 카테고리 이름과 색상을 채웁니다.
    /// 비활성 카테고리도 기존 일정에 남을 수 있으므로 ID로 직접 조회합니다.
    /// </summary>
    private async Task FillCategoryDisplayInfoAsync(
        IReadOnlyCollection<AllocationPreviewItem> allocations)
    {
        Dictionary<int, Category> categoriesById = new();
        List<int> categoryIds = allocations
            .Select(allocation => allocation.CategoryId)
            .Distinct()
            .OrderBy(categoryId => categoryId)
            .ToList();

        // 같은 카테고리를 여러 배정이 사용해도 ID별로 한 번만 조회합니다.
        foreach (int categoryId in categoryIds)
        {
            Category? category =
                await _categoryRepository.GetByIdAsync(categoryId);

            if (category is null)
            {
                throw new InvalidOperationException(
                    $"카테고리 ID {categoryId}을(를) 찾을 수 없습니다.");
            }

            categoriesById[categoryId] = category;
        }

        foreach (AllocationPreviewItem allocation in allocations)
        {
            Category category = categoriesById[allocation.CategoryId];
            allocation.CategoryName = category.Name;
            allocation.CategoryColorKey = category.ColorKey;
        }
    }

    /// <summary>사용자가 확인한 미리보기와 저장 직전 재계산 결과가 같은지 확인합니다.</summary>
    private static bool HasSameAllocationResult(
        AutoSchedulePreview preview,
        AutoSchedulePreview currentPreview)
    {
        if (preview.RecalculationBoundary != currentPreview.RecalculationBoundary ||
            preview.ThroughDate.Date != currentPreview.ThroughDate.Date ||
            preview.TotalRequiredMinutes != currentPreview.TotalRequiredMinutes ||
            preview.TotalPreservedPlannedMinutes !=
                currentPreview.TotalPreservedPlannedMinutes ||
            preview.TotalAllocatedMinutes != currentPreview.TotalAllocatedMinutes ||
            preview.TotalUnallocatedMinutes != currentPreview.TotalUnallocatedMinutes)
        {
            return false;
        }

        List<AllocationPreviewItem> previewAllocations = preview.Allocations
            .OrderBy(item => item.AllocationDate.Date)
            .ThenBy(item => item.StartTime)
            .ThenBy(item => item.EndTime)
            .ThenBy(item => item.ScheduleId)
            .ToList();
        List<AllocationPreviewItem> currentAllocations = currentPreview.Allocations
            .OrderBy(item => item.AllocationDate.Date)
            .ThenBy(item => item.StartTime)
            .ThenBy(item => item.EndTime)
            .ThenBy(item => item.ScheduleId)
            .ToList();

        if (previewAllocations.Count != currentAllocations.Count)
        {
            return false;
        }

        for (int index = 0; index < previewAllocations.Count; index++)
        {
            AllocationPreviewItem left = previewAllocations[index];
            AllocationPreviewItem right = currentAllocations[index];

            if (left.ScheduleId != right.ScheduleId ||
                left.CategoryId != right.CategoryId ||
                left.AllocationDate.Date != right.AllocationDate.Date ||
                left.StartTime != right.StartTime ||
                left.EndTime != right.EndTime ||
                left.AllocatedMinutes != right.AllocatedMinutes)
            {
                return false;
            }
        }

        List<FixedScheduleListItem> previewFixedSchedules = preview.FixedSchedules
            .OrderBy(item => item.FixedDate.Date)
            .ThenBy(item => item.StartTime)
            .ThenBy(item => item.FixedScheduleId)
            .ToList();
        List<FixedScheduleListItem> currentFixedSchedules = currentPreview.FixedSchedules
            .OrderBy(item => item.FixedDate.Date)
            .ThenBy(item => item.StartTime)
            .ThenBy(item => item.FixedScheduleId)
            .ToList();

        if (previewFixedSchedules.Count != currentFixedSchedules.Count)
        {
            return false;
        }

        for (int index = 0; index < previewFixedSchedules.Count; index++)
        {
            FixedScheduleListItem left = previewFixedSchedules[index];
            FixedScheduleListItem right = currentFixedSchedules[index];

            if (left.FixedScheduleId != right.FixedScheduleId ||
                left.CategoryId != right.CategoryId ||
                left.FixedDate.Date != right.FixedDate.Date ||
                left.StartTime != right.StartTime ||
                left.EndTime != right.EndTime ||
                left.Status != right.Status)
            {
                return false;
            }
        }

        List<ScheduleAllocationSummary> previewSummaries = preview.ScheduleSummaries
            .OrderBy(summary => summary.ScheduleId)
            .ToList();
        List<ScheduleAllocationSummary> currentSummaries = currentPreview.ScheduleSummaries
            .OrderBy(summary => summary.ScheduleId)
            .ToList();

        if (previewSummaries.Count != currentSummaries.Count)
        {
            return false;
        }

        for (int index = 0; index < previewSummaries.Count; index++)
        {
            ScheduleAllocationSummary left = previewSummaries[index];
            ScheduleAllocationSummary right = currentSummaries[index];

            if (left.ScheduleId != right.ScheduleId ||
                left.EstimatedMinutes != right.EstimatedMinutes ||
                left.CompletedMinutes != right.CompletedMinutes ||
                left.RemainingMinutes != right.RemainingMinutes ||
                left.PreservedPlannedMinutes != right.PreservedPlannedMinutes ||
                left.AllocatedMinutes != right.AllocatedMinutes ||
                left.UnallocatedMinutes != right.UnallocatedMinutes)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>화면용 미리보기 구간을 새 Planned 배정 Model로 변환합니다.</summary>
    private static List<DailyAllocation> ConvertToDailyAllocations(
        AutoSchedulePreview preview)
    {
        List<DailyAllocation> allocations = new();

        foreach (AllocationPreviewItem item in preview.Allocations)
        {
            DateTime allocationStart =
                item.AllocationDate.Date + item.StartTime;
            TimeSpan duration = item.EndTime - item.StartTime;

            // 미리보기 DTO가 화면 등에서 잘못 바뀐 상태로 저장되는 것을 막습니다.
            bool isInvalid =
                item.ScheduleId <= 0 ||
                item.StartTime < TimeSpan.Zero ||
                item.EndTime > TimeSpan.FromDays(1) ||
                duration <= TimeSpan.Zero ||
                duration.Ticks % TimeSpan.TicksPerMinute != 0 ||
                item.AllocatedMinutes <= 0 ||
                item.AllocatedMinutes != (int)duration.TotalMinutes ||
                allocationStart < preview.RecalculationBoundary ||
                item.AllocationDate.Date > preview.ThroughDate.Date;

            if (isInvalid)
            {
                throw new ArgumentException(
                    "저장할 자동배치 미리보기 구간의 값이 올바르지 않습니다.",
                    nameof(preview));
            }

            allocations.Add(new DailyAllocation
            {
                ScheduleId = item.ScheduleId,
                AllocationDate = item.AllocationDate.Date,
                StartTime = item.StartTime,
                EndTime = item.EndTime,
                AllocatedMinutes = item.AllocatedMinutes,
                CompletedMinutes = 0,
                Status = AllocationStatus.Planned,
                ExecutionMemo = null
            });
        }

        // 서로 다른 일정이라도 같은 시간대를 공유하면 실제 사용자는 두 작업을 동시에 할 수 없습니다.
        foreach (IGrouping<DateTime, DailyAllocation> group in allocations
            .GroupBy(allocation => allocation.AllocationDate.Date))
        {
            List<DailyAllocation> ordered = group
                .OrderBy(allocation => allocation.StartTime)
                .ThenBy(allocation => allocation.EndTime)
                .ThenBy(allocation => allocation.ScheduleId)
                .ToList();

            for (int index = 1; index < ordered.Count; index++)
            {
                if (ordered[index].StartTime < ordered[index - 1].EndTime)
                {
                    throw new ArgumentException(
                        "저장할 자동배치 미리보기에는 서로 겹치는 시간 구간을 포함할 수 없습니다.",
                        nameof(preview));
                }
            }
        }

        return allocations;
    }
}
