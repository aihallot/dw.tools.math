using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14AcademicFiscalRedTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private const BusinessWeekdays Workdays = BusinessWeekdays.Monday | BusinessWeekdays.Tuesday |
        BusinessWeekdays.Wednesday | BusinessWeekdays.Thursday | BusinessWeekdays.Friday;

    [TestMethod]
    public void ObserveCompiledAcademicFiscalContractGaps()
    {
        var assembly = typeof(CivilDate).Assembly;
        Assert.AreEqual("dw.tools.math.temporal", assembly.GetName().Name);
        var exported = assembly.GetExportedTypes();
        Assert.IsTrue(exported.Contains(typeof(CivilDate)));
        Assert.IsTrue(exported.Contains(typeof(CalendarPeriod)));
        Assert.IsTrue(exported.Contains(typeof(BusinessDayCalendar)));
        Assert.IsTrue(exported.Contains(typeof(BusinessDayOperations)));
        Assert.IsTrue(exported.Contains(typeof(GregorianCalendarOperations)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearPolicyKind)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearPolicyIdentity)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearBoundary)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearPolicy)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearPeriodKind)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearPeriod)));
        Assert.IsTrue(exported.Contains(typeof(CivilYearPeriodPolicy)));
        string[] names = ["Dw.Tools.Math.Temporal.TeachingWeekCountMode", "Dw.Tools.Math.Temporal.TeachingDayOperations"];
        foreach (string name in names)
        {
            Assert.IsFalse(exported.Any(type => type.FullName == name), name);
            Console.WriteLine("MATH-RS892-COMPILED-GAP|type=" + name + "|PASS");
        }
        Console.WriteLine("MATH-RS892-COMPILED|yearTypes=4|periodTypes=3|remainingGaps=2|PASS");
    }

    [TestMethod]
    public void RetainedCivilDateSupportsExactFiscalAndAcademicBoundaries()
    {
        Assert.AreEqual(D(2024, 7, 1), D(2023, 7, 1).AddDays(366));
        Assert.AreEqual(D(2025, 7, 1), D(2024, 7, 1).AddDays(365));
        Assert.AreEqual(D(2025, 3, 31), D(2025, 4, 1).AddDays(-1));
        Assert.AreEqual(D(2025, 4, 1), D(2025, 3, 31).AddDays(1));
        Assert.AreEqual(D(2024, 2, 29), D(2024, 3, 1).AddDays(-1));
        Assert.AreEqual(D(9999, 12, 31), D(9999, 12, 30).AddDays(1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => D(9999, 12, 31).AddDays(1));
        Console.WriteLine("MATH-RS889-CIVIL-CONTROL|leapAndOrdinaryYears=PASS|adjacency=PASS|upperBound=PASS");
    }

    [TestMethod]
    public void RetainedBusinessCalendarSupportsExplicitTeachingInputControls()
    {
        var start = D(2024, 9, 2);
        var end = D(2024, 9, 9);
        var ordinary = new BusinessDayCalendar(Workdays, [], 0);
        var exclusions = new List<CivilDate> { D(2024, 9, 4), D(2024, 9, 4) };
        var snapshot = new BusinessDayCalendar(Workdays, exclusions, 2);
        exclusions.Clear();
        var weekend = new BusinessDayCalendar(Workdays, [D(2024, 9, 7)], 1);
        var empty = new BusinessDayCalendar(BusinessWeekdays.None, [], 0);
        Assert.AreEqual(5, BusinessDayOperations.Count(ordinary, start, end, 7));
        Assert.AreEqual(4, BusinessDayOperations.Count(snapshot, start, end, 7));
        Assert.AreEqual(5, BusinessDayOperations.Count(weekend, start, end, 7));
        Assert.AreEqual(0, BusinessDayOperations.Count(empty, start, end, 7));
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.Count(ordinary, start, end, 6));
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.Count(empty, start, end, 6));
        Assert.AreEqual(2, BusinessDayOperations.Count(ordinary, D(2024, 9, 6), D(2024, 9, 10), 4));
        Assert.ThrowsExactly<InvalidOperationException>(() => new BusinessDayCalendar(Workdays, [D(2024, 9, 4), D(2024, 9, 4)], 1));
        Console.WriteLine("MATH-RS889-BUSINESS-CONTROL|callerExclusions=PASS|snapshot=PASS|fullQueryBudget=PASS");
    }

    [TestMethod]
    public void RetainedIsoWeekLabelsDistinguishWeekBucketsAcrossCivilYear()
    {
        var monday = GregorianCalendarOperations.GetIsoWeekDate(D(2024, 12, 30));
        var friday = GregorianCalendarOperations.GetIsoWeekDate(D(2025, 1, 3));
        var next = GregorianCalendarOperations.GetIsoWeekDate(D(2025, 1, 6));
        Assert.AreEqual(2025, monday.WeekYear);
        Assert.AreEqual(1, monday.Week);
        Assert.AreEqual(1, monday.Weekday);
        Assert.AreEqual(2025, friday.WeekYear);
        Assert.AreEqual(1, friday.Week);
        Assert.AreEqual(5, friday.Weekday);
        Assert.AreEqual(2025, next.WeekYear);
        Assert.AreEqual(2, next.Week);
        Assert.AreEqual(1, next.Weekday);
        Assert.AreEqual(1, GregorianCalendarOperations.GetIsoWeekDate(D(1, 1, 1)).Weekday);
        Console.WriteLine("MATH-RS889-WEEK-CONTROL|crossYearBucket=PASS|nextBucket=PASS|civilOrigin=PASS");
    }
}
