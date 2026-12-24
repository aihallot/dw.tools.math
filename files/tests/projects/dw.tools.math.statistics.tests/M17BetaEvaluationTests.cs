using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17BetaEvaluationTests
{
    [TestMethod] public void UniformAndSupport()
    {
        var d=new BetaDistribution64(1,1,65536);
        Assert.AreEqual(1d,d.ProbabilityDensity(0d));
        Assert.AreEqual(1d,d.ProbabilityDensity(0.25),2e-8);
        Assert.AreEqual(0.25,d.CumulativeProbability(0.25),2e-12);
        Assert.AreEqual(0.75,d.SurvivalProbability(0.25),2e-12);
        Assert.AreEqual(0d,d.ProbabilityDensity(-1));
        Assert.AreEqual(1d,d.CumulativeProbability(2));
        Assert.AreEqual(0d,d.SurvivalProbability(1));
    }
    [TestMethod] public void PolynomialReference()
    {
        var d=new BetaDistribution64(2,3,65536);
        Assert.AreEqual(1.6875,d.ProbabilityDensity(0.25),2e-8);
        Assert.AreEqual(0.26171875,d.CumulativeProbability(0.25),2e-12);
        Assert.AreEqual(0.73828125,d.SurvivalProbability(0.25),2e-12);
    }
    [TestMethod] public void DirectSmallTails()
    {
        var left=new BetaDistribution64(32,1,65536);
        var right=new BetaDistribution64(1,32,65536);
        double expected=global::System.Math.Pow(0.125,32);
        Assert.AreEqual(expected,left.CumulativeProbability(0.125),expected*2e-8);
        Assert.AreEqual(expected,right.SurvivalProbability(0.875),expected*2e-8);
    }
    [TestMethod] public void FractionalAndMaximumShapes()
    {
        var d=new BetaDistribution64(1.5,1,65536);
        Assert.AreEqual(0.125,d.CumulativeProbability(0.25),2e-12);
        Assert.AreEqual(0.75,d.ProbabilityDensity(0.25),2e-8);
        Assert.AreEqual(0.5,new BetaDistribution64(32,32,65536).CumulativeProbability(0.5),2e-12);
    }
    [TestMethod] public void Refusals()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new BetaDistribution64(0.5,1,65536));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new BetaDistribution64(1,33,65536));
        var d=new BetaDistribution64(2,2,1);
        Assert.ThrowsExactly<ArithmeticException>(()=>d.CumulativeProbability(0.5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>d.ProbabilityDensity(double.NaN));
    }
}
