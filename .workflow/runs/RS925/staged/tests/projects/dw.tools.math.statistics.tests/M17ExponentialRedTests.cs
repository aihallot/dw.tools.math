using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17ExponentialRedTests
{
    [TestMethod]
    public void ObserveExponentialTypeAbsentBeforeGreen()
    {
        Assert.IsNull(typeof(BernoulliDistribution64).Assembly.GetType(
            "Dw.Tools.Math.Statistics.ExponentialDistribution64"));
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
