using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17DistributionReplayVerifyTests
{
    private const int B=65536;
    private static void Replay(Func<SplitMix64Random,double> sample,int words)
    {
        foreach(ulong seed in new ulong[]{0,42,123456789})
        {
            var a=new SplitMix64Random(seed);
            _=sample(a);
            var b=SplitMix64Random.FromSnapshot(SplitMix64PositionCodec.Parse(SplitMix64PositionCodec.Format(a.Snapshot())));
            for(int i=0;i<8;i++)
            {
                ulong before=a.Counter;
                Assert.AreEqual(BitConverter.DoubleToInt64Bits(sample(a)),BitConverter.DoubleToInt64Bits(sample(b)));
                Assert.AreEqual(before+(ulong)words,a.Counter);
                Assert.AreEqual(a.Snapshot(),b.Snapshot());
            }
            Assert.AreEqual(a.NextUInt64(),b.NextUInt64());
        }
    }
    [TestMethod] public void ExponentialReplay()=>Replay(g=>new ExponentialDistribution64(2).Sample(g,ExponentialDistribution64.SamplingTransformId,1,B),1);
    [TestMethod] public void BinomialReplay()=>Replay(g=>new BinomialDistribution64(3,0.25,B).Sample(g,BinomialDistribution64.SamplingTransformId,3,B),3);
    [TestMethod] public void PoissonReplay()=>Replay(g=>new PoissonDistribution64(2,B).Sample(g,PoissonDistribution64.SamplingTransformId,1),1);
    [TestMethod] public void NormalReplay()=>Replay(g=>new NormalDistribution64(0,1,B).Sample(g,NormalDistribution64.SamplingTransformId,2,B),2);
    [TestMethod] public void GammaReplay()=>Replay(g=>new GammaDistribution64(2,1,B).Sample(g,GammaDistribution64.SamplingTransformId,1,B),1);
    [TestMethod] public void BetaReplay()=>Replay(g=>new BetaDistribution64(2,3,B).Sample(g,BetaDistribution64.SamplingTransformId,1,B),1);
    [TestMethod] public void FixedCostAndDegenerateBinomial()
    {
        var g=new SplitMix64Random(42);
        Assert.AreEqual(0,new BinomialDistribution64(0,0.5,B).Sample(g,BinomialDistribution64.SamplingTransformId,1,B));
        Assert.AreEqual(0UL,g.Counter);
        Assert.AreEqual(0,new BinomialDistribution64(3,0,B).Sample(g,BinomialDistribution64.SamplingTransformId,3,B));
        Assert.AreEqual(3UL,g.Counter);
        Assert.AreEqual(3,new BinomialDistribution64(3,1,B).Sample(g,BinomialDistribution64.SamplingTransformId,3,B));
        Assert.AreEqual(6UL,g.Counter);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new BinomialDistribution64(3,0.5,B).Sample(g,BinomialDistribution64.SamplingTransformId,2,B));
        Assert.AreEqual(6UL,g.Counter);
    }
    [TestMethod] public void DirectTailAndSupportAreDistinct()
    {
        var e=new ExponentialDistribution64(2);
        Assert.AreEqual(1d,e.SurvivalProbability(-1));
        Assert.AreEqual(0d,e.CumulativeProbability(-1));
        Assert.AreEqual(4.248354255291589e-18,e.SurvivalProbability(20),1e-25);
        var n=new NormalDistribution64(0,1,B);
        Assert.AreEqual(6.220960574271784e-16,n.SurvivalProbability(8),1e-23);
        var b=new BetaDistribution64(1,32,B);
        Assert.AreEqual(0d,b.SurvivalProbability(1));
        Assert.AreEqual(global::System.Math.Pow(0.125,32),b.SurvivalProbability(0.875),global::System.Math.Pow(0.125,32)*2e-8);
    }
}
