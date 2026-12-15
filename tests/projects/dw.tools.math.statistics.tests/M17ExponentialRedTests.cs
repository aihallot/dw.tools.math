using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17ExponentialRedTests
{
    [TestMethod]
    public void ExponentialProductMatchesIndependentMedian()
    {
        var law = new ExponentialDistribution64(2d);
        Assert.AreEqual(2d, law.Rate);
        Assert.AreEqual((double)(LnTwo() / 2m), law.Quantile(0.5d), 1e-14);
        Assert.AreEqual(0.5d, law.CumulativeProbability((double)(LnTwo() / 2m)), 1e-14);
        Assert.AreEqual(1d, law.ProbabilityDensity((double)(LnTwo() / 2m)), 1e-14);
    }

    [TestMethod]
    public void ExponentialProductPreservesSmallCdfAndDirectTail()
    {
        var law = new ExponentialDistribution64(1d);
        Assert.AreEqual((double)SmallCdf(0.000000000001m), law.CumulativeProbability(1e-12), 1e-24);
        Assert.AreEqual(4.248354255291589e-18, law.SurvivalProbability(40d), 1e-30);
        Assert.AreEqual(1.0000000000005e-12, law.Quantile(1e-12), 1e-24);
        Assert.AreEqual(1e-20, law.Quantile(1e-20), 1e-32);
        Assert.AreEqual((double)SmallCdf(0.5m), law.CumulativeProbability(0.5d), 1e-14);
        Assert.AreEqual((double)SmallCdf(0.500000000000001m), law.CumulativeProbability(0.500000000000001d), 1e-14);
        Assert.AreEqual((double)(53m * LnTwo()), law.Quantile(1d - 1d / 9007199254740992d), 1e-12);
    }

    [TestMethod]
    public void ExponentialProductSupportAndRefusals()
    {
        var law = new ExponentialDistribution64(2d);
        Assert.AreEqual(0d, law.ProbabilityDensity(-1d));
        Assert.AreEqual(0d, law.CumulativeProbability(-1d));
        Assert.AreEqual(1d, law.SurvivalProbability(-1d));
        Assert.AreEqual(2d, law.ProbabilityDensity(0d));
        Assert.AreEqual(0d, law.Quantile(0d));
        Assert.IsTrue(law.SurvivalProbability(350d) > 0d);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ExponentialDistribution64(0d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ExponentialDistribution64(double.NaN));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(1d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.CumulativeProbability(double.PositiveInfinity));
        Assert.ThrowsExactly<ArithmeticException>(() => law.SurvivalProbability(351d));
        Assert.ThrowsExactly<ArithmeticException>(() => new ExponentialDistribution64(1e-300).ProbabilityDensity(4e302));
        Assert.ThrowsExactly<ArithmeticException>(() => new ExponentialDistribution64(double.Epsilon).Quantile(0.5d));
        Assert.ThrowsExactly<ArithmeticException>(() => new ExponentialDistribution64(double.Epsilon).CumulativeProbability(0.5d));
        Assert.ThrowsExactly<ArithmeticException>(() => new ExponentialDistribution64(double.MaxValue).Quantile(double.Epsilon));
    }

    private static decimal LnTwo()
    {
        decimal sum = 0m, term = 1m / 3m;
        for (int k = 0; k < 40; k++)
        {
            sum += term / (2 * k + 1);
            term /= 9m;
        }
        return 2m * sum;
    }

    private static decimal SmallCdf(decimal z)
    {
        decimal term = z, sum = z;
        for (int k = 2; k <= 32; k++)
        {
            term *= -z / k;
            sum += term;
        }
        return sum;
    }

    [TestMethod]
    public void MedianReferenceMatchesIndependentLogSeries()
    {
        Assert.IsTrue(decimal.Abs(LnTwo() / 2m - 0.3465735902799726547086160607m) < 0.000000000000000000000000001m);
        Assert.IsTrue(decimal.Abs(SmallCdf(LnTwo()) - 0.5m) < 0.00000000000000000000000001m);
    }

    [TestMethod]
    public void SmallCdfReferenceRetainsCancellationSensitiveValue()
    {
        Assert.IsTrue(decimal.Abs(SmallCdf(0.000000000001m) - 0.0000000000009999999999995m) < 0.000000000000000000000000001m);
    }

    [TestMethod]
    public void DirectTailReferenceRemainsPositive()
    {
        decimal e = 1m - SmallCdf(0.5m);
        decimal tail = 1m;
        for (int k = 0; k < 80; k++) tail *= e;
        Assert.IsTrue(tail > 0m);
        Assert.IsTrue(decimal.Abs(tail - 0.0000000000000000042483542553m) < 0.000000000000000000000000001m);
    }

    [TestMethod]
    public void EndpointAndReplayReferencesAreExplicit()
    {
        Assert.AreEqual(2m, 2m * (1m - SmallCdf(0m)));
        Assert.AreEqual(0m, SmallCdf(0m));
        Assert.IsTrue(decimal.Abs(53m * LnTwo() - 36.736800569677101399113302437m) < 0.000000000000000000000001m);
    }
}
