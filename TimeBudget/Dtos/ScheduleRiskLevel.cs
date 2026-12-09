namespace TimeBudget.Dtos;

/// <summary>자동배치 미리보기에서 작업의 배치 위험도를 구분하는 값입니다.</summary>
public enum ScheduleRiskLevel
{
    /// <summary>남은 작업을 마감일까지 모두 배치할 수 있는 상태입니다.</summary>
    Safe,

    /// <summary>배치는 가능하지만 마감까지 여유가 적어 주의가 필요한 상태입니다.</summary>
    Warning,

    /// <summary>마감일까지 배치하지 못한 시간이 존재하는 상태입니다.</summary>
    Danger
}
