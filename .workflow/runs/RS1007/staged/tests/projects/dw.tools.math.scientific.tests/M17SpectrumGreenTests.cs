using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17SpectrumGreenTests
{
    [TestMethod]
    public void IndependentOddAndSingletonReferences()
    {
        Check([new(1,0),new(2,0),new(3,0)],[36d,3d,3d]);
        Check([new(3,-4)],[25d]);
    }

    [TestMethod]
    public void NegativeToneRemainsInUnshiftedNegativeFrequencyBin()
    {
        Check([Complex.One,-Complex.ImaginaryOne,-Complex.One,Complex.ImaginaryOne],[0d,0d,0d,16d]);
    }

    [TestMethod]
    public void AllLengthsImpulseAndExactBudget()
    {
        for(int n=1;n<=32;n++)
        {
            var input=new Complex[n]; input[0]=Complex.One;
            Check(input,Enumerable.Repeat(1d,n).ToArray());
            Refuse(FiniteRawSpectrum64.Compute(input,n*n+n-1),FiniteSpectrumStatus64.BudgetExceeded);
        }
    }

    [TestMethod]
    public void SquaredMagnitudeUsesItsOwnCeiling()
    {
        var input=Enumerable.Repeat(new Complex(1e6,1e6),32).ToArray();
        var result=FiniteRawSpectrum64.Compute(input,1056);
        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(2.048e15,result.Bins![0]);
        Assert.AreEqual(1024,result.CompletedDftTerms);
        Assert.AreEqual(32,result.ProjectionsPerformed);
    }

    [TestMethod]
    public void RefusalsAreNonpartial()
    {
        Refuse(FiniteRawSpectrum64.Compute(null),FiniteSpectrumStatus64.InvalidLength);
        Refuse(FiniteRawSpectrum64.Compute([]),FiniteSpectrumStatus64.InvalidLength);
        Refuse(FiniteRawSpectrum64.Compute(new Complex[33]),FiniteSpectrumStatus64.InvalidLength);
        Refuse(FiniteRawSpectrum64.Compute([new(double.NaN,0)]),FiniteSpectrumStatus64.InvalidInput);
        Refuse(FiniteRawSpectrum64.Compute([new(0,double.PositiveInfinity)]),FiniteSpectrumStatus64.InvalidInput);
        Refuse(FiniteRawSpectrum64.Compute([new(1000001,0)]),FiniteSpectrumStatus64.OutsideQualifiedRange);
        Refuse(FiniteRawSpectrum64.Compute([Complex.One],-1),FiniteSpectrumStatus64.InvalidBudget);
        Refuse(FiniteRawSpectrum64.Compute(null,-1,new CancellationToken(true)),FiniteSpectrumStatus64.Cancelled);
    }

    private static void Check(Complex[] input,double[] expected)
    {
        var original=input.ToArray();
        var result=FiniteRawSpectrum64.Compute(input,input.Length*input.Length+input.Length);
        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(expected.Length,result.Bins!.Length);
        Assert.AreEqual(input.Length*input.Length,result.CompletedDftTerms);
        Assert.AreEqual(input.Length,result.ProjectionsPerformed);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        for(int k=0;k<expected.Length;k++) Assert.AreEqual(expected[k],result.Bins![k],1e-10);
        CollectionAssert.AreEqual(original,input);
    }

    private static void Refuse(FiniteSpectrumOutcome64 result,FiniteSpectrumStatus64 status)
    {
        Assert.AreEqual(status,result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Bins);
        Assert.AreEqual(0,result.CompletedDftTerms);
        Assert.AreEqual(0,result.ProjectionsPerformed);
    }
}
