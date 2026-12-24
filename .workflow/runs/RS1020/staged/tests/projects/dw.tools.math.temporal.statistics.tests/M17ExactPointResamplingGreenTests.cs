using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17ExactPointResamplingGreenTests
{
    private static TemporalInstant T(long n,long d=1) => new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
    private static WindowedSeriesSample64 S(long n,double v) => new(T(n),v);

    [TestMethod]
    public void ExactMatchesAndMissingProvenance()
    {
        var result=PointResampling64.Exact([S(0,0),S(2,6)],[T(-1),T(0),T(1),T(2),T(3)],2,5);
        CollectionAssert.AreEqual(new double?[]{null,0,null,6,null},result.Select(x=>x.Value).ToArray());
        CollectionAssert.AreEqual(new[]{SeriesPointProvenance.Missing,SeriesPointProvenance.Observed,SeriesPointProvenance.Missing,SeriesPointProvenance.Observed,SeriesPointProvenance.Missing},result.Select(x=>x.Provenance).ToArray());
        Assert.AreEqual(T(0),result[1].SourceStart);
        Assert.AreEqual(T(0),result[1].SourceEnd);
        Assert.IsNull(result[0].SourceStart);
        Assert.IsNull(result[0].SourceEnd);
    }

    [TestMethod]
    public void ExactRationalAndNearBoundary()
    {
        var result=PointResampling64.Exact([new(T(1,3),7),S(1,9)],[T(2,6),T(999999999,1000000000),T(1)],2,3);
        CollectionAssert.AreEqual(new double?[]{7,null,9},result.Select(x=>x.Value).ToArray());
    }

    [TestMethod]
    public void EmptyAndSingleton()
    {
        var grid=new[]{T(0),T(1),T(2)};
        Assert.IsTrue(PointResampling64.Exact([],grid,1,3).All(x=>x.Value is null));
        CollectionAssert.AreEqual(new double?[]{null,4,null},PointResampling64.Exact([S(1,4)],grid,1,3).Select(x=>x.Value).ToArray());
    }

    [TestMethod]
    public void InvalidOrderAndNonfiniteOutsideSupportRefuse()
    {
        Assert.ThrowsExactly<ArgumentException>(()=>PointResampling64.Exact([S(1,1),S(1,2)],[T(1)],2,1));
        Assert.ThrowsExactly<ArgumentException>(()=>PointResampling64.Exact([S(2,1),S(1,2)],[T(1)],2,1));
        Assert.ThrowsExactly<ArgumentException>(()=>PointResampling64.Exact([S(1,1)],[T(1),T(1)],1,2));
        Assert.ThrowsExactly<ArgumentException>(()=>PointResampling64.Exact([S(1,1)],[T(2),T(1)],1,2));
        Assert.ThrowsExactly<ArithmeticException>(()=>PointResampling64.Exact([S(1,1),S(9,double.NaN)],[T(1)],2,1));
    }

    [TestMethod]
    public void CountLimitsAndEmptyTargets()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>PointResampling64.Exact([], [T(0)],0,1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>PointResampling64.Exact([], [T(0)],1,4097));
        Assert.ThrowsExactly<ArgumentException>(()=>PointResampling64.Exact([],[],1,1));
        var grid=Enumerable.Range(0,4097).Select(i=>T(i)).ToArray();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>PointResampling64.Exact([],grid,1,4096));
        Assert.AreEqual(4096,PointResampling64.Exact([],grid.Take(4096).ToArray(),1,4096).Count);
    }

    [TestMethod]
    public void SnapshotAndReadOnlyOutput()
    {
        WindowedSeriesSample64[] source=[S(0,-0d)];
        TemporalInstant[] grid=[T(0)];
        var result=PointResampling64.Exact(source,grid,1,1);
        source[0]=S(0,99); grid[0]=T(9);
        Assert.AreEqual(T(0),result[0].Instant);
        Assert.AreEqual(BitConverter.DoubleToInt64Bits(-0d),BitConverter.DoubleToInt64Bits(result[0].Value!.Value));
        Assert.ThrowsExactly<NotSupportedException>(()=>((IList<ResampledSeriesPoint64>)result)[0]=result[0]);
    }
}
