using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17BetaQuantileTests
{
    [TestMethod] public void UniformAndEndpoints()
    {
        var d=new BetaDistribution64(1,1,65536);
        Assert.AreEqual(0d,d.Quantile(0,1));
        Assert.AreEqual(1d,d.Quantile(1,1));
        foreach(double p in new[]{1e-12,0.25,0.5,0.875})
            Assert.AreEqual(p,d.Quantile(p,65536),p*2e-8);
    }
    [TestMethod] public void IndependentPowerReferences()
    {
        var d=new BetaDistribution64(2,1,65536);
        Assert.AreEqual(0.25,d.Quantile(0.0625,65536),2e-8);
        var e=new BetaDistribution64(1,2,65536);
        Assert.AreEqual(0.75,e.Quantile(0.9375,65536),2e-8);
    }
    [TestMethod] public void PolynomialAndSymmetry()
    {
        var d=new BetaDistribution64(2,3,65536);
        Assert.AreEqual(0.25,d.Quantile(0.26171875,65536),2e-8);
        Assert.AreEqual(0.5,new BetaDistribution64(32,32,65536).Quantile(0.5,65536),2e-8);
    }
    [TestMethod] public void Refusals()
    {
        var d=new BetaDistribution64(2,2,65536);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>d.Quantile(double.NaN,65536));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>d.Quantile(1.1,65536));
        Assert.ThrowsExactly<ArithmeticException>(()=>d.Quantile(0.5,1));
    }
}
