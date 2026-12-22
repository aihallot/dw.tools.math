using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Immutable target point; absent value is distinct from observed zero.</summary>
public sealed class ResampledSeriesPoint64
{
    internal ResampledSeriesPoint64(TemporalInstant instant, double? value,
        SeriesPointProvenance provenance, TemporalInstant? sourceStart, TemporalInstant? sourceEnd)
    {
        Instant = instant;
        Value = value;
        Provenance = provenance;
        SourceStart = sourceStart;
        SourceEnd = sourceEnd;
    }

    public TemporalInstant Instant { get; }
    public double? Value { get; }
    public SeriesPointProvenance Provenance { get; }
    public TemporalInstant? SourceStart { get; }
    public TemporalInstant? SourceEnd { get; }
}
