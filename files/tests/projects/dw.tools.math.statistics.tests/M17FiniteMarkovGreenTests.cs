using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;
using dw.quantities;
using System.Numerics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17FiniteMarkovGreenTests
{
    [TestMethod] public void ExactPropagationAndDefensiveMatrix()
    {
        int[,] weights={{3,1},{2,2}};
        var chain=new FiniteMarkovChain64(weights,4);
        weights[0,0]=0;
        var p=chain.Propagate(0,3);
        Assert.AreEqual(new ExactRational(43,64),p[0]);
        Assert.AreEqual(new ExactRational(21,64),p[1]);
        Assert.AreEqual(ExactRational.One,p[0]+p[1]);
        Assert.AreEqual(ExactRational.One,chain.Propagate(1,0)[1]);
    }
    [TestMethod] public void ReplayAndZeroSteps()
    {
        var chain=new FiniteMarkovChain64(new int[,]{{3,1},{2,2}},4);
        var start=new SplitMix64Random(0).Snapshot();
        var a=chain.Sample(0,2,start,2);
        var b=chain.Sample(0,2,start,2);
        CollectionAssert.AreEqual(new[]{0,1,0},a.States.ToArray());
        CollectionAssert.AreEqual(a.States.ToArray(),b.States.ToArray());
        Assert.AreEqual(a.FinalPosition,b.FinalPosition);
        Assert.AreEqual(2UL,a.FinalPosition.Counter);
        Assert.AreEqual(start,chain.Sample(0,0,start,1).FinalPosition);
    }
    [TestMethod] public void InvalidMassAndBudgetRefuse()
    {
        Assert.ThrowsExactly<ArgumentException>(()=>new FiniteMarkovChain64(new int[,]{{1,0},{0,0}},1));
        var chain=new FiniteMarkovChain64(new int[,]{{1}},1);
        var start=new SplitMix64Random(0).Snapshot();
        Assert.ThrowsExactly<InvalidOperationException>(()=>chain.Sample(0,2,start,1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>chain.Propagate(0,129));
        Assert.AreEqual(ExactRational.One,chain.Propagate(0,128)[0]);
    }
}
