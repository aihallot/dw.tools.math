using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

[TestClass]
public sealed class M17SeasonalRedContractTests
{
    [TestMethod]
    public void OddPeriodAnalyticTrend()
    {
        int[] phase = [-2, 0, 2];
        var values = Enumerable.Range(0, 9).Select(i => 10 + phase[i % 3]).ToArray();
        var sums = Enumerable.Range(1, 7).Select(i => values[i-1]+values[i]+values[i+1]).ToArray();
        CollectionAssert.AreEqual(Enumerable.Repeat(30, 7).ToArray(), sums);
        CollectionAssert.AreEqual(new int[] {-2,0,2,-2,0,2,-2,0,2}, values.Select(x=>x-10).ToArray());
    }

    [TestMethod]
    public void EvenPeriodAnalyticTrend()
    {
        int[] values = [7,13,7,13,7,13];
        var weighted = Enumerable.Range(1,4).Select(i=>values[i-1]+2*values[i]+values[i+1]).ToArray();
        CollectionAssert.AreEqual(Enumerable.Repeat(40,4).ToArray(), weighted);
        CollectionAssert.AreEqual(new int[]{-3,3,-3,3,-3,3},values.Select(x=>x-10).ToArray());
    }

    [TestMethod]
    public void LinearTrendWithOddSeason()
    {
        int[] phase = [-2,0,2];
        var values=Enumerable.Range(0,9).Select(i=>2*i+5+phase[i%3]).ToArray();
        var actual=Enumerable.Range(1,7).Select(i=>values[i-1]+values[i]+values[i+1]).ToArray();
        CollectionAssert.AreEqual(new int[]{21,27,33,39,45,51,57},actual);
        CollectionAssert.AreEqual(phase,values.Take(3).Select((x,i)=>x-(2*i+5)).ToArray());
    }

    [TestMethod]
    public void LinearTrendWithEvenFourSeason()
    {
        int[] phase = [-3,-1,1,3];
        var values=Enumerable.Range(0,12).Select(i=>2*i+5+phase[i%4]).ToArray();
        var actual=Enumerable.Range(2,8).Select(i=>values[i-2]+2*values[i-1]+2*values[i]+2*values[i+1]+values[i+2]).ToArray();
        CollectionAssert.AreEqual(new int[]{72,88,104,120,136,152,168,184},actual);
        CollectionAssert.AreEqual(phase,values.Take(4).Select((x,i)=>x-(2*i+5)).ToArray());
    }

    [TestMethod]
    public void ExactGridTranslationAndUnequalStep()
    {
        TemporalInstant Point(long n)=>new(TemporalInstant.UniformUnixSecondsScaleId,new ExactRational(n,3));
        var step=Point(1).DifferenceFrom(Point(0)).Seconds;
        foreach(long offset in new long[]{0,3000000000})
        {
            Assert.AreEqual(step,Point(offset+1).DifferenceFrom(Point(offset)).Seconds);
            Assert.AreEqual(step,Point(offset+2).DifferenceFrom(Point(offset+1)).Seconds);
            Assert.AreNotEqual(step,Point(offset+4).DifferenceFrom(Point(offset+2)).Seconds);
        }
    }

    [TestMethod]
    public void PhaseCenteringAndConstantReference()
    {
        int[] phaseMeans=[1,3,5];
        int mean=phaseMeans.Sum()/phaseMeans.Length;
        var centered=phaseMeans.Select(x=>x-mean).ToArray();
        CollectionAssert.AreEqual(new int[]{-2,0,2},centered);
        Assert.AreEqual(0,centered.Sum());
        int[] constant=Enumerable.Repeat(7,9).ToArray();
        CollectionAssert.AreEqual(new int[9],constant.Select(x=>x-7).ToArray());
    }
}
