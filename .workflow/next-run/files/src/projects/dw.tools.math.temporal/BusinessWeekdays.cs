namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit allowed Gregorian weekdays, independent of administrative calendars.</summary>
[Flags]
public enum BusinessWeekdays
{
    None = 0,
    Monday = 1,
    Tuesday = 2,
    Wednesday = 4,
    Thursday = 8,
    Friday = 16,
    Saturday = 32,
    Sunday = 64,
    All = Monday | Tuesday | Wednesday | Thursday | Friday | Saturday | Sunday
}
