namespace TimeBudget.Models;

/// <summary>
/// fixed_schedules 테이블의 한 행을 C#에서 표현하는 Model입니다.
/// Repository는 DB에서 읽은 한 행을 이 객체에 담아 반환합니다.
/// </summary>
public sealed class FixedSchedule
{
    /// <summary>
    /// DB의 fixed_schedule_id 컬럼입니다.
    /// 고정 일정을 수정하거나 취소할 때 대상을 찾는 고유 번호입니다.
    /// </summary>
    public int FixedScheduleId { get; set; }

    /// <summary>
    /// DB의 user_id 컬럼입니다.
    /// 이 고정 일정의 소유 사용자를 나타냅니다.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// DB의 category_id 컬럼입니다.
    /// 개인, 업무, 기타 중 어떤 카테고리인지 찾는 번호입니다.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// DB의 title 컬럼입니다.
    /// 화면에 표시할 고정 일정 이름입니다.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// DB의 memo 컬럼입니다.
    /// 세부 내용이 없을 수 있으므로 null을 허용합니다.
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// DB의 fixed_date 컬럼입니다.
    /// 시간 부분은 사용하지 않고 날짜 부분만 사용합니다.
    /// </summary>
    public DateTime FixedDate { get; set; }

    /// <summary>
    /// DB의 start_time 컬럼입니다.
    /// 날짜가 아닌 하루 안의 시작 시각만 표현하므로 TimeSpan을 사용합니다.
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// DB의 end_time 컬럼입니다.
    /// 날짜가 아닌 하루 안의 종료 시각만 표현하므로 TimeSpan을 사용합니다.
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// DB의 status 컬럼입니다.
    /// 문자열 대신 FixedScheduleStatus enum으로 가능한 값을 제한합니다.
    /// </summary>
    public FixedScheduleStatus Status { get; set; } = FixedScheduleStatus.Active;

    /// <summary>
    /// DB의 created_at 컬럼입니다.
    /// 이 행이 최초로 만들어진 시각입니다.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// DB의 updated_at 컬럼입니다.
    /// 이 행이 마지막으로 수정된 시각입니다.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
