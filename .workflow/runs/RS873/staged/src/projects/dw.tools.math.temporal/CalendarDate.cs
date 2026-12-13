using System.Globalization;

namespace Dw.Tools.Math.Temporal;

/// <summary>A validated proleptic calendar label, distinct from an elapsed or Julian Day coordinate.</summary>
public sealed record CalendarDate
{
    public CalendarDate(CalendarSystem calendar, int year, int month, int day)
    {
        ValidateCalendar(calendar);
        if (year is < 1 or > 9999)
            throw new ArgumentOutOfRangeException(nameof(year));
        if (month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(month));
        int lastDay = month == 2
            ? ((calendar == CalendarSystem.Julian ? year % 4 == 0 : DateTime.IsLeapYear(year)) ? 29 : 28)
            : DateTime.DaysInMonth(year, month);
        if (day < 1 || day > lastDay)
            throw new ArgumentOutOfRangeException(nameof(day));

        Calendar = calendar;
        Year = year;
        Month = month;
        Day = day;
    }

    public CalendarSystem Calendar { get; }
    public int Year { get; }
    public int Month { get; }
    public int Day { get; }

    /// <summary>Convert the same day to the retained Gregorian civil coordinate.</summary>
    public CivilDate ToCivilDate()
    {
        if (Calendar == CalendarSystem.Gregorian)
            return new CivilDate(Year, Month, Day);

        // A syntactically valid Julian label can lie outside the common day domain.
        var value = new JulianCalendar().ToDateTime(Year, Month, Day, 0, 0, 0, 0);
        return new CivilDate(value.Year, value.Month, value.Day);
    }

    /// <summary>Express a Gregorian civil day using the explicitly selected calendar.</summary>
    public static CalendarDate FromCivilDate(CivilDate date, CalendarSystem calendar)
    {
        ArgumentNullException.ThrowIfNull(date);
        ValidateCalendar(calendar);
        if (calendar == CalendarSystem.Gregorian)
            return new CalendarDate(calendar, date.Year, date.Month, date.Day);

        var value = new DateTime(date.Year, date.Month, date.Day);
        var julian = new JulianCalendar();
        return new CalendarDate(calendar, julian.GetYear(value), julian.GetMonth(value), julian.GetDayOfMonth(value));
    }

    private static void ValidateCalendar(CalendarSystem calendar)
    {
        if (calendar is not (CalendarSystem.Gregorian or CalendarSystem.Julian))
            throw new ArgumentOutOfRangeException(nameof(calendar));
    }
}
