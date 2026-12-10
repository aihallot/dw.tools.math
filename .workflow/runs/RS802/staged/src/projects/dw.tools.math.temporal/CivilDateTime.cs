namespace Dw.Tools.Math.Temporal;

/// <summary>A civil date and time label; it does not identify an instant without an explicit offset or zone policy.</summary>
public sealed record CivilDateTime
{
    public CivilDateTime(CivilDate date, CivilTime time)
    {
        ArgumentNullException.ThrowIfNull(date);
        ArgumentNullException.ThrowIfNull(time);
        Date = date;
        Time = time;
    }

    public CivilDate Date { get; }
    public CivilTime Time { get; }
}
