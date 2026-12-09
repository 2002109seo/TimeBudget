using System.Collections.Concurrent;
using System.Globalization;

namespace TimeBudget.Service;

/// <summary>
/// 한국의 법정 공휴일과 대체공휴일 명칭을 계산합니다.
/// 외부 API 없이 양력·음력 공휴일을 표시하며, 선거일과 임시공휴일은 확정 목록으로 보완합니다.
/// </summary>
public static class KoreanHolidayProvider
{
    private static readonly KoreanLunisolarCalendar LunarCalendar = new();
    private static readonly ConcurrentDictionary<int, IReadOnlyDictionary<DateTime, string>>
        HolidaysByYear = new();

    private static readonly IReadOnlyDictionary<DateTime, string> AnnouncedSpecialHolidays =
        new Dictionary<DateTime, string>
        {
            [new DateTime(2020, 4, 15)] = "제21대 국회의원 선거",
            [new DateTime(2020, 8, 17)] = "임시공휴일",
            [new DateTime(2022, 3, 9)] = "제20대 대통령 선거",
            [new DateTime(2022, 6, 1)] = "제8회 전국동시지방선거",
            [new DateTime(2023, 10, 2)] = "임시공휴일",
            [new DateTime(2024, 4, 10)] = "제22대 국회의원 선거",
            [new DateTime(2024, 10, 1)] = "국군의 날 임시공휴일",
            [new DateTime(2025, 1, 27)] = "임시공휴일",
            [new DateTime(2025, 6, 3)] = "제21대 대통령 선거",
            [new DateTime(2026, 6, 3)] = "제9회 전국동시지방선거"
        };

    /// <summary>해당 날짜가 공휴일이면 표시할 명칭을, 아니면 null을 반환합니다.</summary>
    public static string? GetHolidayName(DateTime date)
    {
        IReadOnlyDictionary<DateTime, string> holidays =
            HolidaysByYear.GetOrAdd(date.Year, BuildHolidays);
        return holidays.TryGetValue(date.Date, out string? name) ? name : null;
    }

    private static IReadOnlyDictionary<DateTime, string> BuildHolidays(int year)
    {
        Dictionary<DateTime, List<string>> baseHolidays = new();
        AddHoliday(baseHolidays, new DateTime(year, 1, 1), "신정");
        AddHoliday(baseHolidays, new DateTime(year, 3, 1), "삼일절");
        AddHoliday(baseHolidays, new DateTime(year, 5, 5), "어린이날");
        AddHoliday(baseHolidays, new DateTime(year, 6, 6), "현충일");
        AddHoliday(baseHolidays, new DateTime(year, 8, 15), "광복절");
        AddHoliday(baseHolidays, new DateTime(year, 10, 3), "개천절");
        AddHoliday(baseHolidays, new DateTime(year, 10, 9), "한글날");
        AddHoliday(baseHolidays, new DateTime(year, 12, 25), "기독탄신일");

        // 2026년 법 개정으로 제헌절과 노동절이 법정 공휴일에 추가되었습니다.
        if (year >= 2026)
        {
            AddHoliday(baseHolidays, new DateTime(year, 5, 1), "노동절");
            AddHoliday(baseHolidays, new DateTime(year, 7, 17), "제헌절");
        }

        DateTime[] seollalDays = Array.Empty<DateTime>();
        DateTime[] chuseokDays = Array.Empty<DateTime>();
        DateTime? buddhasBirthday = null;
        if (TryConvertRegularLunarDate(year, 1, 1, out DateTime seollal))
        {
            seollalDays = new[] { seollal.AddDays(-1), seollal, seollal.AddDays(1) };
            AddHoliday(baseHolidays, seollalDays[0], "설날 연휴");
            AddHoliday(baseHolidays, seollalDays[1], "설날");
            AddHoliday(baseHolidays, seollalDays[2], "설날 연휴");
        }

        if (TryConvertRegularLunarDate(year, 4, 8, out DateTime buddhaDate))
        {
            buddhasBirthday = buddhaDate;
            AddHoliday(baseHolidays, buddhaDate, "부처님오신날");
        }

        if (TryConvertRegularLunarDate(year, 8, 15, out DateTime chuseok))
        {
            chuseokDays = new[] { chuseok.AddDays(-1), chuseok, chuseok.AddDays(1) };
            AddHoliday(baseHolidays, chuseokDays[0], "추석 연휴");
            AddHoliday(baseHolidays, chuseokDays[1], "추석");
            AddHoliday(baseHolidays, chuseokDays[2], "추석 연휴");
        }

        foreach ((DateTime date, string name) in AnnouncedSpecialHolidays)
        {
            if (date.Year == year)
            {
                AddHoliday(baseHolidays, date, name);
            }
        }

        Dictionary<DateTime, List<string>> holidays = baseHolidays.ToDictionary(
            pair => pair.Key,
            pair => new List<string>(pair.Value));

        AddGroupSubstituteHoliday(holidays, baseHolidays, seollalDays, "설날");
        AddGroupSubstituteHoliday(holidays, baseHolidays, chuseokDays, "추석");
        AddSingleSubstituteHoliday(
            holidays,
            baseHolidays,
            new DateTime(year, 5, 5),
            "어린이날",
            appliesFromYear: 2014);

        if (year >= 2021)
        {
            AddSingleSubstituteHoliday(holidays, baseHolidays, new DateTime(year, 3, 1), "삼일절", 2021);
            AddSingleSubstituteHoliday(holidays, baseHolidays, new DateTime(year, 8, 15), "광복절", 2021);
            AddSingleSubstituteHoliday(holidays, baseHolidays, new DateTime(year, 10, 3), "개천절", 2021);
            AddSingleSubstituteHoliday(holidays, baseHolidays, new DateTime(year, 10, 9), "한글날", 2021);
        }

        if (year >= 2023 && buddhasBirthday.HasValue)
        {
            AddSingleSubstituteHoliday(
                holidays,
                baseHolidays,
                buddhasBirthday.Value,
                "부처님오신날",
                2023);
            AddSingleSubstituteHoliday(
                holidays,
                baseHolidays,
                new DateTime(year, 12, 25),
                "기독탄신일",
                2023);
        }

        if (year >= 2026)
        {
            AddSingleSubstituteHoliday(holidays, baseHolidays, new DateTime(year, 5, 1), "노동절", 2026);
            AddSingleSubstituteHoliday(holidays, baseHolidays, new DateTime(year, 7, 17), "제헌절", 2026);
        }

        return holidays.ToDictionary(
            pair => pair.Key,
            pair => string.Join(" · ", pair.Value.Distinct(StringComparer.Ordinal)));
    }

