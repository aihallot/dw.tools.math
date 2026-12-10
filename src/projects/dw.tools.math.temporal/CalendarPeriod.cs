namespace Dw.Tools.Math.Temporal;

/// <summary>A signed Gregorian calendar displacement, applied months first and days second.
/// This is not a fixed number of elapsed seconds.</summary>
public readonly record struct CalendarPeriod
{
    public CalendarPeriod(int months, int days)
    {
        Months = months;
        Days = days;
    }

    public int Months { get; }
    public int Days { get; }

    public static CalendarPeriod FromYears(int years) => new(checked(years * 12), 0);
    public static CalendarPeriod FromWeeks(int weeks) => new(0, checked(weeks * 7));

    public CivilDate ApplyTo(CivilDate date, MonthEndPolicy monthEndPolicy)
    {
        ArgumentNullException.ThrowIfNull(date);
        if (monthEndPolicy is not (MonthEndPolicy.Clamp or MonthEndPolicy.Reject))
            throw new ArgumentOutOfRangeException(nameof(monthEndPolicy));

        // Use a wider month coordinate before checking the civil domain.
        long monthIndex = ((long)date.Year - 1) * 12 + date.Month - 1 + Months;
        if (monthIndex < 0 || monthIndex >= 9999L * 12)
            throw new ArgumentOutOfRangeException(nameof(date), "Calendar period leaves the civil year range.");

        int year = (int)(monthIndex / 12) + 1;
        int month = (int)(monthIndex % 12) + 1;
        int lastDay = DateTime.DaysInMonth(year, month);
        if (date.Day > lastDay && monthEndPolicy == MonthEndPolicy.Reject)
            throw new ArgumentException("The target month does not contain the source day.", nameof(monthEndPolicy));

        var afterMonths = new CivilDate(year, month, global::System.Math.Min(date.Day, lastDay));
        // No elapsed-seconds projection, and no cancellation of an invalid intermediate date.
        return afterMonths.AddDays(Days);
    }
}
