using System.Data;
using MySqlConnector;
using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Dtos;
using TimeBudget.Exceptions;
using TimeBudget.Models;

namespace TimeBudget.Repositories;

/// <summary>
/// daily_allocations 테이블의 실제 자동배치 결과를 담당하는 담당자 A의 Repository입니다.
/// 자동배치 계산은 Service가 하고, 이 클래스는 계산된 결과를 DB에 저장하거나 조회합니다.
/// </summary>
public sealed class DailyAllocationRepository
{
    private readonly MySqlConnectionFactory _connectionFactory;
    private readonly LocalUserContext _currentUserContext;

    /// <summary>DB 연결 생성 클래스와 현재 사용자 정보 클래스를 전달받아 보관합니다.</summary>
    public DailyAllocationRepository(
        MySqlConnectionFactory connectionFactory,
        LocalUserContext currentUserContext)
    {
        _connectionFactory = connectionFactory;
        _currentUserContext = currentUserContext;
    }

    /// <summary>배정 결과 ID로 현재 사용자의 자동배치 결과 한 구간을 가져옵니다.</summary>
    /// <param name="allocationId">찾고 싶은 daily_allocations.allocation_id 값입니다.</param>
    /// <returns>찾은 DailyAllocation 객체이며, 없으면 null입니다.</returns>
    public async Task<DailyAllocation?> GetByIdAsync(int allocationId)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_id = @allocationId
  AND s.user_id = @userId;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@allocationId", MySqlDbType.Int32).Value = allocationId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return ReadDailyAllocation(reader);
    }

    /// <summary>특정 날짜에 배정된 현재 사용자의 자동 일정 시간 구간을 가져옵니다.</summary>
    /// <param name="date">달력이나 오늘 일정 화면에서 조회할 날짜입니다.</param>
    /// <returns>시작 시각 순서의 DailyAllocation 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<DailyAllocation>> GetByDateAsync(DateTime date)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_date = @date
  AND s.user_id = @userId
  AND s.status <> 'CANCELLED'
  AND
  (
      da.status <> 'PLANNED'
      OR
      (
          da.allocation_date BETWEEN s.start_date AND s.deadline
          AND
          (
              (DAYOFWEEK(da.allocation_date) BETWEEN 2 AND 6 AND s.allow_weekday = TRUE)
              OR (DAYOFWEEK(da.allocation_date) IN (1, 7) AND s.allow_weekend = TRUE)
          )
      )
  )
ORDER BY da.start_time, da.allocation_id;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@date", MySqlDbType.Date).Value = date.Date;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await ReadListAsync(command);
    }

    /// <summary>지정한 기간에 배정된 현재 사용자의 모든 자동 일정 시간 구간을 가져옵니다.</summary>
    /// <param name="fromDate">조회할 첫 날짜입니다.</param>
    /// <param name="throughDate">조회할 마지막 날짜이며 이 날짜도 포함합니다.</param>
    /// <returns>기간 안의 DailyAllocation 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<DailyAllocation>> GetBetweenAsync(
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_date BETWEEN @fromDate AND @throughDate
  AND s.user_id = @userId
  AND s.status <> 'CANCELLED'
  AND
  (
      da.status <> 'PLANNED'
      OR
      (
          da.allocation_date BETWEEN s.start_date AND s.deadline
          AND
          (
              (DAYOFWEEK(da.allocation_date) BETWEEN 2 AND 6 AND s.allow_weekday = TRUE)
              OR (DAYOFWEEK(da.allocation_date) IN (1, 7) AND s.allow_weekend = TRUE)
          )
      )
  )
ORDER BY da.allocation_date, da.start_time, da.allocation_id;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await ReadListAsync(command);
    }

    /// <summary>자동 일정 원본 한 건에서 만들어진 모든 배정 결과를 가져옵니다.</summary>
    /// <param name="scheduleId">배정 결과를 확인할 schedules.schedule_id 값입니다.</param>
    /// <returns>해당 Schedule의 DailyAllocation 목록이며, 없으면 빈 List입니다.</returns>
    public async Task<List<DailyAllocation>> GetByScheduleAsync(int scheduleId)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.schedule_id = @scheduleId
  AND s.user_id = @userId
