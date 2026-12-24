using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactUnixTimeConversionTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    private static TemporalInstant Point(BigInteger numerator, BigInteger denominator) =>
        new(Scale, new ExactRational(numerator, denominator));

    private static void Count(ExactInt64ScaleResult actual, ExactInt64ScaleStatus status, long? expected)
    {
        Assert.AreEqual(status, actual.Status);
        Assert.AreEqual(expected, actual.Value);
    }

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS822-ORACLE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void LiteralSignedCountAndResolutionRows()
    {
        Row("U01", () => Assert.AreEqual(Point(0, 1), UniformUnixTimeConversions.FromCount(0, UnixTimeUnit.Seconds)));
        Row("U02", () => Assert.AreEqual(Point(-1, 1), UniformUnixTimeConversions.FromCount(-1, UnixTimeUnit.Seconds)));
        Row("U03", () => Assert.AreEqual(Point(-1, 1000), UniformUnixTimeConversions.FromCount(-1, UnixTimeUnit.Milliseconds)));
        Row("U04", () => Assert.AreEqual(Point(-1, 1000000), UniformUnixTimeConversions.FromCount(-1, UnixTimeUnit.Microseconds)));
        Row("U05", () => Assert.AreEqual(Point(-1, 1000000000), UniformUnixTimeConversions.FromCount(-1, UnixTimeUnit.Nanoseconds)));
        Row("U06", () => Count(UniformUnixTimeConversions.ToCountExact(Point(1, 2), UnixTimeUnit.Milliseconds), ExactInt64ScaleStatus.Success, 500));
        Row("U07", () => Count(UniformUnixTimeConversions.ToCountExact(Point(-1, 2), UnixTimeUnit.Seconds), ExactInt64ScaleStatus.NonIntegral, null));
        Row("U08", () => Count(UniformUnixTimeConversions.ToCountExact(Point(1, 3), UnixTimeUnit.Nanoseconds), ExactInt64ScaleStatus.NonIntegral, null));
    }

    [TestMethod]
    public void LiteralInt64BoundariesRefuseWithoutNarrowingTheCore()
    {
        var max = new BigInteger(long.MaxValue);
        var min = new BigInteger(long.MinValue);
        Row("U10", () => Count(UniformUnixTimeConversions.ToCountExact(Point(max, 1), UnixTimeUnit.Seconds), ExactInt64ScaleStatus.Success, long.MaxValue));
        Row("U11", () => Count(UniformUnixTimeConversions.ToCountExact(Point(max + 1, 1), UnixTimeUnit.Seconds), ExactInt64ScaleStatus.Overflow, null));
        Row("U12", () => Count(UniformUnixTimeConversions.ToCountExact(Point(min, 1), UnixTimeUnit.Seconds), ExactInt64ScaleStatus.Success, long.MinValue));
        Row("U13", () => Count(UniformUnixTimeConversions.ToCountExact(Point(min - 1, 1), UnixTimeUnit.Seconds), ExactInt64ScaleStatus.Overflow, null));
        Assert.AreEqual(new ExactRational(max + 1, 1), Point(max + 1, 1).EpochSeconds);
        Assert.AreEqual(new ExactRational(min - 1, 1), Point(min - 1, 1).EpochSeconds);
    }

    [TestMethod]
    public void EveryDeclaredResolutionRoundTripsBothSignedCountExtremes()
    {
        (UnixTimeUnit Unit, long Divisor)[] units =
        [
            (UnixTimeUnit.Seconds, 1L),
            (UnixTimeUnit.Milliseconds, 1000L),
            (UnixTimeUnit.Microseconds, 1000000L),
            (UnixTimeUnit.Nanoseconds, 1000000000L),
        ];
        foreach (var (unit, divisor) in units)
        {
            foreach (long count in new[] { long.MinValue, -1L, 0L, 1L, long.MaxValue })
            {
                var instant = UniformUnixTimeConversions.FromCount(count, unit);
                Assert.AreEqual(Scale, instant.ScaleId);
                Assert.AreEqual(Point(count, divisor), instant);
                Count(UniformUnixTimeConversions.ToCountExact(instant, unit), ExactInt64ScaleStatus.Success, count);
            }
            Count(UniformUnixTimeConversions.ToCountExact(Point(new BigInteger(long.MaxValue) + 1, divisor), unit),
                ExactInt64ScaleStatus.Overflow, null);
            Count(UniformUnixTimeConversions.ToCountExact(Point(new BigInteger(long.MinValue) - 1, divisor), unit),
                ExactInt64ScaleStatus.Overflow, null);
        }
        Console.WriteLine("MATH-RS822-UNIX-BOUNDARIES|units=4|roundTrips=20|overflowRefusals=8|PASS");
    }

    [TestMethod]
    public void UnitAndNullRefusalsAreExplicitAndPreservePrecedence()
    {
        Assert.AreEqual(1, (int)UnixTimeUnit.Seconds);
        Assert.AreEqual(2, (int)UnixTimeUnit.Milliseconds);
        Assert.AreEqual(3, (int)UnixTimeUnit.Microseconds);
        Assert.AreEqual(4, (int)UnixTimeUnit.Nanoseconds);
        CollectionAssert.AreEqual(new[] { UnixTimeUnit.Seconds, UnixTimeUnit.Milliseconds, UnixTimeUnit.Microseconds, UnixTimeUnit.Nanoseconds },
            Enum.GetValues<UnixTimeUnit>());
        foreach (var invalid in new[] { default(UnixTimeUnit), (UnixTimeUnit)(-1), (UnixTimeUnit)5, (UnixTimeUnit)int.MaxValue })
        {
            Assert.AreEqual("unit", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformUnixTimeConversions.FromCount(1, invalid)).ParamName);
            Assert.AreEqual("unit", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformUnixTimeConversions.ToCountExact(Point(0, 1), invalid)).ParamName);
        }
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => UniformUnixTimeConversions.ToCountExact(null!, UnixTimeUnit.Seconds)).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => UniformUnixTimeConversions.ToCountExact(null!, default)).ParamName);
        Console.WriteLine("MATH-RS822-UNIX-AUTHORITY|invalidUnits=true|nullFirst=true|PASS");
    }

    [TestMethod]
    public void ResolutionAndStatusSemanticsRemainExactAcrossUnits()
    {
        var negative = Point(-1, 1000);
        Count(UniformUnixTimeConversions.ToCountExact(negative, UnixTimeUnit.Seconds), ExactInt64ScaleStatus.NonIntegral, null);
        Count(UniformUnixTimeConversions.ToCountExact(negative, UnixTimeUnit.Milliseconds), ExactInt64ScaleStatus.Success, -1);
        Count(UniformUnixTimeConversions.ToCountExact(negative, UnixTimeUnit.Microseconds), ExactInt64ScaleStatus.Success, -1000);
        Count(UniformUnixTimeConversions.ToCountExact(negative, UnixTimeUnit.Nanoseconds), ExactInt64ScaleStatus.Success, -1000000);
        var edge = (BigInteger.One << 2048) - BigInteger.One;
        Count(UniformUnixTimeConversions.ToCountExact(Point(edge, 1), UnixTimeUnit.Nanoseconds), ExactInt64ScaleStatus.Overflow, null);
        Count(UniformUnixTimeConversions.ToCountExact(Point(edge - BigInteger.One, 3), UnixTimeUnit.Nanoseconds), ExactInt64ScaleStatus.NonIntegral, null);
        Assert.AreEqual(new ExactRational(edge, 1), Point(edge, 1).EpochSeconds);
        Console.WriteLine("MATH-RS822-UNIX-STATUS|nonintegralBeforeOverflow=true|coreRangePreserved=true|PASS");
    }
}
