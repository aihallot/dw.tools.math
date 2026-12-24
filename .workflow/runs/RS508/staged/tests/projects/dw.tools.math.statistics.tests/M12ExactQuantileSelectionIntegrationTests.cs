using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M12ExactQuantileSelectionIntegrationTests
{
    [TestMethod]
    public void ThresholdAndAdjacentRanksMatchExactClosedForm()
    {
        foreach(int count in new[]{255,256,257,4096})
        {
            var values=Enumerable.Range(0,count).Reverse().Select(i=>new ExactRational(i,7)).ToArray();
            var witness=(ExactRational[])values.Clone();
            var p=new ExactRational(1,3);
            Assert.AreEqual(new ExactRational(count-1,21),QuantileStatistics64.EvaluateExact(values,p,QuantileConvention64.Type7,count));
            int rank=(count+2)/3-1;
            Assert.AreEqual(new ExactRational(rank,7),QuantileStatistics64.EvaluateExact(values,p,QuantileConvention64.NearestRank,count));
            CollectionAssert.AreEqual(witness,values);
        }
    }

    [TestMethod]
    public void WideOperandsAndRepeatedRanksRemainCanonical()
    {
        var magnitude=BigInteger.One<<160;
        var values=Enumerable.Range(0,256).Select(i=>new ExactRational(magnitude+i,7)).Reverse().ToArray();
        var half=new ExactRational(1,2);
        Assert.AreEqual(new ExactRational(2*magnitude+255,14),QuantileStatistics64.EvaluateExact(values,half,QuantileConvention64.Type7,256));
        Assert.AreEqual(new ExactRational(magnitude+127,7),QuantileStatistics64.EvaluateExact(values,half,QuantileConvention64.NearestRank,256));
        var repeated=Enumerable.Repeat(new ExactRational(-5,17),4096).ToArray();
        foreach(var convention in Enum.GetValues<QuantileConvention64>())
            Assert.AreEqual(new ExactRational(-5,17),QuantileStatistics64.EvaluateExact(repeated,new ExactRational(7,13),convention,4096));
    }

    [TestMethod]
    public void LargeSelectionKeepsEndpointAndIntermediateRefusalSemantics()
    {
        var magnitude=BigInteger.One<<4095;
        var low=new ExactRational(-magnitude,1);
        var high=new ExactRational(magnitude,1);
        var values=Enumerable.Range(0,256).Select(i=>i%2==0?high:low).ToArray();
        var half=new ExactRational(1,2);
        Assert.AreEqual(low,QuantileStatistics64.EvaluateExact(values,ExactRational.Zero,QuantileConvention64.Type7,256));
        Assert.AreEqual(high,QuantileStatistics64.EvaluateExact(values,ExactRational.One,QuantileConvention64.Type7,256));
        Assert.AreEqual(low,QuantileStatistics64.EvaluateExact(values,half,QuantileConvention64.NearestRank,256));
        var error=Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(values,half,QuantileConvention64.Type7,256));
        Assert.AreEqual("value",error.ParamName);
    }

    [TestMethod]
    public void SelectionConsumesAndDisposesOnlyTheDeclaredSample()
    {
        int consumed=0,disposed=0;
        IEnumerable<ExactRational> Sample(int count)
        {
            try
            {
                for(int i=0;i<count;i++){consumed++;yield return new ExactRational(i,1);}
            }
            finally{disposed++;}
        }
        Assert.AreEqual(new ExactRational(255,2),QuantileStatistics64.EvaluateExact(Sample(256),new ExactRational(1,2),QuantileConvention64.Type7,256));
        Assert.AreEqual(256,consumed);
        Assert.AreEqual(1,disposed);
        var error=Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Sample(8192),ExactRational.One,QuantileConvention64.NearestRank,256));
        Assert.AreEqual("count",error.ParamName);
        Assert.AreEqual(513,consumed);
        Assert.AreEqual(2,disposed);
        error=Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>QuantileStatistics64.EvaluateExact(Sample(256),new ExactRational(2,1),QuantileConvention64.Type7,256));
        Assert.AreEqual("probability",error.ParamName);
        Assert.AreEqual(513,consumed);
        Assert.AreEqual(2,disposed);
    }
}
