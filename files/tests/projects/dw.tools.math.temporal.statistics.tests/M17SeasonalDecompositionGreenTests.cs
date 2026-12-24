using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17SeasonalDecompositionGreenTests
{
    private static TemporalInstant T(long n,long d=1)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
    private static SignedElapsedDuration Step(long n=1,long d=1)=>new(new ExactRational(n,d));
    private static IReadOnlyList<ResampledSeriesPoint64> Series(double[] values,TemporalInstant[] grid)
        =>PointResampling64.Exact(values.Select((v,i)=>new WindowedSeriesSample64(grid[i],v)).ToArray(),grid,4096,4096);
    private static IReadOnlyList<ResampledSeriesPoint64> Regular(double[] values)
        =>Series(values,Enumerable.Range(0,values.Length).Select(i=>T(i)).ToArray());

    [TestMethod]
    public void OddPeriodConstantTrend()
    {
        var result=SeasonalDecomposition64.Additive(Regular([8,10,12,8,10,12,8,10,12]),Step(),3,9);
        CollectionAssert.AreEqual(new double?[]{null,10,10,10,10,10,10,10,null},result.Select(x=>x.Trend).ToArray());
        CollectionAssert.AreEqual(new double[]{-2,0,2,-2,0,2,-2,0,2},result.Select(x=>x.Seasonal).ToArray());
        Assert.IsTrue(result.Skip(1).Take(7).All(x=>x.Residual==0));
        Assert.IsNull(result[0].Residual);
        Assert.IsNull(result[^1].Residual);
    }

    [TestMethod]
    public void EvenPeriodCenteredTrend()
    {
        var result=SeasonalDecomposition64.Additive(Regular([7,13,7,13,7,13]),Step(),2,6);
        CollectionAssert.AreEqual(new double?[]{null,10,10,10,10,null},result.Select(x=>x.Trend).ToArray());
        CollectionAssert.AreEqual(new double[]{-3,3,-3,3,-3,3},result.Select(x=>x.Seasonal).ToArray());
    }

    [TestMethod]
    public void OddAndEvenLinearTrend()
    {
        foreach(double[] phase in new double[][]{[-2,0,2],[-3,-1,1,3]})
        {
            int p=phase.Length,n=3*p;
            var input=Regular(Enumerable.Range(0,n).Select(i=>2*i+5+phase[i%p]).ToArray());
            var result=SeasonalDecomposition64.Additive(input,Step(),p,n);
            for(int i=0;i<n;i++)
            {
                Assert.AreEqual(phase[i%p],result[i].Seasonal);
                if(i>=p/2 && i<n-p/2)
                {
                    Assert.AreEqual((double)(2*i+5),result[i].Trend!.Value);
                    Assert.AreEqual(0d,result[i].Residual!.Value);
                }
                else Assert.IsNull(result[i].Trend);
            }
        }
    }

    [TestMethod]
    public void ExactFractionalGridAndTranslation()
    {
        var grid=Enumerable.Range(0,9).Select(i=>T(3000000000L+i,3)).ToArray();
        var input=Series([8,10,12,8,10,12,8,10,12],grid);
        var result=SeasonalDecomposition64.Additive(input,Step(1,3),3,9);
        CollectionAssert.AreEqual(grid,result.Select(x=>x.Instant).ToArray());
        Assert.ThrowsExactly<ArgumentException>(()=>SeasonalDecomposition64.Additive(input,Step(),3,9));
    }

    [TestMethod]
    public void InvalidAdmissionRefuses()
    {
        var input=Regular([1,2,1,2,1,2]);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>SeasonalDecomposition64.Additive(input,Step(0),2,6));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>SeasonalDecomposition64.Additive(input,Step(),1,6));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>SeasonalDecomposition64.Additive(input,Step(),65,6));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>SeasonalDecomposition64.Additive(input,Step(),2,5));
        Assert.ThrowsExactly<ArgumentException>(()=>SeasonalDecomposition64.Additive(input,Step(),3,6));
        Assert.ThrowsExactly<ArgumentException>(()=>SeasonalDecomposition64.Additive(Regular([1,2,1,2,1,1000001]),Step(),2,6));
        var missing=PointResampling64.Exact([],Enumerable.Range(0,6).Select(i=>T(i)).ToArray(),1,6);
        Assert.ThrowsExactly<ArgumentException>(()=>SeasonalDecomposition64.Additive(missing,Step(),2,6));
        Assert.ThrowsExactly<ArgumentException>(()=>SeasonalDecomposition64.Additive([input[0],input[0],input[2],input[3],input[4],input[5]],Step(),2,6));
    }

    [TestMethod]
    public void ConstantMaximumCountAndImmutableOutput()
    {
        var input=Regular(Enumerable.Repeat(1000000d,4096).ToArray());
        var result=SeasonalDecomposition64.Additive(input,Step(),64,4096);
        Assert.AreEqual(4096,result.Count);
        Assert.IsTrue(result.All(x=>x.Seasonal==0));
        Assert.IsTrue(result.Skip(32).Take(4032).All(x=>x.Trend==1000000 && x.Residual==0));
        Assert.ThrowsExactly<NotSupportedException>(()=>((IList<SeasonalSeriesPoint64>)result)[0]=result[0]);
    }
}
