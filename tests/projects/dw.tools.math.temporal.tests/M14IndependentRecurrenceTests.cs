using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentRecurrenceTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilDate J(int day) => D(2024, 1, day);
    private static CivilRecurrence Rule(CivilDate anchor, RecurrenceFrequency frequency = RecurrenceFrequency.Daily,
        RecurrenceInvalidDatePolicy policy = RecurrenceInvalidDatePolicy.Clamp, int step = 1) =>
        new(anchor, frequency, step, policy);
    private static IReadOnlyList<CivilDate> Run(CivilRecurrence rule, CivilDate start, CivilDate end,
        int candidates = 100, int results = 100, IReadOnlyList<CivilDate>? exclusions = null, int inputs = 100) =>
        CivilRecurrenceOperations.Expand(rule, start, end, exclusions ?? [], candidates, results, inputs);
    private static void Pass(string id) => Console.WriteLine("MATH-RS878-REFERENCE|id=" + id + "|PASS");
    private static void Match(string id, CivilDate[] expected, IReadOnlyList<CivilDate> actual)
    {
        CollectionAssert.AreEqual(expected, actual.ToArray(), id);
        Pass(id);
    }

    [TestMethod]
    public void IndependentAnchorAndWindowLiterals()
    {
        var anchor = D(2024, 1, 31);
        var monthly = Rule(anchor, RecurrenceFrequency.Monthly);
        Match("R01", [anchor, D(2024, 2, 29), D(2024, 3, 31), D(2024, 4, 30)],
            Run(monthly, J(1), D(2024, 5, 1)));
        Match("R02", [D(2023, 1, 31), D(2023, 2, 28), D(2023, 3, 31)],
            Run(Rule(D(2023, 1, 31), RecurrenceFrequency.Monthly), D(2023, 1, 1), D(2023, 4, 1)));
        Match("R03", [D(2024, 2, 29), D(2025, 2, 28), D(2026, 2, 28), D(2027, 2, 28), D(2028, 2, 29)],
            Run(Rule(D(2024, 2, 29), RecurrenceFrequency.Yearly), J(1), D(2029, 1, 1)));
        var reject = Rule(anchor, RecurrenceFrequency.Monthly, RecurrenceInvalidDatePolicy.Reject);
        Assert.ThrowsExactly<ArgumentException>(() => Run(reject, J(1), D(2024, 3, 1)));
        Pass("R04");
        Match("R05", [anchor, D(2024, 3, 31)],
            Run(Rule(anchor, RecurrenceFrequency.Monthly, RecurrenceInvalidDatePolicy.Skip), J(1), D(2024, 5, 1)));
        Match("R06", [J(8), J(15)], Run(Rule(J(1), RecurrenceFrequency.Weekly), J(8), J(22)));
        Match("R07", [J(1), J(3)], Run(Rule(J(1)), J(1), J(4), exclusions: [J(2)]));
        Match("R08", [], Run(Rule(J(1)), J(2), J(2)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Run(Rule(J(1)), J(2), J(1)));
        Pass("R09");
        foreach (int step in new[] { 0, -1 })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Rule(J(1), step: step));
        Pass("R10");
        Match("R14", [J(1), J(3)], Run(Rule(J(1)), J(1), J(4), exclusions: [J(2), J(2)]));
        Match("R15", [], Run(Rule(J(10)), J(1), J(10), candidates: 1));
    }

    [TestMethod]
    public void IndependentBudgetAndOrderingLiterals()
    {
        var daily = Rule(J(1));
        Assert.ThrowsExactly<InvalidOperationException>(() => Run(daily, J(1), J(4), results: 2));
        Pass("R12");
        Assert.ThrowsExactly<InvalidOperationException>(() => Run(daily, J(1), J(4), candidates: 2, exclusions: [J(1), J(2), J(3)]));
        Pass("R13");
        Match("R16", [J(3), J(4)], Run(daily, J(3), J(5), candidates: 4, results: 2));
        Assert.ThrowsExactly<InvalidOperationException>(() => Run(daily, J(3), J(5), candidates: 3));
        Pass("R17");
        var reject = Rule(J(31), RecurrenceFrequency.Monthly, RecurrenceInvalidDatePolicy.Reject);
        Match("R18", [D(2024, 3, 31)], Run(reject, D(2024, 3, 1), D(2024, 4, 1), candidates: 3));
        Assert.ThrowsExactly<ArgumentException>(() => Run(reject, D(2024, 2, 1), D(2024, 3, 1), exclusions: [D(2024, 2, 29)]));
        Pass("R19");
        var skip = Rule(J(31), RecurrenceFrequency.Monthly, RecurrenceInvalidDatePolicy.Skip);
        Assert.ThrowsExactly<InvalidOperationException>(() => Run(skip, J(1), D(2024, 5, 1), candidates: 3));
        Pass("R20");
        Assert.ThrowsExactly<InvalidOperationException>(() => Run(daily, J(1), J(3), exclusions: [J(1), J(1)], inputs: 1));
        Pass("R21");
        Match("R22", [], Run(daily, J(1), J(3), candidates: 2, results: 0, exclusions: [J(1), J(2)], inputs: 2));
        var last = D(9999, 12, 30);
        Match("R23", [last], Run(Rule(last, step: int.MaxValue), last, D(9999, 12, 31), candidates: 1));
        Match("R24", [], Run(daily, J(1), J(1), candidates: 1, results: 0, inputs: 0));
        Match("R25", [D(2024, 2, 29)], Run(Rule(J(31), RecurrenceFrequency.Monthly), D(2024, 2, 29), D(2024, 3, 31), candidates: 2));
    }

    // Independent finite day scan: decide if each civil day is a slot marker
    // using modular day/month distance, never CalendarPeriod or product expansion.
    private static (Type? Failure, CivilDate[] Dates) Oracle(DateOnly anchor, DateOnly start, DateOnly end,
        RecurrenceFrequency frequency, RecurrenceInvalidDatePolicy policy, int step,
        int candidates, int results, DateOnly[] excluded)
    {
        var output = new List<CivilDate>();
        int charges = 0;
        for (var day = anchor; day < end; day = day.AddDays(1))
        {
            bool invalid = false;
            if (frequency is RecurrenceFrequency.Daily or RecurrenceFrequency.Weekly)
            {
                int stride = frequency == RecurrenceFrequency.Weekly ? 7 * step : step;
                if ((day.DayNumber - anchor.DayNumber) % stride != 0)
                    continue;
            }
            else
            {
                int months = (day.Year - anchor.Year) * 12 + day.Month - anchor.Month;
                int stride = frequency == RecurrenceFrequency.Yearly ? 12 * step : step;
                if (months % stride != 0)
                    continue;
                int lastDay = DateTime.DaysInMonth(day.Year, day.Month);
                int marker = anchor.Day <= lastDay ? anchor.Day : lastDay;
                if (day.Day != marker)
                    continue;
                invalid = marker != anchor.Day;
            }
            if (++charges > candidates)
                return (typeof(InvalidOperationException), []);
            if (day < start)
                continue;
            if (invalid && policy == RecurrenceInvalidDatePolicy.Reject)
                return (typeof(ArgumentException), []);
            if (invalid && policy == RecurrenceInvalidDatePolicy.Skip)
                continue;
            if (excluded.Contains(day))
                continue;
            if (output.Count == results)
                return (typeof(InvalidOperationException), []);
            output.Add(D(day.Year, day.Month, day.Day));
        }
        return (null, output.ToArray());
    }

    [TestMethod]
    public void IndependentDayScanAgreesAcrossFiniteScenarioGrid()
    {
        DateOnly[] anchors = [new(2023, 1, 31), new(2024, 2, 29), new(2024, 1, 1), new(2099, 12, 31)];
        (int Candidates, int Results)[] budgets = [(500, 500), (2, 500), (500, 1)];
        int checks = 0;
        foreach (var anchor in anchors)
        foreach (var frequency in Enum.GetValues<RecurrenceFrequency>())
        foreach (var policy in Enum.GetValues<RecurrenceInvalidDatePolicy>())
        foreach (int step in new[] { 1, 2, 3 })
        foreach (var budget in budgets)
        {
            var start = anchor.AddDays(5);
            var end = anchor.AddDays(410);
            DateOnly[] exclusions = [anchor.AddDays(7), anchor.AddDays(31), anchor.AddDays(365)];
            var expected = Oracle(anchor, start, end, frequency, policy, step, budget.Candidates, budget.Results, exclusions);
            CivilDate Convert(DateOnly date) => D(date.Year, date.Month, date.Day);
            var rule = Rule(Convert(anchor), frequency, policy, step);
            var input = exclusions.Select(Convert).ToArray();
            Type? failure = null;
            CivilDate[] actual = [];
            try
            {
                actual = Run(rule, Convert(start), Convert(end), budget.Candidates, budget.Results, input, input.Length).ToArray();
            }
            catch (Exception ex) when (ex.GetType() == typeof(InvalidOperationException) || ex.GetType() == typeof(ArgumentException))
            {
                failure = ex.GetType();
            }
            Assert.AreEqual(expected.Failure, failure, $"Scenario {checks}");
            CollectionAssert.AreEqual(expected.Dates, actual, $"Scenario {checks}");
            checks++;
        }
        Assert.AreEqual(432, checks);
        Console.WriteLine("MATH-RS878-SWEEP|scenarios=" + checks + "|PASS");
    }
}
