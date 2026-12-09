namespace TimeBudget.Models;

/// <summary>자동 일정 원본의 현재 상태이며 schedules.status와 대응합니다.</summary>
public enum ScheduleStatus
{
    /// <summary>진행 중인 일정이며 DB의 ACTIVE 값입니다.</summary>
    Active,

    /// <summary>전체 작업을 완료한 일정이며 DB의 COMPLETED 값입니다.</summary>
    Completed,

    /// <summary>삭제 대신 취소 처리한 일정이며 DB의 CANCELLED 값입니다.</summary>
    Cancelled
}
