using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded approximate binary64 exponential law; no sampling contract yet.</summary>
public sealed class ExponentialDistribution64
{
    public ExponentialDistribution64(double rate)
    {
        if (!double.IsFinite(rate) || rate <= 0d)
            throw new ArgumentOutOfRangeException(nameof(rate));
        Rate = rate;
    }

    public double Rate { get; }

    private double Scaled(double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        if (value <= 0d) return value;
        double z = Rate * value;
        if (!double.IsFinite(z) || z > 700d || z == 0d)
            throw new ArithmeticException("Scaled coordinate outside bounded binary64 profile.");
        return z;
    }

    public double ProbabilityDensity(double value)
    {
        double z = Scaled(value);
        if (z < 0d) return 0d;
        double result = Rate * global::System.Math.Exp(-z);
        if (!double.IsFinite(result) || result == 0d)
            throw new ArithmeticException("Positive density is not representable.");
        return result;
    }

    public double CumulativeProbability(double value)
    {
        double z = Scaled(value);
        return z <= 0d ? 0d : -double.ExpM1(-z);
    }

    public double SurvivalProbability(double value)
    {
        double z = Scaled(value);
        return z <= 0d ? 1d : global::System.Math.Exp(-z);
    }

    public double Quantile(double probability)
    {
        if (!double.IsFinite(probability) || probability < 0d || probability >= 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        if (probability == 0d) return 0d;
        double result = -double.LogP1(-probability) / Rate;
        if (!double.IsFinite(result) || result <= 0d)
            throw new ArithmeticException("Positive quantile is not representable.");
        return result;
    }
}
