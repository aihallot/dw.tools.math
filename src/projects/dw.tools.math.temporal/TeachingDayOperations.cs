namespace Dw.Tools.Math.Temporal;

/// <summary>Exact finite teaching counts using explicit academic periods and caller weekday/exclusion rules.</summary>
public static class TeachingDayOperations
{
    public static int CountDays(CivilYearPeriodPolicy policy, BusinessDayCalendar calendar,
        CivilDate startInclusive, CivilDate endExclusive, int maxCandidates)
    {
        Validate(policy, calendar, startInclusive, endExclusive, maxCandidates);
        return Count(policy, calendar, startInclusive, endExclusive).Days;
    }

    public static int CountWeeks(CivilYearPeriodPolicy policy, BusinessDayCalendar calendar,
        CivilDate startInclusive, CivilDate endExclusive, TeachingWeekCountMode mode, int maxCandidates)
    {
        if (mode is not (TeachingWeekCountMode.DistinctMondayWeeks or TeachingWeekCountMode.CompleteFiveTeachingDayBlocks))
            throw new ArgumentOutOfRangeException(nameof(mode));
        Validate(policy, calendar, startInclusive, endExclusive, maxCandidates);
        var counts = Count(policy, calendar, startInclusive, endExclusive);
        return mode == TeachingWeekCountMode.DistinctMondayWeeks ? counts.Weeks : counts.Days / 5;
    }

    private static void Validate(CivilYearPeriodPolicy policy, BusinessDayCalendar calendar,
        CivilDate startInclusive, CivilDate endExclusive, int maxCandidates)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(startInclusive);
        ArgumentNullException.ThrowIfNull(endExclusive);
        if (policy.Years.Identity.Kind != CivilYearPolicyKind.Academic)
            throw new ArgumentException("An academic year policy is required.", nameof(policy));
        if (startInclusive.DayNumber > endExclusive.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(endExclusive));
        if (maxCandidates <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCandidates));
        if (endExclusive.DayNumber - startInclusive.DayNumber > maxCandidates)
            throw new InvalidOperationException("Teaching candidate budget exhausted.");
    }

    private static (int Days, int Weeks) Count(CivilYearPeriodPolicy policy, BusinessDayCalendar calendar,
        CivilDate startInclusive, CivilDate endExclusive)
    {
        int days = 0;
        int weeks = 0;
        int previousWeek = -1;
        for (int day = startInclusive.DayNumber; day < endExclusive.DayNumber; day++)
        {
            var date = CivilDate.FromDayNumber(day);
            if (!calendar.IsBusinessDay(date) || policy.FindPeriod(date, CivilYearPeriodKind.Teaching) is null)
                continue;
            days++;
            // Civil day zero is Monday. The monotone coordinate counts each eligible week once.
            int week = day / 7;
            if (week != previousWeek)
            {
                weeks++;
                previousWeek = week;
            }
        }
        return (days, weeks);
    }
}
