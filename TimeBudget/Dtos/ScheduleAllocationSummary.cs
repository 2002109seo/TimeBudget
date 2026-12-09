namespace TimeBudget.Dtos;

/// <summary>자동배치 미리보기에서 자동 일정 한 건의 배치 결과를 요약한 DTO입니다.</summary>
public sealed class ScheduleAllocationSummary
{
    /// <summary>요약 대상 schedules.schedule_id입니다.</summary>
    public int ScheduleId { get; set; }

    /// <summary>화면에 표시할 자동 일정 제목입니다.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>사용자가 입력한 전체 예상 작업시간입니다.</summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>이미 완료로 인정된 누적 시간입니다.</summary>
    public int CompletedMinutes { get; set; }

    /// <summary>자동배치 전에 남아 있던 작업시간입니다.</summary>
    public int RemainingMinutes { get; set; }

    /// <summary>재계산 후에도 삭제하지 않고 유지하는 기존 예정시간입니다.</summary>
    public int PreservedPlannedMinutes { get; set; }

    /// <summary>이번 미리보기에서 새로 배치한 시간의 합계입니다.</summary>
    public int AllocatedMinutes { get; set; }

    /// <summary>마감일까지 배치하지 못한 시간입니다.</summary>
    public int UnallocatedMinutes { get; set; }

    /// <summary>안전, 주의 또는 위험 중 하나인 배치 위험도입니다.</summary>
    public ScheduleRiskLevel RiskLevel { get; set; } = ScheduleRiskLevel.Safe;

    /// <summary>사용자에게 보여 줄 배치 결과 안내 문구입니다.</summary>
    public string Message { get; set; } = string.Empty;
}
