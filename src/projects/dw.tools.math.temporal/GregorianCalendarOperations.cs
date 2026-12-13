using System.Globalization;

namespace Dw.Tools.Math.Temporal;

/// <summary>Pure Gregorian/ISO calendar-label operations with no ambient clock or zone.</summary>
public static class GregorianCalendarOperations
{
    public static int CompletedYears(CivilDate birth, CivilDate asOf, LeapBirthdayPolicy leapBirthdayPolicy)
    {
        ArgumentNullException.ThrowIfNull(birth);
        ArgumentNullException.ThrowIfNull(asOf);
        if (leapBirthdayPolicy is not (LeapBirthdayPolicy.February28 or LeapBirthdayPolicy.March1))
            throw new ArgumentOutOfRangeException(nameof(leapBirthdayPolicy));
        if (asOf.DayNumber < birth.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(asOf), "The as-of date precedes the birth date.");

        int month = birth.Month;
        int day = birth.Day;
        if (month == 2 && day == 29 && !DateTime.IsLeapYear(asOf.Year))
        {
            if (leapBirthdayPolicy == LeapBirthdayPolicy.February28)
                day = 28;
            else
            {
                month = 3;
                day = 1;
            }
        }

        int years = asOf.Year - birth.Year;
        if (asOf.Month < month || (asOf.Month == month && asOf.Day < day))
            years--;
        return years;
    }

    public static IsoWeekDate GetIsoWeekDate(CivilDate date)
    {
        ArgumentNullException.ThrowIfNull(date);
        // BCL is an internal Gregorian/ISO primitive, not a public provider contract.
        var value = new DateTime(date.Year, date.Month, date.Day);
        int weekday = ((int)value.DayOfWeek + 6) % 7 + 1;
        return new IsoWeekDate(ISOWeek.GetYear(value), ISOWeek.GetWeekOfYear(value), weekday);
    }

    /// <summary>Convert a validated ISO week-date label to its exact Gregorian civil day.</summary>
    public static CivilDate FromIsoWeekDate(int weekYear, int week, int weekday)
    {
        if (weekYear is < 1 or > 9999)
            throw new ArgumentOutOfRangeException(nameof(weekYear));
        if (week < 1 || week > ISOWeek.GetWeeksInYear(weekYear))
            throw new ArgumentOutOfRangeException(nameof(week));
        if (weekday is < 1 or > 7)
            throw new ArgumentOutOfRangeException(nameof(weekday));

        var value = ISOWeek.ToDateTime(weekYear, week, (DayOfWeek)(weekday % 7));
        return new CivilDate(value.Year, value.Month, value.Day);
    }
}
