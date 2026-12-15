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

    private static void Step(ref int steps, int limit)
    {
        if (steps >= limit) throw new ArithmeticException("Gamma work budget exhausted.");
        steps++;
    }

    // Shift to the Stirling profile by the Gamma recurrence. The omitted
    // asymptotic term at x >= 16 is small; this is not a certified error bound.
    private double LogNormalization(ref int steps, int limit)
    {
        double x = Shape, shift = 0d;
        while (x < 16d)
        {
            Step(ref steps, limit);
            shift += global::System.Math.Log(x);
            x += 1d;
        }
        Step(ref steps, limit);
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
            - z - LogNormalization(ref steps, _budget);
        return Positive(global::System.Math.Exp(log));
    }

    public double CumulativeProbability(double value) => Tail(value, upper: false);
    public double SurvivalProbability(double value) => Tail(value, upper: true);

    private double Tail(double value, bool upper)
    {
        double z = Scale(value);
        if (value <= 0d) return upper ? 1d : 0d;
        int steps = 0;
        return TailScaled(z, upper, ref steps, _budget);
    }

    private double TailScaled(double z, bool upper, ref int steps, int limit)
    {
        if (z == 0d) return upper ? 1d : 0d;
        double logFactor = Shape * global::System.Math.Log(z) - z - LogNormalization(ref steps, limit);
        bool directUpper = z >= Shape + 1d;
        double factor = directUpper ? UpperFraction(z, ref steps, limit) : LowerSeries(z, ref steps, limit);
        double direct = Positive(global::System.Math.Exp(logFactor + global::System.Math.Log(factor)));
        if (direct >= 1d) throw new ArithmeticException("Invalid direct Gamma tail.");
        return upper == directUpper ? direct : 1d - direct;
    }

    /// <summary>Bounded finite inverse on scaled coordinates [0,128].
    /// Zero maps to zero; one and unresolved crossings refuse. The constructor
    /// budget limits each tail evaluation; the explicit total budget covers all
    /// kernel work, including the final projection check. Empirical tolerance.</summary>
    public double Quantile(double probability, int maxTotalNumericalSteps)
    {
        if (!double.IsFinite(probability) || probability < 0d || probability >= 1d)
            throw new ArgumentOutOfRangeException(nameof(probability));
        if (maxTotalNumericalSteps is < 1 or > MaximumNumericalSteps)
            throw new ArgumentOutOfRangeException(nameof(maxTotalNumericalSteps));
        if (probability == 0d) return 0d;

        bool upper = probability > 0.5d;
        double target = upper ? 1d - probability : probability;
        int remaining = maxTotalNumericalSteps;
        double Evaluate(double z)
        {
            if (remaining <= 0) throw new ArithmeticException("Gamma inverse work budget exhausted.");
            int steps = 0;
            double tail = TailScaled(z, upper, ref steps, global::System.Math.Min(_budget, remaining));
            remaining -= steps;
            return tail;
        }

        double lo = 0d, hi = 128d;
        double end = Evaluate(hi);
        if (upper ? end > target : end < target)
            throw new ArithmeticException("Outside bounded Gamma inverse profile.");
        for (int i = 0; i < 160; i++)
        {
            double mid = lo + (hi - lo) / 2d;
            if (mid <= lo || mid >= hi)
                throw new ArithmeticException("Gamma inverse bracket cannot be refined.");
            double tail = Evaluate(mid);
            if (upper ? tail > target : tail < target) lo = mid;
            else hi = mid;
            if (hi - lo <= mid * 2e-10 &&
                global::System.Math.Abs(tail - target) <= target * 2e-8)
            {
                double result = Positive(mid / Rate);
                double projected = Scale(result);
                if (global::System.Math.Abs(projected - mid) > mid * 2e-10 ||
                    global::System.Math.Abs(Evaluate(projected) - target) > target * 2e-8)
                    throw new ArithmeticException("Gamma inverse projection loses required accuracy.");
                return result;
            }
        }
        throw new ArithmeticException("Gamma inverse convergence not established.");
    }

    /// <summary>Versioned high-53-bit half-open Gamma inverse transform.</summary>
    public const string SamplingTransformId = "splitmix64-gamma-inverse-cdf/v1";

    /// <summary>Consumes exactly one raw word for a valid request. The explicit
    /// total numerical budget and the constructor tail budget bound inverse work.
    /// Zero maps to zero. Numerical refusal leaves the word consumed; no cache,
    /// redraw, rollback or clipping. Bitwise replay is runtime-profile scoped.</summary>
    public double Sample(SplitMix64Random generator, string transformId,
        int maxRawDraws, int maxNumericalSteps)
    {
        ArgumentNullException.ThrowIfNull(generator);
        if (!string.Equals(transformId, SamplingTransformId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported Gamma sampling transform.", nameof(transformId));
        if (maxRawDraws is < 1 or > 65536)
            throw new ArgumentOutOfRangeException(nameof(maxRawDraws));
        if (maxNumericalSteps is < 1 or > MaximumNumericalSteps)
            throw new ArgumentOutOfRangeException(nameof(maxNumericalSteps));
        return Quantile(generator.NextUnitInterval(), maxNumericalSteps);
    }

    // Positive lower incomplete-Gamma series. Subsequent ratios decrease;
    // bound the omitted series mass by a geometric tail.
    private double LowerSeries(double z, ref int steps, int limit)
    {
        double term = 1d / Shape, sum = term;
        int n = 0;
        while (true)
        {
            Step(ref steps, limit);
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
    private double UpperFraction(double z, ref int steps, int limit)
    {
        const double tiny = 1e-300;
        double b = z + 1d - Shape, c = 1d / tiny, d = 1d / b, h = d;
        int stable = 0;
        for (int i = 1; ; i++)
        {
            Step(ref steps, limit);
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
