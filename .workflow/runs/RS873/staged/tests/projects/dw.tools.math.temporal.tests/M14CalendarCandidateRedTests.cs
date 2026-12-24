using System.Globalization;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14CalendarCandidateRedTests
{
    [TestMethod]
    public void ObserveCompiledTemporalCalendarContracts()
    {
        Assembly assembly = typeof(CivilDate).Assembly;
        Assert.AreEqual("dw.tools.math.temporal", assembly.GetName().Name);
        var exported = assembly.GetExportedTypes();
        Assert.IsTrue(exported.Contains(typeof(CivilDate)));
        Assert.IsTrue(exported.Contains(typeof(IsoWeekDate)));
        Assert.IsTrue(exported.Contains(typeof(GregorianCalendarOperations)));
        Assert.IsTrue(exported.Contains(typeof(CalendarSystem)));
        Assert.IsTrue(exported.Contains(typeof(CalendarDate)));
        var inverse = typeof(GregorianCalendarOperations).GetMethod("FromIsoWeekDate",
            BindingFlags.Public | BindingFlags.Static, null, [typeof(int), typeof(int), typeof(int)], null);
        Assert.IsNotNull(inverse);
        Assert.AreEqual(typeof(CivilDate), inverse.ReturnType);
        Console.WriteLine("MATH-RS873-COMPILED|assembly=" + assembly.GetName().Name +
            "|exported=" + exported.Length + "|CalendarSystem=present|CalendarDate=present|FromIsoWeekDate(int,int,int)=present|PASS");
    }

    [TestMethod]
    public void JulianBclCandidateMatchesIndependentCommonDayLiterals()
    {
        var candidate = new JulianCalendar();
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
            var expected = new DateTime(row.GY, row.GM, row.GD);
            var actual = candidate.ToDateTime(row.Y, row.M, row.D, 0, 0, 0, 0);
            Assert.AreEqual(expected, actual, row.Id);
            Assert.AreEqual((row.Y, row.M, row.D),
                (candidate.GetYear(expected), candidate.GetMonth(expected), candidate.GetDayOfMonth(expected)), row.Id);
            Console.WriteLine("MATH-RS868-JULIAN-CANDIDATE|id=" + row.Id + "|bothDirections=PASS");
        }
        Assert.IsTrue(candidate.IsLeapYear(1900));
        Assert.IsFalse(DateTime.IsLeapYear(1900));
        Assert.IsTrue(DateTime.IsLeapYear(2000));
        Assert.AreEqual(DateTime.MinValue, candidate.MinSupportedDateTime);
        Assert.AreEqual(DateTime.MaxValue, candidate.MaxSupportedDateTime);
        // Observe candidate boundary refusals, not the future Math label-construction contract.
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => candidate.ToDateTime(1, 1, 2, 0, 0, 0, 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => candidate.ToDateTime(9999, 10, 20, 0, 0, 0, 0));
        Console.WriteLine("MATH-RS868-JULIAN-CANDIDATE|C01-C02=PASS|C15-C17=PASS|commonRange=PASS");
    }

    [TestMethod]
    public void IsoBclCandidateMatchesIndependentWeekLiterals()
    {
        (string Id, int Year, int Week, DayOfWeek Day, int GY, int GM, int GD)[] rows =
        [
            ("C08", 2024, 1, DayOfWeek.Monday, 2024, 1, 1),
            ("C09", 2020, 53, DayOfWeek.Friday, 2021, 1, 1),
            ("C18", 1, 1, DayOfWeek.Monday, 1, 1, 1),
            ("C19", 9999, 52, DayOfWeek.Friday, 9999, 12, 31)
        ];
        foreach (var row in rows)
        {
            var expected = new DateTime(row.GY, row.GM, row.GD);
            Assert.AreEqual(expected, ISOWeek.ToDateTime(row.Year, row.Week, row.Day), row.Id);
            Assert.AreEqual(row.Year, ISOWeek.GetYear(expected), row.Id);
            Assert.AreEqual(row.Week, ISOWeek.GetWeekOfYear(expected), row.Id);
            Assert.AreEqual(row.Day, expected.DayOfWeek, row.Id);
            Console.WriteLine("MATH-RS868-ISO-CANDIDATE|id=" + row.Id + "|PASS");
        }
        Assert.AreEqual(52, ISOWeek.GetWeeksInYear(2021));
        Assert.AreEqual(53, ISOWeek.GetWeeksInYear(2020));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ISOWeek.ToDateTime(9999, 52, DayOfWeek.Saturday));
        // Week-count and numeric weekday validation remain explicit Math policy.
        Console.WriteLine("MATH-RS868-ISO-CANDIDATE|C10=weekCountPASS|C20=rangeRefusalPASS|C23=notCandidatePolicy");
    }
}
