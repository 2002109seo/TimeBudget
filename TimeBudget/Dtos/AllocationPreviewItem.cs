namespace TimeBudget.Dtos;

/// <summary>
/// 아직 DB에 저장하지 않은 자동배치 미리보기의 시간 구간 한 개입니다.
/// 저장 전 결과이므로 allocation_id와 실행 완료 상태는 포함하지 않습니다.
/// </summary>
public sealed class AllocationPreviewItem
{
    /// <summary>이 배치 구간의 원본 schedules.schedule_id입니다.</summary>
    public int ScheduleId { get; set; }

    /// <summary>화면에 표시할 자동 일정 제목입니다.</summary>
    public string ScheduleTitle { get; set; } = string.Empty;

    /// <summary>카테고리를 식별하는 categories.category_id입니다.</summary>
    public int CategoryId { get; set; }

    /// <summary>화면에 표시할 카테고리 이름입니다.</summary>
    public string CategoryName { get; set; } = string.Empty;

    /// <summary>카테고리를 표시할 #RRGGBB 형식의 색상값입니다.</summary>
    public string CategoryColorKey { get; set; } = string.Empty;

    /// <summary>자동 일정이 배정된 날짜입니다.</summary>
    public DateTime AllocationDate { get; set; }

    /// <summary>배정 구간 시작 시각입니다.</summary>
    public TimeSpan StartTime { get; set; }

    /// <summary>배정 구간 종료 시각입니다.</summary>
    public TimeSpan EndTime { get; set; }

    /// <summary>이 구간에 배정된 시간을 분 단위로 나타냅니다.</summary>
    public int AllocatedMinutes { get; set; }
}
