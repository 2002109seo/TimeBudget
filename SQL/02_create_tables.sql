-- TimeBudget 시간대 기반 핵심 테이블 생성
-- MySQL 8.0 기준
-- 실행 전 01_create_database.sql을 먼저 실행한다.
-- 이 파일은 신규 데이터베이스의 초기 스키마용이다.
-- 이전 구조의 테이블이 이미 존재하면 별도 마이그레이션이 필요하다.

USE timebudget_db;

SET NAMES utf8mb4;


-- ============================================================
-- 1. 사용자 기반
-- ============================================================
-- MVP에서는 ID 1의 로컬 사용자만 사용한다.
-- 회원가입 기능을 추가하면 MEMBER 사용자를 생성하고 같은 구조를 그대로 사용한다.
CREATE TABLE IF NOT EXISTS users
(
    user_id        INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    login_id       VARCHAR(50) NOT NULL,
    password_hash  VARCHAR(255) NULL,
    display_name   VARCHAR(50) NOT NULL,
    account_type   ENUM('LOCAL', 'MEMBER') NOT NULL DEFAULT 'MEMBER',
    status         ENUM('ACTIVE', 'INACTIVE') NOT NULL DEFAULT 'ACTIVE',
    created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                   ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT uq_users_login_id
        UNIQUE (login_id),
    CONSTRAINT chk_users_login_id
        CHECK (CHAR_LENGTH(TRIM(login_id)) > 0),
    CONSTRAINT chk_users_display_name
        CHECK (CHAR_LENGTH(TRIM(display_name)) > 0),
    CONSTRAINT chk_users_member_password
        CHECK (account_type = 'LOCAL' OR password_hash IS NOT NULL),

    INDEX idx_users_status (status)
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

-- 로그인 UI가 없는 MVP에서 사용할 기본 사용자
INSERT IGNORE INTO users
(
    user_id,
    login_id,
    password_hash,
    display_name,
    account_type,
    status
)
VALUES
(
    1,
    'LOCAL_USER',
    NULL,
    '로컬 사용자',
    'LOCAL',
    'ACTIVE'
);


-- ============================================================
-- 2. 사용자별 일정 카테고리
-- ============================================================
-- 개인과 업무는 삭제할 수 없는 시스템 카테고리다.
-- CUSTOM은 사용자가 이름과 색상을 정해 여러 개 만들 수 있다.
CREATE TABLE IF NOT EXISTS categories
(
    category_id    INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    user_id        INT UNSIGNED NOT NULL DEFAULT 1,
    category_code  VARCHAR(20) NOT NULL,
    name           VARCHAR(30) NOT NULL,
    color_key      VARCHAR(7) NOT NULL
                   COMMENT '#RRGGBB 형식',
    is_editable    BOOLEAN NOT NULL DEFAULT FALSE,
    is_active      BOOLEAN NOT NULL DEFAULT TRUE,
    sort_order     TINYINT UNSIGNED NOT NULL,
    created_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                   ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_categories_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT uq_categories_user_name
        UNIQUE (user_id, name),
    CONSTRAINT uq_categories_id_user
        UNIQUE (category_id, user_id),
    CONSTRAINT chk_categories_code
        CHECK (category_code IN ('PERSONAL', 'WORK', 'CUSTOM')),
    CONSTRAINT chk_categories_name
        CHECK (CHAR_LENGTH(TRIM(name)) > 0),
    CONSTRAINT chk_categories_color_key
        CHECK
        (
            color_key REGEXP '^#[0-9A-Fa-f]{6}$'
        ),
    CONSTRAINT chk_categories_sort_order
        CHECK (sort_order > 0),
    CONSTRAINT chk_categories_type_rules
        CHECK
        (
            (
                category_code = 'PERSONAL'
                AND name = '개인'
                AND is_editable = FALSE
                AND is_active = TRUE
                AND sort_order = 1
            )
            OR
            (
                category_code = 'WORK'
                AND name = '업무'
                AND is_editable = FALSE
                AND is_active = TRUE
                AND sort_order = 2
            )
            OR
            (
                category_code = 'CUSTOM'
                AND is_editable = TRUE
                AND sort_order >= 3
            )
        ),

    INDEX idx_categories_user_active_sort (user_id, is_active, sort_order)
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

-- 기본 카테고리
-- PERSONAL, WORK는 이름 수정과 삭제가 불가능하다.
-- 기타는 최초 제공되는 사용자 정의 카테고리이며 추가·비활성화할 수 있다.
INSERT IGNORE INTO categories
(
    category_id,
    user_id,
    category_code,
    name,
    color_key,
    is_editable,
    is_active,
    sort_order
)
VALUES
    (1, 1, 'PERSONAL', '개인', '#3F6FE0', FALSE, TRUE, 1),
    (2, 1, 'WORK',     '업무', '#2E9D68', FALSE, TRUE, 2),
    (3, 1, 'CUSTOM',   '기타', '#239468', TRUE,  TRUE, 3);


-- ============================================================
-- 3. 자동배치 대상 작업
-- ============================================================
-- 사용자가 전체 작업량과 마감일을 입력한다.
-- 실제 시작·종료 시각은 ScheduleService가 계산한다.
CREATE TABLE IF NOT EXISTS schedules
(
    schedule_id        INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    user_id            INT UNSIGNED NOT NULL DEFAULT 1,
    category_id        INT UNSIGNED NOT NULL,
    title              VARCHAR(100) NOT NULL,
    memo               TEXT NULL,
    start_date         DATE NOT NULL,
    deadline           DATE NOT NULL,
    priority           TINYINT UNSIGNED NOT NULL DEFAULT 2
                       COMMENT '1: 낮음, 2: 보통, 3: 높음',
    estimated_minutes  INT UNSIGNED NOT NULL,
    completed_minutes  INT UNSIGNED NOT NULL DEFAULT 0,
    allow_weekday      BOOLEAN NOT NULL DEFAULT TRUE,
    allow_weekend      BOOLEAN NOT NULL DEFAULT FALSE,
    status             ENUM('ACTIVE', 'COMPLETED', 'CANCELLED')
                       NOT NULL DEFAULT 'ACTIVE',
    created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                       ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_schedules_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_schedules_category
        FOREIGN KEY (category_id, user_id)
        REFERENCES categories (category_id, user_id)
        ON UPDATE RESTRICT
        ON DELETE RESTRICT,
    CONSTRAINT chk_schedules_title
        CHECK (CHAR_LENGTH(TRIM(title)) > 0),
    CONSTRAINT chk_schedules_date
        CHECK (deadline >= start_date),
    CONSTRAINT chk_schedules_priority
        CHECK (priority BETWEEN 1 AND 3),
    CONSTRAINT chk_schedules_estimated_minutes
        CHECK (estimated_minutes > 0),
    CONSTRAINT chk_schedules_completed_minutes
        CHECK (completed_minutes <= estimated_minutes),
    CONSTRAINT chk_schedules_allowed_day
        CHECK (allow_weekday = TRUE OR allow_weekend = TRUE),

    INDEX idx_schedules_user_category (user_id, category_id),
    INDEX idx_schedules_user_deadline (user_id, deadline),
    INDEX idx_schedules_status (status),
    INDEX idx_schedules_priority (priority)
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- ============================================================
-- 4. 고정 일정
-- ============================================================
-- 병원, 수업, 회의, 약속처럼 자동으로 이동할 수 없는 일정이다.
-- 가용시간과 겹치는 부분은 자동배치 가능한 시간에서 제외한다.
CREATE TABLE IF NOT EXISTS fixed_schedules
(
    fixed_schedule_id  INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    user_id            INT UNSIGNED NOT NULL DEFAULT 1,
    category_id        INT UNSIGNED NOT NULL,
    title              VARCHAR(100) NOT NULL,
    memo               TEXT NULL,
    fixed_date         DATE NOT NULL,
    start_time         TIME NOT NULL,
    end_time           TIME NOT NULL,
    status             ENUM('ACTIVE', 'CANCELLED')
                       NOT NULL DEFAULT 'ACTIVE',
    created_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at         DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                       ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_fixed_schedules_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT fk_fixed_schedules_category
        FOREIGN KEY (category_id, user_id)
        REFERENCES categories (category_id, user_id)
        ON UPDATE RESTRICT
        ON DELETE RESTRICT,
    CONSTRAINT chk_fixed_schedules_title
        CHECK (CHAR_LENGTH(TRIM(title)) > 0),
    CONSTRAINT chk_fixed_schedules_time
        CHECK (end_time > start_time),
    CONSTRAINT chk_fixed_schedules_minute_precision
        CHECK (SECOND(start_time) = 0 AND SECOND(end_time) = 0),

    INDEX idx_fixed_schedules_user_category (user_id, category_id),
    INDEX idx_fixed_schedules_user_date_time (user_id, fixed_date, start_time),
    INDEX idx_fixed_schedules_status (status)
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- ============================================================
-- 5. 시간대별 자동배치 결과
-- ============================================================
-- 같은 작업이 한 날짜에 여러 시간 구간으로 나뉘는 것을 허용한다.
-- 예: 17:00~19:00 작업, 19:00~21:00 고정 일정, 21:00~22:00 작업
CREATE TABLE IF NOT EXISTS daily_allocations
(
    allocation_id       INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    schedule_id         INT UNSIGNED NOT NULL,
    allocation_date     DATE NOT NULL,
    start_time          TIME NOT NULL,
    end_time            TIME NOT NULL,
    allocated_minutes   SMALLINT UNSIGNED NOT NULL,
    completed_minutes   SMALLINT UNSIGNED NOT NULL DEFAULT 0,
    status              ENUM('PLANNED', 'PARTIAL', 'COMPLETED', 'INCOMPLETE')
                        NOT NULL DEFAULT 'PLANNED',
    execution_memo      VARCHAR(500) NULL,
    created_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at          DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                        ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_daily_allocations_schedule
        FOREIGN KEY (schedule_id)
        REFERENCES schedules (schedule_id)
        ON DELETE CASCADE,
    CONSTRAINT chk_daily_allocations_time
        CHECK (end_time > start_time),
    CONSTRAINT chk_daily_allocations_minute_precision
        CHECK (SECOND(start_time) = 0 AND SECOND(end_time) = 0),
    CONSTRAINT chk_daily_allocations_allocated_minutes
        CHECK (allocated_minutes > 0),
    CONSTRAINT chk_daily_allocations_duration
        CHECK
        (
            allocated_minutes =
            TIME_TO_SEC(TIMEDIFF(end_time, start_time)) / 60
        ),
    CONSTRAINT chk_daily_allocations_completed_minutes
        CHECK (completed_minutes <= allocated_minutes),

    CONSTRAINT uq_daily_allocations_schedule_date_time
        UNIQUE (schedule_id, allocation_date, start_time),

    INDEX idx_daily_allocations_date_time (allocation_date, start_time),
    INDEX idx_daily_allocations_schedule_date (schedule_id, allocation_date),
    INDEX idx_daily_allocations_status (status)
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- ============================================================
-- 6. 사용자별 가용시간 설정
-- ============================================================
-- 사용자마다 한 행을 사용한다. MVP에서는 로컬 사용자 ID 1의 행만 사용한다.
-- 하루 총 가용시간은 시작 시각과 종료 시각의 차이로 계산한다.
CREATE TABLE IF NOT EXISTS planner_settings
(
    user_id                  INT UNSIGNED PRIMARY KEY,
    weekday_enabled          BOOLEAN NOT NULL DEFAULT TRUE,
    weekday_start_time       TIME NOT NULL DEFAULT '19:00:00',
    weekday_end_time         TIME NOT NULL DEFAULT '22:00:00',
    weekend_enabled          BOOLEAN NOT NULL DEFAULT FALSE,
    weekend_start_time       TIME NOT NULL DEFAULT '10:00:00',
    weekend_end_time         TIME NOT NULL DEFAULT '18:00:00',
    allocation_unit_minutes  SMALLINT UNSIGNED NOT NULL DEFAULT 30,
    updated_at               DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                             ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_planner_settings_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_planner_settings_weekday_time
        CHECK
        (
            weekday_enabled = FALSE
            OR weekday_end_time > weekday_start_time
        ),
    CONSTRAINT chk_planner_settings_weekend_time
        CHECK
        (
            weekend_enabled = FALSE
            OR weekend_end_time > weekend_start_time
        ),
    CONSTRAINT chk_planner_settings_minute_precision
        CHECK
        (
            SECOND(weekday_start_time) = 0
            AND SECOND(weekday_end_time) = 0
            AND SECOND(weekend_start_time) = 0
            AND SECOND(weekend_end_time) = 0
        ),
    CONSTRAINT chk_planner_settings_half_hour
        CHECK
        (
            MINUTE(weekday_start_time) IN (0, 30)
            AND MINUTE(weekday_end_time) IN (0, 30)
            AND MINUTE(weekend_start_time) IN (0, 30)
            AND MINUTE(weekend_end_time) IN (0, 30)
        ),
    CONSTRAINT chk_planner_settings_unit
        CHECK
        (
            allocation_unit_minutes > 0
            AND allocation_unit_minutes <= 1440
        )
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

-- 최초 실행 기본값
-- 평일 19:00~22:00 사용, 주말 사용 안 함, 배정 단위 30분
INSERT IGNORE INTO planner_settings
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
    1,
    TRUE,
    '19:00:00',
    '22:00:00',
    FALSE,
    '10:00:00',
    '18:00:00',
    30
);


-- ============================================================
-- 7. 후순위 UI·알림 기능용 사용자 환경설정
-- ============================================================
-- MVP에서는 기본값만 사용한다. 테마, 폰트와 실행 중 알림 UI는 나중에 연결한다.
CREATE TABLE IF NOT EXISTS user_preferences
(
    user_id                        INT UNSIGNED PRIMARY KEY,
    theme                          ENUM('LIGHT', 'DARK')
                                   NOT NULL DEFAULT 'LIGHT',
    font_size                      ENUM('SMALL', 'MEDIUM', 'LARGE')
                                   NOT NULL DEFAULT 'MEDIUM',
    show_startup_summary           BOOLEAN NOT NULL DEFAULT TRUE,
    upcoming_notification_enabled  BOOLEAN NOT NULL DEFAULT FALSE,
    notification_lead_minutes      SMALLINT UNSIGNED NOT NULL DEFAULT 30,
    updated_at                     DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
                                   ON UPDATE CURRENT_TIMESTAMP,

    CONSTRAINT fk_user_preferences_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT chk_user_preferences_notification_lead
        CHECK
        (
            notification_lead_minutes > 0
            AND notification_lead_minutes <= 1440
        )
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;

INSERT IGNORE INTO user_preferences
(
    user_id,
    theme,
    font_size,
    show_startup_summary,
    upcoming_notification_enabled,
    notification_lead_minutes
)
VALUES
(
    1,
    'LIGHT',
    'MEDIUM',
    TRUE,
    FALSE,
    30
);


-- ============================================================
-- 8. 사용자별 자동 작업 제외 날짜
-- ============================================================
-- 제외 날짜에는 자동 작업을 배치하지 않는다.
-- 고정 일정은 제외 날짜에도 등록하고 표시할 수 있다.
CREATE TABLE IF NOT EXISTS excluded_dates
(
    excluded_date_id  INT UNSIGNED AUTO_INCREMENT PRIMARY KEY,
    user_id           INT UNSIGNED NOT NULL DEFAULT 1,
    excluded_date     DATE NOT NULL,
    reason            VARCHAR(200) NULL,
    created_at        DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_excluded_dates_user
        FOREIGN KEY (user_id)
        REFERENCES users (user_id)
        ON DELETE RESTRICT,
    CONSTRAINT uq_excluded_dates_user_date
        UNIQUE (user_id, excluded_date),

    INDEX idx_excluded_dates_user (user_id)
)
ENGINE = InnoDB
DEFAULT CHARACTER SET = utf8mb4
COLLATE = utf8mb4_0900_ai_ci;


-- 생성 확인
SHOW TABLES;

SELECT
    user_id,
    category_id,
    category_code,
    name,
    is_editable,
    sort_order
FROM categories
ORDER BY user_id, sort_order;
