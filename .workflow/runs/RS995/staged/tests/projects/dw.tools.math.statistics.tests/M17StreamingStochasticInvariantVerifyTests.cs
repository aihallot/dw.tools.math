using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;
using dw.quantities;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingStochasticInvariantVerifyTests
{
    [TestMethod] public void HistogramAccuracyRefusalAndExtremeValuesPreserveState()
    {
        var h=new StreamingHistogram64(new[]{0d,1d},5);
        foreach(double x in new[]{-double.MaxValue,-1d,-0d,0d,double.MaxValue})h.Add(x);
        var before=h.GetResult();
        Assert.ThrowsExactly<InvalidOperationException>(()=>h.QueryRank(2,0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>h.QueryRank(1,5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>h.Add(double.PositiveInfinity));
        CollectionAssert.AreEqual(before.Counts.ToArray(),h.GetResult().Counts.ToArray());
        Assert.AreEqual(0L,BitConverter.DoubleToInt64Bits(h.QueryRank(3,0).Representative));
        Assert.AreEqual(double.MaxValue,h.QueryRank(5,0).Representative);
    }

    [TestMethod] public void WindowRefusalDuringInitialFillAndAfterWrap()
    {
        var w=new StreamingCountWindow64(2,5);
        w.Add(-double.MaxValue);
        Assert.ThrowsExactly<ArithmeticException>(()=>w.Add(double.MaxValue));
        Assert.AreEqual(1,w.Count);
        Assert.IsNull(w.GetResult());
        var ordinary=new StreamingCountWindow64(2,5);
        ordinary.Add(1);ordinary.Add(2);ordinary.Add(3);
        var before=ordinary.GetResult();
        Assert.ThrowsExactly<ArithmeticException>(()=>ordinary.Add(double.MaxValue));
        Assert.AreEqual(before,ordinary.GetResult());
        Assert.AreEqual(3,ordinary.Count);
        ordinary.Add(4);
        Assert.AreEqual(3.5d,ordinary.GetResult()!.Mean);
    }

    [TestMethod] public void MomentCombinationRejectsInconsistentAndNonfiniteRecords()
    {
        var one=new StreamingMomentsResult64(1,1,0,null);
        Assert.ThrowsExactly<ArgumentException>(()=>StreamingMomentCombination64.Combine(new(1,1,1,null),one,2));
        Assert.ThrowsExactly<ArgumentException>(()=>StreamingMomentCombination64.Combine(new(2,1,1,1),one,3));
        Assert.ThrowsExactly<ArgumentException>(()=>StreamingMomentCombination64.Combine(new(1,double.NaN,0,null),one,2));
        Assert.ThrowsExactly<InvalidOperationException>(()=>StreamingMomentCombination64.Combine(one,one,1));
        Assert.AreEqual(new StreamingMomentsResult64(2,1,0,0),StreamingMomentCombination64.Combine(one,one,2));
    }

    [TestMethod] public void MarkovSegmentedReplayMatchesSinglePath()
    {
        var chain=new FiniteMarkovChain64(new int[,]{{1,2},{2,1}},3);
        var start=new SplitMix64Random(123).Snapshot();
        var full=chain.Sample(0,20,start,100);
        var left=chain.Sample(0,7,start,100);
        var right=chain.Sample(left.States[^1],13,left.FinalPosition,100);
        CollectionAssert.AreEqual(full.States.ToArray(),left.States.Concat(right.States.Skip(1)).ToArray());
        Assert.AreEqual(full.FinalPosition,right.FinalPosition);
    }

    [TestMethod] public void MarkovBudgetAndCounterRefusalDoNotReturnPartialPath()
    {
        var chain=new FiniteMarkovChain64(new int[,]{{1}},1);
        var start=new SplitMix64Random(0,ulong.MaxValue-1).Snapshot();
        Assert.ThrowsExactly<InvalidOperationException>(()=>chain.Sample(0,2,start,2));
        Assert.AreEqual(ulong.MaxValue,chain.Sample(0,1,start,1).FinalPosition.Counter);
        Assert.ThrowsExactly<InvalidOperationException>(()=>chain.Sample(0,2,new SplitMix64Random(0).Snapshot(),1));
        Assert.AreEqual(ExactRational.One,chain.Propagate(0,128)[0]);
    }
}
