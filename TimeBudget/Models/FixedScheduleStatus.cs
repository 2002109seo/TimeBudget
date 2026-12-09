namespace TimeBudget.Models;

/// <summary>
/// 고정 일정이 현재 사용 중인지, 취소되었는지를 표현합니다.
/// DB의 fixed_schedules.status ENUM 값과 대응합니다.
/// </summary>
public enum FixedScheduleStatus
{
    /// <summary>
    /// DB의 ACTIVE 값이며, 화면과 자동배치에서 사용하는 일정입니다.
    /// </summary>
    Active,

    /// <summary>
    /// DB의 CANCELLED 값이며, 삭제 대신 취소 처리된 일정입니다.
    /// </summary>
    Cancelled
}
