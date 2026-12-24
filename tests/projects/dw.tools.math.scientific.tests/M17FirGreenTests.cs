using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17FirGreenTests
{
    [TestMethod]
    public void LongerTapsDiscardTail()
    {
        Check([2d,-1d],[3d,4d,-2d],[6d,5d],3);
    }

    [TestMethod]
    public void ImpulseAndSignedSequence()
    {
        Check([1d,0d,0d],[-2d,3d],[-2d,3d,0d],5);
        Check([1d,2d,3d,4d],[2d,-1d],[2d,3d,4d,5d],7);
        Check([-4d],[2d],[-8d],1);
    }

    [TestMethod]
    public void MaximumWorkAndMagnitude()
    {
        var input = Enumerable.Repeat(1e6d,32).ToArray();
        var expected = Enumerable.Range(1,32).Select(n => n*1e12d).ToArray();
        Check(input,input,expected,528);
        Refuse(FiniteFir64.Filter(input,input,527),FiniteFirStatus64.BudgetExceeded);
    }

    [TestMethod]
    public void AllLengthPairsMatchRetainedConvolutionPrefix()
    {
        for(int n=1;n<=32;n++)
        for(int m=1;m<=32;m++)
        {
            var x=Enumerable.Range(0,n).Select(i=>(double)(i%5-2)).ToArray();
            var h=Enumerable.Range(0,m).Select(i=>(double)(i%3-1)).ToArray();
            var direct=FiniteSignal64.LinearConvolution(x,h);
            Assert.IsTrue(direct.Succeeded);
            int work=n<=m?n*(n+1)/2:m*(m+1)/2+(n-m)*m;
            Check(x,h,direct.Samples!.Take(n).ToArray(),work);
        }
    }

    [TestMethod]
    public void RefusalsAreNonpartial()
    {
        Refuse(FiniteFir64.Filter(null,[1d]),FiniteFirStatus64.InvalidLength);
        Refuse(FiniteFir64.Filter([1d],[]),FiniteFirStatus64.InvalidLength);
        Refuse(FiniteFir64.Filter(new double[33],[1d]),FiniteFirStatus64.InvalidLength);
        Refuse(FiniteFir64.Filter([1d],new double[33]),FiniteFirStatus64.InvalidLength);
        Refuse(FiniteFir64.Filter([1d],[1d,double.NaN]),FiniteFirStatus64.InvalidInput);
        Refuse(FiniteFir64.Filter([double.PositiveInfinity],[1d]),FiniteFirStatus64.InvalidInput);
        Refuse(FiniteFir64.Filter([1d],[1000001d]),FiniteFirStatus64.OutsideQualifiedRange);
        Refuse(FiniteFir64.Filter([1d],[1d],-1),FiniteFirStatus64.InvalidBudget);
        Refuse(FiniteFir64.Filter([1d],[1d],0),FiniteFirStatus64.BudgetExceeded);
        Refuse(FiniteFir64.Filter(null,null,-1,new CancellationToken(true)),FiniteFirStatus64.Cancelled);
    }

    private static void Check(double[] x,double[] h,double[] expected,int work)
    {
        var before=x.ToArray(); var taps=h.ToArray();
        var actual=FiniteFir64.Filter(x,h,work);
        Assert.IsTrue(actual.Succeeded);
        Assert.AreEqual(work,actual.ProductsPerformed);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
        CollectionAssert.AreEqual(expected,actual.Samples!);
        Assert.AreNotSame(x,actual.Samples);
        CollectionAssert.AreEqual(before,x);
        CollectionAssert.AreEqual(taps,h);
    }

    private static void Refuse(FiniteFirOutcome64 actual,FiniteFirStatus64 status)
    {
        Assert.AreEqual(status,actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.Samples);
        Assert.AreEqual(0,actual.ProductsPerformed);
    }
}
