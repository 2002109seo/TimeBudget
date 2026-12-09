namespace TimeBudget.Models;

/// <summary>
/// users 테이블의 한 행을 표현하는 Model입니다.
/// 현재 MVP에서는 로그인 기능 없이 UserId 1인 LOCAL_USER만 사용합니다.
/// 회원가입은 후순위이므로 지금은 Model만 두고 UserRepository는 만들지 않습니다.
/// </summary>
public sealed class User
{
    /// <summary>DB의 user_id입니다. 사용자를 구분하는 고유 번호입니다.</summary>
    public int UserId { get; set; }

    /// <summary>DB의 login_id입니다. 나중에 로그인할 때 사용할 아이디입니다.</summary>
    public string LoginId { get; set; } = string.Empty;

    /// <summary>
    /// DB의 password_hash입니다. 원본 비밀번호가 아니라 암호화된 결과를 저장합니다.
    /// 로컬 사용자는 로그인하지 않으므로 null일 수 있습니다.
    /// </summary>
    public string? PasswordHash { get; set; }

    /// <summary>DB의 display_name입니다. 화면에 보여 줄 사용자 이름입니다.</summary>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>DB의 account_type입니다. 로컬 사용자 또는 회원 사용자를 구분합니다.</summary>
    public AccountType AccountType { get; set; } = AccountType.Local;

    /// <summary>DB의 status입니다. 현재 사용할 수 있는 계정인지 나타냅니다.</summary>
    public UserStatus Status { get; set; } = UserStatus.Active;

    /// <summary>DB의 created_at입니다. 사용자 행이 처음 만들어진 시각입니다.</summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>DB의 updated_at입니다. 사용자 행이 마지막으로 수정된 시각입니다.</summary>
    public DateTime UpdatedAt { get; set; }
}