ORDER BY da.allocation_date, da.start_time, da.allocation_id;";

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using MySqlCommand command = new(sql, connection);
        command.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value =
            _currentUserContext.CurrentUserId;

        return await ReadListAsync(command);
    }

    /// <summary>
    /// 재계산 기준 시각 이후의 PLANNED 결과를 지우고 새 자동배치 결과로 교체합니다.
    /// 기존 결과 삭제와 새 결과 추가를 반드시 하나의 Transaction으로 처리합니다.
    /// 완료, 부분 완료, 미완료와 과거 결과는 삭제하지 않습니다.
    /// </summary>
    /// <param name="recalculationBoundary">이 시각 이후의 예정 결과만 교체한다는 기준 시각입니다.</param>
    /// <param name="newAllocations">ScheduleService가 새로 계산한 배정 결과 목록입니다.</param>
    /// <returns>별도 값은 없으며, 실패하면 예외가 발생하고 전체 작업이 취소됩니다.</returns>
    public async Task ReplaceFuturePlannedAsync(
        DateTime recalculationBoundary,
        IReadOnlyCollection<DailyAllocation> newAllocations)
    {
        await ReplaceFuturePlannedCoreAsync(
            recalculationBoundary,
            newAllocations,
            expectedSourceSnapshot: null);
    }

    /// <summary>
    /// 저장 직전 원본 자료를 같은 Transaction에서 잠금 조회한 뒤
    /// 재계산 기준 이후의 PLANNED 전체를 교체합니다.
    /// 미리보기 이후 자료가 달라졌으면 새 결과를 쓰지 않고 전체 작업을 취소합니다.
    /// </summary>
    /// <param name="recalculationBoundary">이 시각 이후의 예정 결과만 교체한다는 기준 시각입니다.</param>
    /// <param name="newAllocations">ScheduleService가 새로 계산한 배정 결과 목록입니다.</param>
    public async Task ReplaceFuturePlannedAsync(
        DateTime recalculationBoundary,
        IReadOnlyCollection<DailyAllocation> newAllocations,
        AllocationSourceSnapshot expectedSourceSnapshot)
    {
        ArgumentNullException.ThrowIfNull(expectedSourceSnapshot);

        await ReplaceFuturePlannedCoreAsync(
            recalculationBoundary,
            newAllocations,
            expectedSourceSnapshot);
    }

    /// <summary>검증·삭제·추가를 하나의 SERIALIZABLE Transaction으로 처리합니다.</summary>
    private async Task ReplaceFuturePlannedCoreAsync(
        DateTime recalculationBoundary,
        IReadOnlyCollection<DailyAllocation> newAllocations,
        AllocationSourceSnapshot? expectedSourceSnapshot)
    {
        const string deleteSql = @"
DELETE da
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.user_id = @userId
  AND da.status = 'PLANNED'
  AND TIMESTAMP(da.allocation_date, da.start_time) >= @recalculationBoundary;";

        const string insertSql = @"
INSERT INTO daily_allocations
(
    schedule_id,
    allocation_date,
    start_time,
    end_time,
    allocated_minutes,
    completed_minutes,
    status,
    execution_memo
)
SELECT
    @scheduleId,
    @allocationDate,
    @startTime,
    @endTime,
    @allocatedMinutes,
    0,
    'PLANNED',
    NULL
FROM schedules AS s
WHERE s.schedule_id = @scheduleId
  AND s.user_id = @userId
  AND s.status = 'ACTIVE';";

        ArgumentNullException.ThrowIfNull(newAllocations);

        foreach (DailyAllocation allocation in newAllocations)
        {
            DateTime allocationStart = allocation.AllocationDate.Date + allocation.StartTime;
            if (allocationStart < recalculationBoundary ||
                expectedSourceSnapshot is not null &&
                allocation.AllocationDate.Date > expectedSourceSnapshot.ThroughDate.Date)
            {
                throw new ArgumentException(
                    "새 자동배치 결과는 자동으로 결정된 재계산 범위를 벗어날 수 없습니다.",
                    nameof(newAllocations));
            }
        }

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction =
            await connection.BeginTransactionAsync(IsolationLevel.Serializable);

        try
        {
            if (expectedSourceSnapshot is not null)
            {
                if (expectedSourceSnapshot.FromDate.Date != recalculationBoundary.Date ||
                    expectedSourceSnapshot.ExistingAllocationThroughDate.Date !=
                        DateTime.MaxValue.Date)
                {
                    throw new ArgumentException(
                        "원본 자료 지문이 재계산 기준 이후의 전체 배정을 포함하지 않습니다.",
                        nameof(expectedSourceSnapshot));
                }

                AllocationSourceSnapshot currentSourceSnapshot =
                    await ReadSourceSnapshotForUpdateAsync(
                        connection,
                        transaction,
                        expectedSourceSnapshot);

                if (!string.Equals(
                        expectedSourceSnapshot.Fingerprint,
                        currentSourceSnapshot.Fingerprint,
                        StringComparison.Ordinal))
                {
                    throw new InvalidOperationException(
                        "자동배치 자료가 저장 직전에 변경되었습니다. 미리보기를 다시 생성해 주세요.");
                }
            }

            // 미리보기 이후 시간이 흘러 시작 시각이 지난 새 구간을 넣거나,
            // 이제 과거가 된 기존 PLANNED 구간을 오래된 경계로 삭제하지 않습니다.
            await EnsureNoElapsedPlannedAllocationsAsync(
                connection,
                transaction,
                _currentUserContext.CurrentUserId,
                recalculationBoundary,
                newAllocations);

            await using (MySqlCommand deleteCommand = new(deleteSql, connection, transaction))
            {
                deleteCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;
                deleteCommand.Parameters.Add("@recalculationBoundary", MySqlDbType.DateTime).Value =
                    recalculationBoundary;

                await deleteCommand.ExecuteNonQueryAsync();
            }

            foreach (DailyAllocation allocation in newAllocations)
            {
                await using MySqlCommand insertCommand = new(insertSql, connection, transaction);
                insertCommand.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value =
                    allocation.ScheduleId;
                insertCommand.Parameters.Add("@allocationDate", MySqlDbType.Date).Value =
                    allocation.AllocationDate.Date;
                insertCommand.Parameters.Add("@startTime", MySqlDbType.Time).Value = allocation.StartTime;
                insertCommand.Parameters.Add("@endTime", MySqlDbType.Time).Value = allocation.EndTime;
                insertCommand.Parameters.Add("@allocatedMinutes", MySqlDbType.Int32).Value =
                    allocation.AllocatedMinutes;
                insertCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;

                int insertedRows = await insertCommand.ExecuteNonQueryAsync();
                if (insertedRows != 1)
                {
                    throw new InvalidOperationException(
                        $"현재 사용자의 자동 일정 ID {allocation.ScheduleId}을(를) 찾지 못했습니다.");
                }
            }

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    /// <summary>
    /// 배정 결과 한 구간의 실행 결과를 저장하고 원본 일정의 누적 진행도를 함께 갱신합니다.
    /// 두 변경은 같은 Connection과 Transaction에서 처리합니다.
    /// </summary>
    /// <param name="allocationId">실행 결과를 기록할 배정 결과 ID입니다.</param>
    /// <param name="completedMinutes">이 배정 구간에서 실제 완료한 시간(분)입니다.</param>
    /// <param name="status">부분 완료, 완료, 미완료 등의 실행 상태입니다.</param>
    /// <param name="executionMemo">새 실행 메모이며 null이면 기존 메모를 유지합니다.</param>
    /// <returns>수정된 행이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> UpdateExecutionResultAsync(
        int allocationId,
        int completedMinutes,
        AllocationStatus status,
        string? executionMemo)
    {
        return await UpdateExecutionAndScheduleProgressAsync(
            allocationId,
            completedMinutes,
            status,
            executionMemo);
    }

    /// <summary>
    /// 배정 결과와 원본 일정의 누적 완료시간 및 상태를 하나의 Transaction으로 저장합니다.
    /// 완료, 부분 완료, 미완료 상태에 맞지 않는 완료시간은 저장하지 않습니다.
    /// </summary>
    /// <param name="allocationId">실행 결과를 기록할 배정 결과 ID입니다.</param>
    /// <param name="completedMinutes">이 배정 구간에서 실제 완료한 시간(분)입니다.</param>
    /// <param name="status">완료, 부분 완료 또는 미완료 상태입니다.</param>
    /// <param name="executionMemo">새 실행 메모이며 null이면 기존 메모를 유지합니다.</param>
    /// <returns>저장된 행이 있으면 true, 현재 사용자의 대상 행이 없으면 false입니다.</returns>
    public async Task<bool> UpdateExecutionAndScheduleProgressAsync(
        int allocationId,
        int completedMinutes,
        AllocationStatus status,
        string? executionMemo)
    {
        const string selectAllocationSql = @"
SELECT
    da.schedule_id,
    da.allocated_minutes,
    da.execution_memo,
    s.estimated_minutes,
    s.status
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE da.allocation_id = @allocationId
  AND s.user_id = @userId
FOR UPDATE;";

        const string updateAllocationSql = @"
UPDATE daily_allocations
SET completed_minutes = @completedMinutes,
    status = @status,
    execution_memo = @executionMemo
WHERE allocation_id = @allocationId
  AND schedule_id = @scheduleId;";

        const string selectScheduleCompletedMinutesSql = @"
SELECT COALESCE(SUM(completed_minutes), 0)
FROM daily_allocations
WHERE schedule_id = @scheduleId;";

        const string updateScheduleSql = @"
UPDATE schedules
SET completed_minutes = @completedMinutes,
    status = @status
WHERE schedule_id = @scheduleId
  AND user_id = @userId
  AND status <> 'CANCELLED';";

        if (executionMemo is not null && executionMemo.Length > 500)
        {
            throw new ArgumentException(
                "실행 메모는 500자를 초과할 수 없습니다.",
                nameof(executionMemo));
        }

        await using MySqlConnection connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

        try
        {
            int scheduleId = 0;
            int allocatedMinutes = 0;
            int estimatedMinutes = 0;
            string scheduleStatus = string.Empty;
            string? existingExecutionMemo = null;
            bool allocationFound;

            await using (MySqlCommand selectCommand =
                         new(selectAllocationSql, connection, transaction))
            {
                selectCommand.Parameters.Add("@allocationId", MySqlDbType.Int32).Value =
                    allocationId;
                selectCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                allocationFound = await reader.ReadAsync();
                if (allocationFound)
                {
                    scheduleId = reader.GetInt32(reader.GetOrdinal("schedule_id"));
                    allocatedMinutes = reader.GetInt32(reader.GetOrdinal("allocated_minutes"));
                    estimatedMinutes = reader.GetInt32(reader.GetOrdinal("estimated_minutes"));
                    scheduleStatus = reader.GetString(reader.GetOrdinal("status"));
                    int memoOrdinal = reader.GetOrdinal("execution_memo");
                    existingExecutionMemo = reader.IsDBNull(memoOrdinal)
                        ? null
                        : reader.GetString(memoOrdinal);
                }
            }

            if (!allocationFound)
            {
                await transaction.RollbackAsync();
                return false;
            }

            if (scheduleStatus.Equals("CANCELLED", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "취소된 자동 일정의 실행 결과는 변경할 수 없습니다.");
            }

            ValidateExecutionResult(completedMinutes, status, allocatedMinutes);
            string? memoToSave = executionMemo ?? existingExecutionMemo;

            await using (MySqlCommand updateAllocationCommand =
                         new(updateAllocationSql, connection, transaction))
            {
                updateAllocationCommand.Parameters.Add("@completedMinutes", MySqlDbType.Int32).Value =
                    completedMinutes;
                updateAllocationCommand.Parameters.Add("@status", MySqlDbType.VarChar).Value =
                    ToDatabaseValue(status);
                updateAllocationCommand.Parameters.Add("@executionMemo", MySqlDbType.VarChar).Value =
                    memoToSave is null ? DBNull.Value : memoToSave;
                updateAllocationCommand.Parameters.Add("@allocationId", MySqlDbType.Int32).Value =
                    allocationId;
                updateAllocationCommand.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value =
                    scheduleId;

                await updateAllocationCommand.ExecuteNonQueryAsync();
            }

            int scheduleCompletedMinutes;
            await using (MySqlCommand sumCommand =
                         new(selectScheduleCompletedMinutesSql, connection, transaction))
            {
                sumCommand.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value = scheduleId;
                object? result = await sumCommand.ExecuteScalarAsync();
                scheduleCompletedMinutes = Convert.ToInt32(result);
            }

            if (scheduleCompletedMinutes > estimatedMinutes)
            {
                throw new InvalidOperationException(
                    "누적 완료시간은 자동 일정의 전체 예상시간을 초과할 수 없습니다.");
            }

            ScheduleStatus newScheduleStatus = scheduleCompletedMinutes == estimatedMinutes
                ? ScheduleStatus.Completed
                : ScheduleStatus.Active;

            await using (MySqlCommand updateScheduleCommand =
                         new(updateScheduleSql, connection, transaction))
            {
                updateScheduleCommand.Parameters.Add("@completedMinutes", MySqlDbType.Int32).Value =
                    scheduleCompletedMinutes;
                updateScheduleCommand.Parameters.Add("@status", MySqlDbType.VarChar).Value =
                    newScheduleStatus.ToString().ToUpperInvariant();
                updateScheduleCommand.Parameters.Add("@scheduleId", MySqlDbType.Int32).Value =
                    scheduleId;
                updateScheduleCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value =
                    _currentUserContext.CurrentUserId;

                await updateScheduleCommand.ExecuteNonQueryAsync();
            }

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
    /// 미리보기 원본 자료를 현재 Transaction 안에서 잠금 조회하고 동일한 지문으로 만듭니다.
    /// SERIALIZABLE 격리 수준과 FOR UPDATE 잠금으로 검사 뒤 교체 전까지 관련 변경을 막습니다.
    /// </summary>
    private async Task<AllocationSourceSnapshot> ReadSourceSnapshotForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        AllocationSourceSnapshot expectedSnapshot)
    {
        int userId = _currentUserContext.CurrentUserId;
        PlannerSettings settings = await ReadPlannerSettingsForUpdateAsync(
            connection,
            transaction,
            userId);
        List<Schedule> schedules = await ReadSchedulesForUpdateAsync(
            connection,
            transaction,
            userId);
        List<FixedSchedule> fixedSchedules = await ReadFixedSchedulesForUpdateAsync(
            connection,
            transaction,
            userId,
            expectedSnapshot.FromDate,
            expectedSnapshot.ThroughDate);
        List<ExcludedDate> excludedDates = await ReadExcludedDatesForUpdateAsync(
            connection,
            transaction,
            userId,
            expectedSnapshot.FromDate,
            expectedSnapshot.ThroughDate);
        List<DailyAllocation> existingAllocations =
            await ReadAllocationsForUpdateAsync(
                connection,
                transaction,
                userId,
                expectedSnapshot.FromDate,
                expectedSnapshot.ExistingAllocationThroughDate);

        return AllocationSourceSnapshot.Create(
            expectedSnapshot.FromDate,
            expectedSnapshot.ThroughDate,
            expectedSnapshot.ExistingAllocationThroughDate,
            settings,
            schedules,
            fixedSchedules,
            excludedDates,
            existingAllocations);
    }

    /// <summary>현재 사용자 가용시간 설정 한 행을 잠금 조회합니다.</summary>
    private static async Task<PlannerSettings> ReadPlannerSettingsForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId)
    {
        const string sql = @"
SELECT
    user_id,
    weekday_enabled,
    weekday_start_time,
    weekday_end_time,
    weekend_enabled,
    weekend_start_time,
    weekend_end_time,
    allocation_unit_minutes,
    updated_at
FROM planner_settings
WHERE user_id = @userId
FOR UPDATE;";

        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            throw new InvalidOperationException(
                "자동배치 가용시간 설정을 저장 직전에 찾지 못했습니다.");
        }

        return new PlannerSettings
        {
            UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
            WeekdayEnabled = reader.GetBoolean(reader.GetOrdinal("weekday_enabled")),
            WeekdayStartTime = reader.GetTimeSpan(reader.GetOrdinal("weekday_start_time")),
            WeekdayEndTime = reader.GetTimeSpan(reader.GetOrdinal("weekday_end_time")),
            WeekendEnabled = reader.GetBoolean(reader.GetOrdinal("weekend_enabled")),
            WeekendStartTime = reader.GetTimeSpan(reader.GetOrdinal("weekend_start_time")),
            WeekendEndTime = reader.GetTimeSpan(reader.GetOrdinal("weekend_end_time")),
            AllocationUnitMinutes = reader.GetInt32(
                reader.GetOrdinal("allocation_unit_minutes")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }

    /// <summary>미리보기 대상 활성 자동 일정 전체를 잠금 조회합니다.</summary>
    private static async Task<List<Schedule>> ReadSchedulesForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId)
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
ORDER BY schedule_id
FOR UPDATE;";

        List<Schedule> schedules = new();
        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            int memoOrdinal = reader.GetOrdinal("memo");
            schedules.Add(new Schedule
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
            });
        }

        return schedules;
    }

    /// <summary>미리보기 범위의 활성 고정 일정을 잠금 조회합니다.</summary>
    private static async Task<List<FixedSchedule>> ReadFixedSchedulesForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    fixed_schedule_id,
    user_id,
    category_id,
    title,
    memo,
    fixed_date,
    start_time,
    end_time,
    status,
    created_at,
    updated_at
