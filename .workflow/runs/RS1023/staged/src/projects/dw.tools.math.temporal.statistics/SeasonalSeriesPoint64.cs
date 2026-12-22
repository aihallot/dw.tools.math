using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Immutable additive decomposition at an exact input instant.</summary>
public sealed class SeasonalSeriesPoint64
{
    internal SeasonalSeriesPoint64(TemporalInstant instant, double? trend, double seasonal, double? residual)
    {
        Instant=instant; Trend=trend; Seasonal=seasonal; Residual=residual;
    }
    public TemporalInstant Instant { get; }
    public double? Trend { get; }
    public double Seasonal { get; }
    public double? Residual { get; }
}
