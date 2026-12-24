namespace Dw.Tools.Math.Temporal;

/// <summary>A proleptic Gregorian date in years 1 through 9999, without clock or zone semantics.</summary>
public sealed record CivilDate
{
    private readonly DateOnly _date;

    public CivilDate(int year, int month, int day) : this(new DateOnly(year, month, day)) { }

    private CivilDate(DateOnly date) => _date = date;

    public int Year => _date.Year;
    public int Month => _date.Month;
    public int Day => _date.Day;

    internal int DayNumber => _date.DayNumber;
    internal static CivilDate FromDayNumber(int dayNumber) => new(DateOnly.FromDayNumber(dayNumber));

    /// <summary>Advance a civil label by calendar days, not by elapsed seconds.</summary>
    public CivilDate AddDays(int days) => new(_date.AddDays(days));
}
