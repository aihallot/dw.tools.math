using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14GregorianCalendarTests
{
    [TestMethod]
    public void MonthEndClampAndRejectAreExplicit()
    {
        var period = new CalendarPeriod(1, 0);
        Assert.AreEqual(new CivilDate(2024, 2, 29), period.ApplyTo(new CivilDate(2024, 1, 31), MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2023, 2, 28), period.ApplyTo(new CivilDate(2023, 1, 31), MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentException>(() => period.ApplyTo(new CivilDate(2024, 1, 31), MonthEndPolicy.Reject));
        Assert.AreEqual(new CivilDate(2024, 2, 15), period.ApplyTo(new CivilDate(2024, 1, 15), MonthEndPolicy.Reject));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => period.ApplyTo(new CivilDate(2024, 1, 15), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => period.ApplyTo(new CivilDate(2024, 1, 15), (MonthEndPolicy)99));
        Console.WriteLine("MATH-RS803-MONTH|C03-C04-C10=PASS|explicitPolicy=true");
    }

    [TestMethod]
    public void CalendarComponentsAreSignedAndApplyMonthsBeforeDays()
    {
        var period = new CalendarPeriod(1, 1);
        Assert.AreEqual(1, period.Months);
        Assert.AreEqual(1, period.Days);
        Assert.AreEqual(new CivilDate(2024, 3, 1), period.ApplyTo(new CivilDate(2024, 1, 31), MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2024, 2, 28), new CalendarPeriod(-1, -1).ApplyTo(new CivilDate(2024, 3, 31), MonthEndPolicy.Clamp));
        var origin = new CivilDate(2024, 2, 29);
        Assert.AreEqual(origin, default(CalendarPeriod).ApplyTo(origin, MonthEndPolicy.Reject));
        Assert.AreEqual(new CalendarPeriod(12, 0), CalendarPeriod.FromYears(1));
        Assert.AreEqual(new CalendarPeriod(-12, 0), CalendarPeriod.FromYears(-1));
        Assert.AreEqual(new CalendarPeriod(0, 7), CalendarPeriod.FromWeeks(1));
        Assert.AreEqual(new CalendarPeriod(0, -7), CalendarPeriod.FromWeeks(-1));
        Assert.AreEqual(new CivilDate(2025, 2, 28), CalendarPeriod.FromYears(1).ApplyTo(origin, MonthEndPolicy.Clamp));
        Assert.AreEqual(new CivilDate(2024, 3, 7), CalendarPeriod.FromWeeks(1).ApplyTo(origin, MonthEndPolicy.Reject));
        Console.WriteLine("MATH-RS803-PERIOD|C09=PASS|signed=true|monthsFirst=true");
    }

    [TestMethod]
    public void PeriodConversionAndCivilDomainOverflowRefuse()
    {
        Assert.ThrowsExactly<OverflowException>(() => CalendarPeriod.FromYears(int.MaxValue));
        Assert.ThrowsExactly<OverflowException>(() => CalendarPeriod.FromYears(int.MinValue));
        Assert.ThrowsExactly<OverflowException>(() => CalendarPeriod.FromWeeks(int.MaxValue));
        Assert.ThrowsExactly<OverflowException>(() => CalendarPeriod.FromWeeks(int.MinValue));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarPeriod(1, 0).ApplyTo(new CivilDate(9999, 12, 31), MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarPeriod(-1, 31).ApplyTo(new CivilDate(1, 1, 1), MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarPeriod(int.MaxValue, 0).ApplyTo(new CivilDate(1970, 1, 1), MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarPeriod(int.MinValue, 0).ApplyTo(new CivilDate(1970, 1, 1), MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CalendarPeriod(0, 1).ApplyTo(new CivilDate(9999, 12, 31), MonthEndPolicy.Clamp));
        Assert.ThrowsExactly<ArgumentNullException>(() => default(CalendarPeriod).ApplyTo(null!, MonthEndPolicy.Clamp));
        Console.WriteLine("MATH-RS803-PERIOD-REFUSAL|checkedComponents=true|civilRange=true|noCancellation=true|PASS");
    }

    [TestMethod]
    public void CompletedYearsUseTheExplicitAsOfDate()
    {
        var birth = new CivilDate(2000, 6, 15);
        Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(birth, new CivilDate(2024, 6, 14), LeapBirthdayPolicy.March1));
        Assert.AreEqual(24, GregorianCalendarOperations.CompletedYears(birth, new CivilDate(2024, 6, 15), LeapBirthdayPolicy.March1));
        Assert.AreEqual(0, GregorianCalendarOperations.CompletedYears(birth, birth, LeapBirthdayPolicy.February28));
        Assert.AreEqual(9998, GregorianCalendarOperations.CompletedYears(new CivilDate(1, 1, 1), new CivilDate(9999, 12, 31), LeapBirthdayPolicy.March1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.CompletedYears(birth, new CivilDate(2000, 6, 14), LeapBirthdayPolicy.March1));
        Assert.ThrowsExactly<ArgumentNullException>(() => GregorianCalendarOperations.CompletedYears(null!, birth, LeapBirthdayPolicy.March1));
        Assert.ThrowsExactly<ArgumentNullException>(() => GregorianCalendarOperations.CompletedYears(birth, null!, LeapBirthdayPolicy.March1));
        Console.WriteLine("MATH-RS803-AGE|C06-C07-C11=PASS|explicitAsOf=true");
    }

    [TestMethod]
    public void LeapBirthdayPolicyDeterminesNonLeapAnniversary()
    {
        var birth = new CivilDate(2000, 2, 29);
        var february = new CivilDate(2023, 2, 28);
        Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(birth, february, LeapBirthdayPolicy.February28));
        Assert.AreEqual(22, GregorianCalendarOperations.CompletedYears(birth, february, LeapBirthdayPolicy.March1));
        Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(birth, new CivilDate(2023, 3, 1), LeapBirthdayPolicy.March1));
        Assert.AreEqual(23, GregorianCalendarOperations.CompletedYears(birth, new CivilDate(2024, 2, 28), LeapBirthdayPolicy.February28));
        Assert.AreEqual(24, GregorianCalendarOperations.CompletedYears(birth, new CivilDate(2024, 2, 29), LeapBirthdayPolicy.March1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.CompletedYears(birth, february, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => GregorianCalendarOperations.CompletedYears(birth, february, (LeapBirthdayPolicy)99));
        Console.WriteLine("MATH-RS803-LEAP-AGE|C08-C08c=PASS|explicitPolicy=true");
    }

    [TestMethod]
    public void IsoWeekYearIsDistinctFromGregorianYear()
    {
        CheckWeek(new CivilDate(2020, 12, 31), 2020, 53, 4);
        CheckWeek(new CivilDate(2021, 1, 1), 2020, 53, 5);
        CheckWeek(new CivilDate(2021, 1, 3), 2020, 53, 7);
        CheckWeek(new CivilDate(2021, 1, 4), 2021, 1, 1);
        CheckWeek(new CivilDate(2018, 12, 31), 2019, 1, 1);
        CheckWeek(new CivilDate(1, 1, 1), 1, 1, 1);
        CheckWeek(new CivilDate(9999, 12, 31), 9999, 52, 5);
        Assert.IsFalse(default(IsoWeekDate).IsValid);
        Assert.ThrowsExactly<ArgumentNullException>(() => GregorianCalendarOperations.GetIsoWeekDate(null!));
        Console.WriteLine("MATH-RS803-ISO-WEEK|W01-W03=PASS|boundaryYears=true");
    }

    private static void CheckWeek(CivilDate date, int year, int week, int weekday)
    {
        var actual = GregorianCalendarOperations.GetIsoWeekDate(date);
        Assert.IsTrue(actual.IsValid);
        Assert.AreEqual(year, actual.WeekYear);
        Assert.AreEqual(week, actual.Week);
        Assert.AreEqual(weekday, actual.Weekday);
    }
}
