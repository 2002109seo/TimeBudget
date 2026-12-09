namespace TimeBudget.Dtos;

/// <summary>
/// AvailabilityForm의 가용시간과 제외 날짜를 Service에 한 번에 전달하는 DTO입니다.
/// 사용자 ID와 수정 시각은 Form이 결정하지 않으므로 포함하지 않습니다.
/// </summary>
public sealed class SaveAvailabilityRequest
{
    /// <summary>평일 자동배치를 사용할지 나타냅니다.</summary>
    public bool WeekdayEnabled { get; set; } = true;

    /// <summary>평일 가용 시작 시각이며 기본값은 19:00입니다.</summary>
    public TimeSpan WeekdayStartTime { get; set; } = new(19, 0, 0);

    /// <summary>평일 가용 종료 시각이며 기본값은 22:00입니다.</summary>
    public TimeSpan WeekdayEndTime { get; set; } = new(22, 0, 0);

    /// <summary>주말 자동배치를 사용할지 나타냅니다.</summary>
    public bool WeekendEnabled { get; set; }

    /// <summary>주말 가용 시작 시각이며 기본값은 10:00입니다.</summary>
    public TimeSpan WeekendStartTime { get; set; } = new(10, 0, 0);

    /// <summary>주말 가용 종료 시각이며 기본값은 18:00입니다.</summary>
    public TimeSpan WeekendEndTime { get; set; } = new(18, 0, 0);

    /// <summary>자동배치 시간 단위이며 현재 MVP에서는 30분을 사용합니다.</summary>
    public int AllocationUnitMinutes { get; set; } = 30;

    /// <summary>
    /// 자동배치에서 제외할 날짜 목록입니다. 날짜의 시간 부분은 사용하지 않습니다.
    /// 목록이 없을 때 null 대신 빈 List를 사용합니다.
    /// </summary>
    public List<DateTime> ExcludedDates { get; set; } = new();
}
