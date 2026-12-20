using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingCountWindowGreenTests
{
    [TestMethod] public void FullWindowsMatchIndependentReferences()
    {
        var w=new StreamingCountWindow64(3,5);
        w.Add(1);w.Add(3);
        Assert.IsNull(w.GetResult());
        for(int i=0;i<3;i++)
        {
            w.Add(5+2*i);
            var r=w.GetResult()!;
            Assert.AreEqual(9d+6*i,r.Sum);
            Assert.AreEqual(3d+2*i,r.Mean);
            Assert.AreEqual(4d,r.SampleVariance!.Value);
        }
        Assert.ThrowsExactly<InvalidOperationException>(()=>w.Add(11));
        Assert.AreEqual(5,w.Count);
        Assert.AreEqual(7d,w.GetResult()!.Mean);
    }

    [TestMethod] public void ArithmeticRefusalPreservesWindowAndBudget()
    {
        var w=new StreamingCountWindow64(2,4);
        w.Add(1);w.Add(3);
        var before=w.GetResult();
        Assert.ThrowsExactly<ArithmeticException>(()=>w.Add(double.MaxValue));
        Assert.AreEqual(2,w.Count);
        Assert.AreEqual(before,w.GetResult());
        w.Add(5);
        Assert.AreEqual(4d,w.GetResult()!.Mean);
    }

    [TestMethod] public void SingletonAndInvalidInput()
    {
        var w=new StreamingCountWindow64(1,2);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>w.Add(double.NaN));
        w.Add(7);
        Assert.IsNull(w.GetResult()!.SampleVariance);
        w.Add(9);
        Assert.AreEqual(9d,w.GetResult()!.Mean);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>new StreamingCountWindow64(0,2));
    }
}
