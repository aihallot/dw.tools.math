using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17PoissonQuantileTests
{
    [TestMethod]
    public void FrozenMedianAndIndependentCrossings()
    {
        var law = new PoissonDistribution64(2d, 65536);
        Assert.AreEqual(0, law.Quantile(0.1d));
        Assert.AreEqual(1, law.Quantile(0.2d));
        Assert.AreEqual(2, law.Quantile(0.5d));
        Assert.AreEqual(3, law.Quantile(0.8d));
        Assert.AreEqual(4, law.Quantile(0.9d));
    }

    [TestMethod]
    public void AmbiguousThresholdRefuses()
    {
        var law = new PoissonDistribution64(2d, 65536);
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(0.4060058497098381d));
    }

    [TestMethod]
    public void EndpointsAndInvalidInputs()
    {
        var law = new PoissonDistribution64(2d, 65536);
        Assert.AreEqual(0, law.Quantile(0d));
        Assert.AreEqual(0, new PoissonDistribution64(0d, 1).Quantile(1d));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(1d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(double.NaN));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(-1d));
    }

    [TestMethod]
    public void SharedWorkBudgetRefuses()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => new PoissonDistribution64(2d, 1).Quantile(0.5d));
    }
}
