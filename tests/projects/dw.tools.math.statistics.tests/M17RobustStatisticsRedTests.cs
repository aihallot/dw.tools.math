using System;
using System.Linq;
using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17RobustStatisticsRedTests
{
    [TestMethod]
    public void LiteralMedianAndDeviationVectorsUseExistingType7Kernel()
    {
        Assert.AreEqual(2d, QuantileStatistics64.Evaluate(new[] { 1d, 2d, 9d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(1d, QuantileStatistics64.Evaluate(new[] { 1d, 0d, 7d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(5d, QuantileStatistics64.Evaluate(new[] { 1d, 3d, 7d, 9d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(3d, QuantileStatistics64.Evaluate(new[] { 4d, 2d, 2d, 4d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(-3d, QuantileStatistics64.Evaluate(new[] { -9d, -3d, -3d, 1d, 7d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(4d, QuantileStatistics64.Evaluate(new[] { 6d, 0d, 0d, 4d, 10d }, 0.5d, QuantileConvention64.Type7));
    }

    [TestMethod]
    public void LiteralDegenerateDeviationVectorsHaveZeroQuantile()
    {
        Assert.AreEqual(0d, QuantileStatistics64.Evaluate(new[] { 0d, 0d, 0d }, 0.5d, QuantileConvention64.Type7));
        Assert.AreEqual(0d, QuantileStatistics64.Evaluate(new[] { 0d }, 0.5d, QuantileConvention64.Type7));
    }

    [TestMethod]
    public void ExistingDefaultQuantileBudgetAndOverflowBoundary()
    {
        Assert.AreEqual(2d, QuantileStatistics64.Evaluate(Enumerable.Repeat(2d, 4096), 0.5d, QuantileConvention64.Type7));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => QuantileStatistics64.Evaluate(
            Enumerable.Repeat(2d, 4097), 0.5d, QuantileConvention64.Type7));
        Assert.ThrowsExactly<ArithmeticException>(() => QuantileStatistics64.Evaluate(
            new[] { -double.MaxValue, double.MaxValue }, 0.5d, QuantileConvention64.Type7));
    }

    [TestMethod]
    public void ExistingExplicitMissingPolicyRefusesAllMissingAndInvalidPolicy()
    {
        var missing = new[] { new FrequencyWeightedObservation64(null, 1) };
        Assert.ThrowsExactly<ArgumentException>(() => FrequencyWeightedStatistics64.Analyze(missing, MissingObservationPolicy64.Skip));
        Assert.ThrowsExactly<ArgumentException>(() => FrequencyWeightedStatistics64.Analyze(missing, MissingObservationPolicy64.Reject));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FrequencyWeightedStatistics64.Analyze(missing, (MissingObservationPolicy64)99));
    }

    [TestMethod]
    public void ExistingMissingSourceBudgetIncludesSkippedRows()
    {
        var input = Enumerable.Repeat(new FrequencyWeightedObservation64(null, 1), 4095)
            .Append(new FrequencyWeightedObservation64(2d, 1));
        var result = FrequencyWeightedStatistics64.Analyze(input, MissingObservationPolicy64.Skip);
        Assert.AreEqual(4096, result.ProvidedCount);
        Assert.AreEqual(1, result.IncludedCount);
        Assert.AreEqual(4095, result.MissingCount);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FrequencyWeightedStatistics64.Analyze(
            input.Append(new FrequencyWeightedObservation64(null, 1)), MissingObservationPolicy64.Skip));
    }
}
