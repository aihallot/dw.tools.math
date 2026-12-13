using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14BusinessDayTests
{
    private const BusinessWeekdays Weekdays = BusinessWeekdays.Monday | BusinessWeekdays.Tuesday |
        BusinessWeekdays.Wednesday | BusinessWeekdays.Thursday | BusinessWeekdays.Friday;

    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilDate Jan(int d) => D(2024, 1, d);
    private static BusinessDayCalendar Calendar(BusinessWeekdays mask = Weekdays,
        IReadOnlyList<CivilDate>? excluded = null, int inputs = 100) => new(mask, excluded ?? [], inputs);

    [TestMethod]
    public void CountUsesOnlyExplicitWeekdaysAndExclusions()
    {
        Assert.AreEqual(5, BusinessDayOperations.Count(Calendar(), Jan(1), Jan(8), 7));
        Assert.AreEqual(4, BusinessDayOperations.Count(Calendar(excluded: [Jan(3)]), Jan(1), Jan(8), 7));
        Assert.AreEqual(5, BusinessDayOperations.Count(Calendar(excluded: [Jan(6)]), Jan(1), Jan(8), 7));
        Assert.AreEqual(2, BusinessDayOperations.Count(Calendar(BusinessWeekdays.Saturday | BusinessWeekdays.Sunday), Jan(1), Jan(8), 7));
        Assert.AreEqual(4, BusinessDayOperations.Count(Calendar(excluded: [Jan(1), Jan(1)]), Jan(1), Jan(8), 7));
        Assert.AreEqual(0, BusinessDayOperations.Count(Calendar(), Jan(1), Jan(1), 1));
        Assert.IsTrue(Calendar().IsBusinessDay(Jan(1)));
        Assert.IsFalse(Calendar().IsBusinessDay(Jan(6)));
        Console.WriteLine("MATH-RS875-BUSINESS|B01-B06-B09=PASS");
    }

    [TestMethod]
    public void SearchDistinguishesExhaustiveAbsenceFromBudgetRefusal()
    {
        var none = Calendar(BusinessWeekdays.None);
        Assert.IsNull(BusinessDayOperations.FindFirst(none, Jan(1), Jan(8), 7));
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.FindFirst(none, Jan(1), Jan(8), 6));
        Assert.AreEqual(0, BusinessDayOperations.Count(none, Jan(1), Jan(8), 7));
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.Count(none, Jan(1), Jan(8), 6));
        Assert.AreEqual(Jan(8), BusinessDayOperations.FindFirst(Calendar(), Jan(6), Jan(9), 3));
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.FindFirst(Calendar(), Jan(6), Jan(9), 2));
        Assert.AreEqual(Jan(1), BusinessDayOperations.FindFirst(Calendar(), Jan(1), Jan(8), 1));
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.Count(Calendar(), Jan(1), Jan(8), 6));
        Assert.IsNull(BusinessDayOperations.FindFirst(Calendar(), Jan(1), Jan(1), 1));
        Console.WriteLine("MATH-RS875-BUSINESS|B08-B10-B11-B12-B13-B14-B15-B16=PASS");
    }

    [TestMethod]
    public void RawInputBudgetAndPrivateSnapshotAreIndependentOfMembership()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => Calendar(excluded: [Jan(1), Jan(1)], inputs: 1));
        var caller = new List<CivilDate> { Jan(1) };
        var snapshot = Calendar(BusinessWeekdays.Monday, caller, 1);
        caller.Clear();
        caller.Add(Jan(8));
        Assert.AreEqual(BusinessWeekdays.Monday, snapshot.Weekdays);
        Assert.IsFalse(snapshot.IsBusinessDay(Jan(1)));
        Assert.IsTrue(snapshot.IsBusinessDay(Jan(8)));
        Assert.AreEqual(1, BusinessDayOperations.Count(snapshot, Jan(1), Jan(9), 8));
        Assert.ThrowsExactly<InvalidOperationException>(() => Calendar(excluded: [D(2000, 1, 1)], inputs: 0));
        Assert.IsTrue(Calendar(inputs: 0).IsBusinessDay(Jan(1)));
        Console.WriteLine("MATH-RS875-BUSINESS|B17-B18=PASS");
    }

    [TestMethod]
    public void UpperCivilBoundaryAndAllWeekdaysAreExplicit()
    {
        var all = Calendar(BusinessWeekdays.All);
        var start = D(9999, 12, 30);
        var end = D(9999, 12, 31);
        Assert.AreEqual(1, BusinessDayOperations.Count(all, start, end, 1));
        Assert.AreEqual(start, BusinessDayOperations.FindFirst(all, start, end, 1));
        Assert.IsTrue(all.IsBusinessDay(end));
        Assert.AreEqual(7, BusinessDayOperations.Count(all, Jan(1), Jan(8), 7));
        BusinessWeekdays[] masks = [BusinessWeekdays.Monday, BusinessWeekdays.Tuesday, BusinessWeekdays.Wednesday,
            BusinessWeekdays.Thursday, BusinessWeekdays.Friday, BusinessWeekdays.Saturday, BusinessWeekdays.Sunday];
        for (int i = 0; i < masks.Length; i++)
        {
            var single = Calendar(masks[i]);
            Assert.AreEqual(1, BusinessDayOperations.Count(single, Jan(1), Jan(8), 7));
            Assert.AreEqual(Jan(i + 1), BusinessDayOperations.FindFirst(single, Jan(1), Jan(8), i + 1));
        }
        Console.WriteLine("MATH-RS875-BUSINESS|B19=PASS|allSevenWeekdays=PASS");
    }

    [TestMethod]
    public void InvalidInputsAreRejectedEvenForEmptyIntervals()
    {
        var calendar = Calendar();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Calendar((BusinessWeekdays)128));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Calendar((BusinessWeekdays)(-1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Calendar(inputs: -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.Count(calendar, Jan(2), Jan(1), 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.FindFirst(calendar, Jan(2), Jan(1), 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.Count(calendar, Jan(1), Jan(1), 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.FindFirst(calendar, Jan(1), Jan(1), 0));
        Assert.ThrowsExactly<ArgumentNullException>(() => new BusinessDayCalendar(Weekdays, null!, 0));
        Assert.ThrowsExactly<ArgumentNullException>(() => Calendar(excluded: [null!]));
        Assert.ThrowsExactly<ArgumentNullException>(() => calendar.IsBusinessDay(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => BusinessDayOperations.Count(null!, Jan(1), Jan(1), 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => BusinessDayOperations.FindFirst(calendar, null!, Jan(1), 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => BusinessDayOperations.Count(calendar, Jan(1), null!, 1));
        Console.WriteLine("MATH-RS875-BUSINESS|B07-B20=PASS");
    }
}
