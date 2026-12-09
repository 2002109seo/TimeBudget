using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// schedules 테이블의 자동 일정 원본을 담당하는 담당자 A의 Repository입니다.
/// 사용자가 입력한 작업의 추가, 조회, 수정, 진행시간 반영과 취소를 처리합니다.
/// 실제 시간대 자동배치 계산은 이 클래스가 아니라 ScheduleService가 담당합니다.
/// </summary>
public sealed class ScheduleRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public ScheduleRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>
    /// 현재 사용자의 취소되지 않은 자동 일정 원본을 가져옵니다.
    /// 검색어가 있으면 제목에 검색어가 포함된 일정만 가져옵니다.
    /// </summary>
    /// <param name="searchText">검색할 제목 일부입니다. 검색하지 않으면 null을 전달하거나 생략합니다.</param>
    /// <returns>Schedule 객체 목록이며, 결과가 없으면 빈 List입니다.</returns>
    public async Task<List<Schedule>> GetAllAsync(string? searchText = null)
    {
        const string sql = @"
SELECT
    schedule_id,
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    completed_minutes,
    allow_weekday,
    allow_weekend,
    status,
    created_at,
    updated_at
FROM schedules
WHERE user_id = @userId
  AND status <> 'CANCELLED'
  AND (@searchText IS NULL OR title LIKE CONCAT('%', @searchText, '%'))
ORDER BY start_date, deadline, created_at, schedule_id;";

        List<Schedule> schedules = new();
        object searchValue = string.IsNullOrWhiteSpace(searchText)
            ? DBNull.Value
            : searchText.Trim();

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;
        command.Parameters.Add("@searchText", MySqlDbType.VarChar).Value = searchValue;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            schedules.Add(ReadSchedule(reader));
        }

        return schedules;
    }

    /// <summary>자동 일정 ID로 현재 사용자의 일정 원본 한 건을 가져옵니다.</summary>
    /// <param name="scheduleId">찾고 싶은 schedules.schedule_id 값입니다.</param>
    /// <returns>찾은 Schedule 객체이며, 없으면 null입니다.</returns>
    public async Task<Schedule?> GetByIdAsync(int scheduleId)
    {
        const string sql = @"
SELECT
    schedule_id,
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    completed_minutes,
    allow_weekday,
    allow_weekend,
    status,
    created_at,
    updated_at
FROM schedules
WHERE schedule_id = @scheduleId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadSchedule(reader);
    }

    /// <summary>
    /// 지정한 기간과 날짜 범위가 겹치는 진행 중인 자동 일정 원본을 가져옵니다.
    /// 자동배치 Service가 계산할 작업 목록을 준비할 때 사용합니다.
    /// </summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간과 관련된 ACTIVE 상태 Schedule 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<Schedule>> GetActiveBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    schedule_id,
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    completed_minutes,
    allow_weekday,
    allow_weekend,
    status,
    created_at,
    updated_at
FROM schedules
WHERE user_id = @userId
  AND status = 'ACTIVE'
  AND start_date <= @throughDate
  AND deadline >= @fromDate
