using System;
using System.Linq;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17EstimationObservationTests
{
    [TestMethod]
    public void ObserveCompiledStatisticsRoster()
    {
        var types = typeof(QuantileStatistics64).Assembly.GetExportedTypes();
        Assert.AreEqual(44, types.Length);
        CollectionAssert.Contains(types, typeof(RegressionStatistics64));
        CollectionAssert.Contains(types, typeof(RegressionFitResult64));
        CollectionAssert.Contains(types, typeof(LogisticRegressionFitResult64));
        CollectionAssert.Contains(types, typeof(ResamplingStatistics64));
        CollectionAssert.Contains(types, typeof(ResamplingIndexBatch64));
        CollectionAssert.Contains(types, typeof(ComparisonStatistics64));
        CollectionAssert.Contains(types, typeof(NormalMeanComparisonResult64));
        CollectionAssert.Contains(types, typeof(PearsonStatistics64));
        CollectionAssert.Contains(types, typeof(PearsonTestResult64));
        CollectionAssert.Contains(types, typeof(ConfidenceIntervalStatistics64));
        CollectionAssert.Contains(types, typeof(NormalMeanConfidenceInterval64));
        CollectionAssert.Contains(types, typeof(LikelihoodStatistics64));
        CollectionAssert.Contains(types, typeof(LikelihoodResult64));
        CollectionAssert.Contains(types, typeof(RobustStatistics64));
        CollectionAssert.Contains(types, typeof(RobustDescriptiveResult64));
        foreach (var type in new[] { typeof(DescriptiveStatistics64), typeof(QuantileStatistics64),
            typeof(CorrelationStatistics64), typeof(FrequencyWeightedStatistics64), typeof(StreamingMoments64),
            typeof(BernoulliDistribution64), typeof(NormalDistribution64), typeof(GammaDistribution64) })
            CollectionAssert.Contains(types, type);
        foreach (var type in types.OrderBy(t => t.FullName, StringComparer.Ordinal))
            Console.WriteLine(type.FullName);
    }

    [TestMethod]
    public void ExistingMedianConventionIsExplicit()
    {
        Assert.AreEqual(2d, QuantileStatistics64.Evaluate(new[] { 1d, 2d, 9d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(5d, QuantileStatistics64.Evaluate(new[] { 1d, 3d, 7d, 9d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(3d, QuantileStatistics64.Evaluate(new[] { 1d, 3d, 7d, 9d }, 0.5d, QuantileConvention64.NearestRank));
    }

    [TestMethod]
    public void ExistingQuantileRefusesEmptyAndNonfinite()
    {
        Assert.ThrowsExactly<ArgumentException>(() => QuantileStatistics64.Evaluate(Array.Empty<double>(), 0.5d, QuantileConvention64.Type7));
        Assert.ThrowsExactly<ArithmeticException>(() => QuantileStatistics64.Evaluate(new[] { 1d, double.NaN }, 0.5d, QuantileConvention64.Type7));
        Assert.ThrowsExactly<ArithmeticException>(() => QuantileStatistics64.Evaluate(new[] { double.PositiveInfinity }, 0.5d, QuantileConvention64.Type7));
    }

    [TestMethod]
    public void ExistingDescriptiveSingletonAndConstant()
    {
        var singleton = DescriptiveStatistics64.Analyze(new[] { 7d });
        Assert.AreEqual(7d, singleton.Mean);
        Assert.IsNull(singleton.SampleVariance);
        Assert.AreEqual(0d, singleton.PopulationVariance);
        Assert.AreEqual(0d, DescriptiveStatistics64.Analyze(new[] { 4d, 4d, 4d }).PopulationVariance);
    }

    [TestMethod]
    public void ExistingMissingPolicyDistinguishesNullAndNaN()
    {
        var observations = new[] { new FrequencyWeightedObservation64(2d, 1),
            new FrequencyWeightedObservation64(null, 1), new FrequencyWeightedObservation64(4d, 1) };
        Assert.ThrowsExactly<ArgumentException>(() => FrequencyWeightedStatistics64.Analyze(observations));
        var skipped = FrequencyWeightedStatistics64.Analyze(observations, MissingObservationPolicy64.Skip);
        Assert.AreEqual(1, skipped.MissingCount);
        Assert.AreEqual(2, skipped.EffectiveCount);
        Assert.AreEqual(3d, skipped.Mean);
        Assert.ThrowsExactly<ArithmeticException>(() => FrequencyWeightedStatistics64.Analyze(
            new[] { new FrequencyWeightedObservation64(double.NaN, 1) }, MissingObservationPolicy64.Skip));
    }

    [TestMethod]
    public void ExistingBernoulliMassSupportsReferenceButIsNotLikelihood()
    {
        var distribution = new BernoulliDistribution64(0.5d);
        Assert.AreEqual(0.5d, distribution.ProbabilityMass(0));
        Assert.AreEqual(0.5d, distribution.ProbabilityMass(1));
        Assert.AreEqual(0d, distribution.ProbabilityMass(2));
        Assert.AreEqual(0d, new BernoulliDistribution64(0d).ProbabilityMass(1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BernoulliDistribution64(-0.1d));
    }
}
