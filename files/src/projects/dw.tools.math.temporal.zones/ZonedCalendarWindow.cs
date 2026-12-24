using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Zones;

/// <summary>A positive half-open instant window retaining both verified zoned boundary labels.</summary>
public sealed class ZonedCalendarWindow
{
    internal ZonedCalendarWindow(ZonedTemporalValue start, ZonedTemporalValue end)
    {
        Start = start;
        End = end;
        Interval = new InstantInterval(start.Instant, end.Instant);
        if (Interval.IsEmpty)
            throw new ArgumentException("A calendar window must be positive.", nameof(end));
    }

    public ZonedTemporalValue Start { get; }
    public ZonedTemporalValue End { get; }
    public InstantInterval Interval { get; }
}
