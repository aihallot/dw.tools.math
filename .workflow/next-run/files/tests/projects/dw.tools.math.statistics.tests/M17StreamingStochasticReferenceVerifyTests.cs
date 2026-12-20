using Microsoft.VisualStudio.TestTools.UnitTesting;
using Dw.Tools.Math.Statistics;
using dw.quantities;
using System.Numerics;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17StreamingStochasticReferenceVerifyTests
{
    [TestMethod] public void ExhaustiveSmallHistogramRanksMatchSortedOracle()
    {
        for(int code=0;code<625;code++)
        {
            int k=code;
            double[] sample=new double[4];
            for(int i=0;i<4;i++){sample[i]=k%5-2;k/=5;}
            var h=new StreamingHistogram64(new[]{-1d,1d},4);
            foreach(var x in sample)h.Add(x);
            var sorted=sample.OrderBy(x=>x).ToArray();
            CollectionAssert.AreEqual(new[]{sample.Count(x=>x< -1),sample.Count(x=>x>= -1 && x<1),sample.Count(x=>x>=1)},h.GetResult().Counts.ToArray());
            for(int rank=1;rank<=4;rank++)
            {
                var c=h.QueryRank(rank,3);
                int first=Array.IndexOf(sorted,c.Representative)+1;
                int last=Array.LastIndexOf(sorted,c.Representative)+1;
                Assert.AreEqual(first-1,c.StrictRank);
                Assert.AreEqual(last,c.InclusiveRank);
                Assert.AreEqual(global::System.Math.Max(0,global::System.Math.Max(first-rank,rank-last)),c.RankError);
            }
        }
    }

    [TestMethod] public void CountWindowsMatchIntegerSufficientStatisticsAcrossWraps()
    {
        int[] values=[-4,2,7,-1,3,3,0,-8,6];
        for(int width=1;width<=values.Length;width++)
        {
            var w=new StreamingCountWindow64(width,values.Length);
            for(int i=0;i<values.Length;i++)
            {
                w.Add(values[i]);
                if(i+1<width){Assert.IsNull(w.GetResult());continue;}
                var sample=values.Skip(i+1-width).Take(width).ToArray();
                long sum=sample.Sum(x=>(long)x), squares=sample.Sum(x=>(long)x*x);
                var result=w.GetResult()!;
                Assert.AreEqual((double)sum,result.Sum,1e-12);
                Assert.AreEqual((double)sum/width,result.Mean,1e-12);
                Assert.AreEqual((double)(width*squares-sum*sum)/(width*width),result.PopulationVariance,1e-12);
                if(width>1)Assert.AreEqual((double)(width*squares-sum*sum)/(width*(width-1)),result.SampleVariance!.Value,1e-12);
                else Assert.IsNull(result.SampleVariance);
            }
        }
    }

    [TestMethod] public void EveryPartitionMatchesExactIntegerMomentOracle()
    {
        int[] sample=[-9,3,5,0,-1,7,2];
        long sum=sample.Sum(x=>(long)x), squares=sample.Sum(x=>(long)x*x);
        int n=sample.Length;
        for(int split=0;split<=n;split++)
        {
            var a=new StreamingMoments64(n);var b=new StreamingMoments64(n);
            foreach(int x in sample.Take(split))a.Add(x);
            foreach(int x in sample.Skip(split))b.Add(x);
            var c=StreamingMomentCombination64.Combine(a.GetResult(),b.GetResult(),n);
            Assert.AreEqual(n,c.Count);
            Assert.AreEqual((double)sum/n,c.Mean!.Value,1e-12);
            Assert.AreEqual((double)(n*squares-sum*sum)/(n*n),c.PopulationVariance!.Value,1e-12);
            Assert.AreEqual((double)(n*squares-sum*sum)/(n*(n-1)),c.SampleVariance!.Value,1e-12);
        }
    }

    [TestMethod] public void MarkovPropagationMatchesIndependentPathEnumeration()
    {
        int[,] weights={{1,2,0},{0,1,2},{2,0,1}};
        var chain=new FiniteMarkovChain64(weights,3);
        for(int start=0;start<3;start++)
        for(int steps=0;steps<=5;steps++)
        {
            int[] counts=new int[3];
            void Walk(int state,int depth,int product)
            {
                if(depth==steps){counts[state]+=product;return;}
                for(int j=0;j<3;j++)Walk(j,depth+1,product*weights[state,j]);
            }
            Walk(start,0,1);
            var actual=chain.Propagate(start,steps);
            for(int j=0;j<3;j++)Assert.AreEqual(new ExactRational(counts[j],BigInteger.Pow(3,steps)),actual[j]);
        }
    }
}
