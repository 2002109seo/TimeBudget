namespace TimeBudget.Exceptions;

/// <summary>
/// 자동배치 미리보기의 첫 시작 시각이 저장 전에 지나 최신 시각으로 다시 계산해야 할 때 발생합니다.
/// 일정이나 가용시간이 변경된 오류와 구분해 화면이 자동으로 새 미리보기를 만들 수 있게 합니다.
/// </summary>
public sealed class AllocationPreviewExpiredException : InvalidOperationException
{
    public AllocationPreviewExpiredException(string message)
        : base(message)
    {
    }
}
