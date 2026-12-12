using System.Globalization;
using System.Numerics;
using System.Reflection;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14RepresentationBoundaryTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    private static ExactRational R(BigInteger numerator, BigInteger denominator) => new(numerator, denominator);
    private static TemporalInstant Point(BigInteger numerator, BigInteger denominator) => new(Scale, R(numerator, denominator));
    private static CivilDateTime Civil(int year, int month, int day, ExactRational seconds) =>
        new(new CivilDate(year, month, day), new CivilTime(seconds));

    private static (string Name, Func<string, TemporalInstant> Import)[] ScaleImports() =>
    [
        ("instant", scale => new TemporalInstant(scale, ExactRational.Zero)),
        ("offset civil", scale => new OffsetCivilDateTime(Civil(1970, 1, 1, ExactRational.Zero), new FixedUtcOffset(0)).ToInstant(scale)),
        ("CLR", scale => ClrTickConversions.FromUniformCivilTicks(621355968000000000L, scale)),
        ("text", scale => UniformTimestampText.ParseExact("1970-01-01T00:00:00Z", scale)),
        ("JD", scale => JulianDayConversions.FromUniformJulianDayExact(R(4881175, 2), scale)),
        ("MJD", scale => JulianDayConversions.FromUniformModifiedJulianDayExact(R(40587, 1), scale)),
        ("NTP", scale => NtpFieldConversions.FromUniformNtpExact(new UniformNtpFields(0, 2208988800U, 0), scale))
    ];

    private static void RefuseScale(string scale)
    {
        foreach (var (name, import) in ScaleImports())
        {
            var error = Assert.ThrowsExactly<ArgumentException>(() => import(scale), name);
            Assert.AreEqual("scaleId", error.ParamName, name);
        }
    }

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS830-ORACLE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void UnsupportedGpsTaiAndLeapAwareUtcAreRefusedByEveryScaleImport()
    {
        Row("X01", () =>
        {
            RefuseScale("gps");
            var label = new OffsetCivilDateTime(Civil(1980, 1, 6, ExactRational.Zero), new FixedUtcOffset(0));
            Assert.AreEqual(Point(315964800, 1), label.ToInstant(Scale));
            Assert.ThrowsExactly<ArgumentException>(() => label.ToInstant("gps"));
            Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant("gps", ExactRational.Zero));
        });
        Row("X02", () => RefuseScale("tai"));
        Row("X03", () =>
        {
            RefuseScale("utc");
            Assert.ThrowsExactly<FormatException>(() => UniformTimestampText.ParseExact("2016-12-31T23:59:60Z", Scale));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilTime(R(86400, 1)));
        });
        foreach (var (name, import) in ScaleImports())
        {
            Assert.AreEqual(Point(0, 1), import(Scale), name);
            Assert.AreEqual("scaleId", Assert.ThrowsExactly<ArgumentNullException>(() => import(null!), name).ParamName, name);
        }
        foreach (var alias in new[] { "", " ", "tt", "ut1", "tdb", "ntp", Scale + " ", Scale.ToUpperInvariant() })
            RefuseScale(alias);
        Console.WriteLine("MATH-RS830-SCALE-MATRIX|importPaths=7|unsupportedScales=3|aliases=8|null=true|PASS");
    }

    [TestMethod]
    public void FixedOffsetsAreCoordinatesRatherThanNamedZoneRules()
    {
        var civil = Civil(1970, 1, 1, ExactRational.Zero);
        var zero = new OffsetCivilDateTime(civil, new FixedUtcOffset(0)).ToInstant(Scale);
        var east = new OffsetCivilDateTime(civil, new FixedUtcOffset(3600)).ToInstant(Scale);
        var west = new OffsetCivilDateTime(civil, new FixedUtcOffset(-3600)).ToInstant(Scale);
        Assert.AreEqual(Point(0, 1), zero);
        Assert.AreEqual(Point(-3600, 1), east);
        Assert.AreEqual(Point(3600, 1), west);
        Assert.AreEqual(R(-7200, 1), east.DifferenceFrom(west).Seconds);
        Assert.ThrowsExactly<FormatException>(() => UniformTimestampText.ParseExact("1970-01-01T00:00:00", Scale));
        Assert.ThrowsExactly<FormatException>(() => UniformTimestampText.ParseExact("1970-01-01T00:00:00Z[Europe/Brussels]", Scale));
        Console.WriteLine("MATH-RS830-ZONE-BOUNDARY|fixedOffset=true|namedZoneResolution=deferred-C04|PASS");
    }

    private static void CheckExactRepresentations()
    {
        var expected = Point(-1, 2);
        Assert.AreEqual(expected, UniformUnixTimeConversions.FromCount(-500, UnixTimeUnit.Milliseconds));
        var unix = UniformUnixTimeConversions.ToCountExact(expected, UnixTimeUnit.Milliseconds);
        Assert.AreEqual(ExactInt64ScaleStatus.Success, unix.Status);
        Assert.AreEqual((long?)-500, unix.Value);
        Assert.AreEqual(expected, ClrTickConversions.FromUniformCivilTicks(621355967995000000L, Scale));
        Assert.AreEqual(621355967995000000L, ClrTickConversions.ToUniformCivilTicksExact(expected));
        Assert.AreEqual(expected, UniformTimestampText.ParseExact("1970-01-01T00:59:59.5+01:00", Scale));
        Assert.AreEqual("1969-12-31T23:59:59.5Z", UniformTimestampText.FormatExact(expected));

        var jd = R(4881175L * 86400 - 1, 172800);
        var mjd = R(40587L * 172800 - 1, 172800);
        Assert.AreEqual(expected, JulianDayConversions.FromUniformJulianDayExact(jd, Scale));
        Assert.AreEqual(expected, JulianDayConversions.FromUniformModifiedJulianDayExact(mjd, Scale));
        Assert.AreEqual(jd, JulianDayConversions.ToUniformJulianDayExact(expected));
        Assert.AreEqual(mjd, JulianDayConversions.ToUniformModifiedJulianDayExact(expected));

        var ntp = new UniformNtpFields(0, 2208988799U, 2147483648U);
        Assert.AreEqual(expected, NtpFieldConversions.FromUniformNtpExact(ntp, Scale));
        Assert.AreEqual(ntp, NtpFieldConversions.ToUniformNtpExact(expected));
        var otherEra = NtpFieldConversions.FromUniformNtpExact(new UniformNtpFields(1, ntp.Seconds, ntp.Fraction), Scale);
        Assert.AreEqual(R(4294967296L, 1), otherEra.DifferenceFrom(expected).Seconds);

        var civil = Civil(1969, 12, 31, R(172799, 2));
        var ole = R(25569L * 172800 - 1, 172800);
        var excel1904 = R(24107L * 172800 - 1, 172800);
        Assert.AreEqual(civil, CivilSerialConversions.FromOleExact(ole));
        Assert.AreEqual(civil, CivilSerialConversions.FromExcelExact(ole, ExcelDateSystem.Excel1900));
        Assert.AreEqual(civil, CivilSerialConversions.FromExcelExact(excel1904, ExcelDateSystem.Excel1904));
        Assert.AreEqual(ole, CivilSerialConversions.ToOleCanonicalExact(civil));
        Assert.AreEqual(ole, CivilSerialConversions.ToExcelExact(civil, ExcelDateSystem.Excel1900));
        Assert.AreEqual(excel1904, CivilSerialConversions.ToExcelExact(civil, ExcelDateSystem.Excel1904));
        Assert.AreEqual(expected, new OffsetCivilDateTime(civil, new FixedUtcOffset(0)).ToInstant(Scale));
    }

    [TestMethod]
    public void CrossFamilyCoordinatesRepeatAcrossCultureWithExplicitAuthority()
    {
        Row("X05", () =>
        {
            var original = CultureInfo.CurrentCulture;
            try
            {
                foreach (var name in new[] { "en-US", "fr-FR", "ar-SA" })
                {
                    CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(name);
                    CheckExactRepresentations();
                    Assert.ThrowsExactly<FormatException>(() => UniformTimestampText.ParseExact("1969-12-31T23:59:59.5", Scale));
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(ExactRational.One, default));
                }
            }
            finally
            {
                CultureInfo.CurrentCulture = original;
            }
        });
        Console.WriteLine("MATH-RS830-CROSS-FAMILY|cultures=3|explicitEra=true|explicitOffset=true|PASS");
    }

    [TestMethod]
    public void ExactPathsRefuseLossAndRoundedPathRetainsImmutableProvenance()
    {
        Row("X06", () =>
        {
            var source = Point(-1, 3);
            var exact = UniformUnixTimeConversions.ToCountExact(source, UnixTimeUnit.Milliseconds);
            Assert.AreEqual(ExactInt64ScaleStatus.NonIntegral, exact.Status);
            Assert.IsNull(exact.Value);
            Assert.ThrowsExactly<ArithmeticException>(() => ClrTickConversions.ToUniformCivilTicksExact(source));
            Assert.ThrowsExactly<ArithmeticException>(() => UniformTimestampText.FormatExact(source));
            Assert.ThrowsExactly<ArithmeticException>(() => NtpFieldConversions.ToUniformNtpExact(source));
            Assert.AreEqual(source, JulianDayConversions.FromUniformJulianDayExact(JulianDayConversions.ToUniformJulianDayExact(source), Scale));
            Assert.AreEqual(source, JulianDayConversions.FromUniformModifiedJulianDayExact(JulianDayConversions.ToUniformModifiedJulianDayExact(source), Scale));

            var floor = UniformUnixTimeConversions.ToCountRounded(source, UnixTimeUnit.Milliseconds, DecimalRoundingMode.Floor);
            var ceiling = UniformUnixTimeConversions.ToCountRounded(source, UnixTimeUnit.Milliseconds, DecimalRoundingMode.Ceiling);
            Assert.AreSame(source, floor.Source);
            Assert.AreSame(source, ceiling.Source);
            Assert.AreEqual(-334L, floor.Count);
            Assert.AreEqual(-333L, ceiling.Count);
            Assert.AreEqual(Point(-167, 500), floor.Represented);
            Assert.AreEqual(Point(-333, 1000), ceiling.Represented);
            Assert.AreEqual(R(-1, 1500), floor.Error.Seconds);
            Assert.AreEqual(R(1, 3000), ceiling.Error.Seconds);
            foreach (var rounded in new[] { floor, ceiling })
            {
                Assert.AreEqual(UnixTimeUnit.Milliseconds, rounded.Unit);
                Assert.AreEqual(R(1, 1000), rounded.ResolutionSeconds);
                Assert.AreEqual(Scale, rounded.Source.ScaleId);
                Assert.AreEqual(Scale, rounded.Represented.ScaleId);
                Assert.AreEqual(rounded.Represented.DifferenceFrom(rounded.Source), rounded.Error);
                Assert.IsFalse(rounded.IsExact);
            }
            Assert.AreEqual(DecimalRoundingMode.Floor, floor.Rounding);
            Assert.AreEqual(DecimalRoundingMode.Ceiling, ceiling.Rounding);
            var alreadyExact = UniformUnixTimeConversions.ToCountRounded(Point(-1, 2), UnixTimeUnit.Milliseconds, DecimalRoundingMode.Floor);
            Assert.IsTrue(alreadyExact.IsExact);
            Assert.AreEqual(ExactRational.Zero, alreadyExact.Error.Seconds);

            var type = typeof(UnixTimeRoundedResult);
            Assert.IsTrue(type.IsSealed);
            Assert.AreEqual(0, type.GetConstructors().Length);
            var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
            CollectionAssert.AreEquivalent(new[] { "Count", "Unit", "Rounding", "Source", "Represented", "Error", "ResolutionSeconds", "IsExact" },
                properties.Select(property => property.Name).ToArray());
            Assert.IsTrue(properties.All(property => property.GetMethod is { IsPublic: true } && !property.CanWrite));
            Assert.AreEqual(Point(-1, 3), source);
        });
    }
}
