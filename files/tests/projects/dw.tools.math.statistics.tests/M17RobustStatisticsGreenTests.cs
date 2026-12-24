using System;
using System.Collections.Generic;
using System.Linq;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17RobustStatisticsGreenTests
{
    private static void Check(double?[] input, double median, double mad, int missing = 0)
    {
        var r = RobustStatistics64.Analyze(input, MissingObservationPolicy64.Skip);
        Assert.AreEqual(input.Length, r.ProvidedCount);
        Assert.AreEqual(input.Length - missing, r.IncludedCount);
        Assert.AreEqual(missing, r.MissingCount);
        Assert.AreEqual(median, r.Median);
        Assert.AreEqual(mad, r.MedianAbsoluteDeviation);
    }
    [TestMethod] public void LiteralReferences()
    {
        Check([1,2,9],2,1); Check([1,3,7,9],5,3); Check([4,4,4],4,0); Check([7],7,0);
        Check([null,-2,4,null],1,3,2); Check([-9,-3,-3,1,7],-3,4); Check(Enumerable.Repeat<double?>(2,4096).ToArray(),2,0);
    }
    [TestMethod] public void MissingAndInvalidInputsRefuse()
    {
        Assert.ThrowsExactly<ArgumentNullException>(()=>RobustStatistics64.Analyze(null!,MissingObservationPolicy64.Skip));
        Assert.ThrowsExactly<ArgumentException>(()=>RobustStatistics64.Analyze([],MissingObservationPolicy64.Skip));
        Assert.ThrowsExactly<ArgumentException>(()=>RobustStatistics64.Analyze([null],MissingObservationPolicy64.Skip));
        Assert.ThrowsExactly<ArgumentException>(()=>RobustStatistics64.Analyze([1,null],MissingObservationPolicy64.Reject));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>RobustStatistics64.Analyze([1],(MissingObservationPolicy64)99));
        foreach(var policy in new[]{MissingObservationPolicy64.Skip,MissingObservationPolicy64.Reject})
        foreach(var value in new[]{double.NaN,double.PositiveInfinity,double.NegativeInfinity})
            Assert.ThrowsExactly<ArithmeticException>(()=>RobustStatistics64.Analyze([value],policy));
    }
    [TestMethod] public void BudgetAndOverflowRefuse()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>RobustStatistics64.Analyze(Enumerable.Repeat<double?>(null,4097),MissingObservationPolicy64.Skip));
        Assert.ThrowsExactly<ArithmeticException>(()=>RobustStatistics64.Analyze([-double.MaxValue,double.MaxValue],MissingObservationPolicy64.Reject));
        Assert.ThrowsExactly<ArithmeticException>(()=>RobustStatistics64.Analyze([-double.MaxValue,-double.MaxValue,double.MaxValue],MissingObservationPolicy64.Reject));
    }
    [TestMethod] public void CallerEnumeratedOnce()
    {
        int calls=0;
        IEnumerable<double?> Input(){if(++calls!=1)throw new InvalidOperationException();yield return 1;yield return 3;}
        var r=RobustStatistics64.Analyze(Input(),MissingObservationPolicy64.Reject);
        Assert.AreEqual(1,calls);Assert.AreEqual(2d,r.Median);Assert.AreEqual(1d,r.MedianAbsoluteDeviation);
    }
}
