namespace TimeBudget.Dtos;

/// <summary>
/// 자동배치 계산 결과 전체를 Form에 전달하는 DTO입니다.
/// 미리보기만 생성했을 때는 DB를 변경하지 않습니다.
/// </summary>
public sealed class AutoSchedulePreview
{
    /// <summary>기존 예정 결과를 다시 계산하기 시작하는 기준 시각입니다.</summary>
    public DateTime RecalculationBoundary { get; set; }

    /// <summary>자동배치를 계산할 마지막 날짜이며 이 날짜도 포함합니다.</summary>
    public DateTime ThroughDate { get; set; }

    /// <summary>날짜와 시간으로 나뉜 미리보기 배치 구간 목록입니다.</summary>
    public List<AllocationPreviewItem> Allocations { get; set; } = new();

    /// <summary>
    /// 자동배치 계산에 사용한 고정 일정 목록입니다.
    /// 고정 일정별 시간은 FixedScheduleListItem.DurationMinutes에서 확인합니다.
    /// </summary>
    public List<FixedScheduleListItem> FixedSchedules { get; set; } = new();

    /// <summary>자동 일정별 배치 성공·부족 상태 요약입니다.</summary>
    public List<ScheduleAllocationSummary> ScheduleSummaries { get; set; } = new();

    /// <summary>계산 전 전체 남은 작업시간입니다.</summary>
    public long TotalRequiredMinutes { get; set; }

    /// <summary>재계산 후에도 유지되는 기존 예정시간의 전체 합계입니다.</summary>
    public long TotalPreservedPlannedMinutes { get; set; }

    /// <summary>미리보기에서 배정한 전체 시간입니다.</summary>
    public long TotalAllocatedMinutes { get; set; }

    /// <summary>마감일까지 배정하지 못한 전체 시간입니다.</summary>
    public long TotalUnallocatedMinutes { get; set; }

    /// <summary>미리보기 화면 상단에 표시할 전체 안내 문구입니다.</summary>
    public string Message { get; set; } = string.Empty;
}
