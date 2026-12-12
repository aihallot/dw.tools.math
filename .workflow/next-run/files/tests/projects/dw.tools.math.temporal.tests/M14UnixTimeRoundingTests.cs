using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14UnixTimeRoundingTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    private static TemporalInstant Point(BigInteger n, BigInteger d) => new(Scale, new ExactRational(n, d));

    private static void Verify(TemporalInstant source, UnixTimeUnit unit, DecimalRoundingMode mode,
        long count, long resolutionDenominator, long errorNumerator, long errorDenominator)
    {
        var result = UniformUnixTimeConversions.ToCountRounded(source, unit, mode);
        Assert.AreEqual(count, result.Count);
        Assert.AreEqual(unit, result.Unit);
        Assert.AreEqual(mode, result.Rounding);
        Assert.AreSame(source, result.Source);
        Assert.AreEqual(Point(count, resolutionDenominator), result.Represented);
        Assert.AreEqual(new ExactRational(1, resolutionDenominator), result.ResolutionSeconds);
        Assert.AreEqual(new ExactRational(errorNumerator, errorDenominator), result.Error.Seconds);
        Assert.AreEqual(result.Represented.DifferenceFrom(source), result.Error);
        Assert.AreEqual(errorNumerator == 0, result.IsExact);
        var roundTrip = UniformUnixTimeConversions.ToCountExact(result.Represented, unit);
        Assert.AreEqual(ExactInt64ScaleStatus.Success, roundTrip.Status);
        Assert.AreEqual((long?)count, roundTrip.Value);
    }

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS824-ORACLE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void FrozenRoundingRowsPreserveExactSignedLoss()
    {
        const UnixTimeUnit unit = UnixTimeUnit.Seconds;
        Row("Q01", () => Verify(Point(-1, 2), unit, DecimalRoundingMode.Floor, -1, 1, -1, 2));
        Row("Q02", () => Verify(Point(-1, 2), unit, DecimalRoundingMode.TowardZero, 0, 1, 1, 2));
        Row("Q03", () => Verify(Point(1, 3), unit, DecimalRoundingMode.Ceiling, 1, 1, 2, 3));
        Row("Q04", () => Verify(Point(1, 2), unit, DecimalRoundingMode.HalfEven, 0, 1, -1, 2));
        Row("Q05", () => Verify(Point(3, 2), unit, DecimalRoundingMode.HalfEven, 2, 1, 1, 2));
        Row("Q06", () => Verify(Point(-3, 2), unit, DecimalRoundingMode.HalfEven, -2, 1, -1, 2));
        Row("Q07", () => Verify(Point(-1, 2), unit, DecimalRoundingMode.HalfEven, 0, 1, 1, 2));
    }

    [TestMethod]
    public void UnitScalingAndAllFivePoliciesPreserveSourceAndRepresentedCoordinates()
    {
        Verify(Point(1, 2), UnixTimeUnit.Seconds, DecimalRoundingMode.HalfAwayFromZero, 1, 1, 1, 2);
        Verify(Point(-1, 2), UnixTimeUnit.Seconds, DecimalRoundingMode.HalfAwayFromZero, -1, 1, -1, 2);
        Verify(Point(1, 3), UnixTimeUnit.Milliseconds, DecimalRoundingMode.HalfEven, 333, 1000, -1, 3000);
        Verify(Point(-1, 3), UnixTimeUnit.Microseconds, DecimalRoundingMode.TowardZero, -333333, 1000000, 1, 3000000);
        Verify(Point(1, 3), UnixTimeUnit.Nanoseconds, DecimalRoundingMode.Ceiling, 333333334, 1000000000, 2, 3000000000L);
        Verify(Point(-1, 2000), UnixTimeUnit.Milliseconds, DecimalRoundingMode.Floor, -1, 1000, -1, 2000);
        Verify(Point(1, 2000000000), UnixTimeUnit.Nanoseconds, DecimalRoundingMode.HalfEven, 0, 1000000000, -1, 2000000000);
        foreach (var mode in Enum.GetValues<DecimalRoundingMode>())
        {
            Verify(Point(-7, 1000), UnixTimeUnit.Milliseconds, mode, -7, 1000, 0, 1);
            Verify(Point(0, 1), UnixTimeUnit.Nanoseconds, mode, 0, 1000000000, 0, 1);
        }
        var exact = UniformUnixTimeConversions.ToCountExact(Point(1, 3), UnixTimeUnit.Milliseconds);
        Assert.AreEqual(ExactInt64ScaleStatus.NonIntegral, exact.Status);
        Assert.IsNull(exact.Value);
        Console.WriteLine("MATH-RS824-UNIX-LOSS|allModes=true|allUnits=true|exactPathUnchanged=true|PASS");
    }

    [TestMethod]
    public void RoundedCountExtremesAndOverflowAreExplicit()
    {
        var max = new BigInteger(long.MaxValue);
        var min = new BigInteger(long.MinValue);
        Verify(Point(max, 1), UnixTimeUnit.Seconds, DecimalRoundingMode.HalfEven, long.MaxValue, 1, 0, 1);
        Verify(Point(min, 1), UnixTimeUnit.Seconds, DecimalRoundingMode.HalfEven, long.MinValue, 1, 0, 1);
        Verify(Point(2 * max + 1, 2), UnixTimeUnit.Seconds, DecimalRoundingMode.TowardZero, long.MaxValue, 1, -1, 2);
        Verify(Point(2 * min - 1, 2), UnixTimeUnit.Seconds, DecimalRoundingMode.Ceiling, long.MinValue, 1, 1, 2);
        Assert.ThrowsExactly<OverflowException>(() => UniformUnixTimeConversions.ToCountRounded(Point(2 * max + 1, 2), UnixTimeUnit.Seconds, DecimalRoundingMode.HalfAwayFromZero));
        Assert.ThrowsExactly<OverflowException>(() => UniformUnixTimeConversions.ToCountRounded(Point(2 * min - 1, 2), UnixTimeUnit.Seconds, DecimalRoundingMode.HalfAwayFromZero));
        Assert.ThrowsExactly<OverflowException>(() => UniformUnixTimeConversions.ToCountRounded(Point(max + 1, 1000), UnixTimeUnit.Milliseconds, DecimalRoundingMode.TowardZero));
        Assert.ThrowsExactly<OverflowException>(() => UniformUnixTimeConversions.ToCountRounded(Point(min - 1, 1000), UnixTimeUnit.Milliseconds, DecimalRoundingMode.TowardZero));
    }

    [TestMethod]
    public void InvalidAuthorityAndUnrepresentableExactLossRefuse()
    {
        var source = Point(1, 3);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => UniformUnixTimeConversions.ToCountRounded(null!, default, (DecimalRoundingMode)99)).ParamName);
        Assert.AreEqual("unit", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformUnixTimeConversions.ToCountRounded(source, default, (DecimalRoundingMode)99)).ParamName);
        Assert.AreEqual("rounding", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformUnixTimeConversions.ToCountRounded(source, UnixTimeUnit.Seconds, (DecimalRoundingMode)99)).ParamName);
        var denominator = (BigInteger.One << 2048) - 3;
        var tiny = Point(1, denominator);
        // The rounded count fits, but the exact signed error has a normalized denominator
        // beyond the temporal admission limit. Refuse rather than return partial provenance.
        Assert.ThrowsExactly<ArithmeticException>(() => UniformUnixTimeConversions.ToCountRounded(tiny, UnixTimeUnit.Nanoseconds, DecimalRoundingMode.Ceiling));
        var truncated = UniformUnixTimeConversions.ToCountRounded(tiny, UnixTimeUnit.Nanoseconds, DecimalRoundingMode.TowardZero);
        Assert.AreEqual(0L, truncated.Count);
        Assert.AreEqual(new ExactRational(-1, denominator), truncated.Error.Seconds);
        Assert.IsFalse(truncated.IsExact);
        Console.WriteLine("MATH-RS824-UNIX-LOSS-LIMIT|exactErrorRefused=true|noPartialResult=true|PASS");
    }
}
