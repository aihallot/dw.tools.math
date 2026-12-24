using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Bounded exact point matching; no implicit interpolation or cadence.</summary>
public static class PointResampling64
{
    private const int MaximumCount = 4096;

    public static IReadOnlyList<ResampledSeriesPoint64> Exact(
        IReadOnlyList<WindowedSeriesSample64> source, IReadOnlyList<TemporalInstant> targets,
        int maxSource, int maxTargets)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(targets);
        if (maxSource is < 1 or > MaximumCount) throw new ArgumentOutOfRangeException(nameof(maxSource));
        if (maxTargets is < 1 or > MaximumCount) throw new ArgumentOutOfRangeException(nameof(maxTargets));
        int n = source.Count, m = targets.Count;
        if (n > maxSource) throw new ArgumentOutOfRangeException(nameof(source));
        if (m > maxTargets) throw new ArgumentOutOfRangeException(nameof(targets));
        if (m == 0) throw new ArgumentException("Targets must not be empty.", nameof(targets));
        var samples = new WindowedSeriesSample64[n];
        var grid = new TemporalInstant[m];
        for (int i = 0; i < n; i++)
        {
            var s = source[i];
            ArgumentNullException.ThrowIfNull(s);
            if (!double.IsFinite(s.Value)) throw new ArithmeticException("Nonfinite observation.");
            if (i > 0 && samples[i-1].Instant.CompareTo(s.Instant) >= 0)
                throw new ArgumentException("Source must be strictly increasing.", nameof(source));
            samples[i] = s;
        }
        for (int i = 0; i < m; i++)
        {
            var t = targets[i];
            ArgumentNullException.ThrowIfNull(t);
            if (i > 0 && grid[i-1].CompareTo(t) >= 0)
                throw new ArgumentException("Targets must be strictly increasing.", nameof(targets));
            grid[i] = t;
        }
        var result = new ResampledSeriesPoint64[m];
        int cursor = 0;
        for (int i = 0; i < m; i++)
        {
            var t = grid[i];
            while (cursor < n && samples[cursor].Instant.CompareTo(t) < 0) cursor++;
            if (cursor < n && samples[cursor].Instant.CompareTo(t) == 0)
            {
                var s = samples[cursor];
                result[i] = new(t, s.Value, SeriesPointProvenance.Observed, s.Instant, s.Instant);
            }
            else result[i] = new(t, null, SeriesPointProvenance.Missing, null, null);
        }
        return Array.AsReadOnly(result);
    }
}