FROM fixed_schedules
WHERE user_id = @userId
  AND fixed_date BETWEEN @fromDate AND @throughDate
  AND status = 'ACTIVE'
ORDER BY fixed_schedule_id
FOR UPDATE;";

        List<FixedSchedule> fixedSchedules = new();
        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            int memoOrdinal = reader.GetOrdinal("memo");
            fixedSchedules.Add(new FixedSchedule
            {
                FixedScheduleId = reader.GetInt32(
                    reader.GetOrdinal("fixed_schedule_id")),
                UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                CategoryId = reader.GetInt32(reader.GetOrdinal("category_id")),
                Title = reader.GetString(reader.GetOrdinal("title")),
                Memo = reader.IsDBNull(memoOrdinal) ? null : reader.GetString(memoOrdinal),
                FixedDate = reader.GetDateTime(reader.GetOrdinal("fixed_date")),
                StartTime = reader.GetTimeSpan(reader.GetOrdinal("start_time")),
                EndTime = reader.GetTimeSpan(reader.GetOrdinal("end_time")),
                Status = FixedScheduleStatus.Active,
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
            });
        }

        return fixedSchedules;
    }

    /// <summary>미리보기 범위의 자동배치 제외 날짜를 잠금 조회합니다.</summary>
    private static async Task<List<ExcludedDate>> ReadExcludedDatesForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    excluded_date_id,
    user_id,
    excluded_date,
    created_at
