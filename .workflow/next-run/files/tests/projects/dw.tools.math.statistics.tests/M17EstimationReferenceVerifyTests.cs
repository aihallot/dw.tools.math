using System;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace Dw.Tools.Math.Statistics.Tests;
[TestClass]
public sealed class M17EstimationReferenceVerifyTests
{
    [TestMethod] public void RobustTranslationAndReflection()
    {
        var a=RobustStatistics64.Analyze([1,4,8,10,20],MissingObservationPolicy64.Reject);
        var b=RobustStatistics64.Analyze([30,42,44,48,51],MissingObservationPolicy64.Reject);
        Assert.AreEqual(8d,a.Median);Assert.AreEqual(4d,a.MedianAbsoluteDeviation);
        Assert.AreEqual(44d,b.Median);Assert.AreEqual(4d,b.MedianAbsoluteDeviation);
    }
    [TestMethod] public void BernoulliOrderedJointMass()
    {
        var a=LikelihoodStatistics64.EvaluateBernoulli(new(0.25d),[1,0,0,1]);
        var b=LikelihoodStatistics64.EvaluateBernoulli(new(0.25d),[0,1,1,0]);
        Assert.AreEqual(0.03515625d,a.Likelihood,1e-14);
        Assert.AreEqual(a.LogLikelihood,b.LogLikelihood,1e-14);
    }
    [TestMethod] public void NormalJointDensityAtMean()
    {
        var a=LikelihoodStatistics64.EvaluateNormal(new(3d,2d,4097),[3d,3d]);
        Assert.AreEqual(0.039788735772973836d,a.Likelihood,1e-14);
    }
    [TestMethod] public void ConfidenceIntervalTranslation()
    {
        var a=ConfidenceIntervalStatistics64.NormalMeanKnownVariance(20,4,16,0.95,4097,262144);
        Assert.AreEqual(18.040036015459947d,a.Lower,1e-8);
        Assert.AreEqual(21.959963984540053d,a.Upper,1e-8);
    }
    [TestMethod] public void IndependentMeansAndPearsonTwoDegrees()
    {
        var a=ComparisonStatistics64.NormalMeansKnownVariance(3,1,2,2,8,8,4097);
        Assert.AreEqual(2d,a.ZStatistic,1e-12);
        Assert.AreEqual(0.0455002638963584d,a.TwoSidedPValue,1e-8);
        var b=PearsonStatistics64.GoodnessOfFit([14,6,10],[10d,10d,10d],65536);
        Assert.AreEqual(3.2d,b.Statistic,1e-12);
        Assert.AreEqual(2,b.DegreesOfFreedom);
        Assert.AreEqual(0.20189651799465538d,b.AsymptoticPValue,1e-8);
    }
}
