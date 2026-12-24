using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Pearson statistic, degrees of freedom and asymptotic upper-tail probability, not an exact test.</summary>
public sealed record PearsonTestResult64(double Statistic, int DegreesOfFreedom, double AsymptoticPValue);

/// <summary>Bounded Pearson tests without fitted parameters, sparse pooling or decision thresholds.</summary>
public static class PearsonStatistics64
{
    private const int MaximumTotal = 4096;
    private const int MaximumDimension = 65;

    public static PearsonTestResult64 GoodnessOfFit(ReadOnlySpan<int> observed, ReadOnlySpan<double> expected, int maxTailSteps)
    {
        if (observed.Length is < 2 or > MaximumDimension) throw new ArgumentOutOfRangeException(nameof(observed));
        if (expected.Length != observed.Length) throw new ArgumentException("Expected and observed lengths differ.", nameof(expected));
        int total = 0;
        double expectedTotal = 0d, expectedCorrection = 0d, statistic = 0d, correction = 0d;
        for (int i = 0; i < observed.Length; i++)
        {
            if (observed[i] < 0 || observed[i] > MaximumTotal - total) throw new ArgumentOutOfRangeException(nameof(observed));
            total += observed[i];
            if (!double.IsFinite(expected[i]) || expected[i] < 5d || expected[i] > MaximumTotal)
                throw new ArgumentOutOfRangeException(nameof(expected));
            DescriptiveStatistics64.Accumulate(expected[i], ref expectedTotal, ref expectedCorrection);
            AccumulateCell(observed[i], expected[i], ref statistic, ref correction);
        }
        if (DescriptiveStatistics64.RequireFinite(expectedTotal + expectedCorrection) != total)
            throw new ArgumentException("Expected and observed totals differ.", nameof(expected));
        return EvaluateTail(DescriptiveStatistics64.RequireFinite(statistic + correction), observed.Length - 1, maxTailSteps);
    }

    public static PearsonTestResult64 Independence(int[][] observed, int maxTailSteps)
    {
        ArgumentNullException.ThrowIfNull(observed);
        if (observed.Length is < 2 or > MaximumDimension || observed[0] is null)
            throw new ArgumentOutOfRangeException(nameof(observed));
        int rows = observed.Length, columns = observed[0].Length;
        if (columns is < 2 or > MaximumDimension || rows * columns > MaximumTotal || (rows - 1) * (columns - 1) > 64)
            throw new ArgumentOutOfRangeException(nameof(observed));
        int[] rowTotals = new int[rows], columnTotals = new int[columns];
        int total = 0;
        for (int r = 0; r < rows; r++)
        {
            var row = observed[r];
            if (row is null || row.Length != columns) throw new ArgumentException("Table must be rectangular.", nameof(observed));
            for (int c = 0; c < columns; c++)
            {
                int count = row[c];
                if (count < 0 || count > MaximumTotal - total) throw new ArgumentOutOfRangeException(nameof(observed));
                total += count;
                rowTotals[r] += count;
                columnTotals[c] += count;
            }
        }
        if (total == 0 || Array.Exists(rowTotals, value => value == 0) || Array.Exists(columnTotals, value => value == 0))
            throw new ArgumentException("Positive margins required.", nameof(observed));
        double statistic = 0d, correction = 0d;
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
            {
                double expected = (double)rowTotals[r] * columnTotals[c] / total;
                if (expected < 5d) throw new ArgumentException("Expected cell below five.", nameof(observed));
                AccumulateCell(observed[r][c], expected, ref statistic, ref correction);
            }
        return EvaluateTail(DescriptiveStatistics64.RequireFinite(statistic + correction), (rows - 1) * (columns - 1), maxTailSteps);
    }

    private static void AccumulateCell(int observed, double expected, ref double statistic, ref double correction)
    {
        double difference = observed - expected;
        DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(difference * difference / expected), ref statistic, ref correction);
    }

    private static PearsonTestResult64 EvaluateTail(double statistic, int df, int maxTailSteps)
    {
        double p = df == 1
            ? 2d * new NormalDistribution64(0d, 1d, maxTailSteps).SurvivalProbability(global::System.Math.Sqrt(statistic))
            : new GammaDistribution64(df / 2d, 0.5d, maxTailSteps).SurvivalProbability(statistic);
        return new(statistic, df, p);
    }
}
