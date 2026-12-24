using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingHistogramGreenTests
{
    [TestMethod] public void CountsAndEdgesAreDefensive()
    {
        double[] edges=[0,2,4];
        var h=new StreamingHistogram64(edges,7);
        edges[0]=99;
        foreach(double x in new[]{-1d,0,1,2,3,4,5})h.Add(x);
        var r=h.GetResult();
        CollectionAssert.AreEqual(new[]{1,2,2,2},r.Counts.ToArray());
        CollectionAssert.AreEqual(new[]{0d,2d,4d},r.Edges.ToArray());
        Assert.AreEqual(7,r.Count);
        Assert.ThrowsExactly<InvalidOperationException>(()=>h.Add(6));
        CollectionAssert.AreEqual(r.Counts.ToArray(),h.GetResult().Counts.ToArray());
    }
    [TestMethod] public void EveryRankCertificateMatchesIndependentCounts()
    {
        double[] values=[-7,1,8,1,0,2,4,4,9,-2];
        var h=new StreamingHistogram64(new[]{0d,2,8},values.Length);
        foreach(double x in values)h.Add(x);
        for(int rank=1;rank<=values.Length;rank++)
        {
            var c=h.QueryRank(rank,values.Length-1);
            Assert.AreEqual(values.Count(x=>x<c.Representative),c.StrictRank);
            Assert.AreEqual(values.Count(x=>x<=c.Representative),c.InclusiveRank);
            Assert.AreEqual(global::System.Math.Max(0,global::System.Math.Max(c.StrictRank+1-rank,rank-c.InclusiveRank)),c.RankError);
        }
        Assert.AreEqual(9d,h.QueryRank(values.Length,0).Representative);
        Assert.ThrowsExactly<InvalidOperationException>(()=>h.QueryRank(2,0));
    }
    [TestMethod] public void RefusalsAndEmptyShape()
    {
        Assert.ThrowsExactly<ArgumentException>(()=>new StreamingHistogram64(new[]{0d,-0d},3));
        var h=new StreamingHistogram64(new[]{0d,1d},3);
        Assert.AreEqual(0,h.GetResult().Count);
        Assert.ThrowsExactly<InvalidOperationException>(()=>h.QueryRank(1,0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>h.Add(double.NaN));
        Assert.AreEqual(0,h.GetResult().Count);
    }
}
