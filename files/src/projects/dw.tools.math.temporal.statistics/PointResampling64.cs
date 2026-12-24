using Dw.Tools.Math.Temporal;
using Dw.Tools.Math.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Temporal.Statistics;

/// <summary>Bounded exact point matching and explicitly requested linear interpolation.</summary>
public static class PointResampling64
{
    private const int MaximumCount = 4096;

    public static IReadOnlyList<ResampledSeriesPoint64> Exact(
        IReadOnlyList<WindowedSeriesSample64> source, IReadOnlyList<TemporalInstant> targets,
        int maxSource, int maxTargets) => Match(source, targets, maxSource, maxTargets, null);

    public static IReadOnlyList<ResampledSeriesPoint64> Linear(
        IReadOnlyList<WindowedSeriesSample64> source, IReadOnlyList<TemporalInstant> targets,
        int maxSource, int maxTargets, SignedElapsedDuration maximumBracket)
    {
        if (maximumBracket.CompareTo(default) <= 0) throw new ArgumentOutOfRangeException(nameof(maximumBracket));
        return Match(source, targets, maxSource, maxTargets, maximumBracket);
    }

    private static IReadOnlyList<ResampledSeriesPoint64> Match(
        IReadOnlyList<WindowedSeriesSample64> source, IReadOnlyList<TemporalInstant> targets,
        int maxSource, int maxTargets, SignedElapsedDuration? maximumBracket)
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
            else if (maximumBracket is { } limit && cursor > 0 && cursor < n)
            {
                var a = samples[cursor-1];
                var b = samples[cursor];
                var width = b.Instant.DifferenceFrom(a.Instant);
                if (width.CompareTo(limit) > 0)
                    result[i] = new(t, null, SeriesPointProvenance.Missing, null, null);
                else
                {
                    var fraction = t.DifferenceFrom(a.Instant).Seconds / width.Seconds;
                    var complement = ExactRational.One - fraction;
                    const int bits = RationalBinary64Conversion.MaximumOperandBits;
                    var left = ExactRationalBudget.Multiply(ExactBinaryNumber.FromDouble(a.Value), complement, bits);
                    var right = ExactRationalBudget.Multiply(ExactBinaryNumber.FromDouble(b.Value), fraction, bits);
                    var exact = ExactRationalBudget.Add(left, right, bits);
                    var converted = RationalBinary64Conversion.TryConvert(exact);
                    if (!converted.IsFiniteResult)
                        throw new ArithmeticException("Interpolation exceeds the qualified binary64 conversion domain.");
                    result[i] = new(t, converted.Value, SeriesPointProvenance.Interpolated, a.Instant, b.Instant);
                }
            }
            else result[i] = new(t, null, SeriesPointProvenance.Missing, null, null);
        }
        return Array.AsReadOnly(result);
    }
}
