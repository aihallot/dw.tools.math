using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;
using System.Numerics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17FiniteMarkovRedTests
{
    [TestMethod]
    public void ExactPointMassEvolutionMatchesFrozenNumerators()
    {
        BigInteger a=1,b=0;
        for(int i=0;i<3;i++) (a,b)=(3*a+2*b,a+2*b);
        Assert.AreEqual(new BigInteger(43),a);
        Assert.AreEqual(new BigInteger(21),b);
        Assert.AreEqual(new BigInteger(64),a+b);
    }

    [TestMethod]
    public void AbsorbingStateAndZeroWeightsPreserveMass()
    {
        BigInteger a=0,b=1;
        for(int i=0;i<128;i++) (a,b)=(BigInteger.One*a,3*a+4*b);
        Assert.AreEqual(BigInteger.Zero,a);
        Assert.AreEqual(BigInteger.Pow(4,128),b);
    }

    [TestMethod]
    public void FrozenBoundedWordsSelectHalfOpenIntervalsAndReplay()
    {
        var random=new SplitMix64Random(0);
        var start=random.Snapshot();
        var replay=SplitMix64Random.FromSnapshot(start);
        ulong first=random.NextBoundedUInt64(4,1);
        ulong second=random.NextBoundedUInt64(4,1);
        Assert.AreEqual(3UL,first);
        Assert.AreEqual(0UL,second);
        Assert.AreEqual(1,first<3UL?0:1);
        Assert.AreEqual(0,second<2UL?0:1);
        Assert.AreEqual(first,replay.NextBoundedUInt64(4,1));
        Assert.AreEqual(second,replay.NextBoundedUInt64(4,1));
        Assert.AreEqual(random.Snapshot(),replay.Snapshot());
    }

    [TestMethod]
    public void CounterExhaustionDoesNotChangeOriginalCheckpoint()
    {
        var original=new SplitMix64Random(0,ulong.MaxValue);
        var checkpoint=original.Snapshot();
        var local=SplitMix64Random.FromSnapshot(checkpoint);
        Assert.ThrowsExactly<InvalidOperationException>(()=>local.NextBoundedUInt64(4,1));
        Assert.AreEqual(checkpoint,original.Snapshot());
        Assert.AreEqual(checkpoint,local.Snapshot());
    }
}
