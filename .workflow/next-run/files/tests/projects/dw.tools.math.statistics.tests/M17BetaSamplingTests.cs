using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17BetaSamplingTests
{
    private const string Transform = "splitmix64-beta-inverse-cdf/v1";
    private const int Budget = 65536;

    [TestMethod]
    public void OneWordPowerReductionAndZeroEndpoint()
    {
        Assert.AreEqual(Transform,
            typeof(BetaDistribution64).GetField(nameof(BetaDistribution64.SamplingTransformId))!
                .GetRawConstantValue());
        const ulong raw = 0xe220a8397b1dcdafUL;
        Assert.AreEqual(raw, new SplitMix64Random(0UL).NextUInt64());
        double u = (raw >> 11) / 9007199254740992d;
        double expected = global::System.Math.Sqrt(u);
        var generator = new SplitMix64Random(0UL);
        var law = new BetaDistribution64(2d, 1d, Budget);
        Assert.AreEqual(expected, law.Sample(generator, Transform, Budget, Budget), expected * 2e-8);
        Assert.AreEqual(1UL, generator.Counter);
        Assert.AreEqual(0x6e789e6aa1b965f4UL, generator.NextUInt64());
        const ulong zeroSeed = 0x61c8864680b583ebUL;
        Assert.AreEqual(0UL, new SplitMix64Random(zeroSeed).NextUInt64());
        var zero = new SplitMix64Random(zeroSeed);
        Assert.AreEqual(0d, law.Sample(zero, Transform, 1, 1));
        Assert.AreEqual(1UL, zero.Counter);
    }

    [TestMethod]
    public void IndependentPolynomialCrossing()
    {
        const ulong raw = 0xe220a8397b1dcdafUL;
        double u = (raw >> 11) / 9007199254740992d;
        var generator = new SplitMix64Random(0UL);
        double value = new BetaDistribution64(2d, 3d, Budget).Sample(generator, Transform, 1, Budget);
        double x = value;
        Assert.AreEqual(u, 6d*x*x-8d*x*x*x+3d*x*x*x*x, 2e-8);
        Assert.AreEqual(1UL, generator.Counter);
    }

    [TestMethod]
    public void CheckpointReplayHasNoHiddenState()
    {
        var original = new SplitMix64Random(0UL);
        var law = new BetaDistribution64(1.5d, 2d, Budget);
        _ = law.Sample(original, Transform, 1, Budget);
        var encoded = SplitMix64PositionCodec.Format(original.Snapshot());
        var resumed = SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(encoded));
        for (int i = 0; i < 8; i++)
        {
            double left = law.Sample(original, Transform, 1, Budget);
            double right = new BetaDistribution64(1.5d, 2d, Budget).Sample(resumed, Transform, 1, Budget);
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(left), BitConverter.DoubleToInt64Bits(right));
            Assert.IsTrue(double.IsFinite(left) && left >= 0d && left <= 1d);
        }
        Assert.AreEqual(9UL, original.Counter);
        Assert.AreEqual(original.Snapshot(), resumed.Snapshot());
        Assert.AreEqual(original.NextUInt64(), resumed.NextUInt64());
    }

    [TestMethod]
    public void InvalidRequestsAndCounterExhaustionDoNotDraw()
    {
        var law = new BetaDistribution64(2d, 1d, Budget);
        var generator = new SplitMix64Random(42UL);
        var before = generator.Snapshot();
        Assert.ThrowsExactly<ArgumentNullException>(() => law.Sample(null!, Transform, 1, Budget));
        Assert.ThrowsExactly<ArgumentException>(() => law.Sample(generator, "unknown/v1", 1, Budget));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 0, Budget));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 65537, Budget));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 1, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 1, 65537));
        Assert.AreEqual(before, generator.Snapshot());
        var exhausted = new SplitMix64Random(0UL, ulong.MaxValue);
        Assert.ThrowsExactly<InvalidOperationException>(() => law.Sample(exhausted, Transform, 1, Budget));
        Assert.AreEqual(ulong.MaxValue, exhausted.Counter);
    }

    [TestMethod]
    public void NumericalRefusalConsumesOneWordWithoutRollbackOrRetry()
    {
        var generator = new SplitMix64Random(0UL);
        var law = new BetaDistribution64(2d, 1d, Budget);
        Assert.ThrowsExactly<ArithmeticException>(() => law.Sample(generator, Transform, 1, 1));
        Assert.AreEqual(1UL, generator.Counter);
        Assert.AreEqual(0x6e789e6aa1b965f4UL, generator.NextUInt64());
    }
}
