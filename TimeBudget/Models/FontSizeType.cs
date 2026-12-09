namespace TimeBudget.Models;

/// <summary>
/// 프로그램에서 사용할 글자 크기를 표현합니다.
/// DB의 user_preferences.font_size ENUM 값과 대응합니다.
/// </summary>
public enum FontSizeType
{
    /// <summary>
    /// DB의 SMALL 값이며 작은 글자 크기입니다.
    /// </summary>
    Small,

    /// <summary>
    /// DB의 MEDIUM 값이며 기본 글자 크기입니다.
    /// </summary>
    Medium,

    /// <summary>
    /// DB의 LARGE 값이며 큰 글자 크기입니다.
    /// </summary>
    Large
}
