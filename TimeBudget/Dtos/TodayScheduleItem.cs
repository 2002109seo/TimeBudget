using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// TodayScheduleForm의 시간표에 표시할 일정 한 줄입니다.
/// 자동 일정과 고정 일정은 같은 시간표에 표시하지만 완료 처리는 자동 일정에만 적용합니다.
/// </summary>
public sealed class TodayScheduleItem
{
    /// <summary>true이면 고정 일정, false이면 자동배치된 일정입니다.</summary>
    public bool IsFixedSchedule { get; set; }

    /// <summary>자동 일정이면 daily_allocations.allocation_id이고 고정 일정이면 null입니다.</summary>
    public int? AllocationId { get; set; }

    /// <summary>고정 일정이면 fixed_schedules.fixed_schedule_id이고 자동 일정이면 null입니다.</summary>
    public int? FixedScheduleId { get; set; }

    /// <summary>자동 일정의 원본 schedules.schedule_id이며 고정 일정이면 null입니다.</summary>
    public int? ScheduleId { get; set; }

    /// <summary>일정을 표시할 날짜입니다.</summary>
    public DateTime Date { get; set; }

    /// <summary>화면에 표시할 일정 제목입니다.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>마우스 올림이나 상세 보기에서 표시할 세부 내용이며 없으면 null입니다.</summary>
    public string? Memo { get; set; }

    /// <summary>일정 시작 시각입니다.</summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>일정 종료 시각입니다.</summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>카테고리를 식별하는 categories.category_id입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>화면에 표시할 카테고리 이름입니다.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>카테고리를 표시할 #RRGGBB 형식의 색상값입니다.</summary>
    public string CategoryColorKey { get; set; } = string.Empty;

    /// <summary>자동 일정의 배정시간이며 고정 일정이면 null입니다.</summary>
    public int? AllocatedMinutes { get; set; }

    /// <summary>자동 일정에서 완료로 인정된 시간이며 고정 일정이면 null입니다.</summary>
    public int? CompletedMinutes { get; set; }

    /// <summary>자동 일정의 예정·부분완료·완료·미완료 상태이며 고정 일정이면 null입니다.</summary>
    public AllocationStatus? Status { get; set; }
}
