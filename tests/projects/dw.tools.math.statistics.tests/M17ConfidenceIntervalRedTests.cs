using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17ConfidenceIntervalRedTests
{
    [TestMethod]
    public void ExistingNormalInverseSupportsLiteralCriticalValues()
    {
        var n = new NormalDistribution64(0d, 1d, 4097);
        Assert.AreEqual(1.959963984540054d, n.Quantile(0.975d, 262144), 1e-8);
        Assert.AreEqual(1.6448536269514722d, n.Quantile(0.95d, 262144), 1e-8);
        Assert.AreEqual(2.5758293035489004d, n.Quantile(0.995d, 262144), 1e-8);
    }
    [TestMethod]
    public void ExistingInverseRefusesEndpointsAndInsufficientBudget()
    {
        var n = new NormalDistribution64(0d, 1d, 4097);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => n.Quantile(1d, 262144));
        Assert.ThrowsExactly<ArithmeticException>(() => n.Quantile(0.975d, 1));
    }
}