ORDER BY deadline,
         priority DESC,
         start_date,
         created_at,
         schedule_id;";

        List<Schedule> schedules = new();

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            schedules.Add(ReadSchedule(reader));
        }

        return schedules;
    }

    /// <summary>검사가 끝난 새 자동 일정 원본을 DB에 추가합니다.</summary>
    /// <param name="schedule">제목, 카테고리, 날짜, 작업시간 등이 담긴 Schedule 객체입니다.</param>
    /// <returns>DB가 새로 만든 schedule_id입니다.</returns>
    public async Task<int> AddAsync(Schedule schedule)
    {
        const string sql = @"
INSERT INTO schedules
(
    user_id,
    category_id,
    title,
    memo,
    start_date,
    deadline,
    priority,
    estimated_minutes,
    allow_weekday,
    allow_weekend
)
VALUES
(
    @userId,
    @categoryId,
    @title,
    @memo,
    @startDate,
    @deadline,
    @priority,
    @estimatedMinutes,
    @allowWeekday,
    @allowWeekend
);";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        AddScheduleInputParameters(command, schedule);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await command.ExecuteNonQueryAsync();
        return checked((int)command.LastInsertedId);
    }

    /// <summary>
    /// 기존 자동 일정 원본을 수정하고 새 기간·허용 요일에서 벗어난 PLANNED 배정과
    /// 아직 시작하지 않은 PLANNED 배정을 삭제합니다. 두 변경은 하나의 Transaction으로 처리합니다.
    /// </summary>
    /// <param name="schedule">ScheduleId와 수정할 값이 담긴 Schedule 객체입니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateAsync(Schedule schedule)
    {
        const string sql = @"
UPDATE schedules
SET category_id = @categoryId,
    title = @title,
    memo = @memo,
    start_date = @startDate,
    deadline = @deadline,
    priority = @priority,
    estimated_minutes = @estimatedMinutes,
    allow_weekday = @allowWeekday,
    allow_weekend = @allowWeekend,
    status = @status
WHERE schedule_id = @scheduleId
  AND user_id = @userId
  AND status <> 'CANCELLED';";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            (int CompletedMinutes, ScheduleStatus Status)? currentProgress =
                await GetProgressForUpdateAsync(
                    connection,
                    transaction,
                    _currentUserContext.CurrentUserId,
                    schedule.ScheduleId);

            if (currentProgress is null ||
                currentProgress.Value.Status == ScheduleStatus.Cancelled)
            {
                await transaction.RollbackAsync();
                return false;
            }

            int completedMinutes = currentProgress.Value.CompletedMinutes;
            if (schedule.EstimatedMinutes < completedMinutes)
            {
                throw new ArgumentException(
                    "예상 작업시간은 이미 완료한 시간보다 작을 수 없습니다.",
                    nameof(schedule));
            }

            int remainingMinutes = schedule.EstimatedMinutes - completedMinutes;
            ScheduleStatus updatedStatus = remainingMinutes == 0
                ? ScheduleStatus.Completed
                : ScheduleStatus.Active;

            if (updatedStatus == ScheduleStatus.Completed)
            {
                // 남은 작업이 없다면 아직 실행 결과를 입력하지 않은 예정 배정은 의미가 없습니다.
                await DeleteAllPlannedAsync(
                    connection,
                    transaction,
                    schedule.ScheduleId);
            }
            else
            {
                // 시작일·마감일 또는 평일/주말 허용값을 바꾸면 새 조건 밖의 과거·진행 중
                // PLANNED도 더 이상 유효한 일정이 아니므로 먼저 제거합니다.
                await DeletePlannedOutsideScheduleRulesAsync(
                    connection,
                    transaction,
                    schedule);
            }

            DateTime recalculationBoundary = await GetDatabaseNowAsync(
                connection,
                transaction);
            long retainedPlannedMinutes =
                await GetInProgressPlannedMinutesForUpdateAsync(
                    connection,
                    transaction,
                    schedule.ScheduleId,
                    recalculationBoundary);

            // 이미 시작했고 아직 끝나지 않은 PLANNED 구간은 미래 삭제 대상이 아닙니다.
            // 예상시간을 줄여 이 구간보다 남은 작업량이 작아지면 DB 행과 요약값이
            // 서로 달라지므로 일정 수정을 원자적으로 거부합니다.
            if (retainedPlannedMinutes > remainingMinutes)
            {
                throw new InvalidOperationException(
                    "예상 작업시간을 줄이면 현재 진행 중인 예정 구간이 남은 작업시간을 초과합니다. " +
                    "해당 구간을 먼저 완료 또는 미완료 처리해 주세요.");
            }

            await using (MySqlCommand command = new(sql, connection, transaction))
            {
                AddScheduleInputParameters(command, schedule);
                command.Parameters.Add("@status", MySqlDbType.VarChar).Value =
                    ToDatabaseValue(updatedStatus);
                command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = schedule.ScheduleId;
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;

                // 위의 FOR UPDATE 조회에서 수정 가능한 행의 존재를 이미 확인했습니다.
                // UseAffectedRows=true에서는 같은 값으로 저장하면 0이 반환되므로
                // ExecuteNonQuery의 숫자를 대상 없음 판정에 사용하지 않습니다.
                await command.ExecuteNonQueryAsync();
            }

            // 이전 조건으로 계산된 미래 배정은 최신 일정처럼 표시하지 않습니다.
            await DeleteFuturePlannedAsync(
                connection,
                transaction,
                schedule.ScheduleId,
                recalculationBoundary);

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            if (transaction.Connection is not null)
            {
                await transaction.RollbackAsync();
            }

            throw;
        }
    }

    /// <summary>
    /// 자동 일정의 누적 완료시간과 전체 상태를 변경합니다.
    /// 사용자가 배정 결과를 완료 또는 부분 완료 처리한 뒤 Service가 호출합니다.
    /// </summary>
    /// <param name="scheduleId">진행상태를 변경할 자동 일정 원본 ID입니다.</param>
    /// <param name="completedMinutes">지금까지 누적된 전체 완료시간(분)입니다.</param>
    /// <param name="status">변경할 일정 상태입니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateProgressAsync(
        int scheduleId,
        int completedMinutes,
        ScheduleStatus status)
    {
        const string sql = @"
UPDATE schedules
SET completed_minutes = @completedMinutes,
    status = @status
WHERE schedule_id = @scheduleId
  AND user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@completedMinutes", MySqlDbType.Int32).Value = completedMinutes;
        command.Parameters.Add("@status", MySqlDbType.VarChar).Value = ToDatabaseValue(status);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        int affectedRows = await command.ExecuteNonQueryAsync();
        if (affectedRows > 0)
        {
            return true;
        }

        // UseAffectedRows=true에서는 기존 값과 같은 진행도를 저장하면 0이 반환됩니다.
        // 실제 대상이 없는 경우와 구분하기 위해 소유권 조건으로 존재 여부를 확인합니다.
        const string existsSql = @"
SELECT COUNT(*)
FROM schedules
WHERE schedule_id = @scheduleId
  AND user_id = @userId;";

        await using MySqlCommand existsCommand = new(existsSql, connection);
        existsCommand.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        existsCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        object? existsResult = await existsCommand.ExecuteScalarAsync();
        return Convert.ToInt32(existsResult) > 0;
    }

    /// <summary>
    /// 자동 일정 행을 CANCELLED 상태로 변경하고 실행 결과가 없는 모든 PLANNED 배정을 삭제합니다.
    /// 부분완료·완료·미완료로 기록된 실행 결과는 날짜와 관계없이 보존합니다.
    /// </summary>
    /// <param name="scheduleId">취소할 schedules.schedule_id 값입니다.</param>
    /// <returns>취소된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> CancelAsync(int scheduleId)
    {
        const string sql = @"
UPDATE schedules
SET status = 'CANCELLED'
WHERE schedule_id = @scheduleId
  AND user_id = @userId
  AND status <> 'CANCELLED';";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int affectedRows;
            await using (MySqlCommand command = new(sql, connection, transaction))
            {
                command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
                command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;

                affectedRows = await command.ExecuteNonQueryAsync();
            }

            if (affectedRows == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await DeleteAllPlannedAsync(
                connection,
                transaction,
                scheduleId);

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            if (transaction.Connection is not null)
            {
                await transaction.RollbackAsync();
            }

            throw;
        }
    }

    /// <summary>
    /// 한 자동 일정에서 재계산 기준 시각 이후에 시작하는 PLANNED 배정만 삭제합니다.
    /// 호출자가 전달한 Transaction에 참여하여 원본 일정 변경과 원자적으로 처리합니다.
    /// </summary>
    private static async Task DeleteFuturePlannedAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int scheduleId,
        DateTime recalculationBoundary)
    {
        const string sql = @"
DELETE FROM daily_allocations
WHERE schedule_id = @scheduleId
  AND status = 'PLANNED'
  AND TIMESTAMP(allocation_date, start_time) >= @recalculationBoundary;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@recalculationBoundary", MySqlDbType.DateTime).Value =
            recalculationBoundary;

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// 수정된 시작일·마감일·허용 요일과 맞지 않는 PLANNED 배정을 삭제합니다.
    /// 완료·부분완료·미완료 기록은 실행 이력이므로 보존합니다.
    /// </summary>
    private static async Task DeletePlannedOutsideScheduleRulesAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        Schedule schedule)
    {
        const string sql = @"
DELETE FROM daily_allocations
WHERE schedule_id = @scheduleId
  AND status = 'PLANNED'
  AND
  (
      allocation_date < @startDate
      OR allocation_date > @deadline
      OR (DAYOFWEEK(allocation_date) BETWEEN 2 AND 6 AND @allowWeekday = FALSE)
      OR (DAYOFWEEK(allocation_date) IN (1, 7) AND @allowWeekend = FALSE)
  );";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value =
            schedule.ScheduleId;
        command.Parameters.Add("@startDate", MySqlDbType.Date).Value =
            schedule.StartDate.Date;
        command.Parameters.Add("@deadline", MySqlDbType.Date).Value =
            schedule.Deadline.Date;
        command.Parameters.Add("@allowWeekday", MySqlDbType.Bool).Value =
            schedule.AllowWeekday;
        command.Parameters.Add("@allowWeekend", MySqlDbType.Bool).Value =
            schedule.AllowWeekend;

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// 취소한 자동 일정에서 아직 실행 결과를 입력하지 않은 PLANNED 배정을 모두 삭제합니다.
    /// 부분완료·완료·미완료 기록은 삭제 조건에 포함하지 않습니다.
    /// </summary>
    private static async Task DeleteAllPlannedAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int scheduleId)
    {
        const string sql = @"
DELETE FROM daily_allocations
WHERE schedule_id = @scheduleId
  AND status = 'PLANNED';";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>수정 대상 일정의 최신 완료시간과 상태를 잠그고 조회합니다.</summary>
    private static async Task<(int CompletedMinutes, ScheduleStatus Status)?>
        GetProgressForUpdateAsync(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int userId,
            int scheduleId)
    {
        const string sql = @"
SELECT completed_minutes, status
FROM schedules
WHERE schedule_id = @scheduleId
  AND user_id = @userId
FOR UPDATE;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return (
            reader.GetInt32(reader.GetOrdinal("completed_minutes")),
            Enum.Parse<ScheduleStatus>(
                reader.GetString(reader.GetOrdinal("status")),
                ignoreCase: true));
    }

    /// <summary>같은 Transaction에서 DB 서버의 현재 시각을 한 번 읽습니다.</summary>
    private static async Task<DateTime> GetDatabaseNowAsync(
        MySqlConnection connection,
        MySqlTransaction transaction)
    {
        const string sql = "SELECT CURRENT_TIMESTAMP(6);";
        await using MySqlCommand command = new(sql, connection, transaction);
        object? value = await command.ExecuteScalarAsync();

        return value is DateTime databaseNow
            ? databaseNow
            : Convert.ToDateTime(value, System.Globalization.CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 현재 시각 전에 시작했고 아직 끝나지 않은 PLANNED 구간을 잠그고 전체 분량을 반환합니다.
    /// </summary>
    private static async Task<long> GetInProgressPlannedMinutesForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int scheduleId,
        DateTime recalculationBoundary)
    {
        const string sql = @"
SELECT allocated_minutes
FROM daily_allocations
WHERE schedule_id = @scheduleId
  AND status = 'PLANNED'
  AND TIMESTAMP(allocation_date, start_time) < @recalculationBoundary
  AND TIMESTAMP(allocation_date, end_time) > @recalculationBoundary
FOR UPDATE;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@recalculationBoundary", MySqlDbType.DateTime).Value =
            recalculationBoundary;

        long totalMinutes = 0;
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            totalMinutes += reader.GetInt32(reader.GetOrdinal("allocated_minutes"));
        }

        return totalMinutes;
    }

    private static void AddScheduleInputParameters(
        MySqlCommand command,
        Schedule schedule)
    {
        command.Parameters.Add("@categoryId", MySqlDbType.Int32).Value = schedule.CategoryId;
        command.Parameters.Add("@title", MySqlDbType.VarChar).Value = schedule.Title;
        command.Parameters.Add("@memo", MySqlDbType.Text).Value =
            schedule.Memo is null ? DBNull.Value : schedule.Memo;
        command.Parameters.Add("@startDate", MySqlDbType.Date).Value = schedule.StartDate.Date;
        command.Parameters.Add("@deadline", MySqlDbType.Date).Value = schedule.Deadline.Date;
        command.Parameters.Add("@priority", MySqlDbType.Int32).Value = (int)schedule.Priority;
        command.Parameters.Add("@estimatedMinutes", MySqlDbType.Int32).Value =
            schedule.EstimatedMinutes;
        command.Parameters.Add("@allowWeekday", MySqlDbType.Bool).Value = schedule.AllowWeekday;
        command.Parameters.Add("@allowWeekend", MySqlDbType.Bool).Value = schedule.AllowWeekend;
    }

    private static Schedule ReadSchedule(MySqlDataReader reader)
    {
        int memoOrdinal = reader.GetOrdinal("memo");

        return new Schedule
        {
            ScheduleId = reader.GetInt32(reader.GetOrdinal("schedule_id")),
            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
            CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
            Title = reader.GetString(reader.GetOrdinal("title")),
            Memo = reader.IsDBNull(memoOrdinal) ? null : reader.GetString(memoOrdinal),
            StartDate = reader.GetDateTime(reader.GetOrdinal("start_date")),
            Deadline = reader.GetDateTime(reader.GetOrdinal("deadline")),
            Priority = (SchedulePriority)reader.GetInt32(reader.GetOrdinal("priority")),
            EstimatedMinutes = reader.GetInt32(reader.GetOrdinal("estimated_minutes")),
            CompletedMinutes = reader.GetInt32(reader.GetOrdinal("completed_minutes")),
            AllowWeekday = reader.GetBoolean(reader.GetOrdinal("allow_weekday")),
            AllowWeekend = reader.GetBoolean(reader.GetOrdinal("allow_weekend")),
            Status = Enum.Parse<ScheduleStatus>(
                reader.GetString(reader.GetOrdinal("status")),
                ignoreCase: true),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }

    private static string ToDatabaseValue(ScheduleStatus status)
    {
        return status.ToString().ToUpperInvariant();
    }
}
