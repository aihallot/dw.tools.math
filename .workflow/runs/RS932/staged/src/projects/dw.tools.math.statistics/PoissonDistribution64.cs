using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded Poisson mass and direct tails; inverse and sampling are separate.</summary>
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
        CheckIndex(value);
        if (value < 0) return 0d;
        if (Lambda == 0d) return 1d;
        int steps = 0;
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
        CheckIndex(value);
        if (value < 0) return 1d;
        if (Lambda == 0d) return 0d;
        int steps = 0;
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
