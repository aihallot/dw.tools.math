using Dw.Tools.Math.Statistics;
using Dw.Tools.Math.Temporal;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Exact timestamp assignment and bounded approximate unweighted sample statistics.</summary>
public static class WindowedSeriesOperations64
{
    private const int MaximumWindows = 4096;

    /// <summary>
    /// Aggregate explicitly ordered samples into positive disjoint half-open windows.
    /// Empty windows have absent statistics; every outside sample is counted as excluded.
    /// </summary>
    /// <remarks>No sorting, deduplication, time weighting, interpolation, or inferred cadence.</remarks>
    public static WindowedSeriesResult64 AggregateUnweighted(IReadOnlyList<InstantInterval> windows,
        IReadOnlyList<WindowedSeriesSample64> samples, int maxWindows, int maxSamples)
    {
        ArgumentNullException.ThrowIfNull(windows);
        ArgumentNullException.ThrowIfNull(samples);
        if (maxWindows is < 1 or > MaximumWindows)
            throw new ArgumentOutOfRangeException(nameof(maxWindows));
        if (maxSamples is < 1 or > DescriptiveStatistics64.MaximumObservations)
            throw new ArgumentOutOfRangeException(nameof(maxSamples));

        int windowCount = windows.Count;
        int sampleCount = samples.Count;
        if (windowCount == 0)
            throw new ArgumentException("At least one window is required.", nameof(windows));
        if (windowCount > maxWindows)
            throw new ArgumentOutOfRangeException(nameof(windows));
        if (sampleCount > maxSamples)
            throw new ArgumentOutOfRangeException(nameof(samples));

        var windowSnapshot = new InstantInterval[windowCount];
        for (int i = 0; i < windowCount; i++)
        {
            var window = windows[i];
            ArgumentNullException.ThrowIfNull(window);
            if (window.IsEmpty || (i > 0 && windowSnapshot[i - 1].End.CompareTo(window.Start) > 0))
                throw new ArgumentException("Windows must be positive, ordered and nonoverlapping.", nameof(windows));
            windowSnapshot[i] = window;
        }

        var sampleSnapshot = new WindowedSeriesSample64[sampleCount];
        for (int i = 0; i < sampleCount; i++)
        {
            var sample = samples[i];
            ArgumentNullException.ThrowIfNull(sample);
            ArgumentNullException.ThrowIfNull(sample.Instant);
            if (!double.IsFinite(sample.Value))
                throw new ArithmeticException("Nonfinite sample values are not admitted.");
            if (i > 0 && sampleSnapshot[i - 1].Instant.CompareTo(sample.Instant) >= 0)
                throw new ArgumentException("Sample instants must be strictly increasing.", nameof(samples));
            sampleSnapshot[i] = sample;
        }

        var buckets = new WindowedSeriesBucket64[windowCount];
        int cursor = 0;
        int excluded = 0;
        for (int i = 0; i < windowCount; i++)
        {
            var window = windowSnapshot[i];
            while (cursor < sampleCount && sampleSnapshot[cursor].Instant.CompareTo(window.Start) < 0)
            {
                cursor++;
                excluded++;
            }

            int start = cursor;
            while (cursor < sampleCount && window.Contains(sampleSnapshot[cursor].Instant))
                cursor++;

            int count = cursor - start;
            FiniteDescriptiveStatistics64? statistics = null;
            if (count > 0)
            {
                var values = new double[count];
                for (int j = 0; j < count; j++)
                    values[j] = sampleSnapshot[start + j].Value;
                statistics = DescriptiveStatistics64.Analyze(values);
            }
            buckets[i] = new WindowedSeriesBucket64(window, statistics);
        }
        excluded += sampleCount - cursor;
        return new WindowedSeriesResult64(buckets, sampleCount, excluded);
    }
}
