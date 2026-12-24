using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17EstimationInvariantVerifyTests
{
    [TestMethod] public void RobustScalePermutationAndMissingness()
    {
        var a = RobustStatistics64.Analyze([null,1,4,8,10,20], MissingObservationPolicy64.Skip);
        var b = RobustStatistics64.Analyze([60,12,null,30,3,24], MissingObservationPolicy64.Skip);
        Assert.AreEqual(8d,a.Median);
        Assert.AreEqual(4d,a.MedianAbsoluteDeviation);
        Assert.AreEqual(24d,b.Median);
        Assert.AreEqual(12d,b.MedianAbsoluteDeviation);
        Assert.AreEqual(6,b.ProvidedCount);
        Assert.AreEqual(5,b.IncludedCount);
        Assert.AreEqual(1,b.MissingCount);
        Assert.ThrowsExactly<ArgumentException>(() => RobustStatistics64.Analyze([60,12,null,30,3,24], MissingObservationPolicy64.Reject));
    }

    [TestMethod] public void BernoulliFactorizationAndZeroMass()
    {
        var a = LikelihoodStatistics64.EvaluateBernoulli(new(0.75d), [1,1]);
        var b = LikelihoodStatistics64.EvaluateBernoulli(new(0.75d), [0,1]);
        var joint = LikelihoodStatistics64.EvaluateBernoulli(new(0.75d), [1,1,0,1]);
        Assert.AreEqual(0.10546875d,joint.Likelihood,1e-14);
        Assert.AreEqual(a.LogLikelihood+b.LogLikelihood,joint.LogLikelihood,1e-14);
        var zero = LikelihoodStatistics64.EvaluateBernoulli(new(1d), [1,0]);
        Assert.IsTrue(zero.HasZeroMass);
        Assert.IsFalse(zero.Underflowed);
        Assert.AreEqual(double.NegativeInfinity,zero.LogLikelihood);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => LikelihoodStatistics64.EvaluateBernoulli(new(1d), [0,2]));
    }

    [TestMethod] public void NormalDensityScaleIdentity()
    {
        var a = LikelihoodStatistics64.EvaluateNormal(new(0d,1d,4097), [-1d,1d]);
        var b = LikelihoodStatistics64.EvaluateNormal(new(10d,2d,4097), [8d,12d]);
        Assert.AreEqual(0.05854983152431917d,a.Likelihood,1e-14);
        Assert.AreEqual(a.Likelihood/4d,b.Likelihood,1e-14);
        Assert.AreEqual(a.LogLikelihood-2d*global::System.Math.Log(2d),b.LogLikelihood,1e-14);
    }

    [TestMethod] public void IntervalWidthAndBudget()
    {
        var a = ConfidenceIntervalStatistics64.NormalMeanKnownVariance(0,2,4,0.95,4097,262144);
        var b = ConfidenceIntervalStatistics64.NormalMeanKnownVariance(0,2,16,0.95,4097,262144);
        Assert.AreEqual(-0.979981992270027d,b.Lower,1e-8);
        Assert.AreEqual(0.979981992270027d,b.Upper,1e-8);
        Assert.AreEqual(a.Upper-a.Lower,2d*(b.Upper-b.Lower),1e-8);
        Assert.ThrowsExactly<ArithmeticException>(() => ConfidenceIntervalStatistics64.NormalMeanKnownVariance(0,2,16,0.95,4097,1));
    }

    [TestMethod] public void UnequalIndependentSampleStandardErrors()
    {
        var a = ComparisonStatistics64.NormalMeansKnownVariance(9,4,6,12,4,9,4097);
        var b = ComparisonStatistics64.NormalMeansKnownVariance(4,9,12,6,9,4,4097);
        Assert.AreEqual(1d,a.ZStatistic,1e-12);
        Assert.AreEqual(-1d,b.ZStatistic,1e-12);
        Assert.AreEqual(0.31731050786291415d,a.TwoSidedPValue,1e-8);
        Assert.AreEqual(a.TwoSidedPValue,b.TwoSidedPValue,1e-12);
    }

    [TestMethod] public void PearsonIndependenceTransposeAndTail()
    {
        var a = PearsonStatistics64.Independence([[14,6,10],[6,14,10]],65536);
        var b = PearsonStatistics64.Independence([[14,6],[6,14],[10,10]],65536);
        Assert.AreEqual(6.4d,a.Statistic,1e-12);
        Assert.AreEqual(2,a.DegreesOfFreedom);
        Assert.AreEqual(0.04076220397836621d,a.AsymptoticPValue,1e-8);
        Assert.AreEqual(a.Statistic,b.Statistic,1e-12);
        Assert.AreEqual(a.DegreesOfFreedom,b.DegreesOfFreedom);
        Assert.AreEqual(a.AsymptoticPValue,b.AsymptoticPValue,1e-12);
    }

    [TestMethod] public void PearsonRefusesSparseExpectedCellsAndInsufficientBudget()
    {
        Assert.ThrowsExactly<ArgumentException>(() => PearsonStatistics64.Independence([[1,9],[9,81]],65536));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PearsonStatistics64.GoodnessOfFit([4,8,8],[4d,8d,8d],65536));
        Assert.ThrowsExactly<ArithmeticException>(() => PearsonStatistics64.Independence([[14,6,10],[6,14,10]],1));
    }
}
