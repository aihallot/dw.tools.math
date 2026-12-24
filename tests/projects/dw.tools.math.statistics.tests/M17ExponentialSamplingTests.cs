using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17ExponentialSamplingTests
{
    private const string Transform = "splitmix64-exponential-inverse-cdf/v1";

    [TestMethod]
    public void TransformAndEndpointWordsHaveExactIndependentWitnesses()
    {
        Assert.AreEqual(Transform,
            typeof(ExponentialDistribution64).GetField(nameof(ExponentialDistribution64.SamplingTransformId))!
                .GetRawConstantValue());
        // Seeds are frozen inverse-mix witnesses; raw outputs are independently checked.
        AssertEndpoint(0x61c8864680b583ebUL, 0x0000000000000000UL, 0d, 0d);
        AssertEndpoint(0x207400b0b9f87a70UL, 0x0000000000000800UL,
            5.5511151231257830102669494424e-17, 1e-30);
        AssertEndpoint(0x2fedf1efce1d5545UL, 0x8000000000000000UL,
            0.3465735902799726547086160607d, 1e-14);
        AssertEndpoint(0x31628af67b2131abUL, 0xffffffffffffffffUL,
            18.3684002848385506995566512185d, 1e-12);
    }

    private static void AssertEndpoint(ulong seed, ulong raw, double expected, double tolerance)
    {
        Assert.AreEqual(raw, new SplitMix64Random(seed).NextUInt64());
        var generator = new SplitMix64Random(seed);
        var law = new ExponentialDistribution64(2d);
        var sample = law.Sample(generator, Transform, 1, 1);
        Assert.AreEqual(expected, sample, tolerance);
        Assert.AreEqual(1UL, generator.Counter);
        if (expected > 0d) Assert.IsTrue(sample > 0d);
    }

    [TestMethod]
    public void CheckpointReplayUsesIdenticalSamplesAndNextWords()
    {
        var law = new ExponentialDistribution64(2d);
        var original = new SplitMix64Random(0UL);
        _ = law.Sample(original, Transform, 1, 1);
        var checkpoint = SplitMix64PositionCodec.Format(original.Snapshot());
        var resumed = SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(checkpoint));
        for (int i = 0; i < 16; i++)
        {
            double left = law.Sample(original, Transform, 1, 1);
            double right = law.Sample(resumed, Transform, 1, 1);
            Assert.AreEqual(BitConverter.DoubleToInt64Bits(left), BitConverter.DoubleToInt64Bits(right));
            Assert.IsTrue(double.IsFinite(left) && left >= 0d);
        }
        Assert.AreEqual(17UL, original.Counter);
        Assert.AreEqual(original.Snapshot(), resumed.Snapshot());
        Assert.AreEqual(original.NextUInt64(), resumed.NextUInt64());
    }

    [TestMethod]
    public void LegacyRawStreamConsumesExactlyOneWordWithoutCache()
    {
        var generator = new SplitMix64Random(0UL);
        var law = new ExponentialDistribution64(2d);
        _ = law.Sample(generator, Transform, 65_536, 65_536);
        Assert.AreEqual(1UL, generator.Counter);
        Assert.AreEqual(0x6e789e6aa1b965f4UL, generator.NextUInt64());
    }

    [TestMethod]
    public void InvalidIdentityOrBudgetsDoNotDraw()
    {
        var generator = new SplitMix64Random(42UL);
        var before = generator.Snapshot();
        var law = new ExponentialDistribution64(2d);
        Assert.ThrowsExactly<ArgumentNullException>(() => law.Sample(null!, Transform, 1, 1));
        Assert.ThrowsExactly<ArgumentException>(() => law.Sample(generator, "unknown/v1", 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 0, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 1, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 65_537, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => law.Sample(generator, Transform, 1, 65_537));
        Assert.AreEqual(before, generator.Snapshot());
    }

    [TestMethod]
    public void CounterExhaustionDoesNotWrap()
    {
        var generator = new SplitMix64Random(0UL, ulong.MaxValue);
        var law = new ExponentialDistribution64(2d);
        Assert.ThrowsExactly<InvalidOperationException>(() => law.Sample(generator, Transform, 1, 1));
        Assert.AreEqual(ulong.MaxValue, generator.Counter);
    }

    [TestMethod]
    public void NumericalRefusalAfterDrawDoesNotRollbackOrRedraw()
    {
        var midpoint = new SplitMix64Random(0x2fedf1efce1d5545UL);
        Assert.ThrowsExactly<ArithmeticException>(() =>
            new ExponentialDistribution64(double.Epsilon).Sample(midpoint, Transform, 1, 1));
        Assert.AreEqual(1UL, midpoint.Counter);
        var tinyUniform = new SplitMix64Random(0x207400b0b9f87a70UL);
        Assert.ThrowsExactly<ArithmeticException>(() =>
            new ExponentialDistribution64(double.MaxValue).Sample(tinyUniform, Transform, 1, 1));
        Assert.AreEqual(1UL, tinyUniform.Counter);
    }
}
