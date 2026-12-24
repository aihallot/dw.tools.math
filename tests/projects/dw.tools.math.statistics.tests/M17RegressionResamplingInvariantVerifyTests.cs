using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17RegressionResamplingInvariantVerifyTests
{
    private const double Rank = 1e-12;
    private const double Score = 1e-10;

    private static void Coefficients(double[] expected, RegressionFitResult64 actual)
    {
        Assert.AreEqual(expected.Length, actual.Coefficients.Length);
        for (int i=0;i<expected.Length;i++) Assert.AreEqual(expected[i],actual.Coefficients[i],1e-9);
    }

    [TestMethod] public void RowReversalAndPredictorReorderingPreserveFit()
    {
        var fit=RegressionStatistics64.FitMultiple(new double[,]{{0,0},{1,0},{0,1},{1,1}},[3,4,-3,2],true,Rank);
        var reordered=RegressionStatistics64.FitMultiple(new double[,]{{1,1},{1,0},{0,1},{0,0}},[2,-3,4,3],true,Rank);
        Coefficients([2,-4,3],reordered);
        Assert.AreEqual(fit.Coefficients[0],reordered.Coefficients[0],1e-9);
        Assert.AreEqual(fit.Coefficients[1],reordered.Coefficients[2],1e-9);
        Assert.AreEqual(fit.Coefficients[2],reordered.Coefficients[1],1e-9);
        Assert.AreEqual(4d,reordered.ResidualSumOfSquares,1e-9);
    }

    [TestMethod] public void AffineResponseTransformScalesResidualEnergy()
    {
        double[,] design={{0,0},{1,0},{0,1},{1,1}};
        double[] response=[3,4,-3,2];
        var fit=RegressionStatistics64.FitMultiple(design,response,true,Rank);
        var transformed=RegressionStatistics64.FitMultiple(design,response.Select(y=>5-2*y).ToArray(),true,Rank);
        Coefficients([1,-6,8],transformed);
        Assert.AreEqual(5-2*fit.Coefficients[0],transformed.Coefficients[0],1e-9);
        Assert.AreEqual(-2*fit.Coefficients[1],transformed.Coefficients[1],1e-9);
        Assert.AreEqual(-2*fit.Coefficients[2],transformed.Coefficients[2],1e-9);
        Assert.AreEqual(4*fit.ResidualSumOfSquares,transformed.ResidualSumOfSquares,1e-9);
        Assert.AreEqual(16d,transformed.ResidualSumOfSquares,1e-9);
    }

    [TestMethod] public void CubicTranslationUsesBinomialChangeOfBasis()
    {
        double[] y=[-6,-2,7,-2,18];
        var original=RegressionStatistics64.FitPolynomial([-2,-1,0,1,2],y,3,Rank);
        var shifted=RegressionStatistics64.FitPolynomial([-1,0,1,2,3],y,3,Rank);
        // z=x+1; 1-2(z-1)+(z-1)^2+2(z-1)^3 = 2+2z-5z^2+2z^3.
        Coefficients([2,2,-5,2],shifted);
        Assert.AreEqual(original.ResidualSumOfSquares,shifted.ResidualSumOfSquares,1e-9);
        Assert.AreEqual(70d,shifted.ResidualSumOfSquares,1e-9);
    }

    [TestMethod] public void LogisticComplementAndRowReversalPreserveLikelihood()
    {
        double[,] x={{-1},{-1},{-1},{-1},{0},{0},{0},{0},{1},{1},{1},{1}};
        int[] y=[0,0,0,1,0,0,1,1,0,1,1,1];
        var fit=RegressionStatistics64.FitLogistic(x,y,true,Rank,Score,64);
        var reversed=new double[12,1];
        for(int i=0;i<12;i++) reversed[i,0]=x[11-i,0];
        var complement=RegressionStatistics64.FitLogistic(reversed,y.Reverse().Select(v=>1-v).ToArray(),true,Rank,Score,64);
        Assert.AreEqual(-fit.Coefficients[0],complement.Coefficients[0],1e-8);
        Assert.AreEqual(-fit.Coefficients[1],complement.Coefficients[1],1e-8);
        Assert.AreEqual(-global::System.Math.Log(3),complement.Coefficients[1],1e-8);
        Assert.AreEqual(fit.LogLikelihood,complement.LogLikelihood,1e-10);
        Assert.IsTrue(complement.ScoreInfinityNorm<=Score);
    }

    [TestMethod] public void HomogeneousOutcomesAndExhaustedIterationLeaveInputsUntouched()
    {
        double[,] design={{0},{0},{1},{1},{1},{1},{0},{0}};
        int[] mixed=[0,0,0,1,1,1,0,1];
        double[] expectedX=[0,0,1,1,1,1,0,0];
        foreach(int outcome in new[]{0,1})
        {
            var homogeneous=Enumerable.Repeat(outcome,8).ToArray();
            Assert.ThrowsExactly<ArithmeticException>(()=>RegressionStatistics64.FitLogistic(design,homogeneous,true,Rank,Score,64));
            CollectionAssert.AreEqual(Enumerable.Repeat(outcome,8).ToArray(),homogeneous);
        }
        Assert.ThrowsExactly<ArithmeticException>(()=>RegressionStatistics64.FitLogistic(design,mixed,true,Rank,Score,1));
        CollectionAssert.AreEqual(new[]{0,0,0,1,1,1,0,1},mixed);
        CollectionAssert.AreEqual(expectedX,Enumerable.Range(0,8).Select(i=>design[i,0]).ToArray());
    }

    [TestMethod] public void LastCounterRejectionCannotWrapAndCheckpointRemainsReusable()
    {
        // seed=gamma and next counter=2^64-1 gives a zero raw word modulo 2^64.
        // Bound three rejects zero; bound two accepts it. Only one word remains.
        const string wire="splitmix64/v1|9e3779b97f4a7c15|fffffffffffffffe";
        var start=SplitMix64PositionCodec.Parse(wire);
        Assert.ThrowsExactly<InvalidOperationException>(()=>ResamplingStatistics64.BootstrapIndices(3,1,1,start,2));
        Assert.AreEqual(wire,SplitMix64PositionCodec.Format(start));
        var accepted=ResamplingStatistics64.BootstrapIndices(2,1,1,start,2);
        Assert.AreEqual(0,accepted.At(0,0));
        Assert.AreEqual(1,accepted.RawDrawCount);
        Assert.AreEqual("splitmix64/v1|9e3779b97f4a7c15|ffffffffffffffff",SplitMix64PositionCodec.Format(accepted.End));
        Assert.ThrowsExactly<InvalidOperationException>(()=>ResamplingStatistics64.BootstrapIndices(2,1,1,accepted.End,1));
    }

    [TestMethod] public void PortableCrossOperationReplayMatchesFrozenBinaryChoices()
    {
        var start=SplitMix64PositionCodec.Parse("splitmix64/v1|0000000000000000|0000000000000000");
        var first=ResamplingStatistics64.BootstrapIndices(2,1,1,start,1);
        Assert.AreEqual(1,first.At(0,0));
        var wire=SplitMix64PositionCodec.Format(first.End);
        Assert.AreEqual("splitmix64/v1|0000000000000000|0000000000000001",wire);
        var checkpoint=SplitMix64PositionCodec.Parse(wire);
        var perm=ResamplingStatistics64.PermutationIndices(2,1,checkpoint,1);
        CollectionAssert.AreEqual(new[]{1,0},perm.Indices.ToArray());
        var second=ResamplingStatistics64.BootstrapIndices(2,1,1,checkpoint,1);
        Assert.AreEqual(0,second.At(0,0));
        Assert.AreEqual(second.End,perm.End);
        Assert.AreEqual(1,perm.RawDrawCount);
        Assert.AreEqual("splitmix64/v1|0000000000000000|0000000000000002",SplitMix64PositionCodec.Format(perm.End));
    }
}