FROM excluded_dates
WHERE user_id = @userId
  AND excluded_date BETWEEN @fromDate AND @throughDate
ORDER BY excluded_date_id
FOR UPDATE;";

        List<ExcludedDate> excludedDates = new();
        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            excludedDates.Add(new ExcludedDate
            {
                ExcludedDateId = reader.GetInt32(
                    reader.GetOrdinal("excluded_date_id")),
                UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                Date = reader.GetDateTime(reader.GetOrdinal("excluded_date")),
                Reason = null,
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at"))
            });
        }

        return excludedDates;
    }

    /// <summary>계산에 사용한 기존 자동배치 결과 전체를 잠금 조회합니다.</summary>
    private static async Task<List<DailyAllocation>> ReadAllocationsForUpdateAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        DateTime fromDate,
        DateTime throughDate)
    {
        const string sql = @"
SELECT
    da.allocation_id,
    da.schedule_id,
    da.allocation_date,
    da.start_time,
    da.end_time,
    da.allocated_minutes,
    da.completed_minutes,
    da.status,
    da.execution_memo,
    da.created_at,
    da.updated_at
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.user_id = @userId
  AND s.status <> 'CANCELLED'
  AND da.allocation_date BETWEEN @fromDate AND @throughDate
  AND
  (
      da.status <> 'PLANNED'
      OR
      (
          da.allocation_date BETWEEN s.start_date AND s.deadline
          AND
          (
              (DAYOFWEEK(da.allocation_date) BETWEEN 2 AND 6 AND s.allow_weekday = TRUE)
              OR (DAYOFWEEK(da.allocation_date) IN (1, 7) AND s.allow_weekend = TRUE)
          )
      )
  )
ORDER BY da.allocation_id
FOR UPDATE;";

        List<DailyAllocation> allocations = new();
        await using MySqlCommand command = new(sql, connection, transaction);
        command.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        command.Parameters.Add("@fromDate", MySqlDbType.Date).Value = fromDate.Date;
        command.Parameters.Add("@throughDate", MySqlDbType.Date).Value = throughDate.Date;
        await using MySqlDataReader reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            allocations.Add(ReadDailyAllocation(reader));
        }

        return allocations;
    }

    private static void ValidateExecutionResult(
        int completedMinutes,
        AllocationStatus status,
        int allocatedMinutes)
    {
        bool isValid = status switch
        {
            AllocationStatus.Completed => completedMinutes == allocatedMinutes,
            AllocationStatus.Partial => completedMinutes > 0 && completedMinutes < allocatedMinutes,
            AllocationStatus.Incomplete => completedMinutes == 0,
            _ => false
        };

        if (!isValid)
        {
            throw new ArgumentException(
                "완료시간이 배정 결과 상태와 일치하지 않습니다.",
                nameof(completedMinutes));
        }
    }

    /// <summary>
    /// DB 서버 시각을 기준으로 이미 시작된 PLANNED 구간의 삽입과 삭제를 막습니다.
    /// </summary>
    private static async Task EnsureNoElapsedPlannedAllocationsAsync(
        MySqlConnection connection,
        MySqlTransaction transaction,
        int userId,
        DateTime recalculationBoundary,
        IReadOnlyCollection<DailyAllocation> newAllocations)
    {
        DateTime databaseNow;
        await using (MySqlCommand nowCommand = new(
                         "SELECT CURRENT_TIMESTAMP(6);",
                         connection,
                         transaction))
        {
            object? value = await nowCommand.ExecuteScalarAsync();
            databaseNow = value is DateTime currentTime
                ? currentTime
                : Convert.ToDateTime(
                    value,
                    System.Globalization.CultureInfo.InvariantCulture);
        }

        bool containsElapsedNewAllocation = newAllocations.Any(allocation =>
            allocation.AllocationDate.Date + allocation.StartTime <= databaseNow);

        if (containsElapsedNewAllocation)
        {
            throw new AllocationPreviewExpiredException(
                "자동배치 미리보기의 시작 시각이 지났습니다. 현재 시각으로 미리보기를 다시 생성해 주세요.");
        }

        const string elapsedExistingSql = @"
SELECT da.allocation_id
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.user_id = @userId
  AND da.status = 'PLANNED'
  AND TIMESTAMP(da.allocation_date, da.start_time) >= @recalculationBoundary
  AND TIMESTAMP(da.allocation_date, da.start_time) <= @databaseNow
LIMIT 1
FOR UPDATE;";

        await using MySqlCommand elapsedCommand = new(
            elapsedExistingSql,
            connection,
            transaction);
        elapsedCommand.Parameters.Add("@userId", MySqlDbType.Int32).Value = userId;
        elapsedCommand.Parameters.Add("@recalculationBoundary", MySqlDbType.DateTime).Value =
            recalculationBoundary;
        elapsedCommand.Parameters.Add("@databaseNow", MySqlDbType.DateTime).Value = databaseNow;

        object? elapsedAllocationId = await elapsedCommand.ExecuteScalarAsync();
        if (elapsedAllocationId is not null and not DBNull)
        {
            throw new AllocationPreviewExpiredException(
                "자동배치 미리보기 이후 기존 예정 구간의 시작 시각이 지났습니다. " +
                "현재 시각으로 미리보기를 다시 생성해 주세요.");
        }
    }

    private static async Task<List<DailyAllocation>> ReadListAsync(MySqlCommand command)
    {
        List<DailyAllocation> allocations = new();

        await using MySqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            allocations.Add(ReadDailyAllocation(reader));
        }

        return allocations;
    }

    private static DailyAllocation ReadDailyAllocation(MySqlDataReader reader)
    {
        int memoOrdinal = reader.GetOrdinal("execution_memo");

        return new DailyAllocation
        {
            AllocationId = reader.GetInt32(reader.GetOrdinal("allocation_id")),
            ScheduleId = reader.GetInt32(reader.GetOrdinal("schedule_id")),
            AllocationDate = reader.GetDateTime(reader.GetOrdinal("allocation_date")),
            StartTime = reader.GetTimeSpan(reader.GetOrdinal("start_time")),
            EndTime = reader.GetTimeSpan(reader.GetOrdinal("end_time")),
            AllocatedMinutes = reader.GetInt32(reader.GetOrdinal("allocated_minutes")),
            CompletedMinutes = reader.GetInt32(reader.GetOrdinal("completed_minutes")),
            Status = Enum.Parse<AllocationStatus>(
                reader.GetString(reader.GetOrdinal("status")),
                ignoreCase: true),
            ExecutionMemo = reader.IsDBNull(memoOrdinal) ? null : reader.GetString(memoOrdinal),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("created_at")),
            UpdatedAt = reader.GetDateTime(reader.GetOrdinal("updated_at"))
        };
    }

    private static string ToDatabaseValue(AllocationStatus status)
    {
        return status.ToString().ToUpperInvariant();
    }
}
