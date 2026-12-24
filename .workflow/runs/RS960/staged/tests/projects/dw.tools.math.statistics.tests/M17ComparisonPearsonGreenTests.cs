using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17ComparisonPearsonGreenTests
{
    private static NormalMeanComparisonResult64 Compare(double a, double b, double s1 = 2d, double s2 = 2d, int n1 = 4, int n2 = 4, int budget = 4097)
        => ComparisonStatistics64.NormalMeansKnownVariance(a,b,s1,s2,n1,n2,budget);

    [TestMethod]
    public void SignedComparisonReferences()
    {
        var a = Compare(10,8);
        var b = Compare(8,10);
        Assert.AreEqual(1.4142135623730951d,a.ZStatistic,1e-12);
        Assert.AreEqual(-1.4142135623730951d,b.ZStatistic,1e-12);
        Assert.AreEqual(0.15729920705028513d,a.TwoSidedPValue,1e-8);
        Assert.AreEqual(a.TwoSidedPValue,b.TwoSidedPValue);
        Assert.AreEqual(1d,Compare(8,8).TwoSidedPValue);
        Assert.AreEqual(a.ZStatistic,Compare(1e200,8e199,2e199,2e199).ZStatistic,1e-12);
    }

    [TestMethod]
    public void ComparisonRefusals()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Compare(double.NaN,0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Compare(1,0,0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Compare(1,0,n2:4097));
        Assert.ThrowsExactly<ArithmeticException>(() => Compare(100,0));
        Assert.ThrowsExactly<ArithmeticException>(() => Compare(10,8,budget:1));
        Assert.ThrowsExactly<ArithmeticException>(() => Compare(1,0,double.Epsilon,1,n1:4096));
        Assert.ThrowsExactly<ArithmeticException>(() => Compare(double.MaxValue,-double.MaxValue));
    }

    private static void Check(PearsonTestResult64 result,double statistic,int df,double p)
    {
        Assert.AreEqual(statistic,result.Statistic,1e-12);
        Assert.AreEqual(df,result.DegreesOfFreedom);
        Assert.AreEqual(p,result.AsymptoticPValue,1e-8);
    }

    [TestMethod]
    public void PearsonLiteralReferences()
    {
        Check(PearsonStatistics64.GoodnessOfFit([12,8],[10d,10d],4097),0.8d,1,0.37109336952269756d);
        Check(PearsonStatistics64.Independence([[12,8],[8,12]],4097),1.6d,1,0.2059032107320683d);
        Check(PearsonStatistics64.GoodnessOfFit([15,5,10],[10d,10d,10d],65536),5d,2,0.0820849986238988d);
        Check(PearsonStatistics64.GoodnessOfFit([10,10],[10d,10d],4097),0d,1,1d);
        Check(PearsonStatistics64.Independence([[5,5],[5,5]],4097),0d,1,1d);
    }

    [TestMethod]
    public void PearsonGoodnessOfFitRefusals()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.GoodnessOfFit([-1,11],[5d,5d],4097));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.GoodnessOfFit([4,6],[4d,6d],4097));
        Assert.ThrowsExactly<ArgumentException>(() => PearsonStatistics64.GoodnessOfFit([10,11],[10d,10d],4097));
        Assert.ThrowsExactly<ArgumentException>(() => PearsonStatistics64.GoodnessOfFit([10,11],[10d],4097));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.GoodnessOfFit([4096,1],[2048d,2049d],4097));
        Assert.ThrowsExactly<ArithmeticException>(() => PearsonStatistics64.GoodnessOfFit([12,8],[10d,10d],1));
        Assert.ThrowsExactly<ArithmeticException>(() => PearsonStatistics64.GoodnessOfFit([100,0],[50d,50d],4097));
        Assert.ThrowsExactly<ArithmeticException>(() => PearsonStatistics64.GoodnessOfFit([15,5,10],[10d,10d,10d],1));
    }

    [TestMethod]
    public void PearsonIndependenceRefusals()
    {
        Assert.ThrowsExactly<ArgumentException>(() => PearsonStatistics64.Independence([[5,5],[5]],4097));
        Assert.ThrowsExactly<ArgumentException>(() => PearsonStatistics64.Independence([[0,0],[10,10]],4097));
        Assert.ThrowsExactly<ArgumentException>(() => PearsonStatistics64.Independence([[1,1],[1,1]],4097));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.Independence([[-1,11],[10,10]],4097));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.Independence([[4096,1],[1,1]],4097));
        int[][] table = new int[10][];
        for (int r=0;r<table.Length;r++) table[r]=new int[10];
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.Independence(table,4097));
    }
}
