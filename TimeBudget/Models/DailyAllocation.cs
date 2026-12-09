namespace TimeBudget.Models;

/// <summary>
/// daily_allocations 테이블의 한 행을 표현하는 Model입니다.
/// ScheduleService가 자동 일정 원본을 실제 날짜와 시간에 배치한 결과 한 구간입니다.
/// 하나의 Schedule이 여러 DailyAllocation으로 나뉠 수 있습니다.
/// 담당자 A의 DailyAllocationRepository가 이 객체를 조회하고 저장합니다.
/// </summary>
public sealed class DailyAllocation
{
    /// <summary>DB의 allocation_id입니다. 배정 결과 한 구간을 구분하는 고유 번호입니다.</summary>
    public int AllocationId { get; set; }

    /// <summary>DB의 schedule_id입니다. 어떤 자동 일정 원본에서 만들어졌는지 나타냅니다.</summary>
    public int ScheduleId { get; set; }

    /// <summary>DB의 allocation_date입니다. 실제로 작업하도록 배정된 날짜입니다.</summary>
    public DateTime AllocationDate { get; set; }

    /// <summary>DB의 start_time입니다. 배정된 시작 시각입니다.</summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>DB의 end_time입니다. 배정된 종료 시각입니다.</summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>DB의 allocated_minutes입니다. 이 구간에 배정된 시간을 분으로 저장합니다.</summary>
    public int AllocatedMinutes { get; set; }

    /// <summary>DB의 completed_minutes입니다. 이 구간에서 실제 완료한 시간을 분으로 저장합니다.</summary>
    public int CompletedMinutes { get; set; }

    /// <summary>DB의 status입니다. 예정, 부분 완료, 완료, 미완료 중 하나입니다.</summary>
    public AllocationStatus Status { get; set; } = AllocationStatus.Planned;

    /// <summary>DB의 execution_memo입니다. 실행 결과 메모가 없을 수 있으므로 null을 허용합니다.</summary>
    public string? ExecutionMemo { get; set; }

    /// <summary>DB의 created_at입니다. 이 배정 결과가 처음 만들어진 시각입니다.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>DB의 updated_at입니다. 이 배정 결과가 마지막으로 수정된 시각입니다.</summary>
    public DateTime UpdatedAt { get; set; }
}
