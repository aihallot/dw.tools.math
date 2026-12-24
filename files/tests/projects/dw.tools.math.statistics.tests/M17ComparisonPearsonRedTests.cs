using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17ComparisonPearsonRedTests
{
    [TestMethod]
    public void NormalTailSupportsComparisonAndOneDegreePearsonReferences()
    {
        var n = new NormalDistribution64(0d, 1d, 4097);
        Assert.AreEqual(0.15729920705028513d, 2d*n.SurvivalProbability(global::System.Math.Sqrt(2d)), 1e-8);
        Assert.AreEqual(0.37109336952269756d, 2d*n.SurvivalProbability(global::System.Math.Sqrt(0.8d)), 1e-8);
        Assert.AreEqual(0.2059032107320683d, 2d*n.SurvivalProbability(global::System.Math.Sqrt(1.6d)), 1e-8);
    }
    [TestMethod]
    public void GammaTailSupportsTwoDegreePearsonReference()
    {
        var g = new GammaDistribution64(1d, 0.5d, 65536);
        Assert.AreEqual(0.0820849986238988d, g.SurvivalProbability(5d), 1e-8);
        Assert.AreEqual(1d, g.SurvivalProbability(0d));
        Assert.ThrowsExactly<ArithmeticException>(() => g.SurvivalProbability(257d));
    }
}
