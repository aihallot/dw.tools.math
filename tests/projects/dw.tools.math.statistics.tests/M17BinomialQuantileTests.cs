using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17BinomialQuantileTests
{
    [TestMethod]
    public void FrozenMedianAndExactThresholdNeighborsMatch()
    {
        var law = new BinomialDistribution64(4, 0.5d, 14);
        Assert.AreEqual(2, law.Quantile(0.5d, 6, 4096));
        Assert.AreEqual(1, law.Quantile(5d / 16d, 6, 4096));
        Assert.AreEqual(1, law.Quantile(global::System.Math.BitDecrement(5d / 16d), 6, 4096));
        Assert.AreEqual(2, law.Quantile(global::System.Math.BitIncrement(5d / 16d), 6, 4096));
        Assert.AreEqual(0, law.Quantile(1d / 16d, 6, 4096));
        Assert.AreEqual(1, law.Quantile(global::System.Math.BitIncrement(1d / 16d), 6, 4096));
    }

    [TestMethod]
    public void ExactSmallSequenceThresholdsAndAdjacentBinary64Values()
    {
        for (int n = 1; n <= 8; n++)
        for (int successesWeight = 1; successesWeight <= 3; successesWeight++)
        {
            var counts = new long[n + 1];
            long denominator = 1L << (2 * n);
            // Independent enumeration; does not use either product recurrence.
            for (int bits = 0; bits < (1 << n); bits++)
            {
                int successes = 0;
                long weight = 1;
                for (int step = 0; step < n; step++)
                {
                    bool hit = (bits & (1 << step)) != 0;
                    if (hit) successes++;
                    weight *= hit ? successesWeight : 4 - successesWeight;
                }
                counts[successes] += weight;
            }
            var law = new BinomialDistribution64(n, successesWeight / 4d, 3 * n + 2);
            long lower = 0;
            for (int k = 0; k <= n; k++)
            {
                lower += counts[k];
                double threshold = (double)lower / denominator;
                Assert.AreEqual(k, law.Quantile(threshold, n + 2, 4096));
                Assert.AreEqual(k, law.Quantile(global::System.Math.BitDecrement(threshold), n + 2, 4096));
                if (k < n)
                    Assert.AreEqual(k + 1, law.Quantile(global::System.Math.BitIncrement(threshold), n + 2, 4096));
            }
            Assert.AreEqual(denominator, lower);
        }
    }

    [TestMethod]
    public void EndpointAndDegenerateQuantilesUsePositiveSupport()
    {
        var general = new BinomialDistribution64(4, 0.5d, 14);
        Assert.AreEqual(0, general.Quantile(0d, 1, 2));
        Assert.AreEqual(4, general.Quantile(1d, 1, 2));
        foreach (var law in new[] {
            new BinomialDistribution64(0, 0.5d, 1),
            new BinomialDistribution64(0, 1d, 1),
            new BinomialDistribution64(4, 0d, 1),
            new BinomialDistribution64(4, 1d, 1) })
        {
            int point = law.ProbabilityOfSuccess == 1d ? law.Trials : 0;
            Assert.AreEqual(point, law.Quantile(0d, 1, 2));
            Assert.AreEqual(point, law.Quantile(0.5d, 1, 2));
            Assert.AreEqual(point, law.Quantile(1d, 1, 2));
        }
    }

    [TestMethod]
    public void ExactCrossingDoesNotMistakeRoundedNearOneCdfForOne()
    {
        // For n=60,p=1/2, survival(58)=61/2^60 and survival(57)=1831/2^60.
        // The target complement is 2^-53 = 128/2^60, strictly between them.
        var law = new BinomialDistribution64(60, 0.5d, 182);
        Assert.AreEqual(58, law.Quantile(global::System.Math.BitDecrement(1d), 62, 4096));
    }

    [TestMethod]
    public void ExactCrossingCanResolveSubnormalTargetWithoutRoundedCdf()
    {
        // At n=1100,p=1/2, the target 2^-1074 corresponds to numerator 2^26.
        // The sum through k=2 is 605551; adding C(1100,3) exceeds 2^26.
        var law = new BinomialDistribution64(1100, 0.5d, 3302);
        Assert.AreEqual(3, law.Quantile(double.Epsilon, 1102, 4096));
        Assert.ThrowsExactly<ArithmeticException>(() => law.CumulativeProbability(2));
    }

    [TestMethod]
    public void MaximumTrialFairMedianUsesExactBoundedWork()
    {
        var law = new BinomialDistribution64(4096, 0.5d, 3 * 4096 + 2);
        Assert.AreEqual(2048, law.Quantile(0.5d, 4098, 8192));
    }

    [TestMethod]
    public void InvalidRequestsAndUnsupportedExactComparisonsRefuse()
    {
        var law = new BinomialDistribution64(4, 0.5d, 14);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(double.NaN, 6, 4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(double.PositiveInfinity, 6, 4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(-0.1d, 6, 4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(1.1d, 6, 4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0.5d, 0, 4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0.5d, 65_537, 4096));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0.5d, 6, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0.5d, 6, 65_537));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(0.5d, 5, 4096));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(0.5d, 6, 2));
        var wide = new BinomialDistribution64(4096, 0.1d, 3 * 4096 + 2);
        Assert.ThrowsExactly<ArithmeticException>(() => wide.Quantile(0.5d, 4098, 65_536));
    }
}
