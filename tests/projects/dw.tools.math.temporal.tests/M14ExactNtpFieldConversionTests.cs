using System.Globalization;
using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactNtpFieldConversionTests
{
    private const string Scale = "uniform-unix-seconds-v1";
    private const long Radix = 4294967296L;

    private static ExactRational R(BigInteger n, BigInteger d) => new(n, d);
    private static TemporalInstant Point(BigInteger n, BigInteger d) => new(Scale, R(n, d));

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS829-ORACLE|id=" + id + "|PASS");
    }

    private static void CheckExact(UniformNtpFields fields, TemporalInstant expected)
    {
        var instant = NtpFieldConversions.FromUniformNtpExact(fields, Scale);
        Assert.AreEqual(expected, instant);
        Assert.AreEqual(fields, NtpFieldConversions.ToUniformNtpExact(instant));
    }

    [TestMethod]
    public void LiteralEpochFractionAndRolloverRows()
    {
        Row("N01", () => CheckExact(new UniformNtpFields(0, 2208988800U, 0), Point(0, 1)));
        Row("N02", () => CheckExact(new UniformNtpFields(0, 2208988799U, 2147483648U), Point(-1, 2)));
        Row("N03", () => CheckExact(new UniformNtpFields(0, 2208988800U, 1), Point(1, 4294967296L)));
        Row("N04", () => CheckExact(new UniformNtpFields(1, 0, 0), Point(2085978496L, 1)));
        Row("N07", () => Assert.ThrowsExactly<ArithmeticException>(() => NtpFieldConversions.ToUniformNtpExact(Point(1, 3))));
        // The explicit numeric tuple is a coordinate, not the zero sentinel in a raw packet.
        CheckExact(new UniformNtpFields(0, 0, 0), Point(-2208988800L, 1));
        CheckExact(new UniformNtpFields(0, 2208988800U, uint.MaxValue), Point(4294967295L, Radix));
    }

    [TestMethod]
    public void NegativeEraFloorDecompositionAndBothRolloverDirections()
    {
        CheckExact(new UniformNtpFields(-1, uint.MaxValue, uint.MaxValue),
            Point(-new BigInteger(2208988800L) * Radix - 1, Radix));
        CheckExact(new UniformNtpFields(-1, uint.MaxValue, 0), Point(-2208988801L, 1));
        CheckExact(new UniformNtpFields(-1, 0, 0), Point(-6503956096L, 1));
        CheckExact(new UniformNtpFields(0, uint.MaxValue, uint.MaxValue),
            Point(new BigInteger(2085978496L) * Radix - 1, Radix));
        CheckExact(new UniformNtpFields(1, 0, 1),
            Point(new BigInteger(2085978496L) * Radix + 1, Radix));
        var rollover = NtpFieldConversions.FromUniformNtpExact(new UniformNtpFields(1, 0, 0), Scale);
        var label = OffsetCivilDateTime.FromInstant(rollover, new FixedUtcOffset(0)).LocalDateTime;
        Assert.AreEqual(new CivilDate(2036, 2, 7), label.Date);
        Assert.AreEqual(R(23296, 1), label.Time.SecondsOfDay);
    }

    [TestMethod]
    public void BothSignedEraExtremesAndExactFieldWidthBoundaries()
    {
        var earliest = BigInteger.Parse("-9223372039063764608", CultureInfo.InvariantCulture);
        var latestWhole = BigInteger.Parse("9223372034645787007", CultureInfo.InvariantCulture);
        CheckExact(new UniformNtpFields(int.MinValue, 0, 0), Point(earliest, 1));
        CheckExact(new UniformNtpFields(int.MinValue, 0, 1), Point(earliest * Radix + 1, Radix));
        CheckExact(new UniformNtpFields(int.MaxValue, uint.MaxValue, 0), Point(latestWhole, 1));
        CheckExact(new UniformNtpFields(int.MaxValue, uint.MaxValue, uint.MaxValue),
            Point(latestWhole * Radix + uint.MaxValue, Radix));
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            NtpFieldConversions.ToUniformNtpExact(Point(earliest * Radix - 1, Radix))).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            NtpFieldConversions.ToUniformNtpExact(Point(latestWhole + 1, 1))).ParamName);
        Console.WriteLine("MATH-RS829-NTP-ERA|bothSignedBounds=true|wideUnixCoordinate=true|PASS");
    }

    [TestMethod]
    public void FieldRoundTripsDoNotInferEraOrQuantizeFraction()
    {
        foreach (int era in new[] { int.MinValue, -2, -1, 0, 1, 2, int.MaxValue })
        foreach (uint seconds in new[] { 0U, 1U, 2208988800U, uint.MaxValue })
        foreach (uint fraction in new[] { 0U, 1U, 2147483648U, uint.MaxValue })
        {
            var fields = new UniformNtpFields(era, seconds, fraction);
            var instant = NtpFieldConversions.FromUniformNtpExact(fields, Scale);
            Assert.AreEqual(Scale, instant.ScaleId);
            Assert.AreEqual(fields, NtpFieldConversions.ToUniformNtpExact(instant));
        }
        Assert.ThrowsExactly<ArithmeticException>(() => NtpFieldConversions.ToUniformNtpExact(Point(1, 1000000000)));
        Assert.ThrowsExactly<ArithmeticException>(() => NtpFieldConversions.ToUniformNtpExact(Point(-1, 3)));
        Assert.ThrowsExactly<ArithmeticException>(() => NtpFieldConversions.ToUniformNtpExact(Point(1, BigInteger.One << 33)));
        var far = Point(BigInteger.One << 2047, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => NtpFieldConversions.ToUniformNtpExact(far));
        Assert.AreEqual(R(BigInteger.One << 2047, 1), far.EpochSeconds);
        Console.WriteLine("MATH-RS829-NTP-REPLAY|fieldTuples=112|exactResolution=true|coreUnchanged=true|PASS");
    }

    [TestMethod]
    public void ExplicitScaleAndReferenceAuthorityAreMandatory()
    {
        var fields = new UniformNtpFields(0, 2208988800U, 0);
        Assert.AreEqual("fields", Assert.ThrowsExactly<ArgumentNullException>(() => NtpFieldConversions.FromUniformNtpExact(null!, Scale)).ParamName);
        Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentNullException>(() => NtpFieldConversions.FromUniformNtpExact(fields, null!)).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => NtpFieldConversions.ToUniformNtpExact(null!)).ParamName);
        foreach (string unsupported in new[] { "", "utc", "gps", "tai", "ntp", Scale + " ", Scale.ToUpperInvariant() })
            Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentException>(() => NtpFieldConversions.FromUniformNtpExact(fields, unsupported)).ParamName);
    }
}
