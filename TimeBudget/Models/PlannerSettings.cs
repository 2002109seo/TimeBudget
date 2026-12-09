namespace TimeBudget.Models;

/// <summary>
/// planner_settings 테이블의 사용자 설정 한 행을 표현하는 Model입니다.
/// 자동배치가 사용할 평일·주말 가용시간과 배정 단위를 담습니다.
/// </summary>
public sealed class PlannerSettings
{
    /// <summary>
    /// 설정 소유자의 user_id이며, 이 테이블에서는 기본키 역할도 합니다.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// 평일에 자동배치를 사용할지 나타냅니다.
    /// </summary>
    public bool WeekdayEnabled { get; set; } = true;

    /// <summary>
    /// 평일 가용 시작 시각이며 기본값은 19:00입니다.
    /// </summary>
    public TimeSpan WeekdayStartTime { get; set; } = new(19, 0, 0);

    /// <summary>
    /// 평일 가용 종료 시각이며 기본값은 22:00입니다.
    /// </summary>
    public TimeSpan WeekdayEndTime { get; set; } = new(22, 0, 0);

    /// <summary>
    /// 주말에 자동배치를 사용할지 나타내며 기본값은 false입니다.
    /// </summary>
    public bool WeekendEnabled { get; set; }

    /// <summary>
    /// 주말 가용 시작 시각이며 저장 기본값은 10:00입니다.
    /// </summary>
    public TimeSpan WeekendStartTime { get; set; } = new(10, 0, 0);

    /// <summary>
    /// 주말 가용 종료 시각이며 저장 기본값은 18:00입니다.
    /// </summary>
    public TimeSpan WeekendEndTime { get; set; } = new(18, 0, 0);

    /// <summary>
    /// 자동배치가 시간을 나눌 기본 단위이며 현재 기본값은 30분입니다.
    /// </summary>
    public int AllocationUnitMinutes { get; set; } = 30;

    /// <summary>
    /// 이 설정 행이 마지막으로 수정된 시각입니다.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
