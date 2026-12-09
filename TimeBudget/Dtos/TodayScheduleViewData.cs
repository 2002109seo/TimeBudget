namespace TimeBudget.Dtos;

/// <summary>
/// TodayScheduleForm 한 화면을 채우는 전체 조회 결과 DTO입니다.
/// 상단 요약 카드와 시간순 일정 목록을 한 번에 Form에 전달합니다.
/// </summary>
public sealed class TodayScheduleViewData
{
    /// <summary>화면에 표시할 기준 날짜입니다.</summary>
    public DateTime Date { get; set; }

    /// <summary>해당 날짜의 설정상 전체 가용시간을 분 단위로 나타냅니다.</summary>
    public int AvailableMinutes { get; set; }

    /// <summary>해당 날짜에 배정된 자동 일정 시간의 합계입니다.</summary>
    public int AutoAllocatedMinutes { get; set; }

    /// <summary>해당 날짜에 등록된 고정 일정 시간의 합계입니다.</summary>
    public int FixedScheduleMinutes { get; set; }

    /// <summary>오늘보다 전에 마감됐고 아직 남은 작업시간이 있는 진행 중 자동 일정의 개수입니다.</summary>
    public int RecentlyOverdueScheduleCount { get; set; }

    /// <summary>오늘보다 전에 마감된 미완료 자동 일정들의 남은 작업시간 합계입니다.</summary>
    public long RecentlyOverdueRemainingMinutes { get; set; }

    /// <summary>자동 일정과 고정 일정을 시작 시각 순서로 합친 목록입니다.</summary>
    public List<TodayScheduleItem> Items { get; set; } = new();
}
