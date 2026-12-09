namespace TimeBudget.Models;

/// <summary>자동배치된 시간 한 구간의 실행 상태이며 daily_allocations.status와 대응합니다.</summary>
public enum AllocationStatus
{
    /// <summary>아직 실행 전인 예정 구간이며 DB의 PLANNED 값입니다.</summary>
    Planned,

    /// <summary>일부 시간만 완료한 구간이며 DB의 PARTIAL 값입니다.</summary>
    Partial,

    /// <summary>배정된 시간을 모두 완료한 구간이며 DB의 COMPLETED 값입니다.</summary>
    Completed,

    /// <summary>실행하지 못한 구간이며 DB의 INCOMPLETE 값입니다.</summary>
    Incomplete
}
