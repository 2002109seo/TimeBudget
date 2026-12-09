# 📅 TimeBudget — 가용시간 기반 자동 일정 배치 프로그램

<p align="center">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&logo=csharp&logoColor=white"/>
  <img src="https://img.shields.io/badge/WinForms-5C2D91?style=flat&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/.NET%208-512BD4?style=flat&logo=dotnet&logoColor=white"/>
  <img src="https://img.shields.io/badge/MySQL-4479A1?style=flat&logo=mysql&logoColor=white"/>
  <img src="https://img.shields.io/badge/GitHub-181717?style=flat&logo=github&logoColor=white"/>
</p>

<p align="center">
  C# WinForms + MySQL 기반 시간 관리 프로그램<br/>
  자동 일정과 고정 일정을 함께 관리하고, 평일·주말 가용시간에 맞춰 일정을 자동으로 배치합니다.
</p>

---

## 📌 프로젝트 개요

사용자가 등록한 **자동 일정**(마감일과 소요 시간만 정하면 프로그램이 시간을 배정하는 일정)과 **고정 일정**(시작·종료 시각이 정해진 일정)을 한 곳에서 관리하는 프로그램입니다.

평일·주말 가용시간, 제외 날짜, 고정 일정을 고려해 남은 시간에 자동 일정을 배치하고, 마감일과 우선순위를 반영해 배치 순서를 정합니다. 완료·부분완료·미완료 상태를 기록하고 달력으로 일정을 확인할 수 있습니다.

화면(Form) → Service → Repository → MySQL 의 계층 구조로 설계하여, 화면은 SQL이나 Repository를 직접 호출하지 않고 Service를 통해서만 기능을 사용합니다.

---

## ⚙️ 주요 기능

### 일정 관리 Service (담당 파트)

| 기능 | 설명 |
|------|------|
| **자동·고정 일정 조회** | 등록된 자동 일정과 고정 일정 목록 조회 |
| **일정 추가** | 자동 일정(마감일·소요 시간·우선순위)과 고정 일정(날짜·시작·종료 시각) 등록 |
| **일정 수정** | 선택한 일정의 내용 수정 |
| **일정 취소** | 자동 일정 취소 시 실행 결과 없는 `PLANNED` 배정만 지우고 완료·부분완료·미완료 기록은 보존 |
| **입력 검증 결과 처리** | 마감일이 과거인 신규 자동 일정 차단 등 입력 조건 검사 후 결과를 화면에 전달 |
| **카테고리 연결** | 일정과 카테고리(기본·사용자 정의)를 연결 |

### 그 외 기능

| 기능 | 설명 |
|------|------|
| **자동 배치** | 가용시간·제외 날짜·고정 일정을 고려한 자동 배치 미리보기와 저장 |
| **가용시간 설정** | 평일·주말 가용시간(30분 단위)과 제외 날짜 관리 |
| **달력** | 월간 달력, 선택 날짜 상세 일정, 오늘 일정 요약 |
| **카테고리** | 사용자 정의 카테고리 추가·비활성화, 색상 저장 |
| **완료 기록** | 자동 일정의 완료 시간 입력과 완료 상태 반영 |
| **마감 경고** | 빈 일정 및 마감 위험 일정 표시 |

---

## 🔄 시스템 구조

```
[Form (화면)] ──Model/DTO──▶ [Service (업무 규칙)] ──▶ [Repository (SQL)] ──▶ [MySQL]
      ▲                              │
      └──────── 결과 / 메시지 ───────┘
```

| 계층 | 역할 |
|------|------|
| **Form** | 사용자 입력을 받고 결과를 표시. 입력값을 Model/DTO에 담아 Service로 전달 |
| **Service** | 조건 검사, 필요한 계산, 여러 Repository 호출 순서 관리, 성공·실패 결과 반환 |
| **Repository** | SQL 실행, DB 데이터를 Model로 변환 |
| **DB** | MySQL (`SQL/` 폴더의 스크립트로 생성) |

### 일정 등록 흐름 (담당 파트)

> **자동 일정** : ScheduleAddForm → `CreateScheduleRequest` → **ScheduleService** (마감일·소요 시간 검증, 카테고리 연결) → ScheduleRepository → MySQL

> **고정 일정** : ScheduleAddForm → `CreateFixedScheduleRequest` → **FixedScheduleService** (시각·입력 검증, 카테고리 연결) → FixedScheduleRepository → MySQL

