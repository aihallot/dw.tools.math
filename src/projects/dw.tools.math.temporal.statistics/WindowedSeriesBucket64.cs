using Dw.Tools.Math.Statistics;
using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>One exact window and its finite unweighted statistics, absent for an empty bucket.</summary>
public sealed class WindowedSeriesBucket64
{
    internal WindowedSeriesBucket64(InstantInterval window, FiniteDescriptiveStatistics64? statistics)
    {
        Window = window;
        Statistics = statistics;
    }

    public InstantInterval Window { get; }
    public int Count => Statistics?.Count ?? 0;
    public FiniteDescriptiveStatistics64? Statistics { get; }
}
