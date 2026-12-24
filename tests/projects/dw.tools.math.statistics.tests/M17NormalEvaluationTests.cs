using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17NormalEvaluationTests
{
    [TestMethod]
    public void FrozenStandardNormalReferences()
    {
        var law = new NormalDistribution64(0d, 1d, 4097);
        Assert.AreEqual(0.5d, law.CumulativeProbability(0d));
        Assert.AreEqual(0.3989422804014327d, law.ProbabilityDensity(0d), 1e-14);
        Assert.AreEqual(0.15865525393145705d, law.CumulativeProbability(-1d), 2e-12);
        Assert.AreEqual(0.8413447460685429d, law.CumulativeProbability(1d), 2e-12);
        Assert.AreEqual(0.15865525393145705d, law.SurvivalProbability(1d), 2e-12);
    }

    [TestMethod]
    public void DirectExtremeTailMatchesIndependentReference()
    {
        var law = new NormalDistribution64(0d, 1d, 4097);
        const double expected = 6.220960574271784e-16;
        Assert.AreEqual(expected, law.SurvivalProbability(8d), expected * 2e-8);
        Assert.AreEqual(expected, law.CumulativeProbability(-8d), expected * 2e-8);
    }

    [TestMethod]
    public void LocationScaleAndSymmetry()
    {
        var law = new NormalDistribution64(10d, 2d, 4097);
        Assert.AreEqual(0.19947114020071635d, law.ProbabilityDensity(10d), 1e-14);
        Assert.AreEqual(0.15865525393145705d, law.CumulativeProbability(8d), 2e-12);
        Assert.AreEqual(law.CumulativeProbability(8d), law.SurvivalProbability(12d));
    }

    [TestMethod]
    public void InvalidDomainAndWorkRefuse()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new NormalDistribution64(0d, 0d, 4097));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new NormalDistribution64(double.NaN, 1d, 4097));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new NormalDistribution64(0d, 1d, 0));
        var law = new NormalDistribution64(0d, 1d, 4096);
        Assert.ThrowsExactly<ArithmeticException>(() => law.SurvivalProbability(1d));
        Assert.ThrowsExactly<ArithmeticException>(() => law.ProbabilityDensity(9d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.CumulativeProbability(double.NaN));
    }
}
