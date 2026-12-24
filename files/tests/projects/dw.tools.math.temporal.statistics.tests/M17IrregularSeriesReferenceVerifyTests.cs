using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17IrregularSeriesReferenceVerifyTests
{
    private static TemporalInstant T(long n,long d=1)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
    private static SignedElapsedDuration Gap(long n,long d=1)=>new(new ExactRational(n,d));

    [TestMethod]
    public void ExhaustiveSmallSubsetsAgainstIntegerCoordinateOracle()
    {
        for(int mask=0;mask<64;mask++)
        {
            int[] coordinates=Enumerable.Range(0,6).Where(i=>(mask&(1<<i))!=0).Select(i=>3*i).ToArray();
            foreach(long epoch in new long[]{0,3000000000})
            {
                var source=coordinates.Select(x=>new WindowedSeriesSample64(T(epoch+x,3),2*x-7)).ToArray();
                int[] targets=Enumerable.Range(-1,18).ToArray();
                var grid=targets.Select(x=>T(epoch+x,3)).ToArray();
                var exact=PointResampling64.Exact(source,grid,6,18);
                var linear=PointResampling64.Linear(source,grid,6,18,Gap(2));
                for(int i=0;i<targets.Length;i++)
                {
                    int x=targets[i];
                    bool observed=coordinates.Contains(x);
                    int? lo=coordinates.Where(v=>v<x).Select(v=>(int?)v).LastOrDefault();
                    int? hi=coordinates.Where(v=>v>x).Select(v=>(int?)v).FirstOrDefault();
                    bool interpolated=!observed && lo.HasValue && hi.HasValue && hi.Value-lo.Value<=6;
                    Assert.AreEqual(observed?(double?)(2*x-7):null,exact[i].Value);
                    Assert.AreEqual(observed||interpolated?(double?)(2*x-7):null,linear[i].Value);
                    Assert.AreEqual(observed?SeriesPointProvenance.Observed:interpolated?SeriesPointProvenance.Interpolated:SeriesPointProvenance.Missing,linear[i].Provenance);
                    Assert.AreEqual(observed?grid[i]:interpolated?T(epoch+lo!.Value,3):null,linear[i].SourceStart);
                    Assert.AreEqual(observed?grid[i]:interpolated?T(epoch+hi!.Value,3):null,linear[i].SourceEnd);
                    Assert.AreEqual(grid[i],linear[i].Instant);
                }
            }
        }
    }

    [TestMethod]
    public void NonDyadicInterpolationAndNearEndpoint()
    {
        var source=new WindowedSeriesSample64[]{new(T(0),0),new(T(3),1)};
        var result=PointResampling64.Linear(source,[T(1),T(2),T(2999999999,1000000000)],2,3,Gap(3));
        Assert.AreEqual(1d/3d,result[0].Value!.Value);
        Assert.AreEqual(2d/3d,result[1].Value!.Value);
        Assert.AreEqual(2999999999d/3000000000d,result[2].Value!.Value);
        Assert.IsTrue(result.All(x=>x.Provenance==SeriesPointProvenance.Interpolated));
    }

    [TestMethod]
    public void ExactOnlyAndLinearRejectNullElements()
    {
        Assert.ThrowsExactly<ArgumentNullException>(()=>PointResampling64.Exact([null!],[T(0)],1,1));
        Assert.ThrowsExactly<ArgumentNullException>(()=>PointResampling64.Linear([], [null!],1,1,Gap(1)));
        Assert.ThrowsExactly<ArgumentNullException>(()=>PointResampling64.Linear(null!, [T(0)],1,1,Gap(1)));
    }

    [TestMethod]
    public void ExhaustiveSmallIntegerDistanceOracle()
    {
        var grid=new[]{T(1,3),T(4,3),T(7)};
        var zero=PointResampling64.Exact(grid.Select(t=>new WindowedSeriesSample64(t,0)).ToArray(),grid,3,3);
        for(int a=-3;a<=3;a++)
        for(int b=-3;b<=3;b++)
        for(int c=-3;c<=3;c++)
        {
            int[] values=[a,b,c];
            var series=PointResampling64.Exact(grid.Select((t,i)=>new WindowedSeriesSample64(t,values[i])).ToArray(),grid,3,3);
            double l1=global::System.Math.Abs(a)+global::System.Math.Abs(b)+global::System.Math.Abs(c);
            double l2=global::System.Math.Sqrt(a*a+b*b+c*c);
            Assert.AreEqual(l1,AlignedSeriesDistance64.L1(series,zero,3,"u","u"));
            Assert.AreEqual(l2,AlignedSeriesDistance64.L2(series,zero,3,"u","u"),1e-12);
            Assert.AreEqual(l2,AlignedSeriesDistance64.L2(zero,series,3,"u","u"),1e-12);
            Assert.AreEqual(0d,AlignedSeriesDistance64.L2(series,series,3,"u","u"));
        }
    }

    [TestMethod]
    public void DistanceOverflowAcrossMultipleFiniteDifferences()
    {
        var grid=new[]{T(0),T(1)};
        var a=PointResampling64.Exact(grid.Select(t=>new WindowedSeriesSample64(t,double.MaxValue)).ToArray(),grid,2,2);
        var b=PointResampling64.Exact(grid.Select(t=>new WindowedSeriesSample64(t,0)).ToArray(),grid,2,2);
        Assert.ThrowsExactly<ArithmeticException>(()=>AlignedSeriesDistance64.L1(a,b,2,"u","u"));
        Assert.ThrowsExactly<ArithmeticException>(()=>AlignedSeriesDistance64.L2(a,b,2,"u","u"));
    }
}
