namespace TimeBudget.Dtos;

/// <summary>
/// 고정 일정을 새로 만들 때 필요한 입력값만 묶은 DTO입니다.
/// DTO는 DB 한 행 전체가 아니라 특정 기능에 필요한 값만 전달합니다.
/// </summary>
public sealed class CreateFixedScheduleRequest
{
    /// <summary>
    /// 사용자가 선택한 카테고리의 DB ID입니다.
    /// 화면에 표시되는 "개인" 같은 이름 대신 ID를 전달합니다.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// 사용자가 입력한 고정 일정 제목입니다.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 사용자가 입력한 선택적인 세부 내용입니다.
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 사용자가 선택한 고정 일정 날짜입니다.
    /// </summary>
    public DateTime FixedDate { get; set; }

    /// <summary>
    /// 사용자가 선택한 시작 시각입니다.
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// 사용자가 선택한 종료 시각입니다.
    /// </summary>
    public TimeSpan EndTime { get; set; }
}
