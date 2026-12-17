using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Signed standardized difference and two-sided normal-reference probability.</summary>
public sealed record NormalMeanComparisonResult64(double ZStatistic, double TwoSidedPValue);

/// <summary>Caller asserts independent normal samples with known population variances; null difference is zero.</summary>
public static class ComparisonStatistics64
{
    public static NormalMeanComparisonResult64 NormalMeansKnownVariance(
        double mean1, double mean2, double sigma1, double sigma2, int count1, int count2, int maxTailSteps)
    {
        if (!double.IsFinite(mean1)) throw new ArgumentOutOfRangeException(nameof(mean1));
        if (!double.IsFinite(mean2)) throw new ArgumentOutOfRangeException(nameof(mean2));
        if (!double.IsFinite(sigma1) || sigma1 <= 0d) throw new ArgumentOutOfRangeException(nameof(sigma1));
        if (!double.IsFinite(sigma2) || sigma2 <= 0d) throw new ArgumentOutOfRangeException(nameof(sigma2));
        if (count1 is < 1 or > ConfidenceIntervalStatistics64.MaximumObservations) throw new ArgumentOutOfRangeException(nameof(count1));
        if (count2 is < 1 or > ConfidenceIntervalStatistics64.MaximumObservations) throw new ArgumentOutOfRangeException(nameof(count2));
        var normal = new NormalDistribution64(0d, 1d, maxTailSteps);
        double se1 = sigma1 / global::System.Math.Sqrt(count1), se2 = sigma2 / global::System.Math.Sqrt(count2);
        if (se1 <= 0d || se2 <= 0d) throw new ArithmeticException("Standard error projection collapsed.");
        double scale = global::System.Math.Max(se1, se2);
        double ratio = global::System.Math.Min(se1, se2) / scale;
        double norm = DescriptiveStatistics64.RequireFinite(scale * global::System.Math.Sqrt(1d + ratio * ratio));
        double difference = DescriptiveStatistics64.RequireFinite(mean1 - mean2);
        double z = DescriptiveStatistics64.RequireFinite(difference / norm);
        if (z == 0d && difference != 0d) throw new ArithmeticException("Comparison projection collapsed.");
        return new(z, 2d * normal.SurvivalProbability(global::System.Math.Abs(z)));
    }
}
