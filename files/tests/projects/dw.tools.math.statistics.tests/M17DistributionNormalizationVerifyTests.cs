using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17DistributionNormalizationVerifyTests
{
    [TestMethod] public void IntegerShapeNormalization()
    {
        for(int a=1;a<=32;a++)
        {
            double factorial=1d;
            for(int i=1;i<a;i++)factorial*=i;
            var g=new GammaDistribution64(a,1,65536);
            double expected=global::System.Math.Exp(-1d)/factorial;
            Assert.AreEqual(expected,g.ProbabilityDensity(1),expected*2e-8);
            for(int b=1;b<=32;b++)
            {
                double coefficient=a;
                for(int j=1;j<b;j++)coefficient*=((double)a+j)/j;
                double density=coefficient*global::System.Math.Pow(0.5,a+b-2);
                Assert.AreEqual(density,new BetaDistribution64(a,b,65536).ProbabilityDensity(0.5),density*2e-8);
            }
        }
    }
    [TestMethod] public void FractionalNormalizationAndBudget()
    {
        Assert.AreEqual(0.75,new BetaDistribution64(1.5,1,65536).ProbabilityDensity(0.25),2e-8);
        Assert.ThrowsExactly<ArithmeticException>(()=>new BetaDistribution64(2,2,1).ProbabilityDensity(0.5));
        Assert.ThrowsExactly<ArithmeticException>(()=>new GammaDistribution64(2,1,1).ProbabilityDensity(1));
    }
}
