namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Ordered read-only window buckets with explicit accounting for all supplied samples.</summary>
public sealed class WindowedSeriesResult64
{
    internal WindowedSeriesResult64(WindowedSeriesBucket64[] buckets, int providedCount, int excludedCount)
    {
        Buckets = Array.AsReadOnly(buckets);
        ProvidedCount = providedCount;
        ExcludedCount = excludedCount;
    }

    public IReadOnlyList<WindowedSeriesBucket64> Buckets { get; }
    public int ProvidedCount { get; }
    public int ExcludedCount { get; }
}
