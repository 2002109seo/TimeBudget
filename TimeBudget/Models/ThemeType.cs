namespace TimeBudget.Models;

/// <summary>
/// 프로그램 화면 테마를 표현합니다.
/// DB의 user_preferences.theme ENUM 값과 대응합니다.
/// </summary>
public enum ThemeType
{
    /// <summary>
    /// DB의 LIGHT 값이며 밝은 화면 테마입니다.
    /// </summary>
    Light,

    /// <summary>
    /// DB의 DARK 값이며 어두운 화면 테마입니다.
    /// </summary>
    Dark
}
