using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17AutocorrelationGreenTests
{
    [TestMethod]
    public void IndependentSignedReferences()
    {
        Check([2d,-1d,3d],[14d,-5d,6d]);
        Check([1d,2d,3d],[14d,8d,3d]);
        Check([-4d],[16d]);
    }

    [TestMethod]
    public void ZeroAndImpulseRemainUnnormalized()
    {
        Check([0d,0d,0d],[0d,0d,0d]);
        Check([0d,-3d,0d,0d],[9d,0d,0d,0d]);
    }

    [TestMethod]
    public void AllLengthsMatchRetainedReversedConvolution()
    {
        for(int n=1;n<=32;n++)
        {
            var input=Enumerable.Range(0,n).Select(i=>(double)(i%5-2)).ToArray();
            var convolution=FiniteSignal64.LinearConvolution(input.Reverse().ToArray(),input);
            Assert.IsTrue(convolution.Succeeded);
            Check(input,convolution.Samples!.Skip(n-1).ToArray());
            Refuse(FiniteRawAutocorrelation64.Compute(input,n*(n+1)/2-1),FiniteAutocorrelationStatus64.BudgetExceeded);
        }
    }

    [TestMethod]
    public void MaximumWorkAndMagnitude()
    {
        var input=Enumerable.Repeat(1e6d,32).ToArray();
        Check(input,Enumerable.Range(1,32).Reverse().Select(n=>n*1e12d).ToArray());
        Refuse(FiniteRawAutocorrelation64.Compute(input,527),FiniteAutocorrelationStatus64.BudgetExceeded);
    }

    [TestMethod]
    public void RefusalsAreNonpartial()
    {
        Refuse(FiniteRawAutocorrelation64.Compute(null),FiniteAutocorrelationStatus64.InvalidLength);
        Refuse(FiniteRawAutocorrelation64.Compute([]),FiniteAutocorrelationStatus64.InvalidLength);
        Refuse(FiniteRawAutocorrelation64.Compute(new double[33]),FiniteAutocorrelationStatus64.InvalidLength);
        Refuse(FiniteRawAutocorrelation64.Compute([double.NaN]),FiniteAutocorrelationStatus64.InvalidInput);
        Refuse(FiniteRawAutocorrelation64.Compute([double.PositiveInfinity]),FiniteAutocorrelationStatus64.InvalidInput);
        Refuse(FiniteRawAutocorrelation64.Compute([-1000001d]),FiniteAutocorrelationStatus64.OutsideQualifiedRange);
        Refuse(FiniteRawAutocorrelation64.Compute([1d],-1),FiniteAutocorrelationStatus64.InvalidBudget);
        Refuse(FiniteRawAutocorrelation64.Compute(null,-1,new CancellationToken(true)),FiniteAutocorrelationStatus64.Cancelled);
    }

    private static void Check(double[] input,double[] expected)
    {
        var original=input.ToArray();
        int n=input.Length;
        var result=FiniteRawAutocorrelation64.Compute(input,n*(n+1)/2);
        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(n*(n+1)/2,result.ProductsPerformed);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
        CollectionAssert.AreEqual(expected,result.Lags!);
        Assert.AreNotSame(input,result.Lags);
        CollectionAssert.AreEqual(original,input);
    }

    private static void Refuse(FiniteAutocorrelationOutcome64 result,FiniteAutocorrelationStatus64 status)
    {
        Assert.AreEqual(status,result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Lags);
        Assert.AreEqual(0,result.ProductsPerformed);
    }
}
