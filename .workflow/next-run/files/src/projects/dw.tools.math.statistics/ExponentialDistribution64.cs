using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded approximate binary64 exponential law with explicit versioned sampling.</summary>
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
        if (z <= 0d) return 0d;
        if (z > 0.5d) return 1d - global::System.Math.Exp(-z);

        // At z <= 1/2, 18 alternating terms avoid cancellation. The
        // series truncation is bounded by the first omitted term.
        double term = z;
        double sum = z;
        for (int k = 2; k <= 18; k++)
        {
            term *= -z / k;
            sum += term;
        }
        return sum;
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
        // Correct for rounding in 1-p, including the case where it rounds
        // to one. For p >= 1/2, subtraction is exact in binary64.
        double complement = 1d - probability;
        double scaled = complement == 1d
            ? probability
            : -global::System.Math.Log(complement) * (probability / (1d - complement));
        double result = scaled / Rate;
        if (!double.IsFinite(result) || result <= 0d)
            throw new ArithmeticException("Positive quantile is not representable.");
        return result;
    }

    /// <summary>Versioned high-53-bit half-open inverse-CDF transformation.</summary>
    public const string SamplingTransformId = "splitmix64-exponential-inverse-cdf/v1";

    /// <summary>
    /// Consume exactly one raw word and at most one noniterative inverse-CDF
    /// evaluation (one numerical step). Both budgets must lie in [1,65536].
    /// U=0 returns zero; U=1 is unreachable. Invalid requests do not draw.
    /// A refusal after the draw leaves that draw consumed; no cache or retry.
    /// Bitwise sample replay is scoped to the same numerical runtime profile.
    /// </summary>
    public double Sample(SplitMix64Random generator, string transformId,
        int maxRawDraws, int maxNumericalSteps)
    {
        ArgumentNullException.ThrowIfNull(generator);
        if (!string.Equals(transformId, SamplingTransformId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported exponential sampling transform.", nameof(transformId));
        if (maxRawDraws is < 1 or > 65_536)
            throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        if (maxNumericalSteps is < 1 or > 65_536)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        return Quantile(generator.NextUnitInterval());
    }
}
