using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17SignalReferenceVerifyTests
{
    [TestMethod]
    public void AlternatingComplexSequenceHasOnlyNyquistBin()
    {
        foreach(int n in new[]{2,4,8,16,32})
        {
            var a=new Complex(2,-3);
            var input=Enumerable.Range(0,n).Select(i=>i%2==0?a:-a).ToArray();
            foreach(bool inverse in new[]{false,true})
            {
                var result=FiniteRadix2Fft64.Transform(input,inverse);
                Assert.IsTrue(result.Succeeded);
                for(int k=0;k<n;k++)
                {
                    var expected=k==n/2?(inverse?a:n*a):Complex.Zero;
                    Assert.AreEqual(expected.Real,result.Bins![k].Real,1e-10);
                    Assert.AreEqual(expected.Imaginary,result.Bins![k].Imaginary,1e-10);
                }
            }
        }
    }

    [TestMethod]
    public void ConstantSpectrumHasOnlyDcForEveryLength()
    {
        for(int n=1;n<=32;n++)
        {
            var result=FiniteRawSpectrum64.Compute(Enumerable.Repeat(new Complex(2,-3),n).ToArray());
            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(13d*n*n,result.Bins![0],1e-10);
            for(int k=1;k<n;k++) Assert.AreEqual(0d,result.Bins![k],1e-10);
        }
    }

    [TestMethod]
    public void ConstantInputFirUsesExactIntegerPrefixSums()
    {
        for(int n=1;n<=32;n++)
        for(int m=1;m<=32;m++)
        {
            var x=Enumerable.Repeat(-2d,n).ToArray();
            var h=Enumerable.Range(1,m).Select(i=>(double)i).ToArray();
            var result=FiniteFir64.Filter(x,h);
            Assert.IsTrue(result.Succeeded);
            for(int i=0;i<n;i++)
            {
                int k=global::System.Math.Min(i+1,m);
                Assert.AreEqual((double)(-k*(k+1)),result.Samples![i]);
            }
        }
    }

    [TestMethod]
    public void AlternatingAutocorrelationHasExactSignedTriangularReference()
    {
        for(int n=1;n<=32;n++)
        {
            var x=Enumerable.Range(0,n).Select(i=>i%2==0?3d:-3d).ToArray();
            var result=FiniteRawAutocorrelation64.Compute(x);
            Assert.IsTrue(result.Succeeded);
            for(int lag=0;lag<n;lag++)
                Assert.AreEqual(9d*(n-lag)*(lag%2==0?1:-1),result.Lags![lag]);
        }
    }
}
