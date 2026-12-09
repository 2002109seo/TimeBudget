using TimeBudget.Context;
using TimeBudget.Data;
using TimeBudget.Forms;
using TimeBudget.Repositories;
using TimeBudget.Service;

namespace TimeBudget;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        string? databaseConfigurationMessage;
        (CalendarService? calendarService,
         DailyAllocationService? dailyAllocationService,
         AvailabilityService? availabilityService,
         ScheduleService? scheduleService,
         FixedScheduleService? fixedScheduleService,
         CategoryService? categoryService,
         ScheduleAllocationService? scheduleAllocationService) =
            TryCreateMainServices(out databaseConfigurationMessage);

        MainForm mainForm = new(
            calendarService,
            dailyAllocationService,
            availabilityService,
            scheduleService,
            fixedScheduleService,
            categoryService,
            scheduleAllocationService);

        if (!string.IsNullOrWhiteSpace(databaseConfigurationMessage))
        {
            string message = databaseConfigurationMessage;
            // MainForm의 Shown 이벤트는 오늘 일정 창을 먼저 열므로,
            // DB 설정 안내는 그보다 앞선 Load 시점에 표시합니다.
            mainForm.Load += (_, _) => MessageBox.Show(
                mainForm,
                message,
                "데이터베이스 설정 확인",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        Application.Run(mainForm);
    }

    /// <summary>
    /// DB 설정이 준비된 실행 환경에서는 MainForm에 필요한 Service를 한 번에 조립합니다.
    /// 같은 Repository 객체를 여러 Service가 함께 사용해 중복 생성을 줄입니다.
    /// 화면 시안만 확인하는 환경에 설정 파일이 없으면 기존 빈 화면으로 계속 실행합니다.
    /// </summary>
    private static (
        CalendarService? CalendarService,
        DailyAllocationService? DailyAllocationService,
        AvailabilityService? AvailabilityService,
        ScheduleService? ScheduleService,
        FixedScheduleService? FixedScheduleService,
        CategoryService? CategoryService,
        ScheduleAllocationService? ScheduleAllocationService)
        TryCreateMainServices(out string? databaseConfigurationMessage)
    {
        databaseConfigurationMessage = null;

        try
        {
            MySqlConnectionFactory connectionFactory = new();
            LocalUserContext currentUserContext = new();

            DailyAllocationRepository dailyAllocationRepository =
                new(connectionFactory, currentUserContext);
            FixedScheduleRepository fixedScheduleRepository =
                new(connectionFactory, currentUserContext);
            ScheduleRepository scheduleRepository =
                new(connectionFactory, currentUserContext);
            CategoryRepository categoryRepository =
                new(connectionFactory, currentUserContext);
            PlannerSettingsRepository plannerSettingsRepository =
                new(connectionFactory, currentUserContext);
            ExcludedDateRepository excludedDateRepository =
                new(connectionFactory, currentUserContext);

            CalendarService calendarService = new(
                dailyAllocationRepository,
                fixedScheduleRepository,
                scheduleRepository,
                categoryRepository,
                plannerSettingsRepository,
                excludedDateRepository);
            DailyAllocationService dailyAllocationService = new(
                dailyAllocationRepository,
                scheduleRepository);
            AvailabilityService availabilityService = new(
                plannerSettingsRepository,
                excludedDateRepository);
            ScheduleService scheduleService = new(
                scheduleRepository,
                categoryRepository);
            FixedScheduleService fixedScheduleService = new(
                fixedScheduleRepository,
                categoryRepository);
            CategoryService categoryService = new(categoryRepository);
            ScheduleAllocationService scheduleAllocationService = new(
                scheduleRepository,
                dailyAllocationRepository,
                fixedScheduleRepository,
                plannerSettingsRepository,
                excludedDateRepository,
                categoryRepository,
                new ScheduleAllocationCalculator());

            return (
                calendarService,
                dailyAllocationService,
                availabilityService,
                scheduleService,
                fixedScheduleService,
                categoryService,
                scheduleAllocationService);
        }
        catch (DatabaseConfigurationException exception)
        {
            databaseConfigurationMessage =
                "DB 설정을 사용할 수 없어 데이터베이스 기능을 끈 상태로 실행합니다." +
                Environment.NewLine +
                Environment.NewLine +
                exception.Message;
        }
        catch (ArgumentException)
        {
            // MySQL Connector가 새 형식 오류를 추가하더라도 실제 연결 문자열은
            // 메시지에 포함하지 않고 안전한 공통 안내만 표시합니다.
            databaseConfigurationMessage =
                "DB 연결 문자열 형식이 올바르지 않아 데이터베이스 기능을 끈 상태로 실행합니다." +
                Environment.NewLine +
                Environment.NewLine +
                MySqlConnectionFactory.GetConfigurationGuide();
        }

        return (null, null, null, null, null, null, null);
    }
}
