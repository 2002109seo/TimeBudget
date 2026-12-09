using System.Security.Cryptography;
using System.Text;
using TimeBudget.Models;

namespace TimeBudget.Dtos;

/// <summary>
/// 자동배치 미리보기를 만든 원본 자료의 범위와 내용 지문입니다.
/// 저장 Transaction 안에서 같은 자료를 다시 잠금 조회해 미리보기 이후 변경을 확인합니다.
/// </summary>
public sealed class AllocationSourceSnapshot
{
    /// <summary>자동배치 자료를 조회한 첫 날짜입니다.</summary>
    public DateTime FromDate { get; init; }

    /// <summary>미리보기가 새 배정을 만드는 마지막 날짜입니다.</summary>
    public DateTime ThroughDate { get; init; }

    /// <summary>범위 뒤에 보존할 기존 배정까지 확인한 마지막 날짜입니다.</summary>
    public DateTime ExistingAllocationThroughDate { get; init; }

    /// <summary>원본 행 전체를 일정한 순서로 직렬화한 SHA-256 지문입니다.</summary>
    public string Fingerprint { get; init; } = string.Empty;

    /// <summary>Calculator에 전달한 원본 자료로 비교용 지문을 만듭니다.</summary>
    public static AllocationSourceSnapshot Create(
        DateTime fromDate,
        DateTime throughDate,
        DateTime existingAllocationThroughDate,
        PlannerSettings settings,
        IReadOnlyCollection<Schedule> schedules,
        IReadOnlyCollection<FixedSchedule> fixedSchedules,
        IReadOnlyCollection<ExcludedDate> excludedDates,
        IReadOnlyCollection<DailyAllocation> existingAllocations)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(schedules);
        ArgumentNullException.ThrowIfNull(fixedSchedules);
        ArgumentNullException.ThrowIfNull(excludedDates);
        ArgumentNullException.ThrowIfNull(existingAllocations);

        StringBuilder source = new();
        Append(source, "RANGE", fromDate.Date.Ticks, throughDate.Date.Ticks,
            existingAllocationThroughDate.Date.Ticks);
        Append(source, "SETTINGS", settings.UserId, settings.WeekdayEnabled,
            settings.WeekdayStartTime.Ticks, settings.WeekdayEndTime.Ticks,
            settings.WeekendEnabled, settings.WeekendStartTime.Ticks,
            settings.WeekendEndTime.Ticks, settings.AllocationUnitMinutes,
            settings.UpdatedAt.Ticks);

        foreach (Schedule schedule in schedules.OrderBy(item => item.ScheduleId))
        {
            Append(source, "SCHEDULE", schedule.ScheduleId, schedule.UserId,
                schedule.CategoryId, schedule.Title, schedule.Memo,
                schedule.StartDate.Date.Ticks, schedule.Deadline.Date.Ticks,
                (int)schedule.Priority, schedule.EstimatedMinutes,
                schedule.CompletedMinutes, schedule.AllowWeekday,
                schedule.AllowWeekend, (int)schedule.Status,
                schedule.CreatedAt.Ticks, schedule.UpdatedAt.Ticks);
        }

        foreach (FixedSchedule fixedSchedule in fixedSchedules
                     .OrderBy(item => item.FixedScheduleId))
        {
            Append(source, "FIXED", fixedSchedule.FixedScheduleId,
                fixedSchedule.UserId, fixedSchedule.CategoryId,
                fixedSchedule.Title, fixedSchedule.Memo,
                fixedSchedule.FixedDate.Date.Ticks,
                fixedSchedule.StartTime.Ticks, fixedSchedule.EndTime.Ticks,
                (int)fixedSchedule.Status, fixedSchedule.CreatedAt.Ticks,
                fixedSchedule.UpdatedAt.Ticks);
        }

        foreach (ExcludedDate excludedDate in excludedDates
                     .OrderBy(item => item.ExcludedDateId))
        {
            Append(source, "EXCLUDED", excludedDate.ExcludedDateId,
                excludedDate.UserId, excludedDate.Date.Date.Ticks,
                excludedDate.Reason, excludedDate.CreatedAt.Ticks);
        }

        foreach (DailyAllocation allocation in existingAllocations
                     .OrderBy(item => item.AllocationId))
        {
            Append(source, "ALLOCATION", allocation.AllocationId,
                allocation.ScheduleId, allocation.AllocationDate.Date.Ticks,
                allocation.StartTime.Ticks, allocation.EndTime.Ticks,
                allocation.AllocatedMinutes, allocation.CompletedMinutes,
                (int)allocation.Status, allocation.ExecutionMemo,
                allocation.CreatedAt.Ticks, allocation.UpdatedAt.Ticks);
        }

        byte[] hash = SHA256.HashData(
            Encoding.UTF8.GetBytes(source.ToString()));

        return new AllocationSourceSnapshot
        {
            FromDate = fromDate.Date,
            ThroughDate = throughDate.Date,
            ExistingAllocationThroughDate = existingAllocationThroughDate.Date,
            Fingerprint = Convert.ToHexString(hash)
        };
    }

    /// <summary>값의 길이까지 포함해 서로 다른 행이 같은 문자열이 되지 않게 기록합니다.</summary>
    private static void Append(
        StringBuilder builder,
        string rowType,
        params object?[] values)
    {
        builder.Append(rowType.Length).Append(':').Append(rowType);

        foreach (object? value in values)
        {
            string text = value switch
            {
                null => "<NULL>",
                bool boolean => boolean ? "1" : "0",
                _ => Convert.ToString(
                    value,
                    System.Globalization.CultureInfo.InvariantCulture) ?? "<NULL>"
            };

            builder.Append('|').Append(text.Length).Append(':').Append(text);
        }

        builder.AppendLine();
    }
}
