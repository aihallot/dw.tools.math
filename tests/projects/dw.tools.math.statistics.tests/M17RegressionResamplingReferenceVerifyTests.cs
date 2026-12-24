using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17RegressionResamplingReferenceVerifyTests
{
    private const double Rank = 1e-12;
    private const double Score = 1e-12;
    private static double Log(double value) => global::System.Math.Log(value);

    // Independent analytic construction: literal coefficients plus an integer residual
    // orthogonal to each design column. No production factorization in the oracle.
    private static void FitReference(double[,] design, double[] response, double[] expected,
        double[] residual, RegressionFitResult64 actual)
    {
        Assert.AreEqual(response.Length, actual.ObservationCount);
        Assert.AreEqual(expected.Length, actual.Coefficients.Length);
        for (int j=0;j<expected.Length;j++)
        {
            Assert.AreEqual(expected[j], actual.Coefficients[j], 1e-10);
            Assert.AreEqual(0d, Enumerable.Range(0,response.Length).Sum(i=>design[i,j]*residual[i]));
        }
        double sse=0d;
        for (int i=0;i<response.Length;i++)
        {
            double prediction=Enumerable.Range(0,expected.Length).Sum(j=>design[i,j]*expected[j]);
            Assert.AreEqual(response[i],prediction+residual[i]);
            double observed=response[i]-Enumerable.Range(0,expected.Length).Sum(j=>design[i,j]*actual.Coefficients[j]);
            Assert.AreEqual(residual[i],observed,1e-10);
            sse+=residual[i]*residual[i];
        }
        Assert.AreEqual(sse,actual.ResidualSumOfSquares,1e-10);
    }

    [TestMethod] public void NonorthogonalMultipleWithExactNonzeroResidual()
    {
        double[,] design={{1,0,0},{1,1,0},{1,0,1},{1,1,1}};
        double[] y=[3,4,-3,2];
        var fit=RegressionStatistics64.FitMultiple(new double[,]{{0,0},{1,0},{0,1},{1,1}},y,true,Rank);
        FitReference(design,y,[2,3,-4],[1,-1,-1,1],fit);
        Assert.AreEqual(4d,fit.ResidualSumOfSquares,1e-10);
    }

    [TestMethod] public void InterceptFreeNonorthogonalReference()
    {
        double[,] design={{1,1},{1,2},{2,1}};
        double[] y=[4,-1,2];
        FitReference(design,y,[2,-1],[3,-1,-1],RegressionStatistics64.FitMultiple(design,y,false,Rank));
    }

    [TestMethod] public void CubicFourthDifferenceResidualReference()
    {
        double[,] design={{1,-2,4,-8},{1,-1,1,-1},{1,0,0,0},{1,1,1,1},{1,2,4,8}};
        double[] y=[-6,-2,7,-2,18];
        var fit=RegressionStatistics64.FitPolynomial([-2,-1,0,1,2],y,3,Rank);
        FitReference(design,y,[1,-2,1,2],[1,-4,6,-4,1],fit);
        Assert.AreEqual(70d,fit.ResidualSumOfSquares,1e-10);
    }

    private static void LogisticReference(double[,] predictors,int[] response,bool intercept,
        double[] expected,double expectedLogLikelihood)
    {
        var result=RegressionStatistics64.FitLogistic(predictors,response,intercept,Rank,Score,64);
        Assert.AreEqual(response.Length,result.ObservationCount);
        Assert.AreEqual(expected.Length,result.Coefficients.Length);
        for(int j=0;j<expected.Length;j++) Assert.AreEqual(expected[j],result.Coefficients[j],1e-8);
        Assert.AreEqual(expectedLogLikelihood,result.LogLikelihood,1e-10);
        Assert.IsTrue(result.ScoreInfinityNorm<=Score);
        var independentScore=new double[expected.Length];
        double independentLogLikelihood=0d;
        for(int i=0;i<response.Length;i++)
        {
            double eta=intercept?result.Coefficients[0]:0d;
            for(int j=0;j<predictors.GetLength(1);j++)eta+=predictors[i,j]*result.Coefficients[j+(intercept?1:0)];
            // Only small analytic fixtures: direct sigmoid and observed log probability.
            double prob=1d/(1d+global::System.Math.Exp(-eta));
            double error=response[i]-prob;
            if(intercept)independentScore[0]+=error;
            for(int j=0;j<predictors.GetLength(1);j++) independentScore[j+(intercept?1:0)]+=predictors[i,j]*error;
            independentLogLikelihood+=Log(response[i]==1?prob:1d-prob);
        }
        Assert.AreEqual(expectedLogLikelihood,independentLogLikelihood,1e-10);
        Assert.IsTrue(independentScore.All(s=>global::System.Math.Abs(s)<=1e-11));
    }

    [TestMethod] public void DistinctThreeGroupSymmetricLogisticReference()
    {
        double[,] x={{-1},{-1},{-1},{-1},{0},{0},{0},{0},{1},{1},{1},{1}};
        int[] y=[0,0,0,1,0,0,1,1,0,1,1,1];
        LogisticReference(x,y,true,[0,Log(3)],2*Log(0.25)+6*Log(0.75)+4*Log(0.5));
    }

    [TestMethod] public void TwoPredictorLogisticSixteenRowSaturatedOddsReference()
    {
        // Four groups: empirical success probabilities 1/4, 1/2, 1/2, 3/4.
        double[,] x={{0,0},{0,0},{0,0},{0,0},{1,0},{1,0},{1,0},{1,0},
            {0,1},{0,1},{0,1},{0,1},{1,1},{1,1},{1,1},{1,1}};
        int[] y=[0,0,0,1,0,0,1,1,0,0,1,1,0,1,1,1];
        LogisticReference(x,y,true,[-Log(3),Log(3),Log(3)],2*Log(0.25)+6*Log(0.75)+8*Log(0.5));
    }

    [TestMethod] public void ScaledInterceptFreeLogisticReference()
    {
        LogisticReference(new double[,]{{2},{2},{2},{2}},[0,1,1,1],false,
            [Log(3)/2],Log(0.25)+3*Log(0.75));
    }

    [TestMethod] public void PublishedFiveResiduesAndPairedIndexMapping()
    {
        var start=new SplitMix64Position("splitmix64/v1",0,0);
        // Retained M9W01C01 frozen bound-three vector, not generated by the product oracle.
        int[] expected=[1,0,1,1,1];
        var batch=ResamplingStatistics64.BootstrapIndices(3,5,1,start,5);
        CollectionAssert.AreEqual(expected,batch.Indices.ToArray());
        string[] labels=["a","b","c"];
        int[] values=[10,20,30];
        CollectionAssert.AreEqual(new[]{"b","a","b","b","b"},batch.Indices.Select(i=>labels[i]).ToArray());
        CollectionAssert.AreEqual(new[]{20,10,20,20,20},batch.Indices.Select(i=>values[i]).ToArray());
        Assert.AreEqual(new SplitMix64Position("splitmix64/v1",0,5),batch.End);
        Assert.AreEqual(5,batch.RawDrawCount);
    }

    [TestMethod] public void NonzeroCheckpointWithPublishedFourthRawWord()
    {
        // M9W01C01 retained fourth word f88bb8a8724c81ec; modulo five is four.
        var start=new SplitMix64Position("splitmix64/v1",0,3);
        var batch=ResamplingStatistics64.BootstrapIndices(5,1,1,start,1);
        Assert.AreEqual(4,batch.At(0,0));
        Assert.AreEqual(1,batch.RawDrawCount);
        Assert.AreEqual(new SplitMix64Position("splitmix64/v1",0,4),batch.End);
    }

    [TestMethod] public void TwoSingletonChoicePermutationsHaveFrozenReplicateOrder()
    {
        // First seed-zero raw word is odd, second even; descending i=1 swaps with 1 then 0.
        var batch=ResamplingStatistics64.PermutationIndices(2,2,new("splitmix64/v1",0,0),2);
        CollectionAssert.AreEqual(new[]{0,1,1,0},batch.Indices.ToArray());
        Assert.AreEqual(2,batch.RawDrawCount);
        Assert.AreEqual(new SplitMix64Position("splitmix64/v1",0,2),batch.End);
        Assert.AreEqual(1,batch.At(1,0));
        Assert.AreEqual(0,batch.At(1,1));
    }
}
