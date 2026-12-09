using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// 고정 일정 목록 화면에 표시할 값을 묶은 조회용 DTO입니다.
/// fixed_schedules와 categories를 JOIN한 결과처럼 여러 테이블의 값을 담을 수 있습니다.
/// </summary>
public sealed class FixedScheduleListItem
{
    /// <summary>
    /// 수정과 취소에 사용할 고정 일정 ID입니다.
    /// 화면에 보이지 않더라도 행의 Tag나 객체 안에 보관해야 합니다.
    /// </summary>
    public int FixedScheduleId { get; set; }

    /// <summary>
    /// 선택된 카테고리의 ID입니다.
    /// </summary>
    public int CategoryId { get; set; }

    /// <summary>
    /// categories.name에서 읽은 화면 표시용 카테고리 이름입니다.
    /// </summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>
    /// categories.color_key에서 읽은 #RRGGBB 형식의 색상값입니다.
    /// </summary>
    public string CategoryColorKey { get; set; } = string.Empty;

    /// <summary>
    /// 화면에 표시할 고정 일정 제목입니다.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 상세 보기나 수정 화면에 다시 채울 세부 내용입니다. 입력하지 않았으면 null입니다.
    /// </summary>
    public string? Memo { get; set; }

    /// <summary>
    /// 화면에 표시할 고정 일정 날짜입니다.
    /// </summary>
    public DateTime FixedDate { get; set; }

    /// <summary>
    /// 화면에 표시할 시작 시각입니다.
    /// </summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>
    /// 화면에 표시할 종료 시각입니다.
    /// </summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>
    /// 이 고정 일정 한 건이 차지하는 시간(분)입니다.
    /// 시작·종료 시각으로 계산하므로 Service가 별도로 값을 채울 필요가 없습니다.
    /// </summary>
    public int DurationMinutes => EndTime > StartTime
        ? (int)(EndTime - StartTime).TotalMinutes
        : 0;

    /// <summary>
    /// 고정 일정의 현재 상태입니다. 목록의 상태 열이나 수정 가능 여부를 판단할 때 사용합니다.
    /// </summary>
    public FixedScheduleStatus Status { get; set; } = FixedScheduleStatus.Active;
}