---

## 🎬 시연 영상

[![시연 영상](https://img.youtube.com/vi/sP5bVkakS0E/0.jpg)](https://youtu.be/sP5bVkakS0E)

> 클릭하면 영상으로 이동합니다.

---

## 🗄️ DB 구조

`SQL/` 폴더의 스크립트로 생성합니다.

| 파일 | 내용 |
|------|------|
| `01_create_database.sql` | DB 생성 |
| `02_create_tables.sql` | 신규 DB 테이블 생성 |
| `03_migrate_custom_categories.sql` | 사용자 정의 카테고리 구조로 변경 |
| `04_enforce_availability_half_hour.sql` | 가용시간 30분 단위 제약 |
| `05_cleanup_cancelled_planned_allocations.sql` | 취소 일정에 남은 예정 배정 정리 |

---

## 📁 프로젝트 구조

```
TimeBudget/
├── SQL/                         # DB 생성 · 마이그레이션 스크립트
├── TimeBudget.sln
└── TimeBudget/
    ├── Forms/                   # 화면 (메인, 일정 추가, 가용시간, 오늘 일정 등)
    ├── Ui/                      # 화면 공통 UI
    ├── Service/
    │   ├── ScheduleService.cs        # ★ 자동 일정 조회·추가·수정·취소 (담당)
    │   ├── FixedScheduleService.cs   # ★ 고정 일정 조회·추가·수정·취소 (담당)
    │   ├── ScheduleAllocationService.cs · ScheduleAllocationCalculator.cs
    │   ├── CalendarService.cs · AvailabilityService.cs · CategoryService.cs
    │   └── DailyAllocationService.cs · UserPreferenceService.cs · KoreanHolidayProvider.cs
    ├── Repositories/            # MySQL 접근
    ├── Models/ · Dtos/          # 데이터 모델 · 요청/응답 DTO
    ├── Data/                    # MySQL 연결
    └── dbsettings.example.json  # DB 연결 설정 예시
```

---

## 🛠️ 기술 스택

| 분류 | 기술 |
|------|------|
| **언어** | C# |
| **UI** | Windows Forms |
| **프레임워크** | .NET 8 (Windows) |
| **데이터베이스** | MySQL |
| **구조** | Form → Service → Repository 계층 구조 |
| **협업** | Git, GitHub (브랜치 · PR) |
| **IDE** | Visual Studio 2022 |

---

## 🔧 환경 설정

실제 연결 문자열은 저장소에 넣지 않습니다. `TimeBudget/dbsettings.example.json`을 참고해 아래 중 하나로 설정합니다.

1. `TIMEBUDGET_DB_CONNECTION_STRING` 환경 변수
2. `TIMEBUDGET_DBSETTINGS_PATH` 환경 변수가 가리키는 JSON 파일
3. `%LocalAppData%\TimeBudget\dbsettings.json`

```powershell
dotnet run --project .\TimeBudget\TimeBudget.csproj
```

---

## 👥 팀 구성 (5팀)

| 이름 | 역할 | 담당 |
|------|------|------|
| 이성민 | 팀장 | 계층형 프로젝트 구조 설계, DB 설계 및 연결 기반 구현, Repository: 고정일정 · 가용시간 · 제외날짜, Service: 일정 완료 · 미완료 · 부분완료 처리, MainForm: 홈 화면 구성 · 데이터 갱신 |
| 천은상 | 부팀장 | Repository: 카테고리 · 자동계산 · 자동일정, Service: 캘린더 데이터 조회, Form: 가용시간 · 제외날짜, 담당 Form → Service → Repository 연결, GitHub 협업 · 관리 |
| 우지훈 | 팀원 | 자동배치 계산 알고리즘 설계 · 구현, 계산기-서비스-DTO를 연결한 미리보기 및 저장 흐름 구현, 자동배치 결과 표시 및 홈 · 캘린더 화면 갱신 연동 |
| **장서진** | **팀원** | **Service: 고정일정 · 자동일정 — 자동·고정 일정 조회, 일정 추가·수정·취소, 입력 검증 결과 처리, 카테고리 연결** |
| 김채연 | 팀원 | 카테고리 색상 · 활성 상태 관리, 오늘 일정 팝업, 빈 일정 및 마감 경고 표시 |
