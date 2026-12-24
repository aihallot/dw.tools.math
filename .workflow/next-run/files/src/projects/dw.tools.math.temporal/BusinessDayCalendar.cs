namespace Dw.Tools.Math.Temporal;

/// <summary>An immutable snapshot of caller-selected weekdays and excluded civil dates.</summary>
public sealed class BusinessDayCalendar
{
    private readonly HashSet<CivilDate> _exclusions;

    public BusinessDayCalendar(BusinessWeekdays weekdays, IReadOnlyList<CivilDate> exclusions, int maxExclusions)
    {
        ArgumentNullException.ThrowIfNull(exclusions);
        if ((weekdays & ~BusinessWeekdays.All) != BusinessWeekdays.None)
            throw new ArgumentOutOfRangeException(nameof(weekdays));
        if (maxExclusions < 0)
            throw new ArgumentOutOfRangeException(nameof(maxExclusions));
        int count = exclusions.Count;
        if (count > maxExclusions)
            throw new InvalidOperationException("Exclusion input budget exhausted.");

        _exclusions = new HashSet<CivilDate>();
        for (int i = 0; i < count; i++)
        {
            var date = exclusions[i];
            ArgumentNullException.ThrowIfNull(date);
            _exclusions.Add(date);
        }
        Weekdays = weekdays;
    }

    public BusinessWeekdays Weekdays { get; }

    public bool IsBusinessDay(CivilDate date)
    {
        ArgumentNullException.ThrowIfNull(date);
        // Gregorian civil day zero (0001-01-01) is Monday.
        var weekday = (BusinessWeekdays)(1 << (date.DayNumber % 7));
        return (Weekdays & weekday) != BusinessWeekdays.None && !_exclusions.Contains(date);
    }
}
