using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// 테마, 글자 크기, 시작 요약과 일정 알림 환경설정의 조회와 검증을 담당합니다.
/// </summary>
public sealed class UserPreferenceService
{
    private readonly UserPreferenceRepository _userPreferenceRepository;

    /// <summary>사용자 환경설정 Repository를 전달받아 보관합니다.</summary>
    public UserPreferenceService(UserPreferenceRepository userPreferenceRepository)
    {
        _userPreferenceRepository = userPreferenceRepository;
    }

    /// <summary>
    /// 현재 사용자의 환경설정을 가져오고 행이 없으면 기본 설정을 생성해 반환합니다.
    /// </summary>
    /// <returns>현재 사용자의 UserPreference 객체입니다.</returns>
    public Task<UserPreference> GetOrCreateDefaultAsync()
    {
        return _userPreferenceRepository.GetOrCreateDefaultAsync();
    }

    /// <summary>
    /// 사용자가 선택한 테마, 글자 크기와 알림 설정을 저장합니다.
    /// 값의 범위를 검사한 뒤 UserPreferenceRepository.UpsertAsync()를 호출합니다.
    /// </summary>
    /// <param name="preference">화면에서 선택한 사용자 환경설정입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공입니다.</returns>
    public Task SaveAsync(UserPreference preference)
    {
        ArgumentNullException.ThrowIfNull(preference);

        // 숫자를 강제로 enum으로 바꿔 전달하는 잘못된 호출도 DB에 도달하기 전에 막습니다.
        if (!Enum.IsDefined(preference.Theme))
        {
            throw new ArgumentOutOfRangeException(
                nameof(preference.Theme),
                "지원하지 않는 화면 테마입니다.");
        }

        if (!Enum.IsDefined(preference.FontSize))
        {
            throw new ArgumentOutOfRangeException(
                nameof(preference.FontSize),
                "지원하지 않는 글자 크기입니다.");
        }

        // DB의 CHECK 제약과 같은 범위로 검사해 사용자에게 원인을 먼저 알려 줍니다.
        if (preference.NotificationLeadMinutes is < 1 or > 1440)
        {
            throw new ArgumentOutOfRangeException(
                nameof(preference.NotificationLeadMinutes),
                "알림 시간은 1분 이상 1440분 이하여야 합니다.");
        }

        return _userPreferenceRepository.UpsertAsync(preference);
    }
}
