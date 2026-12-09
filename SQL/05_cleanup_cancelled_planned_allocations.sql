-- 이전 버전에서 취소된 자동 일정에 남은 PLANNED 배정 정리
-- 완료·부분완료·미완료 결과는 삭제하지 않는다.

USE timebudget_db;

SET NAMES utf8mb4;

SELECT COUNT(*) AS cleanup_target_count
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.status = 'CANCELLED'
  AND da.status = 'PLANNED';

START TRANSACTION;

DELETE da
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.status = 'CANCELLED'
  AND da.status = 'PLANNED';

SELECT ROW_COUNT() AS deleted_count;

COMMIT;

SELECT COUNT(*) AS remaining_cancelled_planned_count
FROM daily_allocations AS da
INNER JOIN schedules AS s
    ON s.schedule_id = da.schedule_id
WHERE s.status = 'CANCELLED'
  AND da.status = 'PLANNED';
