namespace TimeBudget.Models;

/// <summary>사용자 계정 종류이며 users.account_type과 대응합니다.</summary>
public enum AccountType
{
    /// <summary>로그인 없이 사용하는 현재 MVP 사용자이며 DB의 LOCAL 값입니다.</summary>
    Local,

    /// <summary>나중에 회원가입으로 생성할 사용자이며 DB의 MEMBER 값입니다.</summary>
    Member
}
