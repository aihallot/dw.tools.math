using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

// The expected coordinates and exception kinds are literal independent oracle values,
// not values derived by the implementation under test. Compiler-only rows are separate.
[TestClass]
public sealed class M14IndependentTemporalReferenceTests
{
    private const string Scale = "uniform-unix-seconds-v1";
    private static SignedElapsedDuration Elapsed(int n, int d = 1) => new(new ExactRational(n, d));
    private static TemporalInstant Point(int n, int d = 1) => new(Scale, new ExactRational(n, d));
    private static InstantInterval Range(int start, int end) => new(Point(start), Point(end));
    private static OffsetCivilDateTime Label(int y, int m, int d, int n, int denominator, int offset) =>
        new(new CivilDateTime(new CivilDate(y, m, d), new CivilTime(new ExactRational(n, denominator))), new FixedUtcOffset(offset));

    private static void Scalar(ExactRational actual, BigInteger n, BigInteger d)
    {
        Assert.AreEqual(n, actual.Numerator);
        Assert.AreEqual(d, actual.Denominator);
    }

    private static void Date(CivilDate actual, int y, int m, int d)
    {
        Assert.AreEqual(y, actual.Year);
        Assert.AreEqual(m, actual.Month);
        Assert.AreEqual(d, actual.Day);
    }

    private static void Week(CivilDate date, int year, int week, int weekday)
    {
        var actual = GregorianCalendarOperations.GetIsoWeekDate(date);
        Assert.IsTrue(actual.IsValid);
        Assert.AreEqual(year, actual.WeekYear);
        Assert.AreEqual(week, actual.Week);
        Assert.AreEqual(weekday, actual.Weekday);
    }

    private static void Segments(IReadOnlyList<InstantInterval> actual, params (int Sn, int Sd, int En, int Ed)[] expected)
    {
        Assert.AreEqual(expected.Length, actual.Count);
        for (int i = 0; i < expected.Length; i++)
        {
            Assert.AreEqual(Scale, actual[i].Start.ScaleId);
            Assert.AreEqual(Scale, actual[i].End.ScaleId);
            Scalar(actual[i].Start.EpochSeconds, expected[i].Sn, expected[i].Sd);
            Scalar(actual[i].End.EpochSeconds, expected[i].En, expected[i].Ed);
            Assert.IsFalse(actual[i].IsEmpty);
        }
    }

    private static void Row(string id, Action check)
    {
        check();
        Console.WriteLine($"MATH-RS808-ORACLE|id={id}|PASS");
    }

