using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded Poisson mass and direct tails; guarded inverse and versioned sampling.</summary>
public sealed class PoissonDistribution64
{
    public const int MaximumIndex = 512;
    public const int MaximumNumericalSteps = 65_536;
    public double Lambda { get; }
    private readonly int _budget;

    public PoissonDistribution64(double lambda, int maxNumericalSteps)
    {
        if (!double.IsFinite(lambda) || lambda < 0d || lambda > 64d)
            throw new ArgumentOutOfRangeException(nameof(lambda));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        Lambda = lambda;
        _budget = maxNumericalSteps;
    }

    private static void CheckIndex(int value)
    {
        if (value > MaximumIndex) throw new ArgumentOutOfRangeException(nameof(value));
    }

    private void Step(ref int steps)
    {
        if (steps >= _budget) throw new ArithmeticException("Poisson work budget exhausted.");
        steps++;
    }

    private static double Positive(double value)
    {
        if (!double.IsFinite(value) || value <= 0d || double.IsSubnormal(value))
            throw new ArithmeticException("Positive probability outside normal binary64 profile.");
        return value;
    }

    private double Mass(int value, ref int steps)
    {
        Step(ref steps);
        double log = -Lambda;
        for (int k = 1; k <= value; k++)
        {
            Step(ref steps);
            log += global::System.Math.Log(Lambda / k);
        }
        return Positive(global::System.Math.Exp(log));
    }

    public double ProbabilityMass(int value)
    {
        CheckIndex(value);
        if (value < 0) return 0d;
        if (Lambda == 0d) return value == 0 ? 1d : 0d;
        int steps = 0;
        return Mass(value, ref steps);
    }

    public double CumulativeProbability(int value)
    {
        int steps = 0;
        return Lower(value, ref steps);
    }

    private double Lower(int value, ref int steps)
    {
        CheckIndex(value);
        if (value < 0) return 0d;
        if (Lambda == 0d) return 1d;
        double term = Mass(0, ref steps), sum = term;
        for (int k = 1; k <= value; k++)
        {
            Step(ref steps);
            term *= Lambda / k;
            sum += term;
        }
        // Only roundoff-sized overshoot is tolerated, never a truncated normalization.
        if (sum > 1d + 2e-12) throw new ArithmeticException("Invalid lower tail.");
        return global::System.Math.Min(1d, Positive(sum));
    }

    public double SurvivalProbability(int value)
    {
        int steps = 0;
        return Survival(value, ref steps);
    }

    /// <summary>
    /// Bounded inverse crossing using direct tails and a conservative empirical
    /// comparison guard. Ambiguous comparisons refuse; no certified error bound.
    /// The work budget is shared across all evaluations in this call.
    /// </summary>
    public int Quantile(double probability)
    {
        if (!double.IsFinite(probability) || probability < 0d || probability > 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        if (Lambda == 0d || probability == 0d) return 0;
        if (probability == 1d) throw new ArithmeticException("Unbounded upper endpoint.");
        int steps = 0;
        for (int k = 0; k <= MaximumIndex; k++)
        {
            if (!Crosses(k, probability, ref steps)) continue;
            if (k > 0 && Crosses(k - 1, probability, ref steps))
                throw new ArithmeticException("Inconsistent neighboring crossing.");
            return k;
        }
        throw new ArithmeticException("Crossing outside bounded inverse profile.");
    }

    /// <summary>Versioned high-53-bit inverse transformation; unresolved crossings refuse.</summary>
    public const string SamplingTransformId = "splitmix64-poisson-inverse-cdf/v1";

    /// <summary>One raw word, with the constructor's shared inverse work budget.
    /// Invalid transform or draw budget refuses before drawing. Inverse refusal
    /// leaves the word consumed. No redraw, rollback or conditional resampling.</summary>
    public int Sample(SplitMix64Random generator, string transformId, int maxRawDraws)
    {
        ArgumentNullException.ThrowIfNull(generator);
        if (!string.Equals(transformId, SamplingTransformId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported Poisson sampling transform.", nameof(transformId));
        if (maxRawDraws is < 1 or > 65_536)
            throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        return Quantile(generator.NextUnitInterval());
    }

    private bool Crosses(int index, double probability, ref int steps)
    {
        Step(ref steps);
        bool upper = probability > 0.5d;
        double target = upper ? 1d - probability : probability;
        double actual = upper ? Survival(index, ref steps) : Lower(index, ref steps);
        double guard = 2e-8 * global::System.Math.Max(actual, target);
        if (global::System.Math.Abs(actual - target) <= guard)
            throw new ArithmeticException("Numerically unresolved Poisson threshold.");
        return upper ? actual < target : actual > target;
    }

    private double Survival(int value, ref int steps)
    {
        CheckIndex(value);
        if (value < 0) return 1d;
        if (Lambda == 0d) return 0d;
        int k = value + 1;
        double term = Mass(k, ref steps), sum = term;
        while (true)
        {
            double ratio = Lambda / (k + 1d);
            // Subsequent ratios decrease; geometric bound on omitted mass.
            if (ratio < 1d && term * ratio / (1d - ratio) <= sum * 1e-14)
            {
                if (sum > 1d + 2e-12) throw new ArithmeticException("Invalid upper tail.");
                return global::System.Math.Min(1d, Positive(sum));
            }
            Step(ref steps);
            term *= ratio;
            sum += term;
            k++;
        }
    }
}
