using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14RecurrenceBusinessDayRedTests
{
    [TestMethod]
    public void ObserveCompiledRecurrenceContractsAndBusinessDayTypeGaps()
    {
        var assembly = typeof(CivilDate).Assembly;
        Assert.AreEqual("dw.tools.math.temporal", assembly.GetName().Name);
        var exported = assembly.GetExportedTypes();
        Assert.IsTrue(exported.Contains(typeof(CivilDate)));
        Assert.IsTrue(exported.Contains(typeof(CalendarPeriod)));
        Assert.IsTrue(exported.Contains(typeof(MonthEndPolicy)));
        Assert.IsTrue(exported.Contains(typeof(RecurrenceFrequency)));
        Assert.IsTrue(exported.Contains(typeof(RecurrenceInvalidDatePolicy)));
        Assert.IsTrue(exported.Contains(typeof(CivilRecurrence)));
        Assert.IsTrue(exported.Contains(typeof(CivilRecurrenceOperations)));
        string[] names = ["BusinessWeekdays",
            "BusinessDayCalendar", "BusinessDayOperations"];
        foreach (string name in names)
        {
            Assert.IsNull(assembly.GetType("Dw.Tools.Math.Temporal." + name), name);
            Console.WriteLine("MATH-RS874-BUSINESS-GAP|type=" + name + "|absent=PASS");
        }
    }

    [TestMethod]
    public void RetainedCalendarPeriodSupportsAnchorRelativeMonthDisplacement()
    {
        var anchor = new CivilDate(2024, 1, 31);
        Assert.AreEqual(new CivilDate(2024, 1, 31), new CalendarPeriod(0, 0).ApplyTo(anchor, MonthEndPolicy.Clamp));
        var february = new CalendarPeriod(1, 0).ApplyTo(anchor, MonthEndPolicy.Clamp);
        Assert.AreEqual(new CivilDate(2024, 2, 29), february);
        Assert.AreEqual(new CivilDate(2024, 3, 31), new CalendarPeriod(2, 0).ApplyTo(anchor, MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2024, 4, 30), new CalendarPeriod(3, 0).ApplyTo(anchor, MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2024, 3, 29), new CalendarPeriod(1, 0).ApplyTo(february, MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2023, 2, 28), new CalendarPeriod(1, 0).ApplyTo(new CivilDate(2023, 1, 31), MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2023, 3, 31), new CalendarPeriod(2, 0).ApplyTo(new CivilDate(2023, 1, 31), MonthEndPolicy.Clamp));
        var leap = new CivilDate(2024, 2, 29);
        Assert.AreEqual(new CivilDate(2025, 2, 28), CalendarPeriod.FromYears(1).ApplyTo(leap, MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2028, 2, 29), CalendarPeriod.FromYears(4).ApplyTo(leap, MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentException>(() => new CalendarPeriod(1, 0).ApplyTo(anchor, MonthEndPolicy.Reject));
        Console.WriteLine("MATH-RS871-ANCHOR-CONTROL|R01-R04=primitiveControlsPASS|iterativeDriftObserved=true");
    }

    [TestMethod]
    public void RetainedCivilDaysAndGregorianWeekdaySupportLiteralControls()
    {
        var anchor = new CivilDate(2024, 1, 1);
        Assert.AreEqual(new CivilDate(2024, 1, 8), anchor.AddDays(7));
        Assert.AreEqual(new CivilDate(2024, 1, 15), anchor.AddDays(14));
        Assert.AreEqual(new CivilDate(2024, 1, 22), anchor.AddDays(21));
        for (int i = 0; i < 7; i++)
        {
            var date = anchor.AddDays(i);
            Assert.AreEqual(i + 1, GregorianCalendarOperations.GetIsoWeekDate(date).Weekday);
        }
        Assert.AreEqual(new CivilDate(9999, 12, 31), new CivilDate(9999, 12, 30).AddDays(1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilDate(9999, 12, 31).AddDays(1));
        Console.WriteLine("MATH-RS871-CIVIL-CONTROL|R06=primitivePASS|B01-B04=weekdayInputsPASS|upperRange=PASS");
    }
}
