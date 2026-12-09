namespace TimeBudget.Models;

/// <summary>
/// excluded_dates 테이블의 한 행을 표현하는 Model입니다.
/// 이 날짜에는 자동 일정을 배치하지 않지만 고정 일정은 등록할 수 있습니다.
/// </summary>
public sealed class ExcludedDate
{
    /// <summary>
    /// DB의 excluded_date_id 컬럼이며 제외 날짜 행의 고유 번호입니다.
    /// </summary>
    public int ExcludedDateId { get; set; }

    /// <summary>
    /// DB의 user_id 컬럼이며 이 제외 날짜의 소유 사용자입니다.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// DB의 excluded_date 컬럼입니다.
    /// 클래스 이름과 같은 ExcludedDate라는 속성명은 사용할 수 없어 Date로 정했습니다.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// DB의 reason 컬럼이며 제외 이유가 없을 수 있으므로 null을 허용합니다.
    /// </summary>
    public string? Reason { get; set; }

    /// <summary>
    /// DB의 created_at 컬럼이며 제외 날짜를 등록한 시각입니다.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
