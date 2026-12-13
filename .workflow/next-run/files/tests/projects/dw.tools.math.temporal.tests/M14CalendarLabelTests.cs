using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14CalendarLabelTests
{
    [TestMethod]
    public void JulianLabelsMatchIndependentBidirectionalAlignments()
    {
        (string Id, int Y, int M, int D, int GY, int GM, int GD)[] rows =
        [
            ("C03", 1900, 2, 29, 1900, 3, 13),
            ("C04", 1582, 10, 4, 1582, 10, 14),
            ("C05", 1582, 10, 5, 1582, 10, 15),
            ("C06", 2000, 2, 29, 2000, 3, 13),
            ("C07", 2100, 2, 29, 2100, 3, 14),
            ("C14", 1, 1, 3, 1, 1, 1),
            ("C16", 9999, 10, 19, 9999, 12, 31),
            ("C21", 2023, 12, 19, 2024, 1, 1)
        ];
        foreach (var row in rows)
        {
            var label = new CalendarDate(CalendarSystem.Julian, row.Y, row.M, row.D);
            var expected = new CivilDate(row.GY, row.GM, row.GD);
            Assert.AreEqual(expected, label.ToCivilDate(), row.Id);
            Assert.AreEqual(label, CalendarDate.FromCivilDate(expected, CalendarSystem.Julian), row.Id);
            Console.WriteLine("MATH-RS873-CALENDAR|id=" + row.Id + "|PASS");
        }
    }

    [TestMethod]
    public void GregorianAndJulianValidationAndConversionDomainsAreDistinct()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Gregorian, 1900, 2, 29));
        var leap = new CalendarDate(CalendarSystem.Gregorian, 2000, 2, 29);
        Assert.AreEqual(new CivilDate(2000, 2, 29), leap.ToCivilDate());
        Assert.AreEqual(leap, CalendarDate.FromCivilDate(leap.ToCivilDate(), CalendarSystem.Gregorian));
        var lower = new CalendarDate(CalendarSystem.Julian, 1, 1, 2);
        var upper = new CalendarDate(CalendarSystem.Julian, 9999, 10, 20);
        Assert.AreEqual(2, lower.Day);
        Assert.AreEqual(20, upper.Day);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => lower.ToCivilDate());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => upper.ToCivilDate());
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Julian, 1901, 2, 29));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Julian, 0, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Gregorian, 10000, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Julian, 2024, 13, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Julian, 2024, 4, 31));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(CalendarSystem.Gregorian, 2024, 1, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate(default, 2024, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarDate((CalendarSystem)99, 2024, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CalendarDate.FromCivilDate(new CivilDate(2024, 1, 1), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => CalendarDate.FromCivilDate(new CivilDate(2024, 1, 1), (CalendarSystem)99));
        Assert.ThrowsExactly<ArgumentNullException>(() => CalendarDate.FromCivilDate(null!, CalendarSystem.Gregorian));
        Console.WriteLine("MATH-RS873-CALENDAR|C01-C02-C11-C12-C15-C17-C22=PASS");
    }

    [TestMethod]
    public void StructuralLabelEqualityDoesNotMeanSameDay()
    {
        var g = new CalendarDate(CalendarSystem.Gregorian, 2024, 1, 1);
        var j = new CalendarDate(CalendarSystem.Julian, 2023, 12, 19);
        Assert.AreEqual(CalendarSystem.Gregorian, g.Calendar);
        Assert.AreNotEqual(g, j);
        Assert.AreNotEqual(g, new CalendarDate(CalendarSystem.Julian, 2024, 1, 1));
        Assert.AreEqual(g, new CalendarDate(CalendarSystem.Gregorian, 2024, 1, 1));
        Assert.AreEqual(g.ToCivilDate(), j.ToCivilDate());
        Assert.AreEqual(typeof(CalendarDate), g.GetType());
        Console.WriteLine("MATH-RS873-CALENDAR|C21=PASS");
    }

    [TestMethod]
    public void InverseIsoUsesActualWeeksAndExactCivilRange()
    {
        (string Id, int Year, int Week, int Day, int GY, int GM, int GD)[] rows =
        [
            ("C08", 2024, 1, 1, 2024, 1, 1),
            ("C09", 2020, 53, 5, 2021, 1, 1),
            ("C18", 1, 1, 1, 1, 1, 1),
            ("C19", 9999, 52, 5, 9999, 12, 31)
        ];
        foreach (var row in rows)
        {
            var expected = new CivilDate(row.GY, row.GM, row.GD);
            Assert.AreEqual(expected, GregorianCalendarOperations.FromIsoWeekDate(row.Year, row.Week, row.Day), row.Id);
            var iso = GregorianCalendarOperations.GetIsoWeekDate(expected);
            Assert.AreEqual((row.Year, row.Week, row.Day), (iso.WeekYear, iso.Week, iso.Weekday), row.Id);
            Console.WriteLine("MATH-RS873-ISO|id=" + row.Id + "|PASS");
        }
        Assert.AreEqual(new CivilDate(2024, 1, 7), GregorianCalendarOperations.FromIsoWeekDate(2024, 1, 7));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2021, 53, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(9999, 52, 6));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2024, 1, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2024, 1, 8));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(0, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(10000, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.FromIsoWeekDate(2024, 0, 1));
        Console.WriteLine("MATH-RS873-ISO|C10-C20-C23=PASS");
    }
}
