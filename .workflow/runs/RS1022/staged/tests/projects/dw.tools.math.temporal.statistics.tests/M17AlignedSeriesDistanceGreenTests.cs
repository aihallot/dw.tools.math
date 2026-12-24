using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17AlignedSeriesDistanceGreenTests
{
    private static TemporalInstant T(long n,long d=1)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,d));
    private static IReadOnlyList<ResampledSeriesPoint64> Series(double[] values,TemporalInstant[] grid)
        =>PointResampling64.Exact(values.Select((v,i)=>new WindowedSeriesSample64(grid[i],v)).ToArray(),grid,4096,4096);

    [TestMethod]
    public void ThreeFourFiveAndSymmetry()
    {
        var grid=new[]{T(0),T(2),T(5)};
        var a=Series([1,4,0],grid); var b=Series([4,0,0],grid);
        Assert.AreEqual(7d,AlignedSeriesDistance64.L1(a,b,3,"u","u"));
        Assert.AreEqual(5d,AlignedSeriesDistance64.L2(a,b,3,"u","u"));
        Assert.AreEqual(5d,AlignedSeriesDistance64.L2(b,a,3,"u","u"));
        Assert.AreEqual(0d,AlignedSeriesDistance64.L1(a,a,3,"u","u"));
    }

    [TestMethod]
    public void RationalAlignmentAndMismatch()
    {
        var a=Series([0,0],[T(1,3),T(2)]);
        var b=Series([3,4],[T(2,6),T(2)]);
        Assert.AreEqual(7d,AlignedSeriesDistance64.L1(a,b,2,"u","u"));
        Assert.AreEqual(5d,AlignedSeriesDistance64.L2(a,b,2,"u","u"));
        var c=Series([0,0],[T(1,3),T(3)]);
        Assert.ThrowsExactly<ArgumentException>(()=>AlignedSeriesDistance64.L2(a,c,2,"u","u"));
    }

    [TestMethod]
    public void MissingAndUnitMismatchRefuse()
    {
        var a=Series([1],[T(0)]);
        var b=PointResampling64.Exact([], [T(0)],1,1);
        Assert.ThrowsExactly<ArgumentException>(()=>AlignedSeriesDistance64.L1(a,b,1,"u","u"));
        Assert.ThrowsExactly<ArgumentException>(()=>AlignedSeriesDistance64.L2(a,a,1,"m","s"));
        Assert.ThrowsExactly<ArgumentException>(()=>AlignedSeriesDistance64.L1(a,a,1,"",""));
    }

    [TestMethod]
    public void EmptyOrderAndBudgetRefuse()
    {
        var a=Series([1,2],[T(0),T(1)]);
        Assert.ThrowsExactly<ArgumentException>(()=>AlignedSeriesDistance64.L1([],[],1,"u","u"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>AlignedSeriesDistance64.L2(a,a,1,"u","u"));
        Assert.ThrowsExactly<ArgumentException>(()=>AlignedSeriesDistance64.L1([a[1],a[0]],[a[1],a[0]],2,"u","u"));
    }

    [TestMethod]
    public void ExtremeAndTinyNorms()
    {
        var a=Series([double.MaxValue],[T(0)]);
        var b=Series([-double.MaxValue],[T(0)]);
        var zero=Series([0],[T(0)]);
        Assert.ThrowsExactly<ArithmeticException>(()=>AlignedSeriesDistance64.L1(a,b,1,"u","u"));
        Assert.ThrowsExactly<ArithmeticException>(()=>AlignedSeriesDistance64.L2(a,b,1,"u","u"));
        Assert.AreEqual(double.MaxValue,AlignedSeriesDistance64.L2(a,zero,1,"u","u"));
        var tiny=Series([double.Epsilon],[T(0)]);
        Assert.AreEqual(double.Epsilon,AlignedSeriesDistance64.L2(tiny,zero,1,"u","u"));
    }

    [TestMethod]
    public void ExplicitInterpolatedValuesAdmitted()
    {
        var a=PointResampling64.Linear([new(T(0),0),new(T(2),6)],[T(1)],2,1,new SignedElapsedDuration(new ExactRational(2,1)));
        var b=Series([1],[T(1)]);
        Assert.AreEqual(2d,AlignedSeriesDistance64.L1(a,b,1,"u","u"));
    }
}
