using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactClrTickConversionTests
{
    private const string Scale = "uniform-unix-seconds-v1";
    private const long EpochTicks = 621355968000000000L;
    private const long MaximumCivilTicks = 3155378975999999999L;
    private const long TicksPerSecond = 10000000L;

    private static TemporalInstant Point(BigInteger n, BigInteger d) => new(Scale, new ExactRational(n, d));
    private static SignedElapsedDuration Elapsed(BigInteger n, BigInteger d) => new(new ExactRational(n, d));

    private static void Count(ExactInt64ScaleResult result, ExactInt64ScaleStatus status, long? expected)
    {
        Assert.AreEqual(status, result.Status);
        Assert.AreEqual(expected, result.Value);
    }

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS825-ORACLE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void LiteralCivilEpochAndBoundaryRows()
    {
        Row("K01", () => Assert.AreEqual(Point(0, 1), ClrTickConversions.FromUniformCivilTicks(621355968000000000L, Scale)));
        Row("K02", () => Assert.AreEqual(Point(-1, 10000000), ClrTickConversions.FromUniformCivilTicks(621355967999999999L, Scale)));
        Row("K03", () => Assert.AreEqual(Point(-62135596800L, 1), ClrTickConversions.FromUniformCivilTicks(0, Scale)));
        Row("K04", () => Assert.AreEqual(Point(2534023007999999999L, 10000000), ClrTickConversions.FromUniformCivilTicks(3155378975999999999L, Scale)));
        Row("K05", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.FromUniformCivilTicks(-1, Scale)));
        Row("K06", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.FromUniformCivilTicks(3155378976000000000L, Scale)));
        Row("K07", () => Assert.ThrowsExactly<ArithmeticException>(() => ClrTickConversions.ToUniformCivilTicksExact(Point(1, 1000000000))));
        Row("K08", () => Assert.AreEqual(Elapsed(-1, 10000000), ClrTickConversions.FromElapsedTicks(-1)));
        Assert.AreEqual(0L, ClrTickConversions.ToUniformCivilTicksExact(Point(-62135596800L, 1)));
        Assert.AreEqual(MaximumCivilTicks, ClrTickConversions.ToUniformCivilTicksExact(Point(2534023007999999999L, 10000000)));
    }

    [TestMethod]
    public void CivilCountsRoundTripWithinTheExplicitRange()
    {
        foreach (var ticks in new[] { 0L, 1L, EpochTicks - 1, EpochTicks, EpochTicks + 1, MaximumCivilTicks - 1, MaximumCivilTicks })
        {
            var instant = ClrTickConversions.FromUniformCivilTicks(ticks, Scale);
            Assert.AreEqual(Scale, instant.ScaleId);
            Assert.AreEqual(ticks, ClrTickConversions.ToUniformCivilTicksExact(instant));
        }
        Assert.AreEqual(EpochTicks, ClrTickConversions.ToUniformCivilTicksExact(Point(0, 1)));
        Assert.AreEqual(EpochTicks - 1, ClrTickConversions.ToUniformCivilTicksExact(Point(-1, TicksPerSecond)));
        Assert.AreEqual(EpochTicks + 1, ClrTickConversions.ToUniformCivilTicksExact(Point(1, TicksPerSecond)));
        Console.WriteLine("MATH-RS825-CLR-CIVIL|roundTrips=7|bothBounds=true|PASS");
    }

    [TestMethod]
    public void CivilExportChecksRangeBeforeResolutionAndDoesNotNarrowCore()
    {
        var minimum = new BigInteger(-62135596800L) * 1000000000;
        var maximum = new BigInteger(2534023007999999999L) * 100;
        var below = Point(minimum - 1, 1000000000);
        var above = Point(maximum + 1, 1000000000);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.ToUniformCivilTicksExact(below)).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.ToUniformCivilTicksExact(above)).ParamName);
        Assert.ThrowsExactly<ArithmeticException>(() => ClrTickConversions.ToUniformCivilTicksExact(Point(minimum + 1, 1000000000)));
        Assert.ThrowsExactly<ArithmeticException>(() => ClrTickConversions.ToUniformCivilTicksExact(Point(maximum - 1, 1000000000)));
        Assert.ThrowsExactly<ArithmeticException>(() => ClrTickConversions.ToUniformCivilTicksExact(Point(-1, 1000000000)));
        var far = Point(BigInteger.One << 2047, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.ToUniformCivilTicksExact(far));
        Assert.AreEqual(new ExactRational(BigInteger.One << 2047, 1), far.EpochSeconds);
        Console.WriteLine("MATH-RS825-CLR-RANGE|rangeBeforeResolution=true|coreUnchanged=true|PASS");
    }

    [TestMethod]
    public void CivilScaleAndNullAuthorityAreMandatory()
    {
        Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentNullException>(() => ClrTickConversions.FromUniformCivilTicks(0, null!)).ParamName);
        foreach (string scale in new[] { "", "utc", "gps", "tai", "Uniform-Unix-Seconds-v1", Scale + " " })
            Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentException>(() => ClrTickConversions.FromUniformCivilTicks(0, scale)).ParamName);
        Assert.AreEqual("ticks", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.FromUniformCivilTicks(long.MaxValue, Scale)).ParamName);
        Assert.AreEqual("ticks", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ClrTickConversions.FromUniformCivilTicks(long.MinValue, Scale)).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => ClrTickConversions.ToUniformCivilTicksExact(null!)).ParamName);
    }

    [TestMethod]
    public void ElapsedCountsKeepTheirKindAndFullSignedRange()
    {
        foreach (long ticks in new[] { long.MinValue, -1L, 0L, 1L, long.MaxValue })
        {
            var duration = ClrTickConversions.FromElapsedTicks(ticks);
            Assert.AreEqual(Elapsed(ticks, TicksPerSecond), duration);
            Count(ClrTickConversions.ToElapsedTicksExact(duration), ExactInt64ScaleStatus.Success, ticks);
        }
        Count(ClrTickConversions.ToElapsedTicksExact(default), ExactInt64ScaleStatus.Success, 0);
        Count(ClrTickConversions.ToElapsedTicksExact(Elapsed(new BigInteger(long.MaxValue) + 1, TicksPerSecond)), ExactInt64ScaleStatus.Overflow, null);
        Count(ClrTickConversions.ToElapsedTicksExact(Elapsed(new BigInteger(long.MinValue) - 1, TicksPerSecond)), ExactInt64ScaleStatus.Overflow, null);
        Count(ClrTickConversions.ToElapsedTicksExact(Elapsed(1, 1000000000)), ExactInt64ScaleStatus.NonIntegral, null);
        Count(ClrTickConversions.ToElapsedTicksExact(Elapsed(-1, 1000000000)), ExactInt64ScaleStatus.NonIntegral, null);
        Count(ClrTickConversions.ToElapsedTicksExact(Elapsed(1, 3)), ExactInt64ScaleStatus.NonIntegral, null);
        Console.WriteLine("MATH-RS825-CLR-ELAPSED|signedRoundTrips=5|noCivilRange=true|PASS");
    }
}
