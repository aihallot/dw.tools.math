using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17NormalSamplingTests
{
    private const string Transform = "splitmix64-normal-box-muller/v1";

    [TestMethod]
    public void FrozenRawWordsAndLocationScale()
    {
        var random = new SplitMix64Random(0);
        var law = new NormalDistribution64(0d, 1d, 1);
        Assert.AreEqual(-0.45275774021745818d, law.Sample(random, Transform, 2, 1), 1e-14);
        Assert.AreEqual(2UL, random.Counter);
        Assert.AreEqual(0x06c45d188009454fUL, random.NextUInt64());
        Assert.AreEqual(10d + 2d * (-0.45275774021745818d),
            new NormalDistribution64(10d, 2d, 1).Sample(new SplitMix64Random(0), Transform, 2, 1), 1e-13);
    }

    [TestMethod]
    public void CheckpointReplayHasNoCachedSpare()
    {
        var law = new NormalDistribution64(0d, 1d, 1);
        var random = new SplitMix64Random(123, 7);
        var replay = SplitMix64Random.FromSnapshot(random.Snapshot());
        for (int i = 0; i < 16; i++)
            Assert.AreEqual(law.Sample(random, Transform, 2, 1), law.Sample(replay, Transform, 2, 1));
        Assert.AreEqual(39UL, random.Counter);
        Assert.AreEqual(random.NextUInt64(), replay.NextUInt64());
    }

    [TestMethod]
    public void InvalidRequestsDoNotDraw()
    {
        var law = new NormalDistribution64(0d, 1d, 1);
        var random = new SplitMix64Random(0);
        Assert.ThrowsExactly<ArgumentNullException>(() => law.Sample(null!, Transform, 2, 1));
        Assert.ThrowsExactly<ArgumentException>(() => law.Sample(random, "unknown", 2, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(random, Transform, 2, 0));
        Assert.AreEqual(0UL, random.Counter);
    }

    [TestMethod]
    public void ExhaustionAndProjectionRefusalRetainConsumedWords()
    {
        var law = new NormalDistribution64(0d, 1d, 1);
        var exhausted = new SplitMix64Random(0, ulong.MaxValue - 1);
        Assert.ThrowsExactly<InvalidOperationException>(() => law.Sample(exhausted, Transform, 2, 1));
        Assert.AreEqual(ulong.MaxValue, exhausted.Counter);
        var random = new SplitMix64Random(0);
        Assert.ThrowsExactly<ArithmeticException>(() => new NormalDistribution64(1e100, 1d, 1).Sample(random, Transform, 2, 1));
        Assert.AreEqual(2UL, random.Counter);
    }
}
