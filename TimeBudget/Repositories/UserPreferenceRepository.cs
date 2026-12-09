using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// user_preferences 테이블의 테마, 글자 크기와 알림 설정을 담당하는
/// Repository입니다. 사용자 한 명당 설정 한 행을 사용합니다.
/// </summary>
public sealed class UserPreferenceRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public UserPreferenceRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 환경설정을 가져옵니다.
    /// 설정이 없으면 LIGHT, MEDIUM, 시작 요약 사용 등의 기본 행을 만든 뒤 반환합니다.
    /// </summary>
    /// <returns>현재 사용자의 UserPreference 객체입니다. null을 반환하지 않습니다.</returns>
    public async Task<UserPreference> GetOrCreateDefaultAsync()
    {
        const string insertSql = """
            INSERT IGNORE INTO user_preferences (user_id)
            VALUES (@UserId);
            """;
        const string selectSql = """
            SELECT
                user_id,
                theme,
                font_size,
                show_startup_summary,
                upcoming_notification_enabled,
                notification_lead_minutes,
                updated_at
            FROM user_preferences
            WHERE user_id = @UserId;
            """;

        int userId = _currentUserContext.CurrentUserId;
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        // 행이 없을 때는 DB에 정의된 기본값으로 현재 사용자의 행을 먼저 만듭니다.
        await using (MySqlCommand insertCommand = new(insertSql, connection))
        {
            insertCommand.Parameters.Add("@UserId", MySqlDbType.Int32).Value = userId;
            await insertCommand.ExecuteNonQueryAsync();
        }

        await using MySqlCommand selectCommand = new(selectSql, connection);
        selectCommand.Parameters.Add("@UserId", MySqlDbType.Int32).Value = userId;

        await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                "기본 환경설정을 생성한 후에도 조회하지 못했습니다.");
        }

        return ReadUserPreference(reader);
    }

    /// <summary>환경설정 Form에서 전달한 테마, 글자 크기와 알림 설정을 저장합니다.</summary>
    /// <param name="preference">화면에서 선택한 환경설정 값이 담긴 객체입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공, 실패하면 예외가 발생합니다.</returns>
    public async Task UpsertAsync(UserPreference preference)
    {
        ArgumentNullException.ThrowIfNull(preference);

        const string sql = """
            INSERT INTO user_preferences
            (
                user_id,
                theme,
                font_size,
                show_startup_summary,
                upcoming_notification_enabled,
                notification_lead_minutes
            )
            VALUES
            (
                @UserId,
                @Theme,
                @FontSize,
                @ShowStartupSummary,
                @UpcomingNotificationEnabled,
                @NotificationLeadMinutes
            )
            ON DUPLICATE KEY UPDATE
                theme = @Theme,
                font_size = @FontSize,
                show_startup_summary = @ShowStartupSummary,
                upcoming_notification_enabled = @UpcomingNotificationEnabled,
                notification_lead_minutes = @NotificationLeadMinutes;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);

        // 화면 객체의 UserId 대신 현재 로그인 문맥의 사용자 ID를 사용합니다.
        command.Parameters.Add("@UserId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;
        command.Parameters.Add("@Theme", MySqlDbType.VarChar).Value =
            preference.Theme.ToString().ToUpperInvariant();
        command.Parameters.Add("@FontSize", MySqlDbType.VarChar).Value =
            preference.FontSize.ToString().ToUpperInvariant();
        command.Parameters.Add("@ShowStartupSummary", MySqlDbType.Bool).Value =
            preference.ShowStartupSummary;
        command.Parameters.Add("@UpcomingNotificationEnabled", MySqlDbType.Bool).Value =
            preference.UpcomingNotificationEnabled;
        command.Parameters.Add("@NotificationLeadMinutes", MySqlDbType.Int32).Value =
            preference.NotificationLeadMinutes;

        await command.ExecuteNonQueryAsync();
    }

    private static UserPreference ReadUserPreference(MySqlDataReader reader)
    {
        // DB의 대문자 ENUM 값은 C# enum 이름과 대소문자만 다르므로 무시하고 변환합니다.
        return new UserPreference
        {
            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
            Theme = Enum.Parse<ThemeType>(
                reader.GetString(reader.GetOrdinal("theme")),
                ignoreCase: true),
            FontSize = Enum.Parse<FontSizeType>(
                reader.GetString(reader.GetOrdinal("font_size")),
                ignoreCase: true),
            ShowStartupSummary = reader.GetBoolean(
                reader.GetOrdinal("show_startup_summary")),
            UpcomingNotificationEnabled = reader.GetBoolean(
                reader.GetOrdinal("upcoming_notification_enabled")),
            NotificationLeadMinutes = reader.GetInt32(
                reader.GetOrdinal("notification_lead_minutes")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }
}
