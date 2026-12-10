using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14InstantIntervalTests
{
    private static TemporalInstant Point(int numerator, int denominator = 1) =>
        new("uniform-unix-seconds-v1", new ExactRational(numerator, denominator));

    private static InstantInterval Range(int start, int end) => new(Point(start), Point(end));

    private static void Check(IReadOnlyList<InstantInterval> actual, params InstantInterval[] expected)
    {
        Assert.AreEqual(expected.Length, actual.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.AreEqual(expected[i], actual[i]);
            Assert.IsFalse(actual[i].IsEmpty);
            if (i > 0)
                Assert.IsTrue(actual[i - 1].End.CompareTo(actual[i].Start) < 0);
        }
    }

    [TestMethod]
    public void OverlapProducesExactIntersectionUnionAndDifference()
    {
        var a = Range(0, 3);
        var b = Range(1, 4);
        Check(a.Intersect(b), Range(1, 3));
        Check(b.Intersect(a), Range(1, 3));
        Check(a.Union(b), Range(0, 4));
        Check(b.Union(a), Range(0, 4));
        Check(a.Difference(b), Range(0, 1));
        Check(b.Difference(a), Range(3, 4));
        Check(Range(0, 4).Union(Range(1, 3)), Range(0, 4));
        Console.WriteLine("MATH-RS804-OVERLAP|R01-R03=PASS");
    }

    [TestMethod]
    public void SplitDisjointAndTouchingResultsAreCanonical()
    {
        Check(Range(0, 4).Difference(Range(1, 3)), Range(0, 1), Range(3, 4));
        Check(Range(0, 1).Union(Range(2, 3)), Range(0, 1), Range(2, 3));
        Check(Range(2, 3).Union(Range(0, 1)), Range(0, 1), Range(2, 3));
        Check(Range(0, 1).Intersect(Range(1, 2)));
        Check(Range(0, 1).Union(Range(1, 2)), Range(0, 2));
        Check(Range(1, 2).Union(Range(0, 1)), Range(0, 2));
        Check(Range(0, 4).Difference(Range(0, 4)));
        Check(Range(0, 4).Difference(Range(5, 6)), Range(0, 4));
        Check(Range(0, 4).Difference(Range(-2, 0)), Range(0, 4));
        Check(Range(0, 4).Difference(Range(-1, 5)));
        Console.WriteLine("MATH-RS804-SET|R04-R06-R12-R14-R15=PASS");
    }

    [TestMethod]
    public void EmptyLabelsAreStructuralButHaveEmptySetSemantics()
    {
        var empty = Range(2, 2);
        Assert.IsTrue(empty.IsEmpty);
        Assert.AreNotEqual(empty, Range(0, 0));
        Assert.IsFalse(empty.Contains(Point(2)));
        Check(empty.Union(Range(2, 3)), Range(2, 3));
        Check(Range(2, 3).Union(Range(0, 0)), Range(2, 3));
        Check(empty.Union(Range(0, 0)));
        Check(Range(0, 4).Intersect(empty));
        Check(empty.Intersect(Range(0, 4)));
        Check(empty.Difference(Range(0, 4)));
        Check(Range(0, 4).Difference(empty), Range(0, 4));
        Console.WriteLine("MATH-RS804-EMPTY|R07-R13=PASS");
    }

    [TestMethod]
    public void FractionsAndHalfOpenMembershipAreExact()
    {
        var a = new InstantInterval(Point(1, 3), Point(2, 3));
        var b = new InstantInterval(Point(1, 2), Point(1));
        Check(a.Intersect(b), new InstantInterval(Point(1, 2), Point(2, 3)));
        Assert.IsTrue(a.Contains(Point(2, 6)));
        Assert.IsFalse(a.Contains(Point(2, 3)));
        var unit = Range(0, 1);
        Assert.IsFalse(unit.Contains(Point(1)));
        Assert.IsTrue(unit.Contains(Point(0)));
        Assert.IsFalse(unit.Contains(Point(-1, 3)));
        Assert.IsTrue(unit.Contains(Point(1, 3)));
        Console.WriteLine("MATH-RS804-FRACTION|R09-R11=PASS");
    }

    [TestMethod]
    public void InvalidEndpointsAndNullOperandsRefuse()
    {
        Assert.ThrowsExactly<ArgumentException>(() => Range(3, 2));
        Assert.ThrowsExactly<ArgumentNullException>(() => new InstantInterval(null!, Point(0)));
        Assert.ThrowsExactly<ArgumentNullException>(() => new InstantInterval(Point(0), null!));
        var a = Range(0, 1);
        Assert.ThrowsExactly<ArgumentNullException>(() => a.Contains(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => a.Intersect(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => a.Union(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => a.Difference(null!));
        Console.WriteLine("MATH-RS804-REFUSAL|R08=PASS|null=true");
    }

    [TestMethod]
    public void WideAdmittedEndpointsDoNotRequireElapsedArithmeticOrMutableResults()
    {
        var bound = (BigInteger.One << 2048) - BigInteger.One;
        var lower = new TemporalInstant("uniform-unix-seconds-v1", new ExactRational(-bound, BigInteger.One));
        var upper = new TemporalInstant("uniform-unix-seconds-v1", new ExactRational(bound, BigInteger.One));
        var wide = new InstantInterval(lower, upper);
        Assert.IsTrue(wide.Contains(Point(0)));
        Check(wide.Intersect(Range(-1, 1)), Range(-1, 1));
        var result = wide.Difference(Range(-1, 1));
        Check(result, new InstantInterval(lower, Point(-1)), new InstantInterval(Point(1), upper));
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<InstantInterval>)result)[0] = Range(0, 1));
        Console.WriteLine("MATH-RS804-WIDE|comparisonOnly=true|readOnly=true|PASS");
    }
}
