namespace Dw.Tools.Math.Temporal;

/// <summary>An ISO week-date label: week-year, week number, and Monday=1 through Sunday=7.</summary>
public readonly record struct IsoWeekDate
{
    internal IsoWeekDate(int weekYear, int week, int weekday)
    {
        WeekYear = weekYear;
        Week = week;
        Weekday = weekday;
    }

    public int WeekYear { get; }
    public int Week { get; }
    public int Weekday { get; }

    /// <summary>The default value is an invalid label, not a calendar date.</summary>
    public bool IsValid => WeekYear is >= 1 and <= 9999 && Week is >= 1 and <= 53 && Weekday is >= 1 and <= 7;
}