    [TestMethod]
    public void LiteralElapsedAndInstantRows()
    {
        Row("D01", () => Scalar(Elapsed(-1).Seconds, -1, 1));
        Row("D02", () => Scalar(Elapsed(1, 3).Seconds, 1, 3));
        Row("D03", () => Scalar(default(SignedElapsedDuration).Seconds, 0, 1));
        Row("D04", () => Scalar(Elapsed(1, 3).Add(Elapsed(1, 6)).Seconds, 1, 2));
        Row("D05", () => Scalar(Point(0).DifferenceFrom(Point(1, 3)).Seconds, -1, 3));
        Row("D06", () => Scalar(Point(1, 3).DifferenceFrom(Point(0)).Seconds, 1, 3));
        Row("D07", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PhysicalDurationBridge.ToPhysicalDuration(Elapsed(-1))));
        Row("I01", () => { Assert.AreEqual(Scale, Point(0).ScaleId); Scalar(Point(0).EpochSeconds, 0, 1); });
        Row("I02", () => Scalar(Point(-1).EpochSeconds, -1, 1));
        Row("I03", () => Scalar(Point(0).Add(Elapsed(1, 3)).EpochSeconds, 1, 3));
        // I04 is refusal at construction: there is no second admitted scale.
        Row("I04", () => Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant("tai", new ExactRational(0, 1))));
        Row("I05", () => Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant("unknown", new ExactRational(0, 1))));
        Row("I06", () =>
        {
            var a = Label(2024, 1, 1, 0, 1, 7200);
            var b = Label(2023, 12, 31, 79200, 1, 0);
            Assert.AreNotEqual(a, b);
            Scalar(a.ToInstant(Scale).EpochSeconds, 1704060000, 1);
            Scalar(b.ToInstant(Scale).EpochSeconds, 1704060000, 1);
        });
        Row("I08", () =>
        {
            var utc = OffsetCivilDateTime.FromInstant(Point(-1, 3), new FixedUtcOffset(0));
            Date(utc.LocalDateTime.Date, 1969, 12, 31);
            Scalar(utc.LocalDateTime.Time.SecondsOfDay, 259199, 3);
            Assert.AreEqual(0, utc.Offset.Seconds);
        });
        Row("I09", () => Scalar(Label(1970, 1, 1, 1, 3, 1).ToInstant(Scale).EpochSeconds, -2, 3));
        Row("I10", () =>
        {
            var instant = Label(1, 1, 1, 0, 1, 1).ToInstant(Scale);
            Scalar(instant.EpochSeconds, -62135596801L, 1);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => OffsetCivilDateTime.FromInstant(instant, new FixedUtcOffset(0)));
            Scalar(instant.EpochSeconds, -62135596801L, 1);
        });
    }

    [TestMethod]
    public void LiteralGregorianAgeAndWeekRows()
    {
        var june = new CivilDate(2000, 6, 15);
        var leap = new CivilDate(2000, 2, 29);
        var january = new CivilDate(2024, 1, 31);
        Row("C01", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(1900, 2, 29)));
        Row("C02", () => Date(new CivilDate(2000, 2, 29), 2000, 2, 29));
        Row("C03", () => Date(new CalendarPeriod(1, 0).ApplyTo(january, MonthEndPolicy.Clamp), 2024, 2, 29));
        Row("C04", () => Date(new CalendarPeriod(1, 0).ApplyTo(new CivilDate(2023, 1, 31), MonthEndPolicy.Clamp), 2023, 2, 28));
        Row("C06", () => Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(june, new CivilDate(2024, 6, 14), LeapBirthdayPolicy.March1)));
        Row("C07", () => Assert.AreEqual(24, GregorianCalendarOperations.CompletedYears(june, new CivilDate(2024, 6, 15), LeapBirthdayPolicy.March1)));
        Row("C08a", () => Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(leap, new CivilDate(2023, 2, 28), LeapBirthdayPolicy.February28)));
        Row("C08b", () => Assert.AreEqual(22, GregorianCalendarOperations.CompletedYears(leap, new CivilDate(2023, 2, 28), LeapBirthdayPolicy.March1)));
        Row("C08c", () => Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(leap, new CivilDate(2023, 3, 1), LeapBirthdayPolicy.March1)));
        Row("C09", () => Date(new CalendarPeriod(1, 1).ApplyTo(january, MonthEndPolicy.Clamp), 2024, 3, 1));
        Row("C10", () => Assert.ThrowsExactly<ArgumentException>(() => new CalendarPeriod(1, 0).ApplyTo(january, MonthEndPolicy.Reject)));
        Row("C11", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.CompletedYears(june, new CivilDate(2000, 6, 14), LeapBirthdayPolicy.March1)));
        Row("W01", () => Week(new CivilDate(2020, 12, 31), 2020, 53, 4));
        Row("W02", () => Week(new CivilDate(2021, 1, 1), 2020, 53, 5));
        Row("W03", () => Week(new CivilDate(2021, 1, 4), 2021, 1, 1));
    }

    [TestMethod]
    public void LiteralHalfOpenIntervalRows()
    {
        Row("R01", () => Segments(Range(0, 3).Intersect(Range(1, 4)), (1, 1, 3, 1)));
        Row("R02", () => Segments(Range(0, 3).Union(Range(1, 4)), (0, 1, 4, 1)));
        Row("R03", () => Segments(Range(0, 3).Difference(Range(1, 4)), (0, 1, 1, 1)));
        Row("R04", () => Segments(Range(0, 4).Difference(Range(1, 3)), (0, 1, 1, 1), (3, 1, 4, 1)));
        Row("R05", () => Segments(Range(0, 1).Union(Range(2, 3)), (0, 1, 1, 1), (2, 1, 3, 1)));
        Row("R06", () => Segments(Range(0, 1).Intersect(Range(1, 2))));
        Row("R07", () => Assert.IsTrue(Range(2, 2).IsEmpty));
        Row("R08", () => Assert.ThrowsExactly<ArgumentException>(() => Range(3, 2)));
        Row("R09", () => Segments(new InstantInterval(Point(1, 3), Point(2, 3)).Intersect(new InstantInterval(Point(1, 2), Point(1))), (1, 2, 2, 3)));
        Row("R10", () => Assert.IsFalse(Range(0, 1).Contains(Point(1))));
        Row("R11", () => Assert.IsTrue(Range(0, 1).Contains(Point(0))));
        Row("R12", () => Segments(Range(0, 1).Union(Range(1, 2)), (0, 1, 2, 1)));
        // Exact frozen ordering, not the equivalent reversed control.
        Row("R13", () => Segments(Range(0, 0).Union(Range(2, 3)), (2, 1, 3, 1)));
        Row("R14", () => Segments(Range(0, 4).Difference(Range(0, 4))));
        Row("R15", () => Segments(Range(0, 4).Difference(Range(5, 6)), (0, 1, 4, 1)));
    }

    [TestMethod]
    public void LiteralCivilScalarAndOffsetLimits()
    {
        var limit = BigInteger.One << 2048;
        var edge = limit - BigInteger.One;
        var max = new SignedElapsedDuration(new ExactRational(edge, BigInteger.One));
        Row("L01", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(1, 1, 1).AddDays(-1)));
        Row("L02", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(9999, 12, 31).AddDays(1)));
        Row("L03", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(2024, 2, 30)));
        Row("L04", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(2024, 13, 1)));
        Row("L05", () => Assert.ThrowsExactly<ArithmeticException>(() => new SignedElapsedDuration(new ExactRational(limit, BigInteger.One))));
        Row("L05a", () => Assert.ThrowsExactly<ArithmeticException>(() => new TemporalInstant(Scale, new ExactRational(limit, BigInteger.One))));
        Row("L05b", () => Assert.ThrowsExactly<ArithmeticException>(() => new SignedElapsedDuration(new ExactRational(BigInteger.One, limit))));
        Row("L05c", () => Scalar(max.Seconds, edge, BigInteger.One));
        Row("L06", () => Assert.ThrowsExactly<ArithmeticException>(() => max.Add(Elapsed(1))));
        Row("L06a", () => Assert.ThrowsExactly<ArithmeticException>(() => new TemporalInstant(Scale, max.Seconds).Add(Elapsed(1))));
        Row("L06b", () =>
        {
            var left = new SignedElapsedDuration(new ExactRational(edge, edge - 2));
            var right = new SignedElapsedDuration(new ExactRational(edge, edge - 4));
            Assert.ThrowsExactly<ArithmeticException>(() => left.Add(right));
        });
        Row("L08", () => Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new FixedUtcOffset(64801)));
        Row("L08a", () => { Assert.AreEqual(64800, new FixedUtcOffset(64800).Seconds); Assert.AreEqual(-64800, new FixedUtcOffset(-64800).Seconds); });
        Row("L08b", () => { Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new FixedUtcOffset(64801)); Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new FixedUtcOffset(-64801)); });
        Row("L08c", () => Assert.AreEqual(1, new FixedUtcOffset(1).Seconds));
    }
}
