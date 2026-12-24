using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17SignalInvariantVerifyTests
{
    private static Complex[] ComplexFixture(int n) =>
        Enumerable.Range(0,n).Select(i=>new Complex(i%7-3,i%5-2)).ToArray();

    private static double Energy(Complex z) => z.Real*z.Real+z.Imaginary*z.Imaginary;

    [TestMethod]
    public void FftRoundTripAndParsevalHoldWithinBothAdmissionDomains()
    {
        foreach(int n in new[]{1,2,4,8,16,32})
        {
            var input=ComplexFixture(n);
            var forward=FiniteRadix2Fft64.Transform(input);
            Assert.IsTrue(forward.Succeeded);
            var bins=forward.Bins!;
            Assert.AreEqual(n*input.Sum(Energy),bins.Sum(Energy),1e-8);
            var inverse=FiniteRadix2Fft64.Transform(bins,true);
            Assert.IsTrue(inverse.Succeeded);
            for(int i=0;i<n;i++)
            {
                Assert.AreEqual(input[i].Real,inverse.Bins![i].Real,1e-10);
                Assert.AreEqual(input[i].Imaginary,inverse.Bins![i].Imaginary,1e-10);
            }
        }
    }

    [TestMethod]
    public void SpectrumParsevalAndRealInputSymmetryHoldAcrossOddAndEvenLengths()
    {
        for(int n=1;n<=32;n++)
        {
            var complex=ComplexFixture(n);
            var spectrum=FiniteRawSpectrum64.Compute(complex);
            Assert.IsTrue(spectrum.Succeeded);
            Assert.AreEqual(n*complex.Sum(Energy),spectrum.Bins!.Sum(),1e-8);
            var real=complex.Select(z=>new Complex(z.Real,0)).ToArray();
            var symmetric=FiniteRawSpectrum64.Compute(real);
            Assert.IsTrue(symmetric.Succeeded);
            Assert.AreEqual(n*real.Sum(Energy),symmetric.Bins!.Sum(),1e-8);
            for(int k=1;k<n;k++)
                Assert.AreEqual(symmetric.Bins![k],symmetric.Bins![n-k],1e-8);
        }
    }

    [TestMethod]
    public void FirIsLinearForEveryAdmittedLengthPair()
    {
        for(int n=1;n<=32;n++)
        for(int m=1;m<=32;m++)
        {
            var x=Enumerable.Range(0,n).Select(i=>(double)(i%7-3)).ToArray();
            var y=Enumerable.Range(0,n).Select(i=>(double)(i%5-2)).ToArray();
            var h=Enumerable.Range(0,m).Select(i=>(double)(i%3-1)).ToArray();
            var combined=x.Zip(y,(a,b)=>2*a-3*b).ToArray();
            var fx=FiniteFir64.Filter(x,h);
            var fy=FiniteFir64.Filter(y,h);
            var fz=FiniteFir64.Filter(combined,h);
            Assert.IsTrue(fx.Succeeded && fy.Succeeded && fz.Succeeded);
            for(int i=0;i<n;i++)
                Assert.AreEqual(2*fx.Samples![i]-3*fy.Samples![i],fz.Samples![i]);
        }
    }

    [TestMethod]
    public void AutocorrelationPreservesReversalAndEnergySumIdentity()
    {
        for(int n=1;n<=32;n++)
        {
            var x=Enumerable.Range(0,n).Select(i=>(double)(i%7-3)).ToArray();
            var a=FiniteRawAutocorrelation64.Compute(x);
            var b=FiniteRawAutocorrelation64.Compute(x.Reverse().ToArray());
            Assert.IsTrue(a.Succeeded && b.Succeeded);
            var lags=a.Lags!;
            Assert.AreEqual(x.Sum(v=>v*v),lags[0]);
            Assert.AreEqual(x.Sum()*x.Sum(),lags[0]+2*lags.Skip(1).Sum());
            CollectionAssert.AreEqual(lags,b.Lags!);
            foreach(double lag in lags)
                Assert.IsTrue(global::System.Math.Abs(lag)<=lags[0]);
        }
    }

    [TestMethod]
    public void RepeatedCallsPreserveInputsAndReplayValues()
    {
        foreach(int n in new[]{1,2,4,8,16,32})
        {
            var z=ComplexFixture(n);
            var before=(Complex[])z.Clone();
            var f1=FiniteRadix2Fft64.Transform(z);
            var f2=FiniteRadix2Fft64.Transform(z);
            var s1=FiniteRawSpectrum64.Compute(z);
            var s2=FiniteRawSpectrum64.Compute(z);
            Assert.IsTrue(f1.Succeeded && f2.Succeeded && s1.Succeeded && s2.Succeeded);
            CollectionAssert.AreEqual(before,z);
            CollectionAssert.AreEqual(f1.Bins!,f2.Bins!);
            CollectionAssert.AreEqual(s1.Bins!,s2.Bins!);
            var x=z.Select(v=>v.Real).ToArray();
            var h=new[]{1d,-2d,3d};
            var xBefore=(double[])x.Clone();
            var hBefore=(double[])h.Clone();
            var g1=FiniteFir64.Filter(x,h);
            var g2=FiniteFir64.Filter(x,h);
            var a1=FiniteRawAutocorrelation64.Compute(x);
            var a2=FiniteRawAutocorrelation64.Compute(x);
            Assert.IsTrue(g1.Succeeded && g2.Succeeded && a1.Succeeded && a2.Succeeded);
            CollectionAssert.AreEqual(xBefore,x);
            CollectionAssert.AreEqual(hBefore,h);
            CollectionAssert.AreEqual(g1.Samples!,g2.Samples!);
            CollectionAssert.AreEqual(a1.Lags!,a2.Lags!);
        }
    }
}
