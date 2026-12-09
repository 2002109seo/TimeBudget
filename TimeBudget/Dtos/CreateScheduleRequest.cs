using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// 자동 일정 추가 Form에서 Service로 전달할 입력값을 한 번에 묶은 DTO입니다.
/// 아직 DB에 저장되기 전이므로 ScheduleId, UserId, 생성시각 같은 값은 넣지 않습니다.
/// </summary>
public sealed class CreateScheduleRequest
{
    /// <summary>Form에서 선택한 카테고리의 category_id입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>Form에서 입력한 자동 일정 제목입니다.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Form에서 입력한 선택적인 세부 내용이며 없으면 null입니다.</summary>
    public string? Memo { get; set; }

    /// <summary>자동배치를 시작할 수 있는 첫 날짜입니다.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>작업을 끝내야 하는 마지막 날짜입니다.</summary>
    public DateTime Deadline { get; set; }

    /// <summary>Form에서 선택한 낮음, 보통, 높음 우선순위입니다.</summary>
    public SchedulePriority Priority { get; set; } = SchedulePriority.Normal;

    /// <summary>사용자가 입력한 전체 예상 작업시간을 분으로 바꾼 값입니다.</summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>평일에 자동배치해도 되는지 나타냅니다.</summary>
    public bool AllowWeekday { get; set; } = true;

    /// <summary>주말에 자동배치해도 되는지 나타냅니다.</summary>
    public bool AllowWeekend { get; set; }
}
