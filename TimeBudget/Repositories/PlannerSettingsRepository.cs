using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// planner_settings 테이블의 평일·주말 가용시간과 배정 단위를 담당하는
/// 담당자 B의 Repository입니다. 사용자 한 명당 설정 한 행을 사용합니다.
/// </summary>
public sealed class PlannerSettingsRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public PlannerSettingsRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 가용시간 설정을 가져옵니다.
    /// 설정 행이 없으면 평일 19~22시, 주말 비활성, 배정 단위 30분인 기본 행을 만든 뒤 반환합니다.
    /// </summary>
    /// <returns>현재 사용자의 PlannerSettings 객체입니다. null을 반환하지 않습니다.</returns>
    public async Task<PlannerSettings> GetOrCreateDefaultAsync()
    {
        // 실제 구현: user_id로 SELECT하고 행이 없으면 기본 설정을 INSERT합니다.
        string insertSql = """
            INSERT IGNORE INTO planner_settings (user_id)
            VALUES (@UserId);
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand insertCommand = new MySqlCommand(insertSql, connection);

        insertCommand.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        await insertCommand.ExecuteNonQueryAsync();

        string selectSql = """
            SELECT *
            FROM planner_settings
            WHERE user_id = @userId;
            """;

        await using MySqlCommand selectCommand = new MySqlCommand(selectSql, connection);

        selectCommand.Parameters.AddWithValue("@userId",
            _currentUserContext.CurrentUserId);

        await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                "기본 설정을 생성한 후에도 조회하지 못했습니다.");
        }

        PlannerSettings plannerSettings = new PlannerSettings();

        plannerSettings.UserId = reader.GetInt32("user_id");

        plannerSettings.WeekdayEnabled = reader.GetBoolean("weekday_enabled");

        int weekdayStartColumnNumber = reader.GetOrdinal("weekday_start_time");
        plannerSettings.WeekdayStartTime = reader.GetTimeSpan(weekdayStartColumnNumber);

        int weekdayEndColumnNumber = reader.GetOrdinal("weekday_end_time");
        plannerSettings.WeekdayEndTime = reader.GetTimeSpan(weekdayEndColumnNumber);

        plannerSettings.WeekendEnabled = reader.GetBoolean("weekend_enabled");

        int weekendStartColumnNumber = reader.GetOrdinal("weekend_start_time");
        plannerSettings.WeekendStartTime = reader.GetTimeSpan(weekendStartColumnNumber);

        int weekendEndColumnNumber = reader.GetOrdinal("weekend_end_time");
        plannerSettings.WeekendEndTime = reader.GetTimeSpan(weekendEndColumnNumber);

        plannerSettings.AllocationUnitMinutes = reader.GetInt32("allocation_unit_minutes");

        plannerSettings.UpdatedAt = reader.GetDateTime("updated_at");

        return plannerSettings;


    }

    /// <summary>
    /// 가용시간 Form에서 전달한 설정을 저장합니다.
    /// 현재 사용자 행이 있으면 수정하고 없으면 새로 추가합니다.
    /// </summary>
    /// <param name="settings">평일·주말 사용 여부, 시간과 배정 단위가 담긴 객체입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공, 실패하면 예외가 발생합니다.</returns>
    public async Task UpsertAsync(PlannerSettings settings)
    {
        // 실제 구현: INSERT ... ON DUPLICATE KEY UPDATE 방식으로 저장합니다.
        string sql = """
            INSERT INTO planner_settings
            (
                user_id,
                weekday_enabled,
                weekday_start_time,
                weekday_end_time,
                weekend_enabled,
                weekend_start_time,
                weekend_end_time,
                allocation_unit_minutes
            )
            VALUES
            (
                @UserId,
                @WeekdayEnabled,
                @WeekdayStartTime,
                @WeekdayEndTime,
                @WeekendEnabled,
                @WeekendStartTime,
                @WeekendEndTime,
                @AllocationUnitMinutes
            )
            ON DUPLICATE KEY UPDATE
                weekday_enabled = @WeekdayEnabled,
                weekday_start_time = @WeekdayStartTime,
                weekday_end_time = @WeekdayEndTime,
                weekend_enabled = @WeekendEnabled,
                weekend_start_time = @WeekendStartTime,
                weekend_end_time = @WeekendEndTime,
                allocation_unit_minutes = @AllocationUnitMinutes;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        await using MySqlCommand command = new MySqlCommand(sql,connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        command.Parameters.AddWithValue("@WeekdayEnabled",
            settings.WeekdayEnabled);

        command.Parameters.AddWithValue("@WeekdayStartTime",
            settings.WeekdayStartTime);

        command.Parameters.AddWithValue("@WeekdayEndTime",
            settings.WeekdayEndTime);

        command.Parameters.AddWithValue("@WeekendEnabled",
            settings.WeekendEnabled);

        command.Parameters.AddWithValue("@WeekendStartTime",
            settings.WeekendStartTime);

        command.Parameters.AddWithValue("@WeekendEndTime",
            settings.WeekendEndTime);

        command.Parameters.AddWithValue("@AllocationUnitMinutes",
            settings.AllocationUnitMinutes);

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// 가용시간 설정과 최종 제외 날짜 목록을 하나의 Transaction으로 저장합니다.
    /// 한쪽 저장만 성공하는 반쪽 상태를 막고, 계속 선택된 제외 날짜 행은 그대로 보존합니다.
    /// </summary>
    /// <param name="settings">저장할 평일·주말 가용시간 설정입니다.</param>
    /// <param name="excludedDates">저장 후 남아 있어야 하는 제외 날짜 목록입니다.</param>
    public async Task SaveAvailabilityAsync(
        PlannerSettings settings,
        IReadOnlyCollection<DateTime> excludedDates)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(excludedDates);

        HashSet<DateTime> requestedDates = excludedDates
            .Select(date => date.Date)
            .ToHashSet();

        const string upsertSettingsSql = """
            INSERT INTO planner_settings
            (
                user_id,
                weekday_enabled,
                weekday_start_time,
                weekday_end_time,
                weekend_enabled,
                weekend_start_time,
                weekend_end_time,
                allocation_unit_minutes
            )
            VALUES
            (
                @UserId,
                @WeekdayEnabled,
                @WeekdayStartTime,
                @WeekdayEndTime,
                @WeekendEnabled,
                @WeekendStartTime,
                @WeekendEndTime,
                @AllocationUnitMinutes
            )
            ON DUPLICATE KEY UPDATE
                weekday_enabled = VALUES(weekday_enabled),
                weekday_start_time = VALUES(weekday_start_time),
                weekday_end_time = VALUES(weekday_end_time),
                weekend_enabled = VALUES(weekend_enabled),
                weekend_start_time = VALUES(weekend_start_time),
                weekend_end_time = VALUES(weekend_end_time),
                allocation_unit_minutes = VALUES(allocation_unit_minutes);
            """;
        const string selectDatesSql = """
            SELECT excluded_date
            FROM excluded_dates
            WHERE user_id = @UserId
            FOR UPDATE;
            """;
        const string deleteDateSql = """
            DELETE FROM excluded_dates
            WHERE user_id = @UserId
              AND excluded_date = @ExcludedDate;
            """;
        const string insertDateSql = """
            INSERT INTO excluded_dates
            (
                user_id,
                excluded_date,
                reason
            )
            VALUES
            (
                @UserId,
                @ExcludedDate,
                NULL
            );
            """;
        const string deleteFuturePlannedSql = """
            DELETE da
            FROM daily_allocations AS da
            INNER JOIN schedules AS s
                ON s.schedule_id = da.schedule_id
            WHERE s.user_id = @UserId
              AND da.status = 'PLANNED'
              AND TIMESTAMP(da.allocation_date, da.end_time) > CURRENT_TIMESTAMP(6);
            """;

        int userId = _currentUserContext.CurrentUserId;
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            await using (MySqlCommand settingsCommand =
                new(upsertSettingsSql, connection, transaction))
            {
                settingsCommand.Parameters.AddWithValue("@UserId", userId);
                settingsCommand.Parameters.AddWithValue(
                    "@WeekdayEnabled",
                    settings.WeekdayEnabled);
                settingsCommand.Parameters.AddWithValue(
                    "@WeekdayStartTime",
                    settings.WeekdayStartTime);
                settingsCommand.Parameters.AddWithValue(
                    "@WeekdayEndTime",
                    settings.WeekdayEndTime);
                settingsCommand.Parameters.AddWithValue(
                    "@WeekendEnabled",
                    settings.WeekendEnabled);
                settingsCommand.Parameters.AddWithValue(
                    "@WeekendStartTime",
                    settings.WeekendStartTime);
                settingsCommand.Parameters.AddWithValue(
                    "@WeekendEndTime",
                    settings.WeekendEndTime);
                settingsCommand.Parameters.AddWithValue(
                    "@AllocationUnitMinutes",
                    settings.AllocationUnitMinutes);

                await settingsCommand.ExecuteNonQueryAsync();
            }

            HashSet<DateTime> existingDates = new();
            await using (MySqlCommand selectCommand =
                new(selectDatesSql, connection, transaction))
            {
                selectCommand.Parameters.AddWithValue("@UserId", userId);

                await using MySqlDataReader reader =
                    await selectCommand.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    existingDates.Add(
                        reader.GetDateTime("excluded_date").Date);
                }
            }

            foreach (DateTime date in existingDates.Except(requestedDates))
            {
                await using MySqlCommand deleteCommand =
                    new(deleteDateSql, connection, transaction);
                deleteCommand.Parameters.AddWithValue("@UserId", userId);
                deleteCommand.Parameters.AddWithValue("@ExcludedDate", date);
                await deleteCommand.ExecuteNonQueryAsync();
            }

            foreach (DateTime date in requestedDates.Except(existingDates))
            {
                await using MySqlCommand insertCommand =
                    new(insertDateSql, connection, transaction);
                insertCommand.Parameters.AddWithValue("@UserId", userId);
                insertCommand.Parameters.AddWithValue("@ExcludedDate", date);
                await insertCommand.ExecuteNonQueryAsync();
            }

            // 적용을 누를 때마다 이전 조건으로 만든 진행 중·미래 예정 결과를 정리합니다.
            // 따라서 프로그램 업데이트 전에 남은 오래된 배정도 같은 설정을 다시 적용하면 제거됩니다.
            // 이미 종료된 배정은 사용자가 완료 결과를 입력할 수 있도록 보존합니다.
            await using (MySqlCommand deleteFutureCommand =
                new(deleteFuturePlannedSql, connection, transaction))
            {
                deleteFutureCommand.Parameters.AddWithValue("@UserId", userId);
                await deleteFutureCommand.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

}
