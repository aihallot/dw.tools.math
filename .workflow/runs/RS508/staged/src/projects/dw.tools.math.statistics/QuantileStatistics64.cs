using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Statistics;

/// <summary>Two deliberately distinct sample quantile definitions.</summary>
public enum QuantileConvention64
{
    Type7,
    NearestRank
}

/// <summary>
/// Bounded sample quantiles. Exact rationals and finite binary64 have separate
/// entry points; neither is silently converted into the other.
/// </summary>
public static class QuantileStatistics64
{
    public const int MaximumObservations = DescriptiveStatistics64.MaximumObservations;
    public const int MaximumExactOperandBits = DescriptiveStatistics64.MaximumExactOperandBits;
    public const int MaximumFiniteObservations = 1_000_000;
    public const int MaximumExactObservations = 8_192;

    /// <summary>
    /// Type-7 linearly interpolates at (n-1)*p; nearest-rank returns sorted
    /// max(1, ceiling(n*p)), using the first observation for p=0.
    /// </summary>
    public static double Evaluate(
        IEnumerable<double> observations, double probability, QuantileConvention64 convention) =>
        Evaluate(observations, probability, convention, MaximumObservations);

    /// <summary>
    /// Evaluates the same finite binary64 quantile with an explicit observation
    /// budget from 1 through MaximumFiniteObservations. The sample is materialized
    /// and sorted; no approximate sketch or overflow fallback is used.
    /// </summary>
    public static double Evaluate(
        IEnumerable<double> observations, double probability, QuantileConvention64 convention,
        int maxObservations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        if (!double.IsFinite(probability) || probability < 0d || probability > 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        RequireConvention(convention);
        RequireObservationBudget(maxObservations, MaximumFiniteObservations);
        var sorted = observations.Take(maxObservations + 1).ToArray();
        RequireCount(sorted.Length, maxObservations);
        foreach (var value in sorted)
            DescriptiveStatistics64.RequireFinite(value);
        Array.Sort(sorted);

        if (convention == QuantileConvention64.NearestRank)
        {
            var rank = probability == 0d ? 0 :
                (int)global::System.Math.Ceiling(probability * sorted.Length) - 1;
            return sorted[global::System.Math.Clamp(rank, 0, sorted.Length - 1)];
        }

        var position = (sorted.Length - 1) * probability;
        var lower = (int)global::System.Math.Floor(position);
        if (lower == sorted.Length - 1)
            return sorted[lower];
        var fraction = position - lower;
        // Exact knots need no subtraction; adjacent finite samples may span
        // an unrepresentable binary64 difference despite an exact answer.
        if (fraction == 0d || sorted[lower] == sorted[lower + 1])
            return sorted[lower];
        var span = DescriptiveStatistics64.RequireFinite(sorted[lower + 1] - sorted[lower]);
        return DescriptiveStatistics64.RequireFinite(sorted[lower] +
            DescriptiveStatistics64.RequireFinite(fraction * span));
    }

    /// <summary>
    /// Exact rational Type-7 interpolation and nearest-rank with a rational
    /// probability; every operand and reported intermediate is bit-budgeted.
    /// </summary>
    public static ExactRational EvaluateExact(
        IEnumerable<ExactRational> observations, ExactRational probability,
        QuantileConvention64 convention) =>
        EvaluateExact(observations, probability, convention, MaximumObservations);

    /// <summary>
    /// Evaluates the same exact rational quantile with an explicit observation
    /// budget from 1 through MaximumExactObservations. The existing operand and
    /// intermediate bit limits remain in force.
    /// </summary>
    public static ExactRational EvaluateExact(
        IEnumerable<ExactRational> observations, ExactRational probability,
        QuantileConvention64 convention, int maxObservations)
    {
        ArgumentNullException.ThrowIfNull(observations);
        RequireExactBudget(probability);
        if (probability < ExactRational.Zero || probability > ExactRational.One)
            throw new ArgumentOutOfRangeException(nameof(probability));
        RequireConvention(convention);
        RequireObservationBudget(maxObservations, MaximumExactObservations);
        var sorted = observations.Take(maxObservations + 1).ToArray();
        RequireCount(sorted.Length, maxObservations);
        foreach (var value in sorted)
            RequireExactBudget(value);
        bool fullSort = sorted.Length < 256;
        if (fullSort) Array.Sort(sorted);
        ExactRational AtRank(int rank) => fullSort ? sorted[rank] : Select(sorted, rank);

        if (convention == QuantileConvention64.NearestRank)
        {
            if (probability == ExactRational.Zero)
                return AtRank(0);
            var scaled = probability.Numerator * sorted.Length;
            var rank = BigInteger.DivRem(scaled, probability.Denominator, out var rem);
            if (!rem.IsZero) rank++;
            return AtRank((int)rank - 1);
        }

        var scaledPosition = probability.Numerator * (sorted.Length - 1);
        var integer = BigInteger.DivRem(scaledPosition, probability.Denominator,
            out var remainder);
        var lower = (int)integer;
        if (remainder.IsZero || lower == sorted.Length - 1)
            return AtRank(lower);
        var fraction = new ExactRational(remainder, probability.Denominator);
        var left = AtRank(lower);
        var right = AtRank(lower + 1);
        var delta = right - left;
        RequireExactBudget(delta);
        var scaledDelta = fraction * delta;
        RequireExactBudget(scaledDelta);
        var result = left + scaledDelta;
        RequireExactBudget(result);
        return result;

        static ExactRational Select(ExactRational[] values, int rank)
        {
            int lo = 0, hi = values.Length - 1;
            long remaining = 8L * values.Length;
            while (lo < hi)
            {
                int length = hi - lo + 1;
                if (length > remaining)
                {
                    Array.Sort(values, lo, length);
                    return values[rank];
                }
                remaining -= length;
                ExactRational pivot = values[lo + ((hi - lo) >> 1)];
                int lt = lo, i = lo, gt = hi;
                while (i <= gt)
                {
                    int comparison = values[i].CompareTo(pivot);
                    if (comparison < 0)
                    {
                        (values[lt], values[i]) = (values[i], values[lt]);
                        lt++;
                        i++;
                    }
                    else if (comparison > 0)
                    {
                        (values[i], values[gt]) = (values[gt], values[i]);
                        gt--;
                    }
                    else i++;
                }
                if (rank < lt) hi = lt - 1;
                else if (rank > gt) lo = gt + 1;
                else return values[rank];
            }
            return values[rank];
        }
    }

    private static void RequireConvention(QuantileConvention64 convention)
    {
        if (!Enum.IsDefined(convention))
            throw new ArgumentOutOfRangeException(nameof(convention));
    }

    private static void RequireObservationBudget(int maxObservations, int ceiling)
    {
        if (maxObservations < 1 || maxObservations > ceiling)
            throw new ArgumentOutOfRangeException(nameof(maxObservations));
    }

    private static void RequireCount(int count, int maxObservations)
    {
        if (count == 0)
            throw new ArgumentException("At least one observation is required.");
        if (count > maxObservations)
            throw new ArgumentOutOfRangeException(nameof(count),
                FormattableString.Invariant($"Quantiles admit at most {maxObservations} observations."));
    }

    private static void RequireExactBudget(ExactRational value)
    {
        if (BigInteger.Abs(value.Numerator).GetBitLength() > MaximumExactOperandBits ||
            value.Denominator.GetBitLength() > MaximumExactOperandBits)
            throw new ArgumentOutOfRangeException(nameof(value),
                "An exact quantile operand or intermediate exceeds 4096 bits.");
    }
}
