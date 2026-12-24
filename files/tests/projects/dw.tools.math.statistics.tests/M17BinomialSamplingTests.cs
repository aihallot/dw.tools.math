using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17BinomialSamplingTests
{
    private const string Transform = "splitmix64-binomial-bernoulli/v1";

    [TestMethod]
    public void SeedZeroFrozenRawWordsGiveThreeSuccessesInFiveTrials()
    {
        // First five raw words: e220a8397b1dcdaf, 6e789e6aa1b965f4,
        // 06c45d188009454f, f88bb8a8724c81ec, 1b39896a51a8749b.
        // Three are below the half-range threshold.
        var law = new BinomialDistribution64(5, 0.5d, 17);
        var random = new SplitMix64Random(0);
        Assert.AreEqual(3, law.Sample(random, Transform, 5, 5));
        Assert.AreEqual(5UL, random.Counter);
    }

    [TestMethod]
    public void DegenerateAndEmptyLawsRetainFixedDrawPolicy()
    {
        var random = new SplitMix64Random(0);
        Assert.AreEqual(0, new BinomialDistribution64(3, 0d, 1).Sample(random, Transform, 3, 3));
        Assert.AreEqual(3UL, random.Counter);
        Assert.AreEqual(3, new BinomialDistribution64(3, 1d, 1).Sample(random, Transform, 3, 3));
        Assert.AreEqual(6UL, random.Counter);
        Assert.AreEqual(0, new BinomialDistribution64(0, 0.5d, 1).Sample(random, Transform, 1, 1));
        Assert.AreEqual(6UL, random.Counter);
    }

    [TestMethod]
    public void ReplayFromNonzeroCheckpointMatchesRawWordComparison()
    {
        var law = new BinomialDistribution64(32, 0.25d, 98);
        var random = new SplitMix64Random(123, 17);
        var checkpoint = random.Snapshot();
        var oracle = SplitMix64Random.FromSnapshot(checkpoint);
        int expected = 0;
        for (int i = 0; i < 32; i++)
            if (oracle.NextUInt64() < (1UL << 62)) expected++;
        Assert.AreEqual(expected, law.Sample(random, Transform, 32, 32));
        var replay = SplitMix64Random.FromSnapshot(checkpoint);
        Assert.AreEqual(expected, law.Sample(replay, Transform, 32, 32));
        Assert.AreEqual(49UL, random.Counter);
        Assert.AreEqual(random.Snapshot(), replay.Snapshot());
    }

    [TestMethod]
    public void InvalidRequestsDoNotDraw()
    {
        var law = new BinomialDistribution64(3, 0.5d, 11);
        var random = new SplitMix64Random(0);
        Assert.ThrowsExactly<ArgumentNullException>(() => law.Sample(null!, Transform, 3, 3));
        Assert.ThrowsExactly<ArgumentException>(() => law.Sample(random, "unknown", 3, 3));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 2, 3));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 3, 2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 65537, 3));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 3, 65537));
        Assert.AreEqual(0UL, random.Counter);
    }

    [TestMethod]
    public void ExhaustionRetainsConsumedWordAndNeverWraps()
    {
        var law = new BinomialDistribution64(3, 0.5d, 11);
        var random = new SplitMix64Random(0, ulong.MaxValue - 1);
        Assert.ThrowsExactly<InvalidOperationException>(() => law.Sample(random, Transform, 3, 3));
        Assert.AreEqual(ulong.MaxValue, random.Counter);
        Assert.ThrowsExactly<InvalidOperationException>(() => law.Sample(random, Transform, 3, 3));
        Assert.AreEqual(ulong.MaxValue, random.Counter);
    }
}
