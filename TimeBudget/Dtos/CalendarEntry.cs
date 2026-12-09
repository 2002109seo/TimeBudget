using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// 달력에 일정 한 줄을 표시하기 위한 DTO입니다.
/// 자동배치 결과와 고정 일정은 서로 다른 테이블에 있지만 달력에는 비슷한 모양으로 표시되므로
/// Service가 필요한 값을 이 객체로 정리해서 Form에 전달할 수 있습니다.
/// </summary>
public sealed class CalendarEntry
{
    /// <summary>수정이나 상세 조회에 사용할 실제 DB 행의 ID입니다.</summary>
    public int EntryId { get; set; }

    /// <summary>true이면 고정 일정, false이면 자동배치된 일정입니다.</summary>
    public bool IsFixedSchedule { get; set; }

    /// <summary>달력에 표시할 일정 제목입니다.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>달력에 표시할 날짜입니다.</summary>
    public DateTime Date { get; set; }

    /// <summary>달력에 표시할 시작 시각입니다.</summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>달력에 표시할 종료 시각입니다.</summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>카테고리를 식별하고 ComboBox나 상세 화면에서 사용할 category_id입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>자동 일정의 원본 schedule_id이며, 고정 일정이면 null입니다.</summary>
    public int? ScheduleId { get; set; }

    /// <summary>상세 화면에 표시할 일정 메모이며, 입력하지 않았으면 null입니다.</summary>
    public string? Memo { get; set; }

    /// <summary>화면에 표시할 카테고리 이름입니다.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>달력 표시 색상으로 사용할 #RRGGBB 형식의 값입니다.</summary>
    public string CategoryColorKey { get; set; } = string.Empty;

    /// <summary>
    /// 자동일정에 배정된 전체 시간(분)입니다.
    /// 고정일정은 자동배치 결과가 아니므로 null입니다.
    /// </summary>
    public int? AllocatedMinutes { get; set; }

    /// <summary>
    /// 자동일정에서 사용자가 실제로 완료한 시간(분)입니다.
    /// 고정일정은 완료 결과를 입력하지 않으므로 null입니다.
    /// </summary>
    public int? CompletedMinutes { get; set; }

    /// <summary>
    /// 자동일정의 진행 상태입니다.
    /// 고정일정에는 완료·부분완료·미완료를 적용하지 않으므로 null입니다.
    /// </summary>
    public AllocationStatus? Status { get; set; }
}
