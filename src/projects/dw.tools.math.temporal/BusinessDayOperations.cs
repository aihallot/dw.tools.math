namespace Dw.Tools.Math.Temporal;

/// <summary>Bounded business-day counting and forward search over explicit finite civil intervals.</summary>
public static class BusinessDayOperations
{
    public static int Count(BusinessDayCalendar calendar, CivilDate startInclusive,
        CivilDate endExclusive, int maxCandidates)
    {
        Validate(calendar, startInclusive, endExclusive, maxCandidates);
        int start = startInclusive.DayNumber;
        int end = endExclusive.DayNumber;
        // Count necessarily visits every date; reject insufficient budget before traversal.
        if (end - start > maxCandidates)
            throw new InvalidOperationException("Candidate budget exhausted.");

        int count = 0;
        for (int day = start; day < end; day++)
        {
            if (calendar.IsBusinessDay(CivilDate.FromDayNumber(day)))
                count++;
        }
        return count;
    }

    public static CivilDate? FindFirst(BusinessDayCalendar calendar, CivilDate startInclusive,
        CivilDate endExclusive, int maxCandidates)
    {
        Validate(calendar, startInclusive, endExclusive, maxCandidates);
        int start = startInclusive.DayNumber;
        int end = endExclusive.DayNumber;
        for (int day = start; day < end; day++)
        {
            if (day - start == maxCandidates)
                throw new InvalidOperationException("Candidate budget exhausted.");
            var date = CivilDate.FromDayNumber(day);
            if (calendar.IsBusinessDay(date))
                return date;
        }
        return null;
    }

    private static void Validate(BusinessDayCalendar calendar, CivilDate startInclusive,
        CivilDate endExclusive, int maxCandidates)
    {
        ArgumentNullException.ThrowIfNull(calendar);
        ArgumentNullException.ThrowIfNull(startInclusive);
        ArgumentNullException.ThrowIfNull(endExclusive);
        if (startInclusive.DayNumber > endExclusive.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(endExclusive));
        if (maxCandidates <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCandidates));
    }
}
