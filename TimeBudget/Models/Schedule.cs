namespace TimeBudget.Models;

/// <summary>
/// schedules 테이블의 한 행을 표현하는 Model입니다.
/// 사용자가 "언제까지 총 몇 분을 해야 하는가"라고 입력한 자동 일정 원본입니다.
/// 실제 몇 시부터 몇 시까지 할지는 DailyAllocation에 따로 저장됩니다.
/// 담당자 A의 ScheduleRepository가 이 객체를 조회하고 저장합니다.
/// </summary>
public sealed class Schedule
{
    /// <summary>DB의 schedule_id입니다. 자동 일정 원본을 구분하는 고유 번호입니다.</summary>
    public int ScheduleId { get; set; }

    /// <summary>DB의 user_id입니다. 이 자동 일정의 소유 사용자 번호입니다.</summary>
    public int UserId { get; set; }

    /// <summary>DB의 category_id입니다. 개인, 업무, 기타 중 선택한 카테고리 번호입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>DB의 title입니다. 사용자가 입력한 일정 이름입니다.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>DB의 memo입니다. 세부 내용이 없을 수 있으므로 null을 허용합니다.</summary>
    public string? Memo { get; set; }

    /// <summary>
    /// DB의 start_date입니다. 이 날짜부터 자동배치를 시작할 수 있습니다.
    /// DateTime의 시간 부분은 사용하지 않고 날짜만 사용합니다.
    /// </summary>
    public DateTime StartDate { get; set; }

    /// <summary>DB의 deadline입니다. 이 작업을 끝내야 하는 마지막 날짜입니다.</summary>
    public DateTime Deadline { get; set; }

    /// <summary>DB의 priority입니다. 낮음, 보통, 높음 중 하나입니다.</summary>
    public SchedulePriority Priority { get; set; } = SchedulePriority.Normal;

    /// <summary>DB의 estimated_minutes입니다. 작업에 필요한 전체 예상시간을 분으로 저장합니다.</summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>DB의 completed_minutes입니다. 지금까지 실제 완료한 시간을 분으로 저장합니다.</summary>
    public int CompletedMinutes { get; set; }

    /// <summary>DB의 allow_weekday입니다. 평일에 자동배치해도 되는지 나타냅니다.</summary>
    public bool AllowWeekday { get; set; } = true;

    /// <summary>DB의 allow_weekend입니다. 주말에 자동배치해도 되는지 나타냅니다.</summary>
    public bool AllowWeekend { get; set; }

    /// <summary>DB의 status입니다. 진행 중, 완료, 취소 중 하나입니다.</summary>
    public ScheduleStatus Status { get; set; } = ScheduleStatus.Active;

    /// <summary>DB의 created_at입니다. 자동 일정 원본이 처음 만들어진 시각입니다.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>DB의 updated_at입니다. 자동 일정 원본이 마지막으로 수정된 시각입니다.</summary>
    public DateTime UpdatedAt { get; set; }
}
