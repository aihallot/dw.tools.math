using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17SeasonalReferenceVerifyTests
{
    private static TemporalInstant T(long n,long d=1)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
    private static SignedElapsedDuration Step(long n=1,long d=1)=>new(new ExactRational(n,d));
    private static IReadOnlyList<ResampledSeriesPoint64> Series(double[] values,TemporalInstant[] grid)
        =>PointResampling64.Exact(grid.Select((t,i)=>new WindowedSeriesSample64(t,values[i])).ToArray(),grid,4096,4096);

    [TestMethod]
    public void LiteralUnequalPhaseSupportAndNonzeroResidual()
    {
        double[] x=[2,4,8,1,7,3,9];
        var grid=Enumerable.Range(0,x.Length).Select(i=>T(i)).ToArray();
        var result=SeasonalDecomposition64.Additive(Series(x,grid),Step(),2,7);
        double?[] trend=[null,4.5,5.25,4.25,4.5,5.5,null];
        // Supported odd deviations: -1/2,-13/4,-5/2; even: 11/4,5/2.
        double phase=(21d/8d+25d/12d)/2d;
        for(int i=0;i<x.Length;i++)
        {
            Assert.AreEqual(trend[i],result[i].Trend);
            Assert.AreEqual(i%2==0?phase:-phase,result[i].Seasonal,1e-12);
            if(trend[i] is double t)
                Assert.AreEqual(x[i]-t-(i%2==0?phase:-phase),result[i].Residual!.Value,1e-12);
            else Assert.IsNull(result[i].Residual);
        }
        Assert.IsTrue(result.Any(p=>p.Residual is double v && global::System.Math.Abs(v)>0.1));
    }

    [TestMethod]
    public void AllPeriodsAgainstIndependentDecimalTwoStageOracle()
    {
        for(int p=2;p<=64;p++)
        {
            int n=3*p+1;
            int[] x=Enumerable.Range(0,n).Select(i=>(i*i+17*i)%101-50).ToArray();
            var grid=Enumerable.Range(0,n).Select(i=>T(9000000000L+i,7)).ToArray();
            var actual=SeasonalDecomposition64.Additive(Series(x.Select(v=>(double)v).ToArray(),grid),Step(1,7),p,n);
            var moving=Enumerable.Range(0,n-p+1).Select(i=>x.Skip(i).Take(p).Sum()/(decimal)p).ToArray();
            var trend=new decimal?[n];
            for(int i=0;i<moving.Length-(p%2==0?1:0);i++)
                trend[i+p/2]=p%2==0?(moving[i]+moving[i+1])/2:moving[i];
            var phase=Enumerable.Range(0,p).Select(k=>Enumerable.Range(0,n).Where(i=>i%p==k&&trend[i].HasValue).Average(i=>x[i]-trend[i]!.Value)).ToArray();
            decimal center=phase.Average();
            for(int i=0;i<n;i++)
            {
                Assert.AreEqual(grid[i],actual[i].Instant);
                Assert.AreEqual((double)(phase[i%p]-center),actual[i].Seasonal,1e-10);
                if(trend[i] is decimal t)
                {
                    Assert.AreEqual((double)t,actual[i].Trend!.Value,1e-10);
                    Assert.AreEqual((double)(x[i]-t-phase[i%p]+center),actual[i].Residual!.Value,1e-10);
                    Assert.AreEqual((double)x[i],actual[i].Trend!.Value+actual[i].Seasonal+actual[i].Residual!.Value,1e-10);
                }
                else { Assert.IsNull(actual[i].Trend); Assert.IsNull(actual[i].Residual); }
            }
            Assert.AreEqual(0d,actual.Take(p).Sum(v=>v.Seasonal),1e-10);
        }
    }

    [TestMethod]
    public void CivilDaySpringAndAutumnElapsedGridRefusal()
    {
        foreach(var fixture in new[]{(Month:3,Day:28,Change:4,Before:3600,After:7200),(Month:10,Day:24,Change:4,Before:7200,After:3600)})
        {
            var start=new DateTime(2024,fixture.Month,fixture.Day);
            var grid=Enumerable.Range(0,7).Select(i=>T(new DateTimeOffset(start.AddDays(i),TimeSpan.FromSeconds(i<fixture.Change?fixture.Before:fixture.After)).ToUnixTimeSeconds())).ToArray();
            // Frozen explicit offsets; the retained versioned Brussels calendar suite independently qualifies zone rules.
            var input=Series([1,2,3,4,5,6,7],grid);
            Assert.ThrowsExactly<ArgumentException>(()=>SeasonalDecomposition64.Additive(input,Step(86400),2,7));
        }
    }

    [TestMethod]
    public void UniformElapsedDaysAndExplicitInterpolatedInput()
    {
        var grid=Enumerable.Range(0,7).Select(i=>T(i*86400L)).ToArray();
        var source=new[]{new WindowedSeriesSample64(grid[0],0),new WindowedSeriesSample64(grid[6],6)};
        var points=PointResampling64.Linear(source,grid,2,7,Step(6*86400));
        var result=SeasonalDecomposition64.Additive(points,Step(86400),2,7);
        Assert.IsTrue(result.All(v=>v.Seasonal==0));
        Assert.IsTrue(result.Skip(1).Take(5).All(v=>v.Residual==0));
    }
}
