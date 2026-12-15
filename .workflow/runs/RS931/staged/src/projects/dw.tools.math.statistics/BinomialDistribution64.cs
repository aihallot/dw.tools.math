using System;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Statistics;

/// <summary>
/// Bounded approximate binary64 binomial mass and direct tails.
/// Exact bounded inverse crossing is separate from approximate evaluation.
/// Sampling uses a separate versioned finite-grid transformation.
/// </summary>
public sealed class BinomialDistribution64
{
    public const int MaximumTrials = 4_096;
    public const int MaximumNumericalSteps = 65_536;

    private readonly int _pointMass = -1;
    private readonly double[] _weights = [];
    private readonly double[] _prefix = [];
    private readonly double[] _suffix = [];

    /// <summary>
    /// Precompute a finite mode-centered relative mass table and compensated
    /// prefix and suffix sums. A nondegenerate table requires exactly 3*n+2
    /// numerical steps (n recurrence transitions and two n+1 accumulations).
    /// Degenerate laws require no table. Subsequent evaluation is constant-time.
    /// This budget counts table steps, not individual floating-point instructions.
    /// </summary>
    public BinomialDistribution64(int trials, double probabilityOfSuccess, int maxNumericalSteps)
    {
        if (trials is < 0 or > MaximumTrials)
            throw new ArgumentOutOfRangeException(nameof(trials));
        if (!double.IsFinite(probabilityOfSuccess) || probabilityOfSuccess < 0d || probabilityOfSuccess > 1d)
            throw new ArgumentOutOfRangeException(nameof(probabilityOfSuccess));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        Trials = trials;
        ProbabilityOfSuccess = probabilityOfSuccess;
        if (trials == 0 || probabilityOfSuccess == 0d || probabilityOfSuccess == 1d)
        {
            _pointMass = probabilityOfSuccess == 1d ? trials : 0;
            return;
        }
        if (maxNumericalSteps < 3 * trials + 2)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps), "Insufficient mass-table work budget.");

        double p = probabilityOfSuccess;
        double q = 1d - p;
        int mode = global::System.Math.Min(trials, (int)global::System.Math.Floor((trials + 1d) * p));
        _weights = new double[trials + 1];
        _prefix = new double[trials + 1];
        _suffix = new double[trials + 1];
        _weights[mode] = 1d;
        // The directions move away from a mode; no factorial, huge binomial
        // coefficient, or near-zero initial probability is needed.
        for (int k = mode; k > 0; k--)
            _weights[k - 1] = _weights[k] * (((double)k / (trials - k + 1)) * (q / p));
        for (int k = mode; k < trials; k++)
            _weights[k + 1] = _weights[k] * (((double)(trials - k) / (k + 1)) * (p / q));

        double sum = 0d, correction = 0d;
        for (int k = 0; k <= trials; k++)
            _prefix[k] = AddCompensated(_weights[k], ref sum, ref correction);
        sum = 0d;
        correction = 0d;
        for (int k = trials; k >= 0; k--)
            _suffix[k] = AddCompensated(_weights[k], ref sum, ref correction);
    }

    public int Trials { get; }
    public double ProbabilityOfSuccess { get; }

    /// <summary>Mass at an integer support coordinate.</summary>
    public double ProbabilityMass(int value)
    {
        if (value < 0 || value > Trials) return 0d;
        if (_pointMass >= 0) return value == _pointMass ? 1d : 0d;
        return RequirePositiveNormal(_weights[value] / _prefix[Trials]);
    }

    /// <summary>Inclusive lower tail P(X &lt;= value).</summary>
    public double CumulativeProbability(int value)
    {
        if (value < 0) return 0d;
        if (value >= Trials) return 1d;
        if (_pointMass >= 0) return value >= _pointMass ? 1d : 0d;
        double lower = _prefix[value], upper = _suffix[value + 1];
        return RequirePositiveNormal(lower / (lower + upper));
    }

    /// <summary>Direct strict upper tail P(X &gt; value), not 1-CDF.</summary>
    public double SurvivalProbability(int value)
    {
        if (value < 0) return 1d;
        if (value >= Trials) return 0d;
        if (_pointMass >= 0) return value < _pointMass ? 1d : 0d;
        double lower = _prefix[value], upper = _suffix[value + 1];
        return RequirePositiveNormal(upper / (lower + upper));
    }

    /// <summary>Maximum bit budget for the separate exact inverse profile.</summary>
    public const int MaximumQuantileExactBits = 65_536;

    /// <summary>
    /// Least positive-mass support integer whose exact CDF is at least the
    /// exact binary64 input probability. At zero, return the lowest positive
    /// support point; at one, return the highest. No approximate threshold
    /// decisions. The nondegenerate interior profile preflights n+2 work
    /// steps (one initialization and at most n+1 mass/accumulation visits)
    /// and a conservative intermediate bit bound for the recurrence and scaled
    /// target. The two fixed-size binary64 conversions are preflight work.
    /// Out-of-profile work refuses.
    /// </summary>
    public int Quantile(double cumulativeProbability, int maxNumericalSteps, int maxExactBits)
    {
        if (!double.IsFinite(cumulativeProbability) || cumulativeProbability < 0d || cumulativeProbability > 1d)
            throw new ArgumentOutOfRangeException(nameof(cumulativeProbability));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        if (maxExactBits is < 2 or > MaximumQuantileExactBits)
            throw new ArgumentOutOfRangeException(nameof(maxExactBits));
        if (_pointMass >= 0) return _pointMass;
        if (cumulativeProbability == 0d) return 0;
        if (cumulativeProbability == 1d) return Trials;

        if (maxNumericalSteps < Trials + 2)
            throw new ArithmeticException("Insufficient exact quantile work budget.");

        // Reuse the repository's exact binary64 conversion. A reduced finite
        // binary64 probability has power-of-two denominator.
        var parameter = ExactBinaryNumber.FromDouble(ProbabilityOfSuccess);
        var target = ExactBinaryNumber.FromDouble(cumulativeProbability);
        int exponent = checked((int)parameter.Denominator.GetBitLength() - 1);
        int scale = checked(exponent * Trials);
        // Mass numerators are <= 2^scale; recurrence products add at most
        // exponent+13 bits (Trials <= 4096), plus conservative headroom.
        // The shifted target numerator and its denominator also fit the budget.
        long bound = global::System.Math.Max(
            (long)scale + exponent + 16,
            global::System.Math.Max((long)scale + target.Numerator.GetBitLength(),
                target.Denominator.GetBitLength()));
        if (bound > maxExactBits)
            throw new ArithmeticException("Exact quantile crossing exceeds the intermediate bit budget.");

        // CDF(k) = integer cumulative numerator / 2^scale. Comparing with the
        // binary64 target is equivalent to crossing ceil(target * 2^scale).
        var threshold = BigInteger.DivRem(target.Numerator << scale, target.Denominator, out var remainder);
        if (!remainder.IsZero) threshold += BigInteger.One;
        var successes = parameter.Numerator;
        var failures = parameter.Denominator - successes;
        var mass = BigInteger.Pow(failures, Trials);
        var cumulative = BigInteger.Zero;
        for (int k = 0; k <= Trials; k++)
        {
            cumulative += mass;
            if (cumulative >= threshold) return k;
            if (k == Trials) break;
            // Each term is the exact integer C(n,k)*a^k*(D-a)^(n-k).
            mass = BigInteger.DivRem(mass * (Trials - k) * successes,
                (k + 1) * failures, out var residual);
            if (!residual.IsZero)
                throw new ArithmeticException("Exact binomial recurrence was not integral.");
        }
        throw new ArithmeticException("Exact binomial crossing not found.");
    }

    /// <summary>Fixed-cost high-53-bit Bernoulli sequence transformation.</summary>
    public const string SamplingTransformId = "splitmix64-binomial-bernoulli/v1";

    /// <summary>
    /// Consume exactly Trials raw words and comparisons, including p=0 or 1.
    /// The finite uniform grid implies success probability ceil(p*2^53)/2^53
    /// under ideal uniform words, not exact arbitrary dyadic Bernoulli sampling.
    /// Invalid requests and insufficient budgets refuse before drawing.
    /// Counter exhaustion retains already consumed words, without partial result.
    /// </summary>
    public int Sample(SplitMix64Random generator, string transformId,
        int maxRawDraws, int maxNumericalSteps)
    {
        ArgumentNullException.ThrowIfNull(generator);
        if (!string.Equals(transformId, SamplingTransformId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported binomial sampling transform.", nameof(transformId));
        if (maxRawDraws is < 1 or > 65_536 || maxRawDraws < Trials)
            throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps || maxNumericalSteps < Trials)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        int count = 0;
        for (int i = 0; i < Trials; i++)
            if (generator.NextUnitInterval() < ProbabilityOfSuccess) count++;
        return count;
    }

    private static double AddCompensated(double term, ref double sum, ref double correction)
    {
        double adjusted = term - correction;
        double next = sum + adjusted;
        correction = (next - sum) - adjusted;
        sum = next;
        return sum;
    }

    // Mathematically positive values smaller than the normal binary64 range
    // are not inside this first qualified accuracy profile. Never report them
    // as true support zeros. An interior near-one probability may round to one.
    private static double RequirePositiveNormal(double result)
    {
        if (!double.IsFinite(result) || result <= 0d || result > 1d || double.IsSubnormal(result))
            throw new ArithmeticException("Positive probability outside the normal binary64 profile.");
        return result;
    }
}
