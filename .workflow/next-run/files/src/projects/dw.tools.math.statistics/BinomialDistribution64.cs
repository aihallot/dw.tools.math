using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>
/// Bounded approximate binary64 binomial mass and direct tails.
/// Quantile and sampling are separate, not yet admitted operations.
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
