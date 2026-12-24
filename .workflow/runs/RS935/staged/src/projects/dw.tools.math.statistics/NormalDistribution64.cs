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
