using System.Data;
using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;


///// 병원, 수업, 회의처럼 날짜와 시간이 움직이지 않는 일정의 DB 작업을 처리합니다.
public sealed class FixedScheduleRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public FixedScheduleRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }


    /// <summary>
    /// 현재 사용자의 활성 고정 일정 전체를 가져옵니다.
    /// 검색어가 있으면 제목에 검색어가 포함된 일정만 가져옵니다.
    /// </summary>
    /// <param name="searchText">검색할 제목 일부입니다. 검색하지 않으면 null을 전달하거나 생략합니다.</param>
    /// <returns>FixedSchedule 객체 목록이며, 결과가 없으면 빈 List입니다.</returns>

    public async Task<List<FixedSchedule>> GetAllAsync(string? searchText = null)
    {
        // 실제 구현: 현재 user_id, ACTIVE 상태와 검색어를 조건으로 SELECT합니다.
        List<FixedSchedule> fixedSchedules = new List<FixedSchedule>();
        string sql = """
            SELECT *
            FROM fixed_schedules
            WHERE user_id = @UserId
            AND status = 'ACTIVE'
            AND (
                @SearchText IS NULL
                OR title LIKE CONCAT('%', @SearchText, '%')
                )
            ORDER BY fixed_date, start_time;
            """;

        // 연결 객체를 만듦
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(); // 실제 MySQL에 연결

        //어떤 연결로 어떤 SQL을 실행할 지 묶은 command 생성
        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue(  //파라미터에 실제값 대입
            "@UserId",
            _currentUserContext.CurrentUserId);

        command.Parameters.AddWithValue(
            "@SearchText",
            string.IsNullOrWhiteSpace(searchText)
            ? DBNull.Value : searchText.Trim());

        // 준비된 command(SELECT SQL)를 MySQL에서 실행
        // MySQL이 보내준 조회 결과를 한 행씩 읽는 객체 ->MySqlDataReader reader
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync()) // reader.ReadAsync는 다음 행이 있으면 True
        {                               // 없으면 false 반환
            FixedSchedule fixedSchedule = new FixedSchedule();
            fixedSchedule.FixedScheduleId = reader.GetInt32("fixed_schedule_id");
            fixedSchedule.UserId = reader.GetInt32("user_id");
            fixedSchedule.CategoryId = reader.GetInt32("category_id");
            fixedSchedule.Title = reader.GetString("title");

            int memoColumnNumber = reader.GetOrdinal("memo");
            fixedSchedule.Memo = reader.IsDBNull(memoColumnNumber) ? null : reader.GetString("memo");

            fixedSchedule.FixedDate = reader.GetDateTime("fixed_date");

            int startTimeColumnNumber = reader.GetOrdinal("start_time");
            int endTimeColumnNumber = reader.GetOrdinal("end_time");

            fixedSchedule.StartTime = reader.GetTimeSpan(startTimeColumnNumber);
            fixedSchedule.EndTime = reader.GetTimeSpan(endTimeColumnNumber);

            string status = reader.GetString("status");
            fixedSchedule.Status = status == "ACTIVE" ? FixedScheduleStatus.Active : FixedScheduleStatus.Cancelled;

            fixedSchedule.CreatedAt = reader.GetDateTime("created_at");
            fixedSchedule.UpdatedAt = reader.GetDateTime("updated_at");

            fixedSchedules.Add(fixedSchedule);
        }

        return fixedSchedules;
    }



    /// <summary>고정 일정 ID로 현재 사용자의 일정 한 건을 가져옵니다.</summary>
    /// <param name="fixedScheduleId">찾고 싶은 fixed_schedules.fixed_schedule_id 값입니다.</param>
    /// <returns>찾은 FixedSchedule 객체이며, 없으면 null입니다.</returns>

    public async Task<FixedSchedule?> GetByIdAsync(int fixedScheduleId)
    {
        // 실제 구현: fixed_schedule_id와 현재 user_id가 일치하는 행을 SELECT합니다.
        string sql = """
            SELECT *
            FROM fixed_schedules
            WHERE fixed_schedule_id = @FixedScheduleId
                AND user_id = @UserId
            LIMIT 1;
            """;

        // 연결 객체를 만듦
        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(); // 실제 MySQL에 연결

        //어떤 연결로 어떤 SQL을 실행할 지 묶은 command 생성
        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@FixedScheduleId",
            fixedScheduleId);
        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            FixedSchedule fixedSchedule = new FixedSchedule();

            fixedSchedule.FixedScheduleId = reader.GetInt32("fixed_schedule_id");
            fixedSchedule.UserId = reader.GetInt32("user_id");
            fixedSchedule.CategoryId = reader.GetInt32("category_id");
            fixedSchedule.Title = reader.GetString("title");

            int memoColumnNumber = reader.GetOrdinal("memo");
            fixedSchedule.Memo = reader.IsDBNull(memoColumnNumber) ? null : reader.GetString("memo");

            fixedSchedule.FixedDate = reader.GetDateTime("fixed_date");

            int startTimeColumnNumber = reader.GetOrdinal("start_time");
            int endTimeColumnNumber = reader.GetOrdinal("end_time");

            fixedSchedule.StartTime = reader.GetTimeSpan(startTimeColumnNumber);
            fixedSchedule.EndTime = reader.GetTimeSpan(endTimeColumnNumber);

            string status = reader.GetString("status");
            fixedSchedule.Status = status == "ACTIVE" ? FixedScheduleStatus.Active : FixedScheduleStatus.Cancelled;

            fixedSchedule.CreatedAt = reader.GetDateTime("created_at");
            fixedSchedule.UpdatedAt = reader.GetDateTime("updated_at");

            return fixedSchedule;
        }
        return null;
    }



    /// <summary>특정 날짜의 활성 고정 일정을 시작 시각 순서로 가져옵니다.</summary>
    /// <param name="date">달력이나 오늘 일정 화면에서 선택한 날짜입니다.</param>
    /// <returns>해당 날짜의 FixedSchedule 목록이며, 없으면 빈 List입니다.</returns>

    public async Task<List<FixedSchedule>> GetByDateAsync(DateTime date)
    {
        // 실제 구현: fixed_date, 현재 user_id와 ACTIVE 상태를 조건으로 SELECT합니다.
        List<FixedSchedule> fixedSchedules = new List<FixedSchedule>();

        string sql = """
            SELECT *
            FROM fixed_schedules
            WHERE user_id = @UserId
                AND fixed_date = @Date
                AND status = 'ACTIVE'
            ORDER BY start_time ASC;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(); // 실제 MySQL에 연결

        //어떤 연결로 어떤 SQL을 실행할 지 묶은 command 생성
        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@Date",
            date.Date);
        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            FixedSchedule fixedSchedule = new FixedSchedule();

            fixedSchedule.FixedScheduleId = reader.GetInt32("fixed_schedule_id");
            fixedSchedule.UserId = reader.GetInt32("user_id");
            fixedSchedule.CategoryId = reader.GetInt32("category_id");
            fixedSchedule.Title = reader.GetString("title");

            int memoColumnNumber = reader.GetOrdinal("memo");
            fixedSchedule.Memo = reader.IsDBNull(memoColumnNumber) ? null : reader.GetString("memo");

            fixedSchedule.FixedDate = reader.GetDateTime("fixed_date");

            int startTimeColumnNumber = reader.GetOrdinal("start_time");
            int endTimeColumnNumber = reader.GetOrdinal("end_time");

            fixedSchedule.StartTime = reader.GetTimeSpan(startTimeColumnNumber);
            fixedSchedule.EndTime = reader.GetTimeSpan(endTimeColumnNumber);

            string status = reader.GetString("status");
            fixedSchedule.Status = status == "ACTIVE" ? FixedScheduleStatus.Active : FixedScheduleStatus.Cancelled;

            fixedSchedule.CreatedAt = reader.GetDateTime("created_at");
            fixedSchedule.UpdatedAt = reader.GetDateTime("updated_at");

            fixedSchedules.Add(fixedSchedule);
        }

        return fixedSchedules;
    }



    /// <summary>
    /// 지정한 기간의 활성 고정 일정을 가져옵니다.
    /// 월간 달력 표시와 자동배치 Service의 사용 불가능 시간 계산에 사용합니다.
    /// </summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 안의 FixedSchedule 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<FixedSchedule>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        // 실제 구현: 날짜 범위, 현재 user_id와 ACTIVE 상태를 조건으로 SELECT합니다.
        List<FixedSchedule> fixedSchedules = new List<FixedSchedule>();

        string sql = """
            SELECT *
            FROM fixed_schedules
            WHERE user_id = @UserId
                AND fixed_date >= @FromDate
                AND fixed_date <= @ThroughDate
                AND status = 'ACTIVE'
            ORDER BY fixed_date, start_time;
            """;


        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(); // 실제 MySQL에 연결

        //어떤 연결로 어떤 SQL을 실행할 지 묶은 command 생성
        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);
        command.Parameters.AddWithValue("@FromDate",
            fromDate.Date);
        command.Parameters.AddWithValue("@ThroughDate",
            throughDate.Date);

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            FixedSchedule fixedSchedule = new FixedSchedule();

            fixedSchedule.FixedScheduleId = reader.GetInt32("fixed_schedule_id");
            fixedSchedule.UserId = reader.GetInt32("user_id");
            fixedSchedule.CategoryId = reader.GetInt32("category_id");
            fixedSchedule.Title = reader.GetString("title");

            int memoColumnNumber = reader.GetOrdinal("memo");
            fixedSchedule.Memo = reader.IsDBNull(memoColumnNumber) ? null : reader.GetString("memo");

            fixedSchedule.FixedDate = reader.GetDateTime("fixed_date");

            int startTimeColumnNumber = reader.GetOrdinal("start_time");
            int endTimeColumnNumber = reader.GetOrdinal("end_time");

            fixedSchedule.StartTime = reader.GetTimeSpan(startTimeColumnNumber);
            fixedSchedule.EndTime = reader.GetTimeSpan(endTimeColumnNumber);

            string status = reader.GetString("status");
            fixedSchedule.Status = status == "ACTIVE" ? FixedScheduleStatus.Active : FixedScheduleStatus.Cancelled;

            fixedSchedule.CreatedAt = reader.GetDateTime("created_at");
            fixedSchedule.UpdatedAt = reader.GetDateTime("updated_at");

            fixedSchedules.Add(fixedSchedule);
        }

        return fixedSchedules;
    }



    /// <summary>
    /// 같은 날짜의 기존 고정 일정과 새 시간 구간이 겹치는지 확인합니다.
    /// Service는 새 일정 추가 또는 수정 전에 이 메서드를 호출할 수 있습니다.
    /// 실제 저장 시에는 AddAsync와 UpdateAsync가 같은 Transaction 안에서 다시 검사합니다.
    /// </summary>
    /// <param name="date">추가하거나 수정할 고정 일정 날짜입니다.</param>
    /// <param name="startTime">추가하거나 수정할 시작 시각입니다.</param>
    /// <param name="endTime">추가하거나 수정할 종료 시각입니다.</param>
    /// <param name="exceptFixedScheduleId">
    /// 수정할 때 자기 자신을 중복 검사에서 제외하기 위한 ID입니다.
    /// 새 일정 추가라면 null을 전달하거나 생략합니다.
    /// </param>
    /// <returns>겹치는 활성 고정 일정이 있으면 true, 없으면 false입니다.</returns>
    public async Task<bool> HasOverlapAsync(
        DateTime date,
        TimeSpan startTime,
        TimeSpan endTime,
        int? exceptFixedScheduleId = null)
    {
        // 실제 구현: 기존 시작 < 새 종료 AND 기존 종료 > 새 시작 조건으로 조회합니다.

        string sql = """
            SELECT COUNT(*)
            FROM fixed_schedules
            WHERE user_id = @UserId
                AND fixed_date = @FixedDate
                AND status = 'ACTIVE'
                AND start_time < @EndTime
                AND end_time > @StartTime
                AND (
                     @ExceptFixedScheduleId IS NULL
                     OR fixed_schedule_id <> @ExceptFixedScheduleId
                     );
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync(); // 실제 MySQL에 연결

        //어떤 연결로 어떤 SQL을 실행할 지 묶은 command 생성
        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);
        command.Parameters.AddWithValue("@FixedDate",
            date.Date);
        command.Parameters.AddWithValue("@EndTime",
            endTime);
        command.Parameters.AddWithValue("@StartTime",
            startTime);
        command.Parameters.AddWithValue("@ExceptFixedScheduleId",
            exceptFixedScheduleId.HasValue ? exceptFixedScheduleId.Value : DBNull.Value);

        object? result = await command.ExecuteScalarAsync();

        int overlapCount = Convert.ToInt32(result);

        return overlapCount > 0;


    }



    /// <summary>
    /// 검사가 끝난 새 고정 일정을 추가하고 해당 날짜의 미래 PLANNED 배정을 삭제합니다.
    /// 두 변경은 하나의 Transaction으로 처리합니다.
    /// </summary>
    /// <param name="fixedSchedule">제목, 카테고리, 날짜와 시간이 담긴 FixedSchedule 객체입니다.</param>
    /// <returns>DB가 새로 만든 fixed_schedule_id입니다.</returns>
    public async Task<int> AddAsync(FixedSchedule fixedSchedule)
    {
        // 실제 구현: 현재 user_id와 FixedSchedule 값을 Parameter로 INSERT합니다.
        string sql = """
            INSERT INTO fixed_schedules
            (
                user_id,
                category_id,
                title,
                memo,
                fixed_date,
                start_time,
                end_time,
                status
            )
            VALUES
            (
                @UserId,
                @CategoryId,
                @Title,
                @Memo,
                @FixedDate,
                @StartTime,
                @EndTime,
                'ACTIVE'
            );
            """;
        DateTime recalculationBoundary = DateTime.Now;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlTransaction transaction =
            await connection.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            bool hasOverlap = await HasOverlapForUpdateAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                fixedSchedule.FixedDate,
                fixedSchedule.StartTime,
                fixedSchedule.EndTime,
                null);

            if (hasOverlap)
            {
                throw new InvalidOperationException("같은 날짜와 시간에 겹치는 고정 일정이 있습니다.");
            }

            await using MySqlCommand command = new MySqlCommand(sql, connection, transaction);

            command.Parameters.AddWithValue("@UserId",
                _currentUserContext.CurrentUserId);

            command.Parameters.AddWithValue("@CategoryId",
                fixedSchedule.CategoryId);

            command.Parameters.AddWithValue("@Title",
                fixedSchedule.Title);

            command.Parameters.AddWithValue("@FixedDate",
                fixedSchedule.FixedDate.Date);

            command.Parameters.AddWithValue("@StartTime",
                fixedSchedule.StartTime);

            command.Parameters.AddWithValue("@EndTime",
                fixedSchedule.EndTime);

            object memoValue;

            if (fixedSchedule.Memo == null)
            {
                memoValue = DBNull.Value;
            }
            else
            {
                memoValue = fixedSchedule.Memo;
            }

            command.Parameters.AddWithValue("@Memo",
                memoValue);

            await command.ExecuteNonQueryAsync();
            int fixedScheduleId = (int)command.LastInsertedId;

            // 새 고정 일정이 차지하는 날짜의 기존 미래 자동배치는 다시 계산되어야 합니다.
            await DeleteFuturePlannedForDatesAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                recalculationBoundary,
                fixedSchedule.FixedDate);

            await transaction.CommitAsync();
            return fixedScheduleId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }



    /// <summary>
    /// 기존 고정 일정을 수정하고 이전·새 날짜의 미래 PLANNED 배정을 삭제합니다.
    /// 모든 변경은 하나의 Transaction으로 처리합니다.
    /// </summary>
    /// <param name="fixedSchedule">FixedScheduleId와 수정할 값이 담긴 객체입니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateAsync(FixedSchedule fixedSchedule)
    {
        // 실제 구현: fixed_schedule_id와 현재 user_id를 조건으로 UPDATE합니다.
        string sql = """
            UPDATE fixed_schedules
            SET category_id = @CategoryId,
                title = @Title,
                memo = @Memo,
                fixed_date = @FixedDate,
                start_time = @StartTime,
                end_time = @EndTime
            WHERE fixed_schedule_id = @FixedScheduleId
              AND user_id = @UserId
              AND status = 'ACTIVE';
            """;
        DateTime recalculationBoundary = DateTime.Now;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlTransaction transaction =
            await connection.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            DateTime? previousDate = await GetActiveDateForUpdateAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                fixedSchedule.FixedScheduleId);

            if (previousDate is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            bool hasOverlap = await HasOverlapForUpdateAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                fixedSchedule.FixedDate,
                fixedSchedule.StartTime,
                fixedSchedule.EndTime,
                fixedSchedule.FixedScheduleId);

            if (hasOverlap)
            {
                throw new InvalidOperationException("같은 날짜와 시간에 겹치는 고정 일정이 있습니다.");
            }

            await using MySqlCommand command = new MySqlCommand(sql, connection, transaction);

            command.Parameters.AddWithValue("@CategoryId",
                fixedSchedule.CategoryId);

            command.Parameters.AddWithValue("@Title",
                fixedSchedule.Title);

            command.Parameters.AddWithValue("@FixedDate",
                fixedSchedule.FixedDate.Date);

            command.Parameters.AddWithValue("@StartTime",
                fixedSchedule.StartTime);

            command.Parameters.AddWithValue("@EndTime",
                fixedSchedule.EndTime);

            command.Parameters.AddWithValue("@FixedScheduleId",
                fixedSchedule.FixedScheduleId);

            command.Parameters.AddWithValue("@UserId",
                _currentUserContext.CurrentUserId);

            object memoValue;
            if (fixedSchedule.Memo == null)
                memoValue = DBNull.Value;
            else
                memoValue = fixedSchedule.Memo;
            command.Parameters.AddWithValue("@Memo",
                memoValue);

            // GetActiveDateForUpdateAsync에서 수정 가능한 행을 잠그고 확인했습니다.
            // UseAffectedRows=true에서는 같은 값으로 저장하면 0이 반환되므로
            // ExecuteNonQuery의 숫자를 대상 없음 판정에 사용하지 않습니다.
            await command.ExecuteNonQueryAsync();

            // 이전 날짜와 새 날짜 모두 기존 자동배치 결과가 유효하지 않을 수 있습니다.
            await DeleteFuturePlannedForDatesAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                recalculationBoundary,
                previousDate.Value,
                fixedSchedule.FixedDate);

            await transaction.CommitAsync();
            return true;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// 현재 사용자의 활성 고정 일정 날짜를 잠그고 조회합니다.
    /// 수정·취소와 자동배치 무효화가 같은 Transaction에서 처리되도록 사용합니다.
    /// </summary>
    private static async Task<DateTime?> GetActiveDateForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        int fixedScheduleId)
    {
        const string sql = """
            SELECT fixed_date
            FROM fixed_schedules
            WHERE user_id = @UserId
              AND fixed_schedule_id = @FixedScheduleId
              AND status = 'ACTIVE'
            FOR UPDATE;
            """;

        await using MySqlCommand command = new MySqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@UserId", userId);
        command.Parameters.AddWithValue("@FixedScheduleId", fixedScheduleId);

        object? result = await command.ExecuteScalarAsync();
        return result is null or DBNull
            ? null
            : Convert.ToDateTime(result).Date;
    }

    /// <summary>
    /// 영향을 받은 날짜에서 재계산 기준 시각 이후에 시작하는 PLANNED 배정을 삭제합니다.
    /// 과거 결과와 완료·부분완료·미완료 기록은 보존합니다.
    /// </summary>
    private static async Task DeleteFuturePlannedForDatesAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        DateTime recalculationBoundary,
        params DateTime[] affectedDates)
    {
        List<DateTime> dates = affectedDates
            .Select(date => date.Date)
            .Distinct()
            .ToList();

        if (dates.Count == 0)
        {
            return;
        }

        List<string> dateParameterNames = dates
            .Select((_, index) => $"@AffectedDate{index}")
            .ToList();

        string sql = $@"
DELETE da
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.user_id = @UserId
  AND da.status = 'PLANNED'
  AND da.allocation_date IN ({string.Join(", ", dateParameterNames)})
  AND TIMESTAMP(da.allocation_date, da.start_time) >= @RecalculationBoundary;";

        await using MySqlCommand command = new MySqlCommand(sql, connection, transaction);
        command.Parameters.AddWithValue("@UserId", userId);
        command.Parameters.AddWithValue("@RecalculationBoundary", recalculationBoundary);

        for (int index = 0; index < dates.Count; index++)
        {
            command.Parameters.AddWithValue(dateParameterNames[index], dates[index]);
        }

        await command.ExecuteNonQueryAsync();
    }

    private static async Task<bool> HasOverlapForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        DateTime date,
        TimeSpan startTime,
        TimeSpan endTime,
        int? exceptFixedScheduleId)
    {
        string sql = """
            SELECT fixed_schedule_id
            FROM fixed_schedules
            WHERE user_id = @UserId
              AND fixed_date = @FixedDate
              AND status = 'ACTIVE'
              AND start_time < @EndTime
              AND end_time > @StartTime
              AND (
                   @ExceptFixedScheduleId IS NULL
                   OR fixed_schedule_id <> @ExceptFixedScheduleId
                  )
            LIMIT 1
            FOR UPDATE;
            """;

        await using MySqlCommand command = new MySqlCommand(sql, connection, transaction);

        command.Parameters.AddWithValue("@UserId", userId);
        command.Parameters.AddWithValue("@FixedDate", date.Date);
        command.Parameters.AddWithValue("@StartTime", startTime);
        command.Parameters.AddWithValue("@EndTime", endTime);
        command.Parameters.AddWithValue(
            "@ExceptFixedScheduleId",
            exceptFixedScheduleId.HasValue ? exceptFixedScheduleId.Value : DBNull.Value);

        object? result = await command.ExecuteScalarAsync();
        return result is not null && result != DBNull.Value;
    }



    /// <summary>
    /// 고정 일정 행을 CANCELLED 상태로 변경하고 해당 날짜의 미래 PLANNED 배정을 삭제합니다.
    /// 두 변경은 하나의 Transaction으로 처리합니다.
    /// </summary>
    /// <param name="fixedScheduleId">취소할 fixed_schedules.fixed_schedule_id 값입니다.</param>
    /// <returns>취소된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> CancelAsync(int fixedScheduleId)
    {
        // 실제 구현: fixed_schedule_id와 현재 user_id를 조건으로 status를 CANCELLED로 UPDATE합니다.
        string sql = """
            UPDATE fixed_schedules
            SET status = 'CANCELLED'
            WHERE user_id = @UserId
              AND fixed_schedule_id = @FixedScheduleId
              AND status = 'ACTIVE';
            """;
        DateTime recalculationBoundary = DateTime.Now;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            DateTime? fixedDate = await GetActiveDateForUpdateAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                fixedScheduleId);

            if (fixedDate is null)
            {
                await transaction.RollbackAsync();
                return false;
            }

            int affectedRows;
            await using (MySqlCommand command = new MySqlCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@FixedScheduleId",
                    fixedScheduleId);

                command.Parameters.AddWithValue("@UserId",
                    _currentUserContext.CurrentUserId);

                affectedRows = await command.ExecuteNonQueryAsync();
            }

            if (affectedRows == 0)
            {
                await transaction.RollbackAsync();
                return false;
            }

            await DeleteFuturePlannedForDatesAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                recalculationBoundary,
                fixedDate.Value);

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

}
