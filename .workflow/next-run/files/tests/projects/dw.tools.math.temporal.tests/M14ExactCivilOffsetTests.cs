using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactCivilOffsetTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    private static CivilTime Time(long numerator, long denominator = 1) =>
        new(new ExactRational(numerator, denominator));

    private static OffsetCivilDateTime Label(int year, int month, int day, long numerator, long denominator, int offset) =>
        new(new CivilDateTime(new CivilDate(year, month, day), Time(numerator, denominator)), new FixedUtcOffset(offset));

    [TestMethod]
    public void GregorianDatesAdmitLeapYearAndRefuseInvalidDatesAndOverflow()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(1900, 2, 29));
        var leap = new CivilDate(2000, 2, 29);
        Assert.AreEqual(2000, leap.Year);
        Assert.AreEqual(2, leap.Month);
        Assert.AreEqual(29, leap.Day);
        Assert.AreEqual(new CivilDate(2000, 3, 1), leap.AddDays(1));
        Assert.AreEqual(new CivilDate(1900, 3, 1), new CivilDate(1900, 2, 28).AddDays(1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(2024, 2, 30));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(2024, 13, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(1, 1, 1).AddDays(-1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(9999, 12, 31).AddDays(1));
        Console.WriteLine("MATH-RS802-DATE|C01-C02=PASS|L01-L04=PASS");
    }

    [TestMethod]
    public void CivilTimeUsesExactHalfOpenCoordinateAndScalarBudget()
    {
        Assert.AreEqual(new ExactRational(1, 3), Time(1, 3).SecondsOfDay);
        Assert.AreEqual(ExactRational.Zero, Time(0).SecondsOfDay);
        Assert.AreEqual(new ExactRational(259199, 3), Time(259199, 3).SecondsOfDay);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Time(-1, 3));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Time(86400));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Time(259201, 3));
        Assert.ThrowsExactly<ArithmeticException>(() => new CivilTime(new ExactRational(BigInteger.One, BigInteger.One << 2048)));
        Console.WriteLine("MATH-RS802-TIME|halfOpen=true|fractionExact=true|budget=true|PASS");
    }

    [TestMethod]
    public void FixedOffsetsAreSecondGranularAndHaveExplicitLimits()
    {
        var east = new FixedUtcOffset(64800);
        var west = new FixedUtcOffset(-64800);
        var second = new FixedUtcOffset(1);
        Assert.AreEqual(64800, east.Seconds);
        Assert.AreEqual(-64800, west.Seconds);
        Assert.AreEqual(1, second.Seconds);
        Assert.AreEqual(new FixedUtcOffset(0), default(FixedUtcOffset));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new FixedUtcOffset(64801));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new FixedUtcOffset(-64801));
        Console.WriteLine("MATH-RS802-OFFSET|L08-L08c=PASS|defaultZero=true");
    }

    [TestMethod]
    public void DistinctOffsetRepresentationsCanDenoteSameExactInstant()
    {
        var first = Label(2024, 1, 1, 0, 1, 7200);
        var second = Label(2023, 12, 31, 79200, 1, 0);
        Assert.AreNotEqual(first, second);
        Assert.AreEqual(new ExactRational(1704060000, 1), first.ToInstant(Scale).EpochSeconds);
        Assert.AreEqual(first.ToInstant(Scale), second.ToInstant(Scale));
        Assert.AreEqual(first, OffsetCivilDateTime.FromInstant(second.ToInstant(Scale), first.Offset));
        Assert.AreEqual(second, OffsetCivilDateTime.FromInstant(first.ToInstant(Scale), second.Offset));
        Console.WriteLine("MATH-RS802-REPRESENTATION|I06=PASS|structuralDistinct=true");
    }

    [TestMethod]
    public void FractionBeforeEpochUsesFloorAndPreservesSecondOffset()
    {
        var before = new TemporalInstant(Scale, new ExactRational(-1, 3));
        var utc = OffsetCivilDateTime.FromInstant(before, default);
        Assert.AreEqual(Label(1969, 12, 31, 259199, 3, 0), utc);
        Assert.AreEqual(before, utc.ToInstant(Scale));
        var east = Label(1970, 1, 1, 1, 3, 1);
        var instant = east.ToInstant(Scale);
        Assert.AreEqual(new ExactRational(-2, 3), instant.EpochSeconds);
        Assert.AreEqual(east, OffsetCivilDateTime.FromInstant(instant, east.Offset));
        var shifted = OffsetCivilDateTime.FromInstant(before, new FixedUtcOffset(1));
        Assert.AreEqual(Label(1970, 1, 1, 2, 3, 1), shifted);
        Console.WriteLine("MATH-RS802-FRACTION|I08-I09=PASS|floor=true");
    }

    [TestMethod]
    public void CivilProjectionRangeDoesNotNarrowInstantRange()
    {
        var minimum = Label(1, 1, 1, 0, 1, 1);
        var beforeMinimum = minimum.ToInstant(Scale);
        Assert.AreEqual(new ExactRational(-62135596801, 1), beforeMinimum.EpochSeconds);
        Assert.AreEqual(minimum, OffsetCivilDateTime.FromInstant(beforeMinimum, minimum.Offset));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => OffsetCivilDateTime.FromInstant(beforeMinimum, default));
        var maximum = Label(9999, 12, 31, 86399, 1, -1);
        var afterMaximum = maximum.ToInstant(Scale);
        Assert.AreEqual(new ExactRational(253402300800, 1), afterMaximum.EpochSeconds);
        Assert.AreEqual(maximum, OffsetCivilDateTime.FromInstant(afterMaximum, maximum.Offset));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => OffsetCivilDateTime.FromInstant(afterMaximum, default));
        Console.WriteLine("MATH-RS802-CIVIL-RANGE|I10=PASS|upperBoundary=true");
    }

    [TestMethod]
    public void OffsetProjectionRefusesUnsupportedScaleNullAndUnrepresentableResult()
    {
        var epoch = Label(1970, 1, 1, 0, 1, 0);
        Assert.ThrowsExactly<ArgumentException>(() => epoch.ToInstant("tai"));
        Assert.ThrowsExactly<ArgumentNullException>(() => epoch.ToInstant(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => OffsetCivilDateTime.FromInstant(null!, default));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilDateTime(null!, Time(0)));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilDateTime(new CivilDate(1970, 1, 1), null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => new OffsetCivilDateTime(null!, default));
        var denominator = (BigInteger.One << 2048) - BigInteger.One;
        var time = new CivilTime(new ExactRational(BigInteger.One, denominator));
        var local = new CivilDateTime(new CivilDate(1970, 1, 2), time);
        var offset = new OffsetCivilDateTime(local, default);
        Assert.ThrowsExactly<ArithmeticException>(() => offset.ToInstant(Scale));
        // A valid instant may project to an unrepresentable civil time-of-day scalar.
        var beforeEpoch = new TemporalInstant(Scale, new ExactRational(-BigInteger.One, denominator));
        Assert.ThrowsExactly<ArithmeticException>(() => OffsetCivilDateTime.FromInstant(beforeEpoch, default));
        Console.WriteLine("MATH-RS802-REFUSALS|scale=true|null=true|resultBudget=true|PASS");
    }
}
