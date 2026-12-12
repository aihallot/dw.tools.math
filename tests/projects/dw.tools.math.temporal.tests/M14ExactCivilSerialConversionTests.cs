using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactCivilSerialConversionTests
{
    private const string Scale = "uniform-unix-seconds-v1";
    private const ExcelDateSystem E1900 = ExcelDateSystem.Excel1900;
    private const ExcelDateSystem E1904 = ExcelDateSystem.Excel1904;

    private static ExactRational R(BigInteger n, BigInteger d) => new(n, d);
    private static CivilDateTime Label(int y, int m, int d, long seconds = 0, long denominator = 1) =>
        new(new CivilDate(y, m, d), new CivilTime(R(seconds, denominator)));

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine("MATH-RS827-ORACLE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void LiteralOleCoordinatesAndCanonicalInverse()
    {
        Row("O01", () => Assert.AreEqual(Label(1899, 12, 30), CivilSerialConversions.FromOleExact(R(0, 1))));
        Row("O02", () => Assert.AreEqual(Label(1899, 12, 30, 21600), CivilSerialConversions.FromOleExact(R(1, 4))));
        Row("O03", () => Assert.AreEqual(Label(1899, 12, 30, 21600), CivilSerialConversions.FromOleExact(R(-1, 4))));
        Row("O04", () => Assert.AreEqual(Label(1899, 12, 29, 21600), CivilSerialConversions.FromOleExact(R(-5, 4))));
        Row("O05", () =>
        {
            Assert.AreEqual(R(1, 4), CivilSerialConversions.ToOleCanonicalExact(Label(1899, 12, 30, 21600)));
            Assert.AreEqual(R(1, 4), CivilSerialConversions.ToOleCanonicalExact(CivilSerialConversions.FromOleExact(R(-1, 4))));
        });
        Assert.AreEqual(R(-5, 4), CivilSerialConversions.ToOleCanonicalExact(Label(1899, 12, 29, 21600)));
        Assert.AreEqual(R(0, 1), CivilSerialConversions.ToOleCanonicalExact(Label(1899, 12, 30)));
        Assert.AreEqual(R(5, 4), CivilSerialConversions.ToOleCanonicalExact(Label(1899, 12, 31, 21600)));
    }

    [TestMethod]
    public void LiteralExcelDateSystemsAndPhantomDayRefusal()
    {
        Row("E01", () => Assert.AreEqual(Label(1900, 1, 1), CivilSerialConversions.FromExcelExact(R(1, 1), E1900)));
        Row("E02", () => Assert.AreEqual(Label(1900, 2, 28), CivilSerialConversions.FromExcelExact(R(59, 1), E1900)));
        Row("E03", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(R(60, 1), E1900)));
        Row("E04", () => Assert.AreEqual(Label(1900, 3, 1), CivilSerialConversions.FromExcelExact(R(61, 1), E1900)));
        Row("E05", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(R(121, 2), E1900)));
        Row("E06", () => Assert.AreEqual(Label(1904, 1, 1), CivilSerialConversions.FromExcelExact(R(0, 1), E1904)));
        Row("E07", () => Assert.AreEqual(Label(1904, 1, 1, 43200), CivilSerialConversions.FromExcelExact(R(1, 2), E1904)));
        Row("E08", () =>
        {
            Assert.AreEqual(Label(1904, 1, 1), CivilSerialConversions.FromExcelExact(R(1462, 1), E1900));
            Assert.AreEqual(Label(1904, 1, 1), CivilSerialConversions.FromExcelExact(R(0, 1), E1904));
        });
        Assert.AreEqual(R(119, 2), CivilSerialConversions.ToExcelExact(Label(1900, 2, 28, 43200), E1900));
        Assert.AreEqual(R(123, 2), CivilSerialConversions.ToExcelExact(Label(1900, 3, 1, 43200), E1900));
        Assert.AreEqual(R(1462, 1), CivilSerialConversions.ToExcelExact(Label(1904, 1, 1), E1900));
        Assert.AreEqual(R(0, 1), CivilSerialConversions.ToExcelExact(Label(1904, 1, 1), E1904));
        Assert.AreEqual(Label(1900, 2, 28, 518400, 7), CivilSerialConversions.FromExcelExact(R(419, 7), E1900));
        Assert.AreEqual(Label(1900, 3, 1, 86400, 7), CivilSerialConversions.FromExcelExact(R(428, 7), E1900));
        foreach (var serial in new[] { R(421, 7), R(426, 7), R(60999999, 1000000) })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(serial, E1900));
    }

    [TestMethod]
    public void OleRangeAndExactInversePreserveTheSelectedNegativeConvention()
    {
        Assert.AreEqual(Label(100, 1, 1), CivilSerialConversions.FromOleExact(R(-657434, 1)));
        Assert.AreEqual(Label(100, 1, 1, 43200), CivilSerialConversions.FromOleExact(R(-1314869, 2)));
        Assert.AreEqual(Label(9999, 12, 31, 43200), CivilSerialConversions.FromOleExact(R(5916931, 2)));
        foreach (var serial in new[] { R(-657434, 1), R(-1314869, 2), R(-8, 7), R(0, 1), R(1, 7), R(5916931, 2) })
            Assert.AreEqual(serial, CivilSerialConversions.ToOleCanonicalExact(CivilSerialConversions.FromOleExact(serial)));
        foreach (var serial in new[] { R(-657435, 1), R(-657436, 1), R(2958466, 1), R(2958467, 1) })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromOleExact(serial));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.ToOleCanonicalExact(Label(99, 12, 31)));
        Assert.AreEqual(Label(1899, 12, 29, 86400, 7), CivilSerialConversions.FromOleExact(R(-8, 7)));
        Assert.AreEqual(Label(1899, 12, 30, 86400, 7), CivilSerialConversions.FromOleExact(R(-1, 7)));
        Assert.AreEqual(R(1, 7), CivilSerialConversions.ToOleCanonicalExact(Label(1899, 12, 30, 86400, 7)));
    }

    [TestMethod]
    public void ExcelRangeAndBothExactInversesRemainDistinct()
    {
        Assert.AreEqual(Label(9999, 12, 31, 43200), CivilSerialConversions.FromExcelExact(R(5916931, 2), E1900));
        Assert.AreEqual(Label(9999, 12, 31, 43200), CivilSerialConversions.FromExcelExact(R(5914007, 2), E1904));
        foreach (var serial in new[] { R(1, 1), R(8, 7), R(419, 7), R(61, 1), R(428, 7), R(1462, 1), R(5916931, 2) })
            Assert.AreEqual(serial, CivilSerialConversions.ToExcelExact(CivilSerialConversions.FromExcelExact(serial, E1900), E1900));
        foreach (var serial in new[] { R(0, 1), R(1, 7), R(8, 7), R(5914007, 2) })
            Assert.AreEqual(serial, CivilSerialConversions.ToExcelExact(CivilSerialConversions.FromExcelExact(serial, E1904), E1904));
        Assert.AreEqual(R(1462, 1) + R(1, 7),
            CivilSerialConversions.ToExcelExact(Label(1904, 1, 1, 86400, 7), E1900));
        Assert.AreEqual(R(1, 7), CivilSerialConversions.ToExcelExact(Label(1904, 1, 1, 86400, 7), E1904));
        foreach (var serial in new[] { R(-1, 1), R(0, 1), R(1, 2), R(2958466, 1) })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(serial, E1900));
        foreach (var serial in new[] { R(-1, 7), R(-1, 1), R(2957004, 1) })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(serial, E1904));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.ToExcelExact(Label(1899, 12, 31), E1900));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.ToExcelExact(Label(1903, 12, 31), E1904));
    }

    [TestMethod]
    public void InvalidAuthorityAndNormalizedResourceRefusalsAreExplicit()
    {
        CollectionAssert.AreEqual(new[] { "Excel1900", "Excel1904" }, Enum.GetNames<ExcelDateSystem>());
        CollectionAssert.AreEqual(new[] { 1, 2 }, Enum.GetValues<ExcelDateSystem>().Select(value => (int)value).ToArray());
        foreach (var system in new[] { default(ExcelDateSystem), (ExcelDateSystem)(-1), (ExcelDateSystem)3, (ExcelDateSystem)int.MaxValue })
        {
            Assert.AreEqual("system", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.FromExcelExact(R(1, 1), system)).ParamName);
            Assert.AreEqual("system", Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CivilSerialConversions.ToExcelExact(Label(1904, 1, 1), system)).ParamName);
        }
        Assert.AreEqual("civil", Assert.ThrowsExactly<ArgumentNullException>(() => CivilSerialConversions.ToOleCanonicalExact(null!)).ParamName);
        Assert.AreEqual("civil", Assert.ThrowsExactly<ArgumentNullException>(() => CivilSerialConversions.ToExcelExact(null!, E1900)).ParamName);
        var oversized = R(1, BigInteger.One << 2048);
        Assert.ThrowsExactly<ArithmeticException>(() => CivilSerialConversions.FromOleExact(oversized));
        Assert.ThrowsExactly<ArithmeticException>(() => CivilSerialConversions.FromExcelExact(oversized, E1904));
        var denominator = (BigInteger.One << 2048) - 3;
        var nearHalf = R(BigInteger.One << 2047, denominator);
        Assert.ThrowsExactly<ArithmeticException>(() => CivilSerialConversions.FromOleExact(nearHalf));
        Assert.ThrowsExactly<ArithmeticException>(() => CivilSerialConversions.FromExcelExact(nearHalf, E1904));
        var tiny = new CivilTime(R(1, denominator));
        Assert.ThrowsExactly<ArithmeticException>(() => CivilSerialConversions.ToOleCanonicalExact(new CivilDateTime(new CivilDate(1899, 12, 30), tiny)));
        Assert.ThrowsExactly<ArithmeticException>(() => CivilSerialConversions.ToExcelExact(new CivilDateTime(new CivilDate(1904, 1, 1), tiny), E1904));
        var tinySerial = R(1, denominator);
        Assert.AreEqual(tinySerial, CivilSerialConversions.ToOleCanonicalExact(CivilSerialConversions.FromOleExact(tinySerial)));
        Assert.AreEqual(tinySerial, CivilSerialConversions.ToExcelExact(CivilSerialConversions.FromExcelExact(tinySerial, E1904), E1904));
        Console.WriteLine("MATH-RS827-SERIAL-BUDGET|inputAndOutputRefused=true|exactTinyRoundTrip=true|PASS");
    }

    [TestMethod]
    public void CivilLabelsRequireSeparateExplicitInstantProjection()
    {
        var expected = new TemporalInstant(Scale, R(0, 1));
        var ole = CivilSerialConversions.FromOleExact(R(25569, 1));
        var excel = CivilSerialConversions.FromExcelExact(R(25569, 1), E1900);
        Assert.AreEqual(Label(1970, 1, 1), ole);
        Assert.AreEqual(ole, excel);
        Assert.AreEqual(expected, new OffsetCivilDateTime(ole, new FixedUtcOffset(0)).ToInstant(Scale));
        Assert.AreEqual(new TemporalInstant(Scale, R(-3600, 1)), new OffsetCivilDateTime(excel, new FixedUtcOffset(3600)).ToInstant(Scale));
        Assert.ThrowsExactly<ArgumentException>(() => new OffsetCivilDateTime(excel, new FixedUtcOffset(0)).ToInstant("utc"));
    }
}
