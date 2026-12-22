using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17LinearPointResamplingGreenTests
{
    private static TemporalInstant T(long n,long d=1)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
    private static WindowedSeriesSample64 S(long n,double v)=>new(T(n),v);
    private static SignedElapsedDuration Gap(long n)=>new(new ExactRational(n,1));

    [TestMethod]
    public void RationalBracketAndLimitEquality()
    {
        var grid=new[]{T(1,2),T(1),T(3,2)};
        var source=new[]{S(0,0),S(2,6)};
        var result=PointResampling64.Linear(source,grid,2,3,Gap(2));
        CollectionAssert.AreEqual(new double?[]{1.5,3,4.5},result.Select(x=>x.Value).ToArray());
        Assert.IsTrue(result.All(x=>x.Provenance==SeriesPointProvenance.Interpolated && x.SourceStart==T(0) && x.SourceEnd==T(2)));
        Assert.IsTrue(PointResampling64.Linear(source,grid,2,3,Gap(1)).All(x=>x.Value is null));
    }

    [TestMethod]
    public void PiecewiseObservedAndOutsideSupport()
    {
        var source=new[]{S(0,4),S(1,8),S(3,2)};
        var grid=new[]{T(-1),T(1,2),T(1),T(2),T(4)};
        var result=PointResampling64.Linear(source,grid,3,5,Gap(1));
        CollectionAssert.AreEqual(new double?[]{null,6,8,null,null},result.Select(x=>x.Value).ToArray());
        Assert.AreEqual(SeriesPointProvenance.Observed,result[2].Provenance);
        Assert.AreEqual(5d,PointResampling64.Linear(source,grid,3,5,Gap(2))[3].Value!.Value);
    }

    [TestMethod]
    public void ExtremeOppositeEndpointsDoNotOverflow()
    {
        var result=PointResampling64.Linear([S(0,double.MaxValue),S(2,-double.MaxValue)],[T(1)],2,1,Gap(2));
        Assert.AreEqual(0d,result[0].Value!.Value);
    }

    [TestMethod]
    public void NonzeroUnderflowRefusesWholeResult()
    {
        Assert.ThrowsExactly<ArithmeticException>(()=>PointResampling64.Linear([S(0,0),S(2,double.Epsilon)],[T(0),T(1)],2,2,Gap(2)));
    }

    [TestMethod]
    public void InvalidGapAndSourceRefuse()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>PointResampling64.Linear([], [T(0)],1,1,Gap(0)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>PointResampling64.Linear([], [T(0)],1,1,Gap(-1)));
        Assert.ThrowsExactly<ArithmeticException>(()=>PointResampling64.Linear([S(0,1),S(9,double.PositiveInfinity)],[T(0)],2,1,Gap(1)));
    }

    [TestMethod]
    public void EmptyAndSingletonDoNotExtrapolate()
    {
        var grid=new[]{T(0),T(1),T(2)};
        Assert.IsTrue(PointResampling64.Linear([],grid,1,3,Gap(2)).All(x=>x.Value is null));
        CollectionAssert.AreEqual(new double?[]{null,4,null},PointResampling64.Linear([S(1,4)],grid,1,3,Gap(2)).Select(x=>x.Value).ToArray());
    }
}
