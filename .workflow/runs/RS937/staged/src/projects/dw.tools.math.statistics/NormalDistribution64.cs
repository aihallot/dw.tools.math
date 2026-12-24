using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded normal density and direct Gaussian tails.</summary>
public sealed class NormalDistribution64
{
    public double Mean { get; }
    public double StandardDeviation { get; }
    public const int RequiredTailPanels = 4096;
    private readonly int _budget;
    public NormalDistribution64(double mean, double standardDeviation, int maxNumericalSteps)
    {
        if (!double.IsFinite(mean)) throw new ArgumentOutOfRangeException(nameof(mean));
        if (!double.IsFinite(standardDeviation) || standardDeviation <= 0d)
            throw new ArgumentOutOfRangeException(nameof(standardDeviation));
        if (maxNumericalSteps is < 1 or > 65536)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        Mean = mean;
        StandardDeviation = standardDeviation;
        _budget = maxNumericalSteps;
    }

    private double Standardize(double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        double z = (value - Mean) / StandardDeviation;
        if (!double.IsFinite(z) || global::System.Math.Abs(z) > 8d ||
            (z == 0d && value != Mean))
            throw new ArithmeticException("Outside bounded standardized coordinate profile.");
        return z;
    }

    private static double Kernel(double z) => global::System.Math.Exp(-0.5d * z * z) /
        global::System.Math.Sqrt(2d * global::System.Math.PI);

    public double ProbabilityDensity(double value)
    {
        double density = Kernel(Standardize(value)) / StandardDeviation;
        if (!double.IsFinite(density) || density <= 0d)
            throw new ArithmeticException("Density not representable.");
        return density;
    }

    // Composite Simpson integration of the positive Gaussian kernel from |z|
    // to 16. The omitted integral is bounded by Kernel(16)/16.
    // Fixed panel count; empirical quadrature accuracy, not a certified bound.
    private double SmallTail(double z)
    {
        if (z == 0d) return 0.5d;
        if (_budget < RequiredTailPanels + 1)
            throw new ArithmeticException("Insufficient Gaussian tail evaluation budget.");
        double h = (16d - z) / RequiredTailPanels;
        double sum = Kernel(z) + Kernel(16d), correction = 0d;
        for (int i = 1; i < RequiredTailPanels; i++)
        {
            double term = (i % 2 == 0 ? 2d : 4d) * Kernel(z + i * h);
            double adjusted = term - correction;
            double next = sum + adjusted;
            correction = (next - sum) - adjusted;
            sum = next;
        }
        double result = sum * h / 3d;
        if (!double.IsFinite(result) || result <= 0d || result > 0.5d)
            throw new ArithmeticException("Gaussian tail outside profile.");
        return result;
    }

    /// <summary>Bounded inverse with a separate total kernel-evaluation budget.
    /// Both standardized bracket width and relative tail residual must pass.
    /// </summary>
    public double Quantile(double probability, int maxTotalKernelEvaluations)
    {
        if (!double.IsFinite(probability) || probability <= 0d || probability >= 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        if (maxTotalKernelEvaluations is < 1 or > 262144)
            throw new ArgumentOutOfRangeException(nameof(maxTotalKernelEvaluations));
        if (probability == 0.5d) return Mean;
        int remaining = maxTotalKernelEvaluations;
        double Evaluate(double z)
        {
            if (remaining < RequiredTailPanels + 1)
                throw new ArithmeticException("Inverse work budget exhausted.");
            remaining -= RequiredTailPanels + 1;
            return SmallTail(z);
        }
        double target = probability < 0.5d ? probability : 1d - probability;
        double lo = 0d, hi = 8d;
        if (target < Evaluate(hi))
            throw new ArithmeticException("Outside bounded inverse profile.");
        for (int i = 0; i < 48; i++)
        {
            double mid = lo + (hi - lo) / 2d;
            double tail = Evaluate(mid);
            if (tail > target) lo = mid;
            else hi = mid;
            if (hi - lo <= 1e-10 && global::System.Math.Abs(tail - target) <= target * 2e-8)
            {
                double signed = probability < 0.5d ? -mid : mid;
                double result = Mean + StandardDeviation * signed;
                double projected = Standardize(result);
                if (global::System.Math.Abs(projected - signed) > 1e-10 ||
                    global::System.Math.Abs(Evaluate(global::System.Math.Abs(projected)) - target) > target * 2e-8)
                    throw new ArithmeticException("Inverse projection loses required accuracy.");
                return result;
            }
        }
        throw new ArithmeticException("Inverse convergence not established.");
    }

    public const string SamplingTransformId = "splitmix64-normal-box-muller/v1";

    /// <summary>Two raw words, one Box-Muller evaluation, no cached spare.
    /// The first uniform is open; the second is half-open. Sampling is not
    /// truncated to the evaluation domain. Unrepresentable projections refuse.
    /// </summary>
    public double Sample(SplitMix64Random generator, string transformId,
        int maxRawDraws, int maxNumericalSteps)
    {
        ArgumentNullException.ThrowIfNull(generator);
        if (!string.Equals(transformId, SamplingTransformId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported normal sampling transform.", nameof(transformId));
        if (maxRawDraws is < 2 or > 65536)
            throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        if (maxNumericalSteps is < 1 or > 65536)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        double u = ((generator.NextUInt64() >> 12) + 0.5d) / 4503599627370496d;
        double v = generator.NextUnitInterval();
        double z = global::System.Math.Sqrt(-2d * global::System.Math.Log(u)) *
            global::System.Math.Cos(2d * global::System.Math.PI * v);
        double offset = StandardDeviation * z;
        double result = Mean + offset;
        if (!double.IsFinite(result) || !double.IsFinite(offset) ||
            (z != 0d && (offset == 0d || result == Mean)))
            throw new ArithmeticException("Normal sample projection not representable.");
        return result;
    }

    public double CumulativeProbability(double value)
    {
        double z = Standardize(value);
        double tail = SmallTail(global::System.Math.Abs(z));
        return z <= 0d ? tail : 1d - tail;
    }

    public double SurvivalProbability(double value)
    {
        double z = Standardize(value);
        double tail = SmallTail(global::System.Math.Abs(z));
        return z >= 0d ? tail : 1d - tail;
    }
}
