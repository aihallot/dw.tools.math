using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingRankHistogramRedTests
{
    // Independent rank oracle: sort-free counts against the entire retained sample.
    private static (int First,int Last,int Error) Rank(double[] values,double candidate,int target)
    {
        int first=values.Count(x=>x<candidate)+1;
        int last=values.Count(x=>x<=candidate);
        return (first,last,global::System.Math.Max(0,global::System.Math.Max(first-target,target-last)));
    }

    [TestMethod]
    public void TiedRepresentativeHasExactRankIntervalAndBudgetBoundary()
    {
        double[] sample=[-1,0,0,1,1,1,2,4,5];
        Assert.AreEqual((2,3,0),Rank(sample,0,3));
        Assert.AreEqual((2,3,2),Rank(sample,0,5));
        Assert.AreEqual((2,3,1),Rank(sample,0,4));
        Assert.IsTrue(Rank(sample,0,5).Error>1);
        Assert.IsTrue(Rank(sample,0,5).Error<=2);
    }

    [TestMethod]
    public void TailBinsAndExactEdgesConserveMass()
    {
        double[] sample=[-3,-1,0,0,1,2,3,4,4,9];
        double[] edges=[0,2,4];
        int[] counts=[
            sample.Count(x=>x<edges[0]),
            sample.Count(x=>x>=edges[0]&&x<edges[1]),
            sample.Count(x=>x>=edges[1]&&x<edges[2]),
            sample.Count(x=>x>=edges[2])];
        CollectionAssert.AreEqual(new[]{2,3,2,3},counts);
        Assert.AreEqual(sample.Length,counts.Sum());
        Assert.AreEqual((8,9,0),Rank(sample,4,9));
        Assert.AreEqual((10,10,0),Rank(sample,9,10));
    }

    [TestMethod]
    public void RankAccuracyDoesNotImplyValueAccuracy()
    {
        double[] sample=[-double.MaxValue,0,double.MaxValue];
        Assert.AreEqual((1,1,1),Rank(sample,-double.MaxValue,2));
        Assert.AreEqual((3,3,0),Rank(sample,double.MaxValue,3));
        Assert.IsTrue(double.IsPositiveInfinity(sample[2]-sample[0]));
    }

    [TestMethod]
    public void BucketMinimumCertificateMatchesIndependentCountsForEveryRank()
    {
        double[] sample=[-7,1,8,1,0,2,4,4,9,-2];
        double[][] buckets=[[-7,-2],[0,1,1],[2,4,4],[8,9]];
        int prefix=0;
        foreach(var bucket in buckets)
        {
            double minimum=bucket.Min();
            int multiplicity=bucket.Count(x=>x==minimum);
            for(int r=prefix+1;r<=prefix+bucket.Length;r++)
            {
                var expected=(prefix+1,prefix+multiplicity,global::System.Math.Max(0,r-prefix-multiplicity));
                Assert.AreEqual(expected,Rank(sample,minimum,r));
            }
            prefix+=bucket.Length;
        }
        Assert.AreEqual(sample.Length,prefix);
        Assert.AreEqual((10,10,0),Rank(sample,9,10));
    }
}
