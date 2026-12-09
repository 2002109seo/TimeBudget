namespace TimeBudget.Models;

/// <summary>
/// user_preferences 테이블의 사용자 환경설정 한 행을 표현하는 Model입니다.
/// 테마, 글자 크기와 알림 UI는 후순위지만 DB 구조는 미리 준비되어 있습니다.
/// </summary>
public sealed class UserPreference
{
    /// <summary>
    /// 설정 소유자의 user_id이며 이 테이블에서는 기본키 역할도 합니다.
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// DB의 theme 컬럼이며 기본값은 밝은 테마입니다.
    /// </summary>
    public ThemeType Theme { get; set; } = ThemeType.Light;

    /// <summary>
    /// DB의 font_size 컬럼이며 기본값은 중간 크기입니다.
    /// </summary>
    public FontSizeType FontSize { get; set; } = FontSizeType.Medium;

    /// <summary>
    /// 프로그램 시작 시 오늘 일정 요약을 표시할지 나타냅니다.
    /// </summary>
    public bool ShowStartupSummary { get; set; } = true;

    /// <summary>
    /// 프로그램 실행 중 일정 임박 알림을 사용할지 나타냅니다.
    /// </summary>
    public bool UpcomingNotificationEnabled { get; set; }

    /// <summary>
    /// 일정 시작 몇 분 전에 알릴지 나타내며 기본값은 30분입니다.
    /// </summary>
    public int NotificationLeadMinutes { get; set; } = 30;

    /// <summary>
    /// 환경설정이 마지막으로 수정된 시각입니다.
    /// </summary>
    public DateTime UpdatedAt { get; set; }
}
