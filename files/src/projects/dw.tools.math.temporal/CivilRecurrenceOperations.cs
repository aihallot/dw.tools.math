namespace Dw.Tools.Math.Temporal;

/// <summary>Finite, atomic, anchor-relative Gregorian recurrence expansion.</summary>
public static class CivilRecurrenceOperations
{
    public static IReadOnlyList<CivilDate> Expand(CivilRecurrence rule, CivilDate startInclusive,
        CivilDate endExclusive, IReadOnlyList<CivilDate> exclusions, int maxCandidates,
        int maxResults, int maxExclusions)
    {
        ArgumentNullException.ThrowIfNull(rule);
        ArgumentNullException.ThrowIfNull(startInclusive);
        ArgumentNullException.ThrowIfNull(endExclusive);
        ArgumentNullException.ThrowIfNull(exclusions);
        if (startInclusive.DayNumber > endExclusive.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(endExclusive));
        if (maxCandidates <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCandidates));
        if (maxResults < 0)
            throw new ArgumentOutOfRangeException(nameof(maxResults));
        if (maxExclusions < 0)
            throw new ArgumentOutOfRangeException(nameof(maxExclusions));
        int exclusionCount = exclusions.Count;
        if (exclusionCount > maxExclusions)
            throw new InvalidOperationException("Exclusion input budget exhausted.");

        var excluded = new HashSet<CivilDate>();
        for (int i = 0; i < exclusionCount; i++)
        {
            var date = exclusions[i];
            ArgumentNullException.ThrowIfNull(date);
            excluded.Add(date);
        }

        int start = startInclusive.DayNumber;
        int end = endExclusive.DayNumber;
        if (start == end || end <= rule.Anchor.DayNumber)
            return Array.AsReadOnly(Array.Empty<CivilDate>());

        bool byMonths = rule.Frequency is RecurrenceFrequency.Monthly or RecurrenceFrequency.Yearly;
        long stride = rule.Frequency switch
        {
            RecurrenceFrequency.Weekly => 7L * rule.Step,
            RecurrenceFrequency.Yearly => 12L * rule.Step,
            _ => rule.Step
        };
        // Offset is always relative to the original anchor. Each increment starts
        // inside a bounded civil domain, so even the largest int step fits in long.
        long maxOffset = byMonths
            ? 9999L * 12 - 1 - ((rule.Anchor.Year - 1L) * 12 + rule.Anchor.Month - 1)
            : DateOnly.MaxValue.DayNumber - rule.Anchor.DayNumber;
        var results = new List<CivilDate>();
        int candidates = 0;
        for (long offset = 0; offset <= maxOffset; offset += stride)
        {
            CivilDate marker = byMonths
                ? new CalendarPeriod((int)offset, 0).ApplyTo(rule.Anchor, MonthEndPolicy.Clamp)
                : CivilDate.FromDayNumber(rule.Anchor.DayNumber + (int)offset);
            if (marker.DayNumber >= end)
                break;
            if (candidates == maxCandidates)
                throw new InvalidOperationException("Candidate budget exhausted.");
            candidates++;
            if (marker.DayNumber < start)
                continue;

            if (byMonths && marker.Day != rule.Anchor.Day)
            {
                if (rule.InvalidDatePolicy == RecurrenceInvalidDatePolicy.Reject)
                    throw new ArgumentException("The in-window target month does not contain the anchor day.", nameof(rule));
                if (rule.InvalidDatePolicy == RecurrenceInvalidDatePolicy.Skip)
                    continue;
            }

            if (excluded.Contains(marker))
                continue;
            if (results.Count == maxResults)
                throw new InvalidOperationException("Result budget exhausted.");
            results.Add(marker);
        }

        return Array.AsReadOnly(results.ToArray());
    }
}
