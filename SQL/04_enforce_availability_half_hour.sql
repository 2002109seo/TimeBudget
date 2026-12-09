-- TimeBudget 가용시간 30분 단위 제약 추가
-- MySQL 8.0 기준
-- 기존 timebudget_db에 02_create_tables.sql을 적용한 환경에서 한 번 실행한다.

USE timebudget_db;

SET NAMES utf8mb4;

-- 기존 값이 :00 또는 :30이 아니면 아래 ALTER가 실패하며 데이터는 바꾸지 않는다.
-- 먼저 조회 결과가 0건인지 확인하면 어떤 행을 정리해야 하는지 알 수 있다.
SELECT
    user_id,
    weekday_start_time,
    weekday_end_time,
    weekend_start_time,
    weekend_end_time
FROM planner_settings
WHERE MINUTE(weekday_start_time) NOT IN (0, 30)
   OR MINUTE(weekday_end_time) NOT IN (0, 30)
   OR MINUTE(weekend_start_time) NOT IN (0, 30)
   OR MINUTE(weekend_end_time) NOT IN (0, 30);

SET @has_half_hour_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'planner_settings'
      AND constraint_name = 'chk_planner_settings_half_hour'
      AND constraint_type = 'CHECK'
);

SET @sql = IF
(
    @has_half_hour_check = 0,
    'ALTER TABLE planner_settings ADD CONSTRAINT chk_planner_settings_half_hour CHECK (MINUTE(weekday_start_time) IN (0, 30) AND MINUTE(weekday_end_time) IN (0, 30) AND MINUTE(weekend_start_time) IN (0, 30) AND MINUTE(weekend_end_time) IN (0, 30))',
    'SELECT ''chk_planner_settings_half_hour already present'' AS migration_info'
);

PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

SELECT
    constraint_name,
    enforced
FROM information_schema.table_constraints
WHERE constraint_schema = DATABASE()
  AND table_name = 'planner_settings'
  AND constraint_name = 'chk_planner_settings_half_hour';
