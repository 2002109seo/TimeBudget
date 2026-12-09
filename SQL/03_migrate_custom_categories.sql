-- TimeBudget 사용자 정의 카테고리 다중 지원 마이그레이션
-- MySQL 8.0 기준
-- 기존 02_create_tables.sql 구조가 적용된 데이터베이스에서 실행한다.
-- 재실행해도 이미 반영된 인덱스와 제약은 건너뛴다.

USE timebudget_db;

SET NAMES utf8mb4;

-- 여러 CUSTOM 행을 허용하기 위해 기존 UNIQUE(user_id, category_code)를 제거한다.
SET @has_user_code_index =
(
    SELECT COUNT(*)
    FROM information_schema.statistics
    WHERE table_schema = DATABASE()
      AND table_name = 'categories'
      AND index_name = 'uq_categories_user_code'
);
SET @sql = IF
(
    @has_user_code_index > 0,
    'ALTER TABLE categories DROP INDEX uq_categories_user_code',
    'SELECT ''uq_categories_user_code already absent'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

-- 기존 CHECK를 재실행 가능하게 제거한 뒤 새 규칙으로 추가한다.
SET @has_code_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'categories'
      AND constraint_name = 'chk_categories_code'
      AND constraint_type = 'CHECK'
);
SET @sql = IF
(
    @has_code_check > 0,
    'ALTER TABLE categories DROP CHECK chk_categories_code',
    'SELECT ''chk_categories_code already absent'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

SET @has_color_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'categories'
      AND constraint_name = 'chk_categories_color_key'
      AND constraint_type = 'CHECK'
);
SET @sql = IF
(
    @has_color_check > 0,
    'ALTER TABLE categories DROP CHECK chk_categories_color_key',
    'SELECT ''chk_categories_color_key already absent'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

SET @has_type_rules_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'categories'
      AND constraint_name = 'chk_categories_type_rules'
      AND constraint_type = 'CHECK'
);
SET @sql = IF
(
    @has_type_rules_check > 0,
    'ALTER TABLE categories DROP CHECK chk_categories_type_rules',
    'SELECT ''chk_categories_type_rules already absent'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

-- 이전 CHECK가 OTHER만 허용할 수 있으므로 제약을 먼저 제거한 뒤 데이터를 변환한다.
-- 기존 OTHER 행은 일정이 참조할 수 있으므로 삭제하지 않는다.
-- 같은 category_id, 이름, 색상, 활성 상태를 유지하면서 CUSTOM으로 전환한다.
UPDATE categories
SET category_code = 'CUSTOM',
    is_editable = TRUE,
    sort_order = GREATEST(sort_order, 3)
WHERE category_code = 'OTHER';

-- 이미 만들어진 CUSTOM 행도 새 보호 규칙에 맞춘다.
UPDATE categories
SET is_editable = TRUE,
    sort_order = GREATEST(sort_order, 3)
WHERE category_code = 'CUSTOM';

-- 기존 시스템 카테고리를 보호 규칙에 맞춘다.
-- 예전 기본색 그대로인 경우에만 새 기본색으로 바꾸고 사용자가 바꾼 색은 보존한다.
UPDATE categories
SET name = '개인',
    color_key = CASE
        WHEN UPPER(color_key) = '#7E57C2' THEN '#3F6FE0'
        ELSE color_key
    END,
    is_editable = FALSE,
    is_active = TRUE,
    sort_order = 1
WHERE category_code = 'PERSONAL';

UPDATE categories
SET name = '업무',
    color_key = CASE
        WHEN UPPER(color_key) = '#4D73D5' THEN '#2E9D68'
        ELSE color_key
    END,
    is_editable = FALSE,
    is_active = TRUE,
    sort_order = 2
WHERE category_code = 'WORK';

SET @has_code_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'categories'
      AND constraint_name = 'chk_categories_code'
      AND constraint_type = 'CHECK'
);
SET @sql = IF
(
    @has_code_check = 0,
    'ALTER TABLE categories ADD CONSTRAINT chk_categories_code CHECK (category_code IN (''PERSONAL'', ''WORK'', ''CUSTOM''))',
    'SELECT ''chk_categories_code already present'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

SET @has_color_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'categories'
      AND constraint_name = 'chk_categories_color_key'
      AND constraint_type = 'CHECK'
);
SET @sql = IF
(
    @has_color_check = 0,
    'ALTER TABLE categories ADD CONSTRAINT chk_categories_color_key CHECK (color_key REGEXP ''^#[0-9A-Fa-f]{6}$'')',
    'SELECT ''chk_categories_color_key already present'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

SET @has_type_rules_check =
(
    SELECT COUNT(*)
    FROM information_schema.table_constraints
    WHERE constraint_schema = DATABASE()
      AND table_name = 'categories'
      AND constraint_name = 'chk_categories_type_rules'
      AND constraint_type = 'CHECK'
);
SET @sql = IF
(
    @has_type_rules_check = 0,
    'ALTER TABLE categories ADD CONSTRAINT chk_categories_type_rules CHECK (((category_code = ''PERSONAL'' AND name = ''개인'' AND is_editable = FALSE AND is_active = TRUE AND sort_order = 1) OR (category_code = ''WORK'' AND name = ''업무'' AND is_editable = FALSE AND is_active = TRUE AND sort_order = 2) OR (category_code = ''CUSTOM'' AND is_editable = TRUE AND sort_order >= 3)))',
    'SELECT ''chk_categories_type_rules already present'' AS migration_info'
);
PREPARE migration_statement FROM @sql;
EXECUTE migration_statement;
DEALLOCATE PREPARE migration_statement;

-- 마이그레이션 결과 확인
SELECT
    SUM(category_code = 'OTHER') AS remaining_other_count,
    SUM(category_code = 'PERSONAL' AND is_active = FALSE) AS inactive_personal_count,
    SUM(category_code = 'WORK' AND is_active = FALSE) AS inactive_work_count,
    SUM(category_code = 'CUSTOM') AS custom_category_count
FROM categories;

SELECT
    user_id,
    category_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order
FROM categories
ORDER BY user_id, sort_order, category_id;
