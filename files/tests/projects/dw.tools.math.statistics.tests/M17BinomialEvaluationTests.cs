using System;
using System.Numerics;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17BinomialEvaluationTests
{
    [TestMethod]
    public void FrozenMassAndTailReferencesMatch()
    {
        var fair = new BinomialDistribution64(4, 0.5d, 14);
        Assert.AreEqual(3d / 8d, fair.ProbabilityMass(2), 1e-14);
        Assert.AreEqual(5d / 16d, fair.CumulativeProbability(1), 1e-14);
        Assert.AreEqual(5d / 16d, fair.SurvivalProbability(2), 1e-14);
        var biased = new BinomialDistribution64(8, 0.25d, 26);
        Assert.AreEqual(20412d / 65536d, biased.ProbabilityMass(2), 1e-14);
    }

    [TestMethod]
    public void ExactSmallWeightedSequenceEnumerationQualifiesBothTails()
    {
        for (int n = 1; n <= 8; n++)
        for (int successesWeight = 1; successesWeight <= 3; successesWeight++)
        {
            // Independent enumeration of sequences with integer path weights,
            // not the product's mode recurrence or special functions.
            var counts = new long[n + 1];
            long denominator = 1L << (2 * n);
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
                Assert.AreEqual((double)counts[k] / denominator, law.ProbabilityMass(k), 1e-14);
                Assert.AreEqual((double)lower / denominator, law.CumulativeProbability(k), 1e-14);
                Assert.AreEqual((double)(denominator - lower) / denominator, law.SurvivalProbability(k), 1e-14);
            }
            Assert.AreEqual(denominator, lower);
        }
    }

    [TestMethod]
    public void DegenerateLawsAndMathematicalSupportAreExact()
    {
        foreach (var law in new[] {
            new BinomialDistribution64(0, 0.5d, 1),
            new BinomialDistribution64(0, 1d, 1),
            new BinomialDistribution64(4, 0d, 1),
            new BinomialDistribution64(4, 1d, 1) })
        {
            int point = law.ProbabilityOfSuccess == 1d ? law.Trials : 0;
            Assert.AreEqual(1d, law.ProbabilityMass(point));
            Assert.AreEqual(0d, law.ProbabilityMass(point - 1));
            Assert.AreEqual(0d, law.CumulativeProbability(point - 1));
            Assert.AreEqual(1d, law.SurvivalProbability(point - 1));
            Assert.AreEqual(1d, law.CumulativeProbability(point));
            Assert.AreEqual(0d, law.SurvivalProbability(point));
        }
        var nondegenerate = new BinomialDistribution64(4, 0.5d, 14);
        Assert.AreEqual(0d, nondegenerate.ProbabilityMass(int.MinValue));
        Assert.AreEqual(0d, nondegenerate.ProbabilityMass(int.MaxValue));
        Assert.AreEqual(0d, nondegenerate.CumulativeProbability(-1));
        Assert.AreEqual(1d, nondegenerate.SurvivalProbability(-1));
        Assert.AreEqual(1d, nondegenerate.CumulativeProbability(4));
        Assert.AreEqual(0d, nondegenerate.SurvivalProbability(4));
    }

    [TestMethod]
    public void DirectTailStaysPositiveAfterLowerCdfRoundsToOne()
    {
        var rare = new BinomialDistribution64(4, 1e-20, 14);
        Assert.AreEqual(1d, rare.CumulativeProbability(0));
        Assert.AreEqual(4e-20, rare.SurvivalProbability(0), 8e-28);
        var fair = new BinomialDistribution64(1000, 0.5d, 3002);
        double expected = global::System.Math.ScaleB(1d, -1000);
        Assert.AreEqual(expected, fair.SurvivalProbability(999), expected * 2e-8);
        Assert.AreEqual(expected, fair.CumulativeProbability(0), expected * 2e-8);
        Assert.IsTrue(fair.SurvivalProbability(999) > 0d);
    }

    [TestMethod]
    public void MaximumTrialCentralMassMatchesExactIntegerReference()
    {
        const int n = 4096;
        const int k = n / 2;
        BigInteger coefficient = BigInteger.One;
        for (int i = 1; i <= k; i++)
            coefficient = coefficient * (n - i + 1) / i;
        // Keep 60 fractional bits of C(n,k)/2^n; discarded error < 2^-60.
        double expected = global::System.Math.ScaleB((double)(coefficient >> (n - 60)), -60);
        var law = new BinomialDistribution64(n, 0.5d, 3 * n + 2);
        Assert.AreEqual(expected, law.ProbabilityMass(k), expected * 2e-8);
        Assert.AreEqual((1d - expected) / 2d, law.CumulativeProbability(k - 1), 2e-12);
        Assert.AreEqual((1d - expected) / 2d, law.SurvivalProbability(k), 2e-12);
        Assert.AreEqual(1d, law.CumulativeProbability(k) + law.SurvivalProbability(k), 2e-12);
    }

    [TestMethod]
    public void InvalidParametersAndFixedTableBudgetRefuse()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(-1, 0.5d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4097, 0.5d, 65_536));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4, double.NaN, 14));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4, double.PositiveInfinity, 14));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4, -0.01d, 14));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4, 1.01d, 14));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4, 0.5d, 13));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(0, 0d, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(0, 0d, 65_537));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BinomialDistribution64(4096, 0.5d, 3 * 4096 + 1));
    }

    [TestMethod]
    public void PositiveUnderflowAndSubnormalResultsDoNotBecomeSupportZero()
    {
        var fair = new BinomialDistribution64(4096, 0.5d, 3 * 4096 + 2);
        Assert.ThrowsExactly<ArithmeticException>(() => fair.ProbabilityMass(4096));
        Assert.ThrowsExactly<ArithmeticException>(() => fair.CumulativeProbability(0));
        Assert.ThrowsExactly<ArithmeticException>(() => fair.SurvivalProbability(4095));
        var rare = new BinomialDistribution64(1, double.Epsilon, 5);
        Assert.ThrowsExactly<ArithmeticException>(() => rare.ProbabilityMass(1));
        Assert.ThrowsExactly<ArithmeticException>(() => rare.SurvivalProbability(0));
        Assert.AreEqual(0d, fair.ProbabilityMass(4097));
    }
}
