using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Bounded shape/rate Gamma density and direct regularized tails.
/// Shape in [1,32], positive finite rate, scaled coordinate in [0,128].
/// Numerical accuracy is empirical, not a certified error bound.</summary>
public sealed class GammaDistribution64
{
    public const int MaximumNumericalSteps = 65536;
    public double Shape { get; }
    public double Rate { get; }
    private readonly int _budget;

    public GammaDistribution64(double shape, double rate, int maxNumericalSteps)
    {
        if (!double.IsFinite(shape) || shape < 1d || shape > 32d)
            throw new ArgumentOutOfRangeException(nameof(shape));
        if (!double.IsFinite(rate) || rate <= 0d)
            throw new ArgumentOutOfRangeException(nameof(rate));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        Shape = shape;
        Rate = rate;
        _budget = maxNumericalSteps;
    }

    private double Scale(double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        if (value <= 0d) return value;
        double z = Rate * value;
        if (!double.IsFinite(z) || z > 128d || z == 0d)
            throw new ArithmeticException("Outside bounded Gamma coordinate profile.");
        return z;
    }

    private void Step(ref int steps)
    {
        if (steps >= _budget) throw new ArithmeticException("Gamma work budget exhausted.");
        steps++;
    }

    // Shift to the Stirling profile by the Gamma recurrence. The omitted
    // asymptotic term at x >= 16 is small; this is not a certified error bound.
    private double LogNormalization(ref int steps)
    {
        double x = Shape, shift = 0d;
        while (x < 16d)
        {
            Step(ref steps);
            shift += global::System.Math.Log(x);
            x += 1d;
        }
        Step(ref steps);
        double t = 1d / x, t2 = t * t;
        double correction = t * (1d / 12d + t2 * (-1d / 360d +
            t2 * (1d / 1260d + t2 * (-1d / 1680d + t2 / 1188d))));
        return (x - 0.5d) * global::System.Math.Log(x) - x +
            0.5d * global::System.Math.Log(2d * global::System.Math.PI) + correction - shift;
    }

    private static double Positive(double result)
    {
        if (!double.IsFinite(result) || result <= 0d || double.IsSubnormal(result))
            throw new ArithmeticException("Positive Gamma result outside normal binary64 profile.");
        return result;
    }

    public double ProbabilityDensity(double value)
    {
        double z = Scale(value);
        if (value < 0d) return 0d;
        if (value == 0d) return Shape == 1d ? Positive(Rate) : 0d;
        int steps = 0;
        double log = global::System.Math.Log(Rate) + (Shape - 1d) * global::System.Math.Log(z)
            - z - LogNormalization(ref steps);
        return Positive(global::System.Math.Exp(log));
    }

    public double CumulativeProbability(double value) => Tail(value, upper: false);
    public double SurvivalProbability(double value) => Tail(value, upper: true);

    private double Tail(double value, bool upper)
    {
        double z = Scale(value);
        if (value <= 0d) return upper ? 1d : 0d;
        int steps = 0;
        double logFactor = Shape * global::System.Math.Log(z) - z - LogNormalization(ref steps);
        bool directUpper = z >= Shape + 1d;
        double factor = directUpper ? UpperFraction(z, ref steps) : LowerSeries(z, ref steps);
        double direct = Positive(global::System.Math.Exp(logFactor + global::System.Math.Log(factor)));
        if (direct >= 1d) throw new ArithmeticException("Invalid direct Gamma tail.");
        return upper == directUpper ? direct : 1d - direct;
    }

    // Positive lower incomplete-Gamma series. Subsequent ratios decrease;
    // bound the omitted series mass by a geometric tail.
    private double LowerSeries(double z, ref int steps)
    {
        double term = 1d / Shape, sum = term;
        int n = 0;
        while (true)
        {
            Step(ref steps);
            double ratio = z / (Shape + n + 1d);
            if (ratio < 1d && term * ratio / (1d - ratio) <= sum * 1e-15)
                return Positive(sum);
            term *= ratio;
            sum += term;
            n++;
        }
    }

    // Modified Lentz recurrence for the upper incomplete-Gamma fraction.
    // The successive-update criterion is empirical, not a proof of error.
    private double UpperFraction(double z, ref int steps)
    {
        const double tiny = 1e-300;
        double b = z + 1d - Shape, c = 1d / tiny, d = 1d / b, h = d;
        int stable = 0;
        for (int i = 1; ; i++)
        {
            Step(ref steps);
            double a = i * (Shape - i);
            b += 2d;
            double denominator = b + a * d;
            double numerator = b + a / c;
            if (!double.IsFinite(denominator) || !double.IsFinite(numerator) ||
                global::System.Math.Abs(denominator) < tiny || global::System.Math.Abs(numerator) < tiny)
                throw new ArithmeticException("Gamma fraction breakdown.");
            d = 1d / denominator;
            c = numerator;
            double delta = d * c;
            h *= delta;
            if (!double.IsFinite(h) || h <= 0d)
                throw new ArithmeticException("Invalid Gamma fraction.");
            stable = global::System.Math.Abs(delta - 1d) <= 1e-14 ? stable + 1 : 0;
            if (stable == 3) return h;
        }
    }
}
