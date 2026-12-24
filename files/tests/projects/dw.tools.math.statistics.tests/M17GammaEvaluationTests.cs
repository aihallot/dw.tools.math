using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17GammaEvaluationTests
{
    private static void Relative(double expected, double actual)
    {
        Assert.AreEqual(expected, actual, global::System.Math.Abs(expected) * 2e-8);
    }

    [TestMethod]
    public void FrozenIntegerShapeReferences()
    {
        var law = new GammaDistribution64(2d, 1d, 65536);
        double e = global::System.Math.Exp(-1d);
        Relative(1d - 2d * e, law.CumulativeProbability(1d));
        Relative(e, law.ProbabilityDensity(1d));
        Relative(11d * global::System.Math.Exp(-10d), law.SurvivalProbability(10d));
        Relative(5d * global::System.Math.Exp(-2d),
            new GammaDistribution64(3d, 1d, 65536).SurvivalProbability(2d));
    }

    [TestMethod]
    public void NonintegerShapeAndRateScaling()
    {
        // Gamma(3/2,1) CDF(1) from erf(1) - 2 exp(-1)/sqrt(pi).
        var law = new GammaDistribution64(1.5d, 2d, 65536);
        Relative(0.4275932955291202d, law.CumulativeProbability(0.5d));
        Relative(0.5724067044708798d, law.SurvivalProbability(0.5d));
        Relative(4d * global::System.Math.Exp(-1d) / global::System.Math.Sqrt(global::System.Math.PI),
            law.ProbabilityDensity(0.5d));
        // At z=4, upper tail from erfc(2) + 4 exp(-4)/sqrt(pi).
        Relative(0.004677734981047266d + 4d * global::System.Math.Exp(-4d) /
            global::System.Math.Sqrt(global::System.Math.PI), law.SurvivalProbability(2d));
    }

    [TestMethod]
    public void DirectSmallTailsAndUpperBoundary()
    {
        var law = new GammaDistribution64(2d, 1d, 65536);
        Relative(4.999999966666667e-17, law.CumulativeProbability(1e-8));
        Assert.AreEqual(1d, law.CumulativeProbability(64d));
        Relative(65d * global::System.Math.Exp(-64d), law.SurvivalProbability(64d));
        Relative(129d * global::System.Math.Exp(-128d), law.SurvivalProbability(128d));
        Assert.ThrowsExactly<ArithmeticException>(() => law.CumulativeProbability(129d));
    }

    [TestMethod]
    public void MaximumShapeIndependentFiniteErlangSum()
    {
        var law = new GammaDistribution64(32d, 1d, 65536);
        foreach (double z in new[] { 16d, 32d, 33d, 64d, 128d })
        {
            double term = 1d, sum = term;
            for (int k = 1; k < 32; k++)
            {
                term *= z / k;
                sum += term;
            }
            double q = global::System.Math.Exp(-z) * sum;
            Relative(q, law.SurvivalProbability(z));
            Relative(1d - q, law.CumulativeProbability(z));
            Relative(global::System.Math.Exp(-z) * term, law.ProbabilityDensity(z));
        }
    }

    [TestMethod]
    public void SupportBudgetsAndRefusals()
    {
        var law = new GammaDistribution64(2d, 1d, 65536);
        Assert.AreEqual(0d, law.ProbabilityDensity(-1d));
        Assert.AreEqual(0d, law.ProbabilityDensity(0d));
        Assert.AreEqual(0d, law.CumulativeProbability(0d));
        Assert.AreEqual(1d, law.SurvivalProbability(-1d));
        Assert.AreEqual(2d, new GammaDistribution64(1d, 2d, 65536).ProbabilityDensity(0d));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new GammaDistribution64(0d, 1d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new GammaDistribution64(33d, 1d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new GammaDistribution64(2d, 0d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new GammaDistribution64(2d, 1d, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.CumulativeProbability(double.NaN));
        Assert.ThrowsExactly<ArithmeticException>(() => new GammaDistribution64(2d, 1d, 1).CumulativeProbability(1d));
        Assert.ThrowsExactly<ArithmeticException>(() => law.CumulativeProbability(double.Epsilon));
    }
}
