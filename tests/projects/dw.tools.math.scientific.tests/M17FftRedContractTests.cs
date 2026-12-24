using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Scientific.Tests;
[TestClass]
public sealed class M17FftRedContractTests
{
    [TestMethod]
    public void RetainedOddLengthAndPowerOfTwoImpulseReferences()
    {
        foreach (int n in new[] {1,2,3,4,5,8,16,31,32})
        {
            var samples = new Complex[n];
            samples[0] = Complex.One;
            var result = FiniteSignal64.DirectDft(samples);
            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(n,result.Bins!.Length);
            foreach (var bin in result.Bins!) Assert.AreEqual(Complex.One,bin);
            var inverse = FiniteSignal64.DirectDft(Enumerable.Repeat(Complex.One,n).ToArray(),inverse:true);
            Assert.IsTrue(inverse.Succeeded);
            for (int k=0;k<n;k++)
                Assert.IsTrue(Complex.Abs(inverse.Bins![k]-samples[k]) <= 1e-10);
        }
    }
    [TestMethod]
    public void RetainedNonfiniteAndComponentRefusalsAreNonpartial()
    {
        foreach (var pair in new[] {
            (new Complex(double.NaN,0),FiniteSignalStatus64.InvalidInput),
            (new Complex(0,double.PositiveInfinity),FiniteSignalStatus64.InvalidInput),
            (new Complex(1000001,0),FiniteSignalStatus64.OutsideQualifiedRange)})
        {
            var result=FiniteSignal64.DirectDft([pair.Item1]);
            Assert.AreEqual(pair.Item2,result.Status);
            Assert.IsNull(result.Bins);
        }
    }
    [TestMethod]
    public void CandidateRadixTwoWorkReference()
    {
        int[] lengths=[1,2,4,8,16,32];
        int[] expected=[0,1,4,12,32,80];
        for(int i=0;i<lengths.Length;i++)
        {
            int work=0;
            for(int width=2;width<=lengths[i];width*=2) work+=lengths[i]/2;
            Assert.AreEqual(expected[i],work);
        }
    }
}
