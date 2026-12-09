namespace TimeBudget.Models;

/// <summary>
/// 자동 일정의 우선순위입니다.
/// DB의 schedules.priority 숫자 1, 2, 3과 대응합니다.
/// </summary>
public enum SchedulePriority
{
    /// <summary>낮은 우선순위이며 DB 값은 1입니다.</summary>
    Low = 1,

    /// <summary>보통 우선순위이며 DB 기본값은 2입니다.</summary>
    Normal = 2,

    /// <summary>높은 우선순위이며 DB 값은 3입니다.</summary>
    High = 3
}
