using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentCalendarLabelTests
{
    // Integer noon Julian day number. No product, DateOnly, DateTime, JulianCalendar
    // or ISOWeek computation is used to produce expected coordinates.
    private static int Jdn(int year, int month, int day, bool julian = false)
    {
        int a = (14 - month) / 12;
        int y = year + 4800 - a;
        int m = month + 12 * a - 3;
        int common = day + (153 * m + 2) / 5 + 365 * y + y / 4;
        return julian ? common - 32083 : common - y / 100 + y / 400 - 32045;
    }

    private static int Jdn(CivilDate date) => Jdn(date.Year, date.Month, date.Day);
    private static int WeekOne(int year)
    {
        int jan4 = Jdn(year, 1, 4);
        return jan4 - jan4 % 7;
    }

    private static void Pass(string id) => Console.WriteLine("MATH-RS877-REFERENCE|id=" + id + "|PASS");

    [TestMethod]
    public void IndependentCalendarAlignmentRows()
    {
        (string Id, int Y, int M, int D, int ExpectedDay)[] rows =
        [
            ("C03", 1900, 2, 29, 2415092),
            ("C04", 1582, 10, 4, 2299160),
            ("C05", 1582, 10, 5, 2299161),
            ("C06", 2000, 2, 29, 2451617),
            ("C07", 2100, 2, 29, 2488142),
            ("C14", 1, 1, 3, 1721426),
            ("C16", 9999, 10, 19, 5373484)
        ];
        foreach (var row in rows)
        {
            Assert.AreEqual(row.ExpectedDay, Jdn(row.Y, row.M, row.D, true), row.Id);
            var label = new CalendarDate(CalendarSystem.Julian, row.Y, row.M, row.D);
            var civil = label.ToCivilDate();
            Assert.AreEqual(row.ExpectedDay, Jdn(civil), row.Id);
            Assert.AreEqual(label, CalendarDate.FromCivilDate(civil, CalendarSystem.Julian), row.Id);
            Pass(row.Id);
        }
        var gregorian = new CalendarDate(CalendarSystem.Gregorian, 2024, 1, 1);
        var julian = new CalendarDate(CalendarSystem.Julian, 2023, 12, 19);
        Assert.AreNotEqual(gregorian, julian);
        Assert.AreEqual(2460311, Jdn(gregorian.ToCivilDate()));
        Assert.AreEqual(2460311, Jdn(julian.ToCivilDate()));
        Pass("C21");
    }

    [TestMethod]
    public void IndependentCalendarValidationAndRefusalRows()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Gregorian, 1900, 2, 29));
        Pass("C01");
        var leap = new CalendarDate(CalendarSystem.Gregorian, 2000, 2, 29);
        Assert.AreEqual(Jdn(2000, 3, 1) - 1, Jdn(leap.ToCivilDate()));
        Pass("C02");
        var date = new CivilDate(2024, 1, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CalendarDate.FromCivilDate(date, (CalendarSystem)3));
        Pass("C11");
        var lower = new CalendarDate(CalendarSystem.Julian, 1, 1, 2);
        var upper = new CalendarDate(CalendarSystem.Julian, 9999, 10, 20);
        Assert.AreEqual(1721425, Jdn(lower.Year, lower.Month, lower.Day, true));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => lower.ToCivilDate());
        Pass("C15");
        Assert.AreEqual(5373485, Jdn(upper.Year, upper.Month, upper.Day, true));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => upper.ToCivilDate());
        Pass("C17");
        Pass("C12");
        foreach (var invalid in new[] { (CalendarSystem)0, (CalendarSystem)(-1), (CalendarSystem)99 })
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(invalid, 2024, 1, 1));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CalendarDate.FromCivilDate(date, invalid));
        }
        Pass("C22");
    }

    [TestMethod]
    public void IndependentIsoLiteralRowsAndWeekCount()
    {
        (string Id, int Year, int Week, int Day, int ExpectedDay)[] rows =
        [
            ("C08", 2024, 1, 1, 2460311),
            ("C09", 2020, 53, 5, 2459216),
            ("C18", 1, 1, 1, 1721426),
            ("C19", 9999, 52, 5, 5373484)
        ];
        foreach (var row in rows)
        {
            int expected = WeekOne(row.Year) + 7 * (row.Week - 1) + row.Day - 1;
            Assert.AreEqual(row.ExpectedDay, expected, row.Id);
            var civil = GregorianCalendarOperations.FromIsoWeekDate(row.Year, row.Week, row.Day);
            Assert.AreEqual(expected, Jdn(civil), row.Id);
            var iso = GregorianCalendarOperations.GetIsoWeekDate(civil);
            Assert.AreEqual((row.Year, row.Week, row.Day), (iso.WeekYear, iso.Week, iso.Weekday), row.Id);
            Pass(row.Id);
        }
        Assert.AreEqual(52, (WeekOne(2022) - WeekOne(2021)) / 7);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2021, 53, 1));
        Pass("C10");
        Assert.AreEqual(5373485, WeekOne(9999) + 51 * 7 + 5);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(9999, 52, 6));
        Pass("C20");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2024, 1, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2024, 1, 8));
        Pass("C23");
    }

    [TestMethod]
    public void IntegerCalendarAndIsoCoordinatesAcrossEveryYear()
    {
        int calendarChecks = 0;
        int isoChecks = 0;
        for (int year = 1; year <= 9999; year++)
        {
            foreach (int month in new[] { 1, 3, 10, 12 })
            {
                var civil = new CivilDate(year, month, 1);
                int expected = Jdn(year, month, 1);
                var julian = CalendarDate.FromCivilDate(civil, CalendarSystem.Julian);
                Assert.AreEqual(expected, Jdn(julian.Year, julian.Month, julian.Day, true));
                Assert.AreEqual(civil, julian.ToCivilDate());
                var gregorian = CalendarDate.FromCivilDate(civil, CalendarSystem.Gregorian);
                Assert.AreEqual((year, month, 1), (gregorian.Year, gregorian.Month, gregorian.Day));
                Assert.AreEqual(civil, gregorian.ToCivilDate());
                calendarChecks++;
            }
            int first = WeekOne(year);
            int weeks = (WeekOne(year + 1) - first) / 7;
            foreach (var pair in new[] { (Week: 1, Day: 1), (Week: weeks, Day: 5) })
            {
                int expected = first + 7 * (pair.Week - 1) + pair.Day - 1;
                if (expected is < 1721426 or > 5373484)
                {
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                        GregorianCalendarOperations.FromIsoWeekDate(year, pair.Week, pair.Day));
                }
                else
                {
                    var civil = GregorianCalendarOperations.FromIsoWeekDate(year, pair.Week, pair.Day);
                    Assert.AreEqual(expected, Jdn(civil));
                    var iso = GregorianCalendarOperations.GetIsoWeekDate(civil);
                    Assert.AreEqual((year, pair.Week, pair.Day), (iso.WeekYear, iso.Week, iso.Weekday));
                }
                isoChecks++;
            }
        }
        Assert.AreEqual(39996, calendarChecks);
        Assert.AreEqual(19998, isoChecks);
        Console.WriteLine("MATH-RS877-SWEEP|calendar=" + calendarChecks + "|iso=" + isoChecks + "|PASS");
    }
}
