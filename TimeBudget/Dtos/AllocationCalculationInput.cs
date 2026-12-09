using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// ScheduleAllocationService가 DB에서 조회한 자료를 순수 계산 클래스에 전달하는 DTO입니다.
/// Form에서 직접 만들거나 사용하지 않습니다.
/// </summary>
public sealed class AllocationCalculationInput
{
    /// <summary>자동배치를 다시 계산하기 시작할 기준 시각입니다.</summary>
    public DateTime RecalculationBoundary { get; set; }

    /// <summary>계산할 마지막 날짜이며 이 날짜도 포함합니다.</summary>
    public DateTime ThroughDate { get; set; }

    /// <summary>평일·주말 가용시간과 30분 배정 단위 설정입니다.</summary>
    public PlannerSettings Settings { get; set; } = new();

    /// <summary>자동배치 대상이 될 수 있는 자동 일정 원본 목록입니다.</summary>
    public List<Schedule> Schedules { get; set; } = new();

    /// <summary>가용시간에서 빼야 하는 고정 일정 목록입니다.</summary>
    public List<FixedSchedule> FixedSchedules { get; set; } = new();

    /// <summary>자동배치를 수행하지 않을 날짜 목록입니다.</summary>
    public List<ExcludedDate> ExcludedDates { get; set; } = new();

    /// <summary>재계산해도 삭제하지 않고 보존해야 하는 기존 실행 결과 목록입니다.</summary>
    public List<DailyAllocation> PreservedAllocations { get; set; } = new();
}
