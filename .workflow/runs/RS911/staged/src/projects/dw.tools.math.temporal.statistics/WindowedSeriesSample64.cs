using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>An immutable exact timestamp and supplied binary64 observation.</summary>
/// <remarks>Aggregation validates the complete input sequence, including nonfinite observations.</remarks>
public sealed record WindowedSeriesSample64
{
    public WindowedSeriesSample64(TemporalInstant instant, double value)
    {
        ArgumentNullException.ThrowIfNull(instant);
        Instant = instant;
        Value = value;
    }

    public TemporalInstant Instant { get; }
    public double Value { get; }
}
