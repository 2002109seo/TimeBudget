using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// 메인 화면의 자동 일정 목록 한 행에 표시할 값을 묶은 DTO입니다.
/// Schedule과 Category의 값을 함께 담으므로 Form이 Repository를 여러 번 호출할 필요가 없습니다.
/// </summary>
public sealed class ScheduleListItem
{
    /// <summary>수정, 취소와 상세 조회에 사용할 schedules.schedule_id입니다.</summary>
    public int ScheduleId { get; set; }

    /// <summary>선택된 카테고리의 categories.category_id입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>목록에 표시할 카테고리 이름입니다.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>카테고리를 표시할 #RRGGBB 형식의 색상값입니다.</summary>
    public string CategoryColorKey { get; set; } = string.Empty;

    /// <summary>화면에 표시할 자동 일정 제목입니다.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>상세 보기나 수정 화면에 다시 채울 세부 내용이며 없으면 null입니다.</summary>
    public string? Memo { get; set; }

    /// <summary>자동배치를 시작할 수 있는 첫 날짜입니다.</summary>
    public DateTime StartDate { get; set; }

    /// <summary>작업을 끝내야 하는 마지막 날짜입니다.</summary>
    public DateTime Deadline { get; set; }

    /// <summary>낮음, 보통, 높음 중 하나인 일정 우선순위입니다.</summary>
    public SchedulePriority Priority { get; set; } = SchedulePriority.Normal;

    /// <summary>전체 예상 작업시간을 분 단위로 나타냅니다.</summary>
    public int EstimatedMinutes { get; set; }

    /// <summary>지금까지 완료로 인정된 누적 시간을 분 단위로 나타냅니다.</summary>
    public int CompletedMinutes { get; set; }

    /// <summary>평일에 자동배치할 수 있는지 나타냅니다.</summary>
    public bool AllowWeekday { get; set; }

    /// <summary>주말에 자동배치할 수 있는지 나타냅니다.</summary>
    public bool AllowWeekend { get; set; }

    /// <summary>진행 중, 완료 또는 취소 상태입니다.</summary>
    public ScheduleStatus Status { get; set; } = ScheduleStatus.Active;
}
