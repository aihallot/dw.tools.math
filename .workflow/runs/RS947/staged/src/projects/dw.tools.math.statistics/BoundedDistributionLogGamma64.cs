using System;
namespace Dw.Tools.Math.Statistics;

/// <summary>Internal distribution log normalization for shape arguments in [1,64].
/// Preserves the existing recurrence and Stirling evaluation order.</summary>
internal static class BoundedDistributionLogGamma64
{
    internal static double Evaluate(double x, ref int steps, int limit)
    {
        if(!double.IsFinite(x)||x<1d||x>64d)throw new ArgumentOutOfRangeException(nameof(x));
        double shift = 0d;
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
    private static void Step(ref int steps,int limit)
    {
        if(steps>=limit)throw new ArithmeticException("Distribution log normalization work budget exhausted.");
        steps++;
    }
}
