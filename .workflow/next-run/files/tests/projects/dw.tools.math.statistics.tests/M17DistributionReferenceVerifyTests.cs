using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17DistributionReferenceVerifyTests
{
    private const int B=65536;
    private static void Near(double expected,double actual) => Assert.AreEqual(expected,actual,global::System.Math.Abs(expected)*2e-8);
    [TestMethod] public void NormalReferences()
    {
        var d=new NormalDistribution64(0,1,B);
        Near(0.5,d.CumulativeProbability(0)); // N01
        Near(0.3989422804014327,d.ProbabilityDensity(0)); // N02
        Assert.AreEqual(0d,d.Quantile(0.5,B),2e-8); // N03
        Near(0.15865525393145705,d.CumulativeProbability(-1)); // ND01
        Near(6.220960574271784e-16,d.SurvivalProbability(8)); // ND02
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new NormalDistribution64(0,0,B)); // ND03
        Near(0.8413447460685429,d.CumulativeProbability(1)); // NN01
        Near(0.15865525393145705,d.SurvivalProbability(1)); // NN02
    }
    [TestMethod] public void BinomialReferences()
    {
        var d=new BinomialDistribution64(4,0.5,B);
        Near(3d/8,d.ProbabilityMass(2)); // B01
        Near(5d/16,d.CumulativeProbability(1)); // B02
        Assert.AreEqual(2,d.Quantile(0.5,B,4096)); // B03
        Near(1,new BinomialDistribution64(0,0.5,B).ProbabilityMass(0)); // BD01
        Near(1,new BinomialDistribution64(4,0,B).ProbabilityMass(0)); // BD02
        Near(1,new BinomialDistribution64(4,1,B).ProbabilityMass(4)); // BD03
        Near(5d/16,d.SurvivalProbability(2)); // BD04
        Near(20412d/65536,new BinomialDistribution64(8,0.25,B).ProbabilityMass(2)); // BN01
    }
    [TestMethod] public void PoissonReferences()
    {
        var d=new PoissonDistribution64(2,B);
        Near(0.1353352832366127,d.ProbabilityMass(0)); // P01
        Near(0.4060058497098381,d.CumulativeProbability(1)); // P02
        Assert.AreEqual(2,d.Quantile(0.5)); // P03
        Near(1,new PoissonDistribution64(0,B).ProbabilityMass(0)); // PD01
        Near(0.5939941502901619,d.SurvivalProbability(1)); // PD02
        Near(0.2706705664732254,d.ProbabilityMass(2)); // PN01
    }
    [TestMethod] public void ExponentialReferences()
    {
        var d=new ExponentialDistribution64(2);
        Near(0.5,d.CumulativeProbability(0.34657359027997265)); // E01
        Near(2,d.ProbabilityDensity(0)); // E02
        Near(0.34657359027997265,d.Quantile(0.5)); // E03
        Near(4.248354255291589e-18,d.SurvivalProbability(20)); // ED01
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new ExponentialDistribution64(0)); // ED02
        Near(9.999999999995e-13,new ExponentialDistribution64(1).CumulativeProbability(1e-12)); // EN01
    }
    [TestMethod] public void GammaReferences()
    {
        var d=new GammaDistribution64(2,1,B);
        Near(0.26424111765711536,d.CumulativeProbability(1)); // G01
        Near(0.36787944117144233,d.ProbabilityDensity(1)); // G02
        Near(0.34657359027997265,new GammaDistribution64(1,2,B).Quantile(0.5,B)); // G03
        Near(0.0004993992273873334,d.SurvivalProbability(10)); // GD01
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new GammaDistribution64(0,1,B)); // GD02
        Near(0.6766764161830635,new GammaDistribution64(3,1,B).SurvivalProbability(2)); // GN01
    }
    [TestMethod] public void BetaReferences()
    {
        var d=new BetaDistribution64(2,2,B);
        Near(0.5,d.CumulativeProbability(0.5)); // A01
        Near(1.5,d.ProbabilityDensity(0.5)); // A02
        Near(0.5,d.Quantile(0.5,B)); // A03
        Near(5d/32,d.CumulativeProbability(0.25)); // AD01
        Near(5d/32,d.SurvivalProbability(0.75)); // AD02
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new BetaDistribution64(0,2,B)); // AD03
        Near(7d/8,new BetaDistribution64(1,3,B).CumulativeProbability(0.5)); // AN01
        Near(1d/8,new BetaDistribution64(3,1,B).CumulativeProbability(0.5)); // AN02
    }
}
