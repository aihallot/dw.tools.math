using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17NormalQuantileTests
{
    [TestMethod]
    public void IndependentStandardNormalQuantiles()
    {
        var law = new NormalDistribution64(0d, 1d, 4097);
        Assert.AreEqual(0d, law.Quantile(0.5d, 1));
        Assert.AreEqual(1.959963984540054d, law.Quantile(0.975d, 262144), 2e-8);
        Assert.AreEqual(-1.959963984540054d, law.Quantile(0.025d, 262144), 2e-8);
        Assert.AreEqual(-6.361340902404056d, law.Quantile(1e-10, 262144), 2e-8);
    }

    [TestMethod]
    public void LocationScaleProjection()
    {
        var law = new NormalDistribution64(10d, 2d, 4097);
        Assert.AreEqual(10d, law.Quantile(0.5d, 1));
        Assert.AreEqual(13.919927969080108d, law.Quantile(0.975d, 262144), 4e-8);
    }

    [TestMethod]
    public void InvalidEndpointsAndWorkRefuse()
    {
        var law = new NormalDistribution64(0d, 1d, 4097);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0d, 262144));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(1d, 262144));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(double.NaN, 262144));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0.5d, 0));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(0.975d, 4097));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(1e-20, 262144));
    }

    [TestMethod]
    public void UnrepresentableProjectionRefuses()
    {
        var law = new NormalDistribution64(1e100, 1d, 4097);
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(0.975d, 262144));
    }
}
