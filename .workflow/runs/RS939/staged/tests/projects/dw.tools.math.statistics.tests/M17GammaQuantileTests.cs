using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17GammaQuantileTests
{
    private static void Relative(double expected, double actual)
    {
        Assert.AreEqual(expected, actual, global::System.Math.Abs(expected) * 2e-8);
    }

    [TestMethod]
    public void ExponentialReductionAndSmallProbability()
    {
        var law = new GammaDistribution64(1d, 2d, 65536);
        Relative(global::System.Math.Log(2d) / 2d, law.Quantile(0.5d, 65536));
        Relative(5.0000000000025e-13, law.Quantile(1e-12, 65536));
        double p = 1d - global::System.Math.Pow(2d, -52d);
        Relative(26d * global::System.Math.Log(2d), law.Quantile(p, 65536));
    }

    [TestMethod]
    public void IndependentErlangAndHalfIntegerCrossings()
    {
        var law = new GammaDistribution64(2d, 1d, 65536);
        Relative(1.6783469900166607d, law.Quantile(0.5d, 65536));
        double p = 1d - 2d * global::System.Math.Exp(-1d);
        Relative(1d, law.Quantile(p, 65536));
        var fractional = new GammaDistribution64(1.5d, 2d, 65536);
        Relative(0.5d, fractional.Quantile(0.4275932955291202d, 65536));
    }

    [TestMethod]
    public void MaximumShapeIndependentTailAndMonotoneCrossings()
    {
        var law = new GammaDistribution64(32d, 1d, 65536);
        // Independent finite Erlang polynomial at scaled coordinate 64.
        double term = 1d, sum = term;
        for (int k = 1; k < 32; k++)
        {
            term *= 64d / k;
            sum += term;
        }
        double target = 1d - global::System.Math.Exp(-64d) * sum;
        Relative(64d, law.Quantile(target, 65536));
        double a = law.Quantile(0.1d, 65536);
        double b = law.Quantile(0.5d, 65536);
        double c = law.Quantile(0.9d, 65536);
        Assert.IsTrue(a < b && b < c);
        Relative(0.1d, law.CumulativeProbability(a));
        Relative(0.1d, law.SurvivalProbability(c));
    }

    [TestMethod]
    public void EndpointsBudgetsAndUnrepresentableProjection()
    {
        var law = new GammaDistribution64(2d, 1d, 65536);
        Assert.AreEqual(0d, law.Quantile(0d, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(1d, 65536));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(double.NaN, 65536));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Quantile(0.5d, 0));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(0.5d, 1));
        Assert.ThrowsExactly<ArithmeticException>(() => new GammaDistribution64(2d, 1d, 1).Quantile(0.5d, 65536));
        Assert.ThrowsExactly<ArithmeticException>(() => new GammaDistribution64(1d, double.Epsilon, 65536).Quantile(0.5d, 65536));
        Assert.ThrowsExactly<ArithmeticException>(() => law.Quantile(double.Epsilon, 65536));
    }
}
