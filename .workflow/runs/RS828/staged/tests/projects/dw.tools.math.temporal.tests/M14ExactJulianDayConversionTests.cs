using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactJulianDayConversionTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    private static ExactRational R(BigInteger n, BigInteger d) => new(n, d);
    private static TemporalInstant Point(BigInteger n, BigInteger d) => new(Scale, R(n, d));

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS828-ORACLE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void LiteralEpochNoonAndReferenceCoordinates()
    {
        Row("J01", () => Assert.AreEqual(Point(0, 1), JulianDayConversions.FromUniformJulianDayExact(R(4881175, 2), Scale)));
        Row("J02", () => Assert.AreEqual(Point(0, 1), JulianDayConversions.FromUniformModifiedJulianDayExact(R(40587, 1), Scale)));
        Row("J03", () => Assert.AreEqual(Point(43200, 1), JulianDayConversions.FromUniformJulianDayExact(R(2440588, 1), Scale)));
        Row("J04", () => Assert.AreEqual(Point(-43200, 1), JulianDayConversions.FromUniformModifiedJulianDayExact(R(81173, 2), Scale)));
        Row("J05", () => Assert.AreEqual(Point(946728000, 1), JulianDayConversions.FromUniformJulianDayExact(R(2451545, 1), Scale)));
        Assert.AreEqual(R(4881175, 2), JulianDayConversions.ToUniformJulianDayExact(Point(0, 1)));
        Assert.AreEqual(R(40587, 1), JulianDayConversions.ToUniformModifiedJulianDayExact(Point(0, 1)));
        Assert.AreEqual(R(2440588, 1), JulianDayConversions.ToUniformJulianDayExact(Point(43200, 1)));
        Assert.AreEqual(R(81173, 2), JulianDayConversions.ToUniformModifiedJulianDayExact(Point(-43200, 1)));
        Assert.AreEqual(R(2451545, 1), JulianDayConversions.ToUniformJulianDayExact(Point(946728000, 1)));
    }

    [TestMethod]
    public void SignedCoordinatesAndNonterminatingFractionsAreExact()
    {
        Assert.AreEqual(Point(-210866760000L, 1), JulianDayConversions.FromUniformJulianDayExact(R(0, 1), Scale));
        Assert.AreEqual(Point(-210866803200L, 1), JulianDayConversions.FromUniformJulianDayExact(R(-1, 2), Scale));
        Assert.AreEqual(Point(-3506716800L, 1), JulianDayConversions.FromUniformModifiedJulianDayExact(R(0, 1), Scale));
        Assert.AreEqual(Point(-3506760000L, 1), JulianDayConversions.FromUniformModifiedJulianDayExact(R(-1, 2), Scale));
        Assert.AreEqual(Point(86400, 7), JulianDayConversions.FromUniformJulianDayExact(R(34168227, 14), Scale));
        Assert.AreEqual(Point(-86400, 7), JulianDayConversions.FromUniformModifiedJulianDayExact(R(284108, 7), Scale));
        foreach (var instant in new[] { Point(-1, 7), Point(1, 3), Point(1, 10000000000L), Point(-86400, 7), Point(43200, 1) })
        {
            var jd = JulianDayConversions.ToUniformJulianDayExact(instant);
            var mjd = JulianDayConversions.ToUniformModifiedJulianDayExact(instant);
            Assert.AreEqual(R(4800001, 2), jd - mjd);
            Assert.AreEqual(instant, JulianDayConversions.FromUniformJulianDayExact(jd, Scale));
            Assert.AreEqual(instant, JulianDayConversions.FromUniformModifiedJulianDayExact(mjd, Scale));
        }
    }

    [TestMethod]
    public void ExactInverseDoesNotDependOnCivilOrInt64Ranges()
    {
        foreach (var day in new[] { R(-1, 7), R(0, 1), R(1, 7), R(2451545, 1), R(BigInteger.One << 120, 1), R(-(BigInteger.One << 120), 1) })
        {
            var jd = JulianDayConversions.FromUniformJulianDayExact(day, Scale);
            var mjd = JulianDayConversions.FromUniformModifiedJulianDayExact(day, Scale);
            Assert.AreEqual(Scale, jd.ScaleId);
            Assert.AreEqual(Scale, mjd.ScaleId);
            Assert.AreEqual(day, JulianDayConversions.ToUniformJulianDayExact(jd));
            Assert.AreEqual(day, JulianDayConversions.ToUniformModifiedJulianDayExact(mjd));
        }
        var outsideCivil = Point(BigInteger.One << 120, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => OffsetCivilDateTime.FromInstant(outsideCivil, new FixedUtcOffset(0)));
        Assert.AreEqual(outsideCivil, JulianDayConversions.FromUniformJulianDayExact(JulianDayConversions.ToUniformJulianDayExact(outsideCivil), Scale));
        Assert.AreEqual(outsideCivil, JulianDayConversions.FromUniformModifiedJulianDayExact(JulianDayConversions.ToUniformModifiedJulianDayExact(outsideCivil), Scale));
    }

    [TestMethod]
    public void NormalizedInputAndOutputBudgetsRemainIndependent()
    {
        var tooWide = R(BigInteger.One << 2048, 1);
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.FromUniformJulianDayExact(tooWide, Scale));
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.FromUniformModifiedJulianDayExact(tooWide, Scale));
        var admittedDay = R(BigInteger.One << 2047, 1);
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.FromUniformJulianDayExact(admittedDay, Scale));
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.FromUniformModifiedJulianDayExact(admittedDay, Scale));
        var denominator = (BigInteger.One << 2048) - 3;
        var admittedInstant = Point(1, denominator);
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.ToUniformJulianDayExact(admittedInstant));
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.ToUniformModifiedJulianDayExact(admittedInstant));
        Assert.AreEqual(R(1, denominator), admittedInstant.EpochSeconds);

        var nearBoundary = R(BigInteger.One << 2020, 1);
        Assert.AreEqual(nearBoundary, JulianDayConversions.ToUniformJulianDayExact(JulianDayConversions.FromUniformJulianDayExact(nearBoundary, Scale)));
        Assert.AreEqual(nearBoundary, JulianDayConversions.ToUniformModifiedJulianDayExact(JulianDayConversions.FromUniformModifiedJulianDayExact(nearBoundary, Scale)));

        // The intermediate subtraction denominator may exceed the scalar
        // limit and then normalize. A half-origin with a 2048-bit denominator
        // is independently exercised through the reused checked substrate.
        var wideDenominator = BigInteger.One << 2047;
        var tinyDay = R(1, wideDenominator);
        var difference = ExactRationalBudget.Add(tinyDay, R(-4881175, 2), 4096);
        Assert.AreEqual(R(1 - 4881175 * (wideDenominator / 2), wideDenominator), difference);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactRationalBudget.Add(tinyDay, R(-4881175, 2), 2048));
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.FromUniformJulianDayExact(tinyDay, Scale));
        Assert.ThrowsExactly<ArithmeticException>(() => JulianDayConversions.FromUniformModifiedJulianDayExact(tinyDay, Scale));
        Assert.AreEqual(R(1, wideDenominator), tinyDay);

        // A near-boundary admitted rational day with exact subday displacement.
        var d = BigInteger.One << 2025;
        var day = R(4881175 * (d / 2) + 1, d);
        var expected = Point(675, BigInteger.One << 2018);
        Assert.AreEqual(expected, JulianDayConversions.FromUniformJulianDayExact(day, Scale));
        Assert.AreEqual(day, JulianDayConversions.ToUniformJulianDayExact(expected));
        Console.WriteLine("MATH-RS828-JULIAN-BUDGET|inputAndOutputRefused=true|admittedRoundTrip=true|PASS");
    }

    [TestMethod]
    public void ScaleAuthorityIsMandatoryBeforeArithmetic()
    {
        var tooWide = R(BigInteger.One << 2048, 1);
        Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentNullException>(() => JulianDayConversions.FromUniformJulianDayExact(tooWide, null!)).ParamName);
        Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentNullException>(() => JulianDayConversions.FromUniformModifiedJulianDayExact(tooWide, null!)).ParamName);
        foreach (var scale in new[] { "", "tt", "ut1", "tdb", "tai", "utc", "gps", Scale + " ", Scale.ToUpperInvariant() })
        {
            Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentException>(() => JulianDayConversions.FromUniformJulianDayExact(tooWide, scale)).ParamName);
            Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentException>(() => JulianDayConversions.FromUniformModifiedJulianDayExact(tooWide, scale)).ParamName);
        }
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => JulianDayConversions.ToUniformJulianDayExact(null!)).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => JulianDayConversions.ToUniformModifiedJulianDayExact(null!)).ParamName);
    }
}
