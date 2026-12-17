using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17ConfidenceIntervalGreenTests
{
    private static NormalMeanConfidenceInterval64 Eval(double m,double s,int n,double c,int budget=262144)=>ConfidenceIntervalStatistics64.NormalMeanKnownVariance(m,s,n,c,4097,budget);
    private static void Check(double m,double s,int n,double c,double lo,double hi)
    {
        var r=Eval(m,s,n,c);Assert.AreEqual(m,r.SampleMean);Assert.AreEqual(s,r.PopulationStandardDeviation);Assert.AreEqual(n,r.SampleCount);Assert.AreEqual(c,r.ConfidenceLevel);Assert.AreEqual(lo,r.Lower,1e-8);Assert.AreEqual(hi,r.Upper,1e-8);
    }
    [TestMethod] public void LiteralReferences()
    {
        Check(10,2,4,0.95,8.040036015459947,11.959963984540053);
        Check(0,1,1,0.90,-1.6448536269514722,1.6448536269514722);
        Check(0,1,1,0.99,-2.5758293035489004,2.5758293035489004);
        Check(0,2,4,0.95,-1.959963984540054,1.959963984540054);
        Check(0,64,4096,0.95,-1.959963984540054,1.959963984540054);
    }
    [TestMethod] public void InvalidInputsRefuse()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Eval(double.NaN,1,1,0.95));
        foreach(double s in new[]{0d,-1d,double.NaN,double.PositiveInfinity})Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Eval(0,s,1,0.95));
        foreach(int n in new[]{0,4097})Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Eval(0,1,n,0.95));
        foreach(double c in new[]{0d,1d,double.NaN})Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Eval(0,1,1,c));
    }
    [TestMethod] public void NumericalRefusals()
    {
        Assert.ThrowsExactly<ArithmeticException>(()=>Eval(0,1,1,double.Epsilon));
        Assert.ThrowsExactly<ArithmeticException>(()=>Eval(0,1,1,global::System.Math.BitDecrement(1d)));
        Assert.ThrowsExactly<ArithmeticException>(()=>Eval(0,1,1,0.95,1));
        Assert.ThrowsExactly<ArithmeticException>(()=>Eval(0,double.Epsilon,4096,0.95));
        Assert.ThrowsExactly<ArithmeticException>(()=>Eval(double.MaxValue,1,1,0.95));
        Assert.ThrowsExactly<ArithmeticException>(()=>Eval(0,double.MaxValue,1,0.95));
    }
}
