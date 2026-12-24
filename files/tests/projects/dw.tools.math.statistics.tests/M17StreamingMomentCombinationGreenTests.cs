using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingMomentCombinationGreenTests
{
    [TestMethod] public void UnequalPartitionsMatchIndependentMoments()
    {
        var a=new StreamingMoments64(2);a.Add(1);a.Add(3);
        var b=new StreamingMoments64(3);b.Add(5);b.Add(7);b.Add(9);
        var left=a.GetResult();var right=b.GetResult();
        var c=StreamingMomentCombination64.Combine(left,right,5);
        Assert.AreEqual(5,c.Count);
        Assert.AreEqual(5d,c.Mean!.Value,1e-12);
        Assert.AreEqual(8d,c.PopulationVariance!.Value,1e-12);
        Assert.AreEqual(10d,c.SampleVariance!.Value,1e-12);
        Assert.AreEqual(left,a.GetResult());
        Assert.AreEqual(right,b.GetResult());
    }
    [TestMethod] public void EmptyIdentityAndBudget()
    {
        var empty=new StreamingMomentsResult64(0,null,null,null);
        var one=new StreamingMomentsResult64(1,7,0,null);
        Assert.AreEqual(one,StreamingMomentCombination64.Combine(empty,one,1));
        Assert.AreEqual(one,StreamingMomentCombination64.Combine(one,empty,1));
        Assert.ThrowsExactly<InvalidOperationException>(()=>StreamingMomentCombination64.Combine(one,one,1));
    }
    [TestMethod] public void MalformedAndOverflowRefusals()
    {
        var one=new StreamingMomentsResult64(1,7,0,null);
        Assert.ThrowsExactly<ArgumentException>(()=>StreamingMomentCombination64.Combine(new(2,1,1,99),one,3));
        Assert.ThrowsExactly<ArgumentException>(()=>StreamingMomentCombination64.Combine(new(0,0,null,null),one,3));
        Assert.ThrowsExactly<ArithmeticException>(()=>StreamingMomentCombination64.Combine(new(1,-double.MaxValue,0,null),new(1,double.MaxValue,0,null),2));
    }
}
