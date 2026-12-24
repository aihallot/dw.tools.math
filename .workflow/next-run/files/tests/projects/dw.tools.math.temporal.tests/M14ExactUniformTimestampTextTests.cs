using System.Globalization;
using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactUniformTimestampTextTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    private static TemporalInstant Point(BigInteger n, BigInteger d) => new(Scale, new ExactRational(n, d));
    private static TemporalInstant Parse(string text) => UniformTimestampText.ParseExact(text, Scale);

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS826-ORACLE|id=" + id + "|PASS");
    }

    private static void CheckExact(string text, TemporalInstant expected, string canonical)
    {
        var instant = Parse(text);
        Assert.AreEqual(expected, instant);
        Assert.AreEqual(canonical, UniformTimestampText.FormatExact(instant));
        Assert.AreEqual(expected, Parse(canonical));
    }

    [TestMethod]
    public void LiteralTimestampCoordinatesAndCanonicalLabels()
    {
        Row("S01", () => CheckExact("1970-01-01T00:00:00Z", Point(0, 1), "1970-01-01T00:00:00Z"));
        Row("S02", () => CheckExact("1969-12-31T23:59:59.999999999Z", Point(-1, 1000000000), "1969-12-31T23:59:59.999999999Z"));
        Row("S03", () => CheckExact("2024-01-01T00:00:00+02:00", Point(1704060000, 1), "2023-12-31T22:00:00Z"));
        Row("S04", () => CheckExact("1970-01-01T00:00:00.000000001Z", Point(1, 1000000000), "1970-01-01T00:00:00.000000001Z"));
    }

    [TestMethod]
    public void FrozenRefusalsRejectSyntaxAndInexactRendering()
    {
        Row("S05", () => Assert.ThrowsExactly<FormatException>(() => Parse("1970-01-01T00:00:00")));
        Row("S06", () => Assert.ThrowsExactly<FormatException>(() => Parse("1970-01-01T00:00:00-00:00")));
        Row("S07", () => Assert.ThrowsExactly<FormatException>(() => Parse("2016-12-31T23:59:60Z")));
        Row("S08", () => Assert.ThrowsExactly<FormatException>(() => Parse("1900-02-29T00:00:00Z")));
        Row("S09", () => Assert.ThrowsExactly<ArithmeticException>(() => UniformTimestampText.FormatExact(Point(1, 3))));
        Row("S10", () => Assert.ThrowsExactly<FormatException>(() => Parse("1970-01-01T00:00:00+18:01")));
        Row("S11", () => Assert.ThrowsExactly<FormatException>(() => Parse("1970-01-01T24:00:00Z")));
    }

    [TestMethod]
    public void StrictAsciiGrammarRejectsUnqualifiedAlternatives()
    {
        string[] invalid =
        [
            "", "1970-01-01t00:00:00Z", "1970-01-01T00:00:00z",
            "1970-01-01 00:00:00Z", " 1970-01-01T00:00:00Z", "1970-01-01T00:00:00Z ",
            "1970-01-01T00:00:00Z\n", "19700101T000000Z", "1970-001T00:00:00Z",
            "1970-W01-4T00:00:00Z", "+01970-01-01T00:00:00Z", "10000-01-01T00:00:00Z",
            "1970-01-01T00:00Z", "1970-01-01T00:60:00Z", "1970-01-01T00:00:00,Z",
            "1970-01-01T00:00:00,1Z", "1970-01-01T00:00:00.Z", "1970-01-01T00:00:00.",
            "1970-01-01T00:00:00.1234567890Z", "1970-01-01T00:00:00.123456789",
            "1970-01-01T00:00:00+0000", "1970-01-01T00:00:00+00:00:01",
            "1970-01-01T00:00:00+00:60", "1970-01-01T00:00:00-18:01", "1970-01-01T00:00:00+19:00",
            "1970-01-01T00:00:00Z[Europe/Brussels]", "1970-01-01T00:00:00.١Z",
            "１９７０-01-01T00:00:00Z", "1970-01-01T00:00:00−01:00",
            "0000-01-01T00:00:00Z", "1970-00-01T00:00:00Z", "1970-13-01T00:00:00Z",
            "1970-04-31T00:00:00Z", "1970-01-00T00:00:00Z"
        ];
        foreach (var text in invalid)
            Assert.ThrowsExactly<FormatException>(() => Parse(text), text);
        Console.WriteLine("MATH-RS826-TEXT-GRAMMAR|invalidCases=" + invalid.Length + "|PASS");
    }

    [TestMethod]
    public void ExplicitOffsetBoundsAndCanonicalCivilRangeRemainDistinct()
    {
        CheckExact("1970-01-01T00:00:00+18:00", Point(-64800, 1), "1969-12-31T06:00:00Z");
        CheckExact("1970-01-01T00:00:00-18:00", Point(64800, 1), "1970-01-01T18:00:00Z");
        CheckExact("1970-01-01T00:00:00+00:00", Point(0, 1), "1970-01-01T00:00:00Z");
        CheckExact("1970-01-01T00:00:00.123456789+05:30",
            Point(-19800000000000L + 123456789L, 1000000000), "1969-12-31T18:30:00.123456789Z");
        CheckExact("0001-01-01T00:00:00Z", Point(-62135596800L, 1), "0001-01-01T00:00:00Z");
        var maximum = Point(new BigInteger(253402300799L) * 1000000000 + 999999999, 1000000000);
        CheckExact("9999-12-31T23:59:59.999999999Z", maximum, "9999-12-31T23:59:59.999999999Z");
        var before = Parse("0001-01-01T00:00:00+18:00");
        var after = Parse("9999-12-31T23:59:59-18:00");
        Assert.AreEqual(Point(-62135661600L, 1), before);
        Assert.AreEqual(Point(253402365599L, 1), after);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformTimestampText.FormatExact(before));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformTimestampText.FormatExact(after));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => UniformTimestampText.FormatExact(Point(BigInteger.One << 2047, 1)));
        Console.WriteLine("MATH-RS826-TEXT-RANGE|offsetBounds=true|asymmetricCivilRange=true|PASS");
    }

    [TestMethod]
    public void CanonicalFractionIsExactRatherThanAnInferredDisplayPrecision()
    {
        CheckExact("1970-01-01T00:00:00.000000000Z", Point(0, 1), "1970-01-01T00:00:00Z");
        CheckExact("1970-01-01T00:00:00.125000000Z", Point(1, 8), "1970-01-01T00:00:00.125Z");
        CheckExact("1970-01-01T00:00:00.1Z", Point(1, 10), "1970-01-01T00:00:00.1Z");
        CheckExact("1970-01-01T00:00:00.001200000Z", Point(3, 2500), "1970-01-01T00:00:00.0012Z");
        Assert.ThrowsExactly<ArithmeticException>(() => UniformTimestampText.FormatExact(Point(1, 10000000000L)));
        Assert.ThrowsExactly<ArithmeticException>(() => UniformTimestampText.FormatExact(Point(-1, 7)));
        Assert.ThrowsExactly<ArithmeticException>(() => UniformTimestampText.FormatExact(Point(1, BigInteger.One << 2047)));
    }

    [TestMethod]
    public void ScaleAuthorityAndInvariantCultureRemainExplicit()
    {
        Assert.AreEqual("text", Assert.ThrowsExactly<ArgumentNullException>(() => UniformTimestampText.ParseExact(null!, Scale)).ParamName);
        Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentNullException>(() => UniformTimestampText.ParseExact("1970-01-01T00:00:00Z", null!)).ParamName);
        Assert.AreEqual("instant", Assert.ThrowsExactly<ArgumentNullException>(() => UniformTimestampText.FormatExact(null!)).ParamName);
        foreach (var scale in new[] { "", "utc", "gps", "tai", Scale + " ", "Uniform-Unix-Seconds-v1" })
            Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentException>(() => UniformTimestampText.ParseExact("1970-01-01T00:00:00Z", scale)).ParamName);

        var previous = CultureInfo.CurrentCulture;
        try
        {
            foreach (var name in new[] { "fr-FR", "ar-SA" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
                CheckExact("2000-02-29T00:00:00.125Z", Point(7614259201L, 8), "2000-02-29T00:00:00.125Z");
            }
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
        Console.WriteLine("MATH-RS826-TEXT-AUTHORITY|scaleExplicit=true|invariantCulture=true|PASS");
    }
}
