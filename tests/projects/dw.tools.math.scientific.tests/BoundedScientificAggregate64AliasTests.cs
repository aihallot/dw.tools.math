using System.Numerics;
using System.Text.Json;
using Dw.Tools.Math.Scientific;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class BoundedScientificAggregate64AliasTests
{
    private static M6W02C03Request64 Good() =>
        new([0d, 0d], [3d, 4d], [1d, 0d],
            [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero],
            [1d, 2d], [1d, 1d], [1d, 3d, 6d], 1d, 2);

    private static M6W02C03BoundaryRequest64 Boundary() =>
        new(Good(), [0d, 1d, 2d], M6W02C03UnitPolicy64.CallerManagesIndependentUnits,
            FiniteSignalSamplingPolicy64.CallerAcceptsDiscreteSamples,
            FiniteSignalConvolutionPolicy64.LinearZeroExtended);

    private static void Same<T>(T legacy, T alias) =>
        Assert.AreEqual(JsonSerializer.Serialize(legacy), JsonSerializer.Serialize(alias));

    [TestMethod]
    public void AggregatePreservesAllSevenResults()
    {
        var request = Good();
        var actual = BoundedScientificAggregate64.Evaluate(request: request);
        Same(M6W02C03Contract.Evaluate(request), actual);
        Assert.IsTrue(actual.Succeeded);
        Assert.AreEqual(5d, actual.Norm!.Scalar!.Value);
        Assert.AreEqual(5d, actual.Distance!.Scalar!.Value);
        CollectionAssert.AreEqual(new double[] { 3d, 0d }, actual.Projection!.Coordinates);
        CollectionAssert.AreEqual(new Complex[] { Complex.One, Complex.One, Complex.One, Complex.One }, actual.Dft!.Bins);
        CollectionAssert.AreEqual(new double[] { 1d, 3d, 2d }, actual.LinearConvolution!.Samples);
        CollectionAssert.AreEqual(new double[] { 2d, 3d }, actual.Differences!.Samples);
        CollectionAssert.AreEqual(new double[] { 2d, 4.5d }, actual.MovingAverage!.Samples);
        Assert.AreEqual(M6W02C03Contract.RuleId, actual.RuleId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    [TestMethod]
    public void AggregatePreservesRefusalsAndCancellation()
    {
        var token = new CancellationToken(true);
        var bad = Good() with { GeometryEnd = null };
        foreach (var request in new M6W02C03Request64?[] { null, bad })
        {
            var actual = BoundedScientificAggregate64.Evaluate(request);
            Same(M6W02C03Contract.Evaluate(request), actual);
            Assert.IsFalse(actual.Succeeded);
            Assert.IsNull(actual.Norm);
            Assert.IsNull(actual.MovingAverage);
        }
        var cancelled = BoundedScientificAggregate64.Evaluate(null, token);
        Same(M6W02C03Contract.Evaluate(null, token), cancelled);
        Assert.AreEqual(M6W02C03Status64.Cancelled, cancelled.Status);
    }

    [TestMethod]
    public void BoundaryAggregatePreservesAllSevenAudits()
    {
        var request = Boundary();
        var actual = BoundedScientificBoundaryAggregate64.Evaluate(request: request);
        Same(M6W02C03BoundaryAggregate64.Evaluate(request), actual);
        Assert.IsTrue(actual.Succeeded);
        Assert.AreEqual(5d, actual.Norm!.Outcome!.Scalar!.Value);
        Assert.AreEqual(5d, actual.Distance!.Outcome!.Scalar!.Value);
        CollectionAssert.AreEqual(new double[] { 3d, 0d }, actual.Projection!.Outcome!.Coordinates);
        CollectionAssert.AreEqual(new Complex[] { Complex.One, Complex.One, Complex.One, Complex.One }, actual.Dft!.Transform!.Bins);
        CollectionAssert.AreEqual(new double[] { 1d, 3d, 2d }, actual.LinearConvolution!.Convolution!.Samples);
        CollectionAssert.AreEqual(new double[] { 2d, 3d }, actual.Differences!.Outcome!.Samples);
        CollectionAssert.AreEqual(new double[] { 2d, 4.5d }, actual.MovingAverage!.Outcome!.Samples);
        Assert.AreEqual(M6W02C03BoundaryAggregate64.RuleId, actual.RuleId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    [TestMethod]
    public void BoundaryAggregatePreservesRefusalsAndCancellation()
    {
        var bad = Boundary() with { UnitPolicy = M6W02C03UnitPolicy64.Unspecified };
        var actual = BoundedScientificBoundaryAggregate64.Evaluate(bad);
        Same(M6W02C03BoundaryAggregate64.Evaluate(bad), actual);
        Assert.AreEqual(M6W02C03BoundaryStatus64.UnitPolicyRequired, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.Norm);
        Assert.IsNull(actual.MovingAverage);
        Same(M6W02C03BoundaryAggregate64.Evaluate(null), BoundedScientificBoundaryAggregate64.Evaluate(null));
        var token = new CancellationToken(true);
        var cancelled = BoundedScientificBoundaryAggregate64.Evaluate(null, token);
        Same(M6W02C03BoundaryAggregate64.Evaluate(null, token), cancelled);
        Assert.AreEqual(M6W02C03BoundaryStatus64.Cancelled, cancelled.Status);
    }
}
