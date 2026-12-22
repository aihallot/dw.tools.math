using dw.quantities;
using Dw.Tools.Math.Temporal;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Statistics.Tests;

/// <summary>Prospective analytic RED references; not a production resampler or distance implementation.</summary>
[TestClass]
public sealed class M17IrregularSeriesRedContractTests
{
    private static TemporalInstant Point(long n, long d = 1) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(n, d));

    [TestMethod]
    public void R01_ExactMatchesPreserveZeroAndMissing()
    {
        int[] source = [0, 2];
        int[] targets = [-1, 0, 1, 2, 3];
        int[] values = [0, 6];
        int?[] expected = [null, 0, null, 6, null];
        int?[] actual = targets.Select(t =>
        {
            int index = Array.IndexOf(source, t);
            return index < 0 ? (int?)null : values[index];
        }).ToArray();
        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void R02_RationalLinearBracketReferences()
    {
        // The analytic line through (0,0) and (2,6) is y=3t.
        decimal[] targets = [0.5m, 1m, 1.5m];
        CollectionAssert.AreEqual(new decimal[] { 1.5m, 3m, 4.5m },
            targets.Select(t => 3m * t).ToArray());
        Assert.IsTrue(Point(2).CompareTo(Point(1)) > 0);
    }

    [TestMethod]
    public void R03_PiecewiseLinearBracketReferences()
    {
        // Independent analytic lines; coefficients and targets are evaluated per row.
        decimal[] targets = [0.5m, 1m, 2m];
        decimal[] intercepts = [4m, 11m, 11m];
        decimal[] slopes = [4m, -3m, -3m];
        decimal[] expected = [6m, 8m, 5m];
        var actual = targets.Select((t, i) => intercepts[i] + slopes[i] * t).ToArray();
        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void R04_ExactRationalAlignmentDoesNotQuantize()
    {
        Assert.AreEqual(0, Point(1, 3).CompareTo(Point(2, 6)));
        Assert.IsTrue(Point(999999999, 1000000000).CompareTo(Point(1)) < 0);
    }

    [TestMethod]
    public void R07_ExactEpochTranslationPreservesFraction()
    {
        var original = Point(1, 3).DifferenceFrom(Point(0));
        var translated = Point(3000000001, 3).DifferenceFrom(Point(1000000000));
        Assert.AreEqual(original.Seconds, translated.Seconds);
    }

    [TestMethod]
    public void D01_IndependentThreeFourFiveDistanceReference()
    {
        // Residual vector (-3,4,0), independently known 3-4-5 triangle.
        int[] a = [1, 4, 0];
        int[] b = [4, 0, 0];
        int[] residual = a.Zip(b, (x, y) => x - y).ToArray();
        Assert.AreEqual(7, residual.Sum(x => System.Math.Abs(x)));
        Assert.AreEqual(25, residual.Sum(x => x * x));
        Assert.AreEqual(5d, System.Math.Sqrt(residual.Sum(x => x * x)));
        int[] reversed = b.Zip(a, (x, y) => x - y).ToArray();
        Assert.AreEqual(25, reversed.Sum(x => x * x));
        Assert.AreEqual(7, reversed.Sum(x => System.Math.Abs(x)));
        Assert.AreEqual(0, a.Zip(a, (x, y) => x - y).Sum(x => x * x));
    }

    [TestMethod]
    public void D02_UnnormalizedDistanceReference()
    {
        // The independent two-point residual is (3,4), not divided by count.
        int[] residual = [3, 4];
        double l1 = residual.Sum(x => System.Math.Abs(x));
        double l2 = System.Math.Sqrt(residual.Sum(x => x * x));
        Assert.AreEqual(7d, l1);
        Assert.AreEqual(5d, l2);
        Assert.AreNotEqual(3.5d, l1);
        Assert.AreNotEqual(System.Math.Sqrt(12.5d), l2);
    }

    [TestMethod]
    public void D03_EqualValuesCannotProveTimestampAlignment()
    {
        Assert.IsTrue(Point(2).CompareTo(Point(3)) < 0);
        Assert.AreEqual(0, Point(1, 3).CompareTo(Point(2, 6)));
    }
}