    private static void AddGroupSubstituteHoliday(
        Dictionary<DateTime, List<string>> holidays,
        IReadOnlyDictionary<DateTime, List<string>> baseHolidays,
        IReadOnlyList<DateTime> groupDates,
        string name)
    {
        if (groupDates.Count == 0)
        {
            return;
        }

        bool needsSubstitute = groupDates.Any(date =>
            date.DayOfWeek == DayOfWeek.Sunday
            || baseHolidays.TryGetValue(date, out List<string>? names) && names.Count > 1);
        if (!needsSubstitute)
        {
            return;
        }

        DateTime substituteDate = FindNextNonHoliday(groupDates.Max(), holidays);
        AddHoliday(holidays, substituteDate, $"대체공휴일({name})");
    }

    private static void AddSingleSubstituteHoliday(
        Dictionary<DateTime, List<string>> holidays,
        IReadOnlyDictionary<DateTime, List<string>> baseHolidays,
        DateTime holidayDate,
        string name,
        int appliesFromYear)
    {
        if (holidayDate.Year < appliesFromYear)
        {
            return;
        }

        bool overlapsAnotherHoliday =
            baseHolidays.TryGetValue(holidayDate, out List<string>? names) && names.Count > 1;
        bool overlapsWeekend = holidayDate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
        if (!overlapsWeekend && !overlapsAnotherHoliday)
        {
            return;
        }

        DateTime substituteDate = FindNextNonHoliday(holidayDate, holidays);
        AddHoliday(holidays, substituteDate, $"대체공휴일({name})");
    }

    private static DateTime FindNextNonHoliday(
        DateTime holidayDate,
        IReadOnlyDictionary<DateTime, List<string>> holidays)
    {
        DateTime candidate = holidayDate.Date.AddDays(1);
        while (candidate.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday
               || holidays.ContainsKey(candidate))
        {
            candidate = candidate.AddDays(1);
        }

        return candidate;
    }

    private static bool TryConvertRegularLunarDate(
        int lunarYear,
        int lunarMonth,
        int lunarDay,
        out DateTime solarDate)
    {
        try
        {
            int calendarMonth = lunarMonth;
            int leapMonth = LunarCalendar.GetLeapMonth(lunarYear);
            if (leapMonth > 0 && lunarMonth >= leapMonth)
            {
                calendarMonth++;
            }

            solarDate = LunarCalendar.ToDateTime(
                lunarYear,
                calendarMonth,
                lunarDay,
                0,
                0,
                0,
                0).Date;
            return true;
        }
        catch (ArgumentOutOfRangeException)
        {
            solarDate = default;
            return false;
        }
    }

    private static void AddHoliday(
        IDictionary<DateTime, List<string>> holidays,
        DateTime date,
        string name)
    {
        DateTime day = date.Date;
        if (!holidays.TryGetValue(day, out List<string>? names))
        {
            names = new List<string>();
            holidays[day] = names;
        }

        if (!names.Contains(name, StringComparer.Ordinal))
        {
            names.Add(name);
        }
    }
}
