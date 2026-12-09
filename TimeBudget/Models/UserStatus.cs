namespace TimeBudget.Models;

/// <summary>사용자 계정 상태이며 users.status와 대응합니다.</summary>
public enum UserStatus
{
    /// <summary>사용 가능한 계정이며 DB의 ACTIVE 값입니다.</summary>
    Active,

    /// <summary>사용하지 않는 계정이며 DB의 INACTIVE 값입니다.</summary>
    Inactive
}
