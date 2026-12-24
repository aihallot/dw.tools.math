using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17PoissonSamplingTests
{
    private const string Transform = "splitmix64-poisson-inverse-cdf/v1";

    [TestMethod]
    public void FrozenSeedZeroCrossingsAndReplay()
    {
        // First five high-53 uniforms are approximately .8833,.4315,.0264,.9709,.1063.
        // Independent lambda=2 CDF knots: .135335,.406006,.676676,.857123,.947347,.983436.
        var law = new PoissonDistribution64(2d, 65536);
        var random = new SplitMix64Random(0);
        var replay = SplitMix64Random.FromSnapshot(random.Snapshot());
        foreach (int expected in new[] {4,2,0,5,0})
        {
            Assert.AreEqual(expected, law.Sample(random, Transform, 1));
            Assert.AreEqual(expected, law.Sample(replay, Transform, 1));
        }
        Assert.AreEqual(5UL, random.Counter);
        Assert.AreEqual(random.Snapshot(), replay.Snapshot());
    }

    [TestMethod]
    public void ZeroLawConsumesOneWord()
    {
        var random = new SplitMix64Random(0);
        Assert.AreEqual(0, new PoissonDistribution64(0d, 1).Sample(random, Transform, 1));
        Assert.AreEqual(1UL, random.Counter);
    }

    [TestMethod]
    public void InvalidRequestsDoNotDraw()
    {
        var law = new PoissonDistribution64(2d, 65536);
        var random = new SplitMix64Random(0);
        Assert.ThrowsExactly<ArgumentNullException>(() => law.Sample(null!, Transform, 1));
        Assert.ThrowsExactly<ArgumentException>(() => law.Sample(random, "unknown", 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 65537));
        Assert.AreEqual(0UL, random.Counter);
    }

    [TestMethod]
    public void InverseBudgetRefusalConsumesWordWithoutRetry()
    {
        var random = new SplitMix64Random(0);
        Assert.ThrowsExactly<ArithmeticException>(() => new PoissonDistribution64(2d, 1).Sample(random, Transform, 1));
        Assert.AreEqual(1UL, random.Counter);
    }

    [TestMethod]
    public void ExhaustedCounterDoesNotWrap()
    {
        var random = new SplitMix64Random(0, ulong.MaxValue);
        Assert.ThrowsExactly<InvalidOperationException>(() => new PoissonDistribution64(2d, 65536).Sample(random, Transform, 1));
        Assert.AreEqual(ulong.MaxValue, random.Counter);
    }
}
