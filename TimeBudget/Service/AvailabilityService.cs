using TimeBudget.Dtos;
using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// AvailabilityForm에서 함께 편집하는 평일·주말 가용시간과 제외 날짜를 담당합니다.
/// PlannerSettingsService와 ExcludedDateService로 나누지 않고 한 화면 기능으로 묶습니다.
/// </summary>
public sealed class AvailabilityService
{
    private readonly PlannerSettingsRepository _plannerSettingsRepository;
    private readonly ExcludedDateRepository _excludedDateRepository;

    /// <summary>가용시간 설정과 제외 날짜 Repository를 전달받아 보관합니다.</summary>
    public AvailabilityService(
        PlannerSettingsRepository plannerSettingsRepository,
        ExcludedDateRepository excludedDateRepository)
    {
        _plannerSettingsRepository = plannerSettingsRepository;
        _excludedDateRepository = excludedDateRepository;
    }

    /// <summary>
    /// AvailabilityForm에 채울 현재 가용시간과 제외 날짜를 가져옵니다.
    /// 구현할 때 두 Repository의 결과를 SaveAvailabilityRequest 한 객체로 조합합니다.
    /// </summary>
    /// <returns>현재 설정과 제외 날짜가 담긴 DTO입니다.</returns>
    public async Task<SaveAvailabilityRequest> GetAsync()
    {
        PlannerSettings settings = await _plannerSettingsRepository.GetOrCreateDefaultAsync();
        List<ExcludedDate> excludedDates = await _excludedDateRepository.GetAllAsync();

        return new SaveAvailabilityRequest
        {
            WeekdayEnabled = settings.WeekdayEnabled,
            WeekdayStartTime = settings.WeekdayStartTime,
            WeekdayEndTime = settings.WeekdayEndTime,
            WeekendEnabled = settings.WeekendEnabled,
            WeekendStartTime = settings.WeekendStartTime,
            WeekendEndTime = settings.WeekendEndTime,
            AllocationUnitMinutes = settings.AllocationUnitMinutes,
            ExcludedDates = excludedDates
                .Select(excludedDate => excludedDate.Date.Date)
                .Distinct()
                .OrderBy(date => date)
                .ToList()
        };
    }

    /// <summary>
    /// AvailabilityForm에서 누른 한 번의 적용 요청을 저장합니다.
    /// 시간 순서, 30분 단위와 제외 날짜 중복을 검사해야 합니다.
    /// 두 테이블을 반드시 함께 저장하기로 확정하면 Repository의 통합 Transaction 메서드가 선행되어야 합니다.
    /// </summary>
    /// <param name="request">가용시간과 제외 날짜가 담긴 DTO입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public async Task SaveAsync(SaveAvailabilityRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(request.ExcludedDates);

        ValidateTimeRange(
            request.WeekdayStartTime,
            request.WeekdayEndTime,
            request.WeekdayEnabled,
            "평일");
        ValidateTimeRange(
            request.WeekendStartTime,
            request.WeekendEndTime,
            request.WeekendEnabled,
            "주말");

        if (request.AllocationUnitMinutes != 30)
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "현재 자동배치 단위는 30분만 사용할 수 있습니다.");
        }

        DateTime minimumMySqlDate = new(1000, 1, 1);
        List<DateTime> distinctDates = request.ExcludedDates
            .Select(date => date.Date)
            .Distinct()
            .OrderBy(date => date)
            .ToList();

        if (distinctDates.Any(date => date < minimumMySqlDate))
        {
            throw new ArgumentOutOfRangeException(
                nameof(request),
                "제외 날짜는 1000년 1월 1일 이후여야 합니다.");
        }

        PlannerSettings settings = new()
        {
            WeekdayEnabled = request.WeekdayEnabled,
            WeekdayStartTime = request.WeekdayStartTime,
            WeekdayEndTime = request.WeekdayEndTime,
            WeekendEnabled = request.WeekendEnabled,
            WeekendStartTime = request.WeekendStartTime,
            WeekendEndTime = request.WeekendEndTime,
            AllocationUnitMinutes = request.AllocationUnitMinutes
        };

        await _plannerSettingsRepository.SaveAvailabilityAsync(
            settings,
            distinctDates);
    }

    private static void ValidateTimeRange(
        TimeSpan startTime,
        TimeSpan endTime,
        bool enabled,
        string label)
    {
        bool hasWholeMinutePrecision =
            startTime.Ticks % TimeSpan.TicksPerMinute == 0 &&
            endTime.Ticks % TimeSpan.TicksPerMinute == 0;
        bool isWithinDay =
            startTime >= TimeSpan.Zero &&
            startTime < TimeSpan.FromDays(1) &&
            endTime > TimeSpan.Zero &&
            endTime <= TimeSpan.FromDays(1);

        if (!hasWholeMinutePrecision || !isWithinDay)
        {
            throw new ArgumentOutOfRangeException(
                label,
                $"{label} 가용시간은 하루 안의 분 단위 시각이어야 합니다.");
        }

        bool usesThirtyMinuteUnit =
            startTime.Ticks % TimeSpan.FromMinutes(30).Ticks == 0 &&
            endTime.Ticks % TimeSpan.FromMinutes(30).Ticks == 0;

        if (!usesThirtyMinuteUnit)
        {
            throw new ArgumentException(
                $"{label} 가용시간은 30분 단위(:00 또는 :30)로 입력해야 합니다.",
                label);
        }

        if (enabled && endTime <= startTime)
        {
            throw new ArgumentException(
                $"{label} 종료 시각은 시작 시각보다 늦어야 합니다.",
                label);
        }
    }
}
