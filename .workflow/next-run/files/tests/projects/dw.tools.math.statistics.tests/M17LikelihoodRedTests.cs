using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17LikelihoodRedTests
{
    [TestMethod]
    public void BernoulliMassSupportsLiteralLikelihoodReferences()
    {
        var b = new BernoulliDistribution64(0.25d);
        Assert.AreEqual(0.1875d, b.ProbabilityMass(1) * b.ProbabilityMass(0));
        Assert.AreEqual(-1.6739764335716716d, global::System.Math.Log(b.ProbabilityMass(1)) + global::System.Math.Log(b.ProbabilityMass(0)), 1e-14);
        Assert.AreEqual(0d, new BernoulliDistribution64(0d).ProbabilityMass(1));
    }
    [TestMethod]
    public void NormalDensitySupportsLiteralLogReference()
    {
        var n = new NormalDistribution64(0d, 1d, 4097);
        Assert.AreEqual(-2.3378770664093453d, global::System.Math.Log(n.ProbabilityDensity(0d)) + global::System.Math.Log(n.ProbabilityDensity(1d)), 1e-14);
        Assert.AreEqual(3.989422804014327d, new NormalDistribution64(0d, 0.1d, 4097).ProbabilityDensity(0d), 1e-14);
        Assert.ThrowsExactly<ArithmeticException>(() => n.ProbabilityDensity(9d));
    }
}
