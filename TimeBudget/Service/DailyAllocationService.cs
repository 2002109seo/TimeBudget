using TimeBudget.Models;
using TimeBudget.Repositories;

namespace TimeBudget.Service;

/// <summary>
/// TodayScheduleForm에서 자동 일정의 완료·부분완료·미완료 결과를 처리합니다.
/// 고정 일정은 이 Service의 처리 대상이 아닙니다.
/// </summary>
public sealed class DailyAllocationService
{
    private readonly DailyAllocationRepository _dailyAllocationRepository;
    private readonly ScheduleRepository _scheduleRepository;

    /// <summary>배정 결과와 자동 일정 원본 Repository를 전달받아 보관합니다.</summary>
    public DailyAllocationService(
        DailyAllocationRepository dailyAllocationRepository,
        ScheduleRepository scheduleRepository)
    {
        _dailyAllocationRepository = dailyAllocationRepository;
        _scheduleRepository = scheduleRepository;
    }

    /// <summary>
    /// 자동배치된 한 구간을 완료 처리합니다.
    /// 자동배치 단계에서 확정된 현재 구간의 배정시간 전체를 완료시간으로 인정합니다.
    /// </summary>
    /// <param name="allocationId">완료 처리할 daily_allocations.allocation_id입니다.</param>
    /// <returns>처리된 자동 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> CompleteAsync(int allocationId)
    {
        if (allocationId <= 0)
        {
            throw new ArgumentException(
                "배정 결과 ID는 0보다 커야 합니다.",
                nameof(allocationId));
        }
        DailyAllocation? allocation =
            await _dailyAllocationRepository.GetByIdAsync(allocationId);
        ///// 자동배치된 한 구간을 받아옴.

        if (allocation == null)
        {
            return false;
        }

        EnsureAllocationHasEnded(allocation, DateTime.Now);

        // 완료 시간은 배정 시간과 동일 (완료기준)
        allocation.CompletedMinutes = allocation.AllocatedMinutes;
        allocation.Status = AllocationStatus.Completed;

        return await _dailyAllocationRepository
            .UpdateExecutionAndScheduleProgressAsync(
            allocationId,
            allocation.CompletedMinutes,
            allocation.Status,
            null);
    }



    /// <summary>
    /// 자동배치된 한 구간에서 사용자가 입력한 일부 시간만 완료 처리합니다.
    /// completedMinutes는 0보다 크고 현재 구간에서 완료 가능한 최대 시간보다 작아야 합니다.
    /// </summary>
    /// <param name="allocationId">부분완료 처리할 daily_allocations.allocation_id입니다.</param>
    /// <param name="completedMinutes">사용자가 실제 완료한 분 단위 시간입니다.</param>
    /// <returns>처리된 자동 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> CompletePartiallyAsync(
        int allocationId,
        int completedMinutes)
    {

        if (allocationId <= 0)
        {
            throw new ArgumentException(
                "배정 결과 ID는 0보다 커야 합니다.",
                nameof(allocationId));
        }

        // 부분완료 시간을 입력 받으므로 제한
        if (completedMinutes <= 0)
        {
            throw new ArgumentException(
                "부분완료 시간은 0보다 커야 합니다.",
                nameof(completedMinutes));
        }

        // 자동배치된 한 구간을 받아옴.
        DailyAllocation? allocation =
            await _dailyAllocationRepository.GetByIdAsync(allocationId);


        if (allocation == null)
        {
            return false;
        }

        EnsureAllocationHasEnded(allocation, DateTime.Now);

        // 부분완료 시간을 입력 받으므로 제한
        if (completedMinutes >= allocation.AllocatedMinutes)
        {
            throw new ArgumentException(
                "부분완료 시간은 배정시간보다 작아야 합니다. 전체 시간을 완료했다면 완료 처리를 사용하세요.",
                nameof(completedMinutes));
        }

        allocation.CompletedMinutes = completedMinutes;
        allocation.Status = AllocationStatus.Partial;


        return await _dailyAllocationRepository
            .UpdateExecutionAndScheduleProgressAsync(
            allocationId,
            allocation.CompletedMinutes,
            allocation.Status,
            null);
    }



    /// <summary>
    /// 자동배치된 한 구간을 미완료로 처리하고 완료 인정시간을 0으로 저장합니다.
    /// </summary>
    /// <param name="allocationId">미완료 처리할 daily_allocations.allocation_id입니다.</param>
    /// <returns>처리된 자동 일정이 있으면 true, 대상이 없으면 false입니다.</returns>
    public async Task<bool> MarkIncompleteAsync(int allocationId)
    {     ///// 자동일정의 미완료 동작
        if (allocationId <= 0)
        {
            throw new ArgumentException(
                "배정 결과 ID는 0보다 커야 합니다.",
                nameof(allocationId));
        }

        // 자동배치된 한 구간을 받아옴.
        DailyAllocation? allocation =
            await _dailyAllocationRepository.GetByIdAsync(allocationId);


        if (allocation == null)
        {
            return false;
        }

        EnsureAllocationHasEnded(allocation, DateTime.Now);

        ///// 미완료니까 자동배치 구간의 완료시간을 0, 상태를 미완료로 설정
        allocation.CompletedMinutes = 0;
        allocation.Status = AllocationStatus.Incomplete;


        ///// DB에 그 정보를 넣어줌.
        return await _dailyAllocationRepository
            .UpdateExecutionAndScheduleProgressAsync(
            allocationId,
            allocation.CompletedMinutes,
            allocation.Status,
            null);
    }

    /// <summary>
    /// 자동배치 구간이 실제로 끝난 뒤에만 실행 결과를 기록할 수 있도록 검사합니다.
    /// 날짜만 비교하면 오늘 아직 시작하지 않았거나 진행 중인 구간도 처리될 수 있으므로
    /// 배정 날짜와 종료 시각을 합친 값으로 현재 시각과 비교합니다.
    /// </summary>
    private static void EnsureAllocationHasEnded(
        DailyAllocation allocation,
        DateTime currentTime)
    {
        DateTime allocationEnd = allocation.AllocationDate.Date + allocation.EndTime;
        if (allocationEnd > currentTime)
        {
            throw new InvalidOperationException(
                $"자동 일정이 {allocationEnd:yyyy-MM-dd HH:mm}에 끝난 뒤 결과를 처리할 수 있습니다.");
        }
    }

}
