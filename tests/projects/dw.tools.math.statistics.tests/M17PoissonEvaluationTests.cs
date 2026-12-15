using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17PoissonEvaluationTests
{
    [TestMethod]
    public void FrozenAnalyticReferences()
    {
        var law = new PoissonDistribution64(2d, 4096);
        Assert.AreEqual(0.1353352832366127d, law.ProbabilityMass(0), 1e-14);
        Assert.AreEqual(0.2706705664732254d, law.ProbabilityMass(2), 1e-14);
        Assert.AreEqual(0.4060058497098381d, law.CumulativeProbability(1), 1e-14);
        Assert.AreEqual(0.5939941502901619d, law.SurvivalProbability(1), 1e-14);
    }

    [TestMethod]
    public void DirectTailSurvivesRoundedLowerTail()
    {
        var law = new PoissonDistribution64(2d, 4096);
        // Independent decimal sum of exp(-2)*2^k/k!, k=41..60.
        decimal term = 0.1353352832366126918939994950m;
        // Scale first to avoid decimal underflow in the oracle.
        term *= 1000000000000000000000000000m;
        decimal sum = 0m;
        for (int k = 1; k <= 60; k++)
        {
            term = term * 2m / k;
            if (k >= 41) sum += term;
        }
        // The scaled decimal sum is representable at this tail.
        double expected = (double)sum * 1e-27;
        Assert.IsTrue(expected > 0d);
        Assert.AreEqual(expected, law.SurvivalProbability(40), expected * 2e-8);
    }

    [TestMethod]
    public void ZeroAndNegativeSupportAreAnalytic()
    {
        var law = new PoissonDistribution64(0d, 1);
        Assert.AreEqual(1d, law.ProbabilityMass(0));
        Assert.AreEqual(0d, law.ProbabilityMass(1));
        Assert.AreEqual(1d, law.CumulativeProbability(0));
        Assert.AreEqual(0d, law.SurvivalProbability(0));
        Assert.AreEqual(0d, law.CumulativeProbability(-1));
        Assert.AreEqual(1d, law.SurvivalProbability(-1));
    }

    [TestMethod]
    public void UpperBoundaryDoesNotTruncateLaw()
    {
        var law = new PoissonDistribution64(64d, 4096);
        Assert.IsTrue(law.SurvivalProbability(512) > 0d);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.ProbabilityMass(513));
    }

    [TestMethod]
    public void InvalidAndExhaustedWorkRefuse()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PoissonDistribution64(double.NaN, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PoissonDistribution64(65d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PoissonDistribution64(-1d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new PoissonDistribution64(1d, 0));
        var law = new PoissonDistribution64(2d, 1);
        Assert.ThrowsExactly<ArithmeticException>(() => law.SurvivalProbability(1));
        Assert.ThrowsExactly<ArithmeticException>(() => new PoissonDistribution64(1d, 4096).ProbabilityMass(512));
    }
}
