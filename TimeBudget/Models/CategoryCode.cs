namespace TimeBudget.Models;

/// <summary>
/// 프로그램에서 사용하는 카테고리 종류입니다.
/// DB에는 PERSONAL, WORK, CUSTOM 문자열로 저장됩니다.
/// </summary>
public enum CategoryCode
{
    /// <summary>개인 일정입니다. DB의 PERSONAL 값과 대응합니다.</summary>
    Personal,

    /// <summary>업무 일정입니다. DB의 WORK 값과 대응합니다.</summary>
    Work,

    /// <summary>사용자가 이름과 색상을 정해 추가한 카테고리입니다. DB의 CUSTOM 값과 대응합니다.</summary>
    Custom
}
