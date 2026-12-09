using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// excluded_dates 테이블의 자동배치 제외 날짜를 담당하는 담당자 B의 Repository입니다.
/// 제외 날짜에는 자동 일정만 배치하지 않으며 고정 일정은 계속 등록할 수 있습니다.
/// </summary>
public sealed class ExcludedDateRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public ExcludedDateRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>현재 사용자가 등록한 모든 자동배치 제외 날짜를 가져옵니다.</summary>
    /// <returns>ExcludedDate 객체 목록이며, 결과가 없으면 빈 List입니다.</returns>
    public async Task<List<ExcludedDate>> GetAllAsync()
    {
        // 실제 구현: 현재 user_id의 모든 제외 날짜를 SELECT합니다.
        List<ExcludedDate> excludedDates = new List<ExcludedDate>();
        string sql = """
            SELECT *
            FROM excluded_dates
            WHERE user_id = @UserId
            ORDER BY excluded_date DESC;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            ExcludedDate excludedDate = new ExcludedDate();
            excludedDate.ExcludedDateId = reader.GetInt32("excluded_date_id");
            excludedDate.UserId = reader.GetInt32("user_id");
            excludedDate.Date = reader.GetDateTime("excluded_date");
            excludedDate.Reason = null;
            excludedDate.CreatedAt = reader.GetDateTime("created_at");

            excludedDates.Add(excludedDate);
        }

        return excludedDates;
    }



    /// <summary>자동배치 계산 기간 안의 제외 날짜만 가져옵니다.</summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 안의 ExcludedDate 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<ExcludedDate>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        // 실제 구현: 현재 user_id와 날짜 범위를 조건으로 SELECT합니다.
        List<ExcludedDate > excludedDates = new List<ExcludedDate>();

        string sql = """
            SELECT *
            FROM excluded_dates
            WHERE user_id = @UserId
              AND excluded_date >= @FromDate
              AND excluded_date <= @ThroughDate ;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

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
            ExcludedDate excludedDate = new ExcludedDate();
            excludedDate.ExcludedDateId = reader.GetInt32("excluded_date_id");

            excludedDate.UserId = reader.GetInt32("user_id");

            excludedDate.Date = reader.GetDateTime("excluded_date");

            excludedDate.Reason = null;

            excludedDate.CreatedAt = reader.GetDateTime("created_at");

            excludedDates.Add(excludedDate);
        }

        return excludedDates;
    }



    /// <summary>같은 제외 날짜가 이미 등록되어 있는지 확인합니다.</summary>
    /// <param name="date">중복 여부를 확인할 날짜입니다.</param>
    /// <returns>이미 등록되어 있으면 true, 없으면 false입니다.</returns>
    public async Task<bool> ExistsAsync(DateTime date)
    {
        // 실제 구현: 같은 user_id와 excluded_date가 존재하는지 조회합니다.
        string sql = """
            SELECT COUNT(*)
            FROM excluded_dates
            WHERE user_id = @UserId
              AND excluded_date = @ExcludedDate;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        command.Parameters.AddWithValue("@ExcludedDate",
            date.Date);

        object? result = await command.ExecuteScalarAsync();

        int overlapCount = Convert.ToInt32(result);

        return overlapCount > 0;
    }



    /// <summary>제외 날짜 한 건을 DB에 추가합니다.</summary>
    /// <param name="excludedDate">날짜와 선택적인 제외 이유가 담긴 객체입니다.</param>
    /// <returns>DB가 새로 만든 excluded_date_id입니다.</returns>
    public async Task<int> AddAsync(ExcludedDate excludedDate)
    {
        // 실제 구현: 현재 user_id, 날짜와 이유를 Parameter로 INSERT합니다.
        string sql = """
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
                @Reason
            );
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);
        command.Parameters.AddWithValue("@ExcludedDate",
            excludedDate.Date.Date);
        command.Parameters.AddWithValue("@Reason",
            DBNull.Value);

        await command.ExecuteNonQueryAsync();

        return (int)command.LastInsertedId;
    }



    /// <summary>현재 사용자의 특정 제외 날짜를 실제로 삭제합니다.</summary>
    /// <param name="date">삭제할 날짜입니다. 제외 날짜에는 상태 컬럼이 없어 날짜로 DELETE합니다.</param>
    /// <returns>삭제된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> RemoveAsync(DateTime date)
    {
        // 실제 구현: 현재 user_id와 excluded_date가 일치하는 행을 DELETE합니다.

        string sql = """
            DELETE
            FROM excluded_dates
            WHERE user_id = @UserId
              AND excluded_date = @ExcludedDate;
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new MySqlCommand(sql, connection);

        command.Parameters.AddWithValue("@UserId",
            _currentUserContext.CurrentUserId);

        command.Parameters.AddWithValue("@ExcludedDate",
            date.Date);

        int affectedRows = await command.ExecuteNonQueryAsync();


        return affectedRows > 0;
    }



    /// <summary>
    /// 기존 제외 날짜를 Form에서 최종 선택한 날짜 목록으로 한 번에 교체합니다.
    /// 기존 행 삭제와 새 행 추가는 하나의 Transaction으로 처리합니다.
    /// </summary>
    /// <param name="dates">사용자가 확인 버튼을 눌렀을 때 최종 선택되어 있는 날짜 목록입니다.</param>
    /// <returns>별도 값은 없으며 정상 종료되면 성공, 실패하면 기존 상태로 되돌리고 예외가 발생합니다.</returns>
    public async Task ReplaceAllAsync(IReadOnlyCollection<DateTime> dates)
    {
        // 실제 구현: 같은 Connection과 Transaction으로 기존 행 DELETE 후 새 행 INSERT를 수행합니다.
        ArgumentNullException.ThrowIfNull(dates);

        string deleteSql = """
            DELETE FROM excluded_dates
            WHERE user_id = @UserId;
            """;

        string insertSql = """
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
                @Reason
            );
            """;

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        // 이 Transaction 안에 아래의 DELETE와 모든 INSERT를 함께 묶습니다.
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            // 현재 사용자의 기존 제외 날짜를 먼저 전부 삭제합니다.
            await using MySqlCommand deleteCommand =
                new MySqlCommand(deleteSql, connection, transaction);

            deleteCommand.Parameters.AddWithValue("@UserId",
                _currentUserContext.CurrentUserId);

            await deleteCommand.ExecuteNonQueryAsync();

            // 시간 부분을 없애고 중복 날짜를 제거한 뒤 새 목록을 저장합니다.
            IEnumerable<DateTime> distinctDates = dates
                .Select(date => date.Date)
                .Distinct();

            foreach (DateTime date in distinctDates)
            {
                await using MySqlCommand insertCommand =
                    new MySqlCommand(insertSql, connection, transaction);

                insertCommand.Parameters.AddWithValue("@UserId",
                    _currentUserContext.CurrentUserId);
                insertCommand.Parameters.AddWithValue("@ExcludedDate",
                    date);
                insertCommand.Parameters.AddWithValue("@Reason",
                    DBNull.Value);

                await insertCommand.ExecuteNonQueryAsync();
            }

            // 삭제와 추가가 모두 성공했을 때만 실제 DB에 반영합니다.
            await transaction.CommitAsync();
        }
        catch
        {
            // 하나라도 실패하면 삭제까지 포함해 작업 전 상태로 되돌립니다.
            await transaction.RollbackAsync();
            throw;
        }
    }
}
