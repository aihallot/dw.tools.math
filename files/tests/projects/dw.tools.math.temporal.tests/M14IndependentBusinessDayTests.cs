using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentBusinessDayTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilDate J(int day) => D(2024, 1, day);
    private const BusinessWeekdays Workdays = BusinessWeekdays.Monday | BusinessWeekdays.Tuesday |
        BusinessWeekdays.Wednesday | BusinessWeekdays.Thursday | BusinessWeekdays.Friday;
    private static BusinessDayCalendar Calendar(BusinessWeekdays mask = Workdays,
        IReadOnlyList<CivilDate>? excluded = null, int budget = 100) => new(mask, excluded ?? [], budget);
    private static void Pass(string id) => Console.WriteLine("MATH-RS879-REFERENCE|id=" + id + "|PASS");
    private static void EqualCount(string id, int expected, BusinessDayCalendar calendar,
        CivilDate start, CivilDate end, int budget)
    {
        Assert.AreEqual(expected, BusinessDayOperations.Count(calendar, start, end, budget), id);
        Pass(id);
    }
    private static void EqualFirst(string id, CivilDate? expected, BusinessDayCalendar calendar,
        CivilDate start, CivilDate end, int budget)
    {
        Assert.AreEqual(expected, BusinessDayOperations.FindFirst(calendar, start, end, budget), id);
        Pass(id);
    }

    [TestMethod]
    public void IndependentLiteralMembershipAndCountRows()
    {
        EqualCount("B01", 5, Calendar(), J(1), J(8), 7);
        EqualCount("B02", 4, Calendar(excluded: [J(3)]), J(1), J(8), 7);
        EqualCount("B03", 5, Calendar(excluded: [J(6)]), J(1), J(8), 7);
        EqualCount("B04", 2, Calendar(BusinessWeekdays.Saturday | BusinessWeekdays.Sunday), J(1), J(8), 7);
        EqualCount("B05", 4, Calendar(excluded: [J(1), J(1)]), J(1), J(8), 7);
        EqualCount("B06", 0, Calendar(), J(1), J(1), 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.Count(Calendar(), J(8), J(1), 8));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.FindFirst(Calendar(), J(8), J(1), 8));
        Pass("B07");
        EqualFirst("B08", null, Calendar(BusinessWeekdays.None), J(1), J(8), 7);
        Assert.IsTrue(Calendar(BusinessWeekdays.Monday).IsBusinessDay(J(1)));
        Pass("B09");
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.FindFirst(Calendar(excluded: [J(1), J(2)]), J(1), J(8), 2));
        Pass("B10");
    }

    [TestMethod]
    public void IndependentSearchAndBudgetRows()
    {
        EqualFirst("B11", null, Calendar(BusinessWeekdays.None), J(1), J(8), 7);
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.FindFirst(Calendar(BusinessWeekdays.None), J(1), J(8), 6));
        Pass("B12");
        EqualFirst("B13", J(8), Calendar(), J(6), J(9), 3);
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.FindFirst(Calendar(), J(6), J(9), 2));
        Pass("B14");
        EqualFirst("B15", J(1), Calendar(), J(1), J(8), 1);
        Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.Count(Calendar(), J(1), J(8), 6));
        Pass("B16");
        Assert.ThrowsExactly<InvalidOperationException>(() => Calendar(BusinessWeekdays.Monday, [J(1), J(1)], 1));
        Pass("B17");
        var exclusions = new List<CivilDate> { J(1) };
        var snapshot = Calendar(BusinessWeekdays.Monday, exclusions, 1);
        exclusions.Clear();
        exclusions.Add(J(8));
        Assert.IsFalse(snapshot.IsBusinessDay(J(1)));
        Assert.IsTrue(snapshot.IsBusinessDay(J(8)));
        Pass("B18");
        var last = D(9999, 12, 30);
        var end = D(9999, 12, 31);
        Assert.AreEqual(1, BusinessDayOperations.Count(Calendar(BusinessWeekdays.All), last, end, 1));
        Assert.AreEqual(last, BusinessDayOperations.FindFirst(Calendar(BusinessWeekdays.All), last, end, 1));
        Pass("B19");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Calendar((BusinessWeekdays)128));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.Count(Calendar(), J(1), J(1), 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => BusinessDayOperations.FindFirst(Calendar(), J(1), J(1), 0));
        Pass("B20");
    }

    // Independent weekday oracle: DateOnly.DayOfWeek with an explicit Sunday-first
    // table, not the product's Gregorian day-number modulo or membership operation.
    private static readonly int[] DayBits = [64, 1, 2, 4, 8, 16, 32];
    private static CivilDate Convert(DateOnly day) => D(day.Year, day.Month, day.Day);
    private static CivilDate[] Expected(DateOnly start, int length, int mask, DateOnly[] excluded) =>
        Enumerable.Range(0, length).Select(start.AddDays)
            .Where(day => (mask & DayBits[(int)day.DayOfWeek]) != 0 && !excluded.Contains(day))
            .Select(Convert).ToArray();

    [TestMethod]
    public void IndependentWeekdayMaskAndFiniteBudgetGrid()
    {
        DateOnly[] anchors = [new(1, 1, 1), new(1900, 2, 25), new(2000, 2, 25), new(2024, 12, 24), new(9999, 12, 17)];
        int checks = 0;
        foreach (var anchor in anchors)
        foreach (int mask in Enumerable.Range(0, 128))
        foreach (int length in new[] { 0, 1, 7, 14 })
        foreach (bool withExclusions in new[] { false, true })
        {
            DateOnly[] excluded = withExclusions ? [anchor, anchor.AddDays(3), anchor.AddDays(3)] : [];
            var calendar = Calendar((BusinessWeekdays)mask, excluded.Select(Convert).ToArray(), excluded.Length);
            var expected = Expected(anchor, length, mask, excluded);
            var start = Convert(anchor);
            var end = Convert(anchor.AddDays(length));
            int fullBudget = length == 0 ? 1 : length;
            Assert.AreEqual(expected.Length, BusinessDayOperations.Count(calendar, start, end, fullBudget), $"Scenario {checks}");
            Assert.AreEqual(expected.FirstOrDefault(), BusinessDayOperations.FindFirst(calendar, start, end, fullBudget), $"Scenario {checks}");

            // Independently identify the first eligible day index without a product date operation.
            int firstIndex = -1;
            for (int i = 0; i < length; i++)
            {
                var day = anchor.AddDays(i);
                bool eligible = (mask & DayBits[(int)day.DayOfWeek]) != 0 && !excluded.Contains(day);
                Assert.AreEqual(eligible, calendar.IsBusinessDay(Convert(day)), $"Scenario {checks}, day {i}");
                if (eligible && firstIndex < 0)
                    firstIndex = i;
            }
            if (length > 1)
            {
                Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.Count(calendar, start, end, length - 1));
                if (firstIndex < 0 || firstIndex == length - 1)
                    Assert.ThrowsExactly<InvalidOperationException>(() => BusinessDayOperations.FindFirst(calendar, start, end, length - 1));
                else
                    Assert.AreEqual(expected[0], BusinessDayOperations.FindFirst(calendar, start, end, length - 1));
            }
            checks++;
        }
        Assert.AreEqual(5120, checks);
        Console.WriteLine("MATH-RS879-SWEEP|scenarios=" + checks + "|masks=128|PASS");
    }
}
