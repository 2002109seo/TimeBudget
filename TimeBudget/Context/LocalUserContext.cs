namespace TimeBudget.Context;

/// <summary>
/// 로그인 없이 로컬 사용자 한 명만 사용하는 현재 MVP용 클래스입니다.
/// 현재 사용자의 ID를 여러 Repository에 숫자 1로 반복 작성하지 않기 위해 사용합니다.
/// </summary>
public sealed class LocalUserContext
{
    /// <summary>
    /// SQL에서 미리 생성한 LOCAL_USER의 user_id인 1을 반환합니다.
    /// 이 숫자가 한 곳에만 있으므로 나중에 사용자 처리 방식을 바꾸기 쉽습니다.
    /// </summary>
    public int CurrentUserId => 1;
}
