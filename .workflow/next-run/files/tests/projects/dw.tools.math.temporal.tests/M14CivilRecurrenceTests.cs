using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14CivilRecurrenceTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilRecurrence Rule(CivilDate anchor, RecurrenceFrequency frequency = RecurrenceFrequency.Daily,
        RecurrenceInvalidDatePolicy policy = RecurrenceInvalidDatePolicy.Clamp, int step = 1) =>
        new(anchor, frequency, step, policy);

    private static IReadOnlyList<CivilDate> Expand(CivilRecurrence rule, CivilDate start, CivilDate end,
        int candidates = 100, int results = 100, IReadOnlyList<CivilDate>? exclusions = null, int inputs = 100) =>
        CivilRecurrenceOperations.Expand(rule, start, end, exclusions ?? [], candidates, results, inputs);

    [TestMethod]
    public void MonthlyAndYearlyRulesRemainAnchored()
    {
        var monthly = Rule(D(2024, 1, 31), RecurrenceFrequency.Monthly);
        CollectionAssert.AreEqual(new[] { D(2024, 1, 31), D(2024, 2, 29), D(2024, 3, 31), D(2024, 4, 30) },
            Expand(monthly, D(2024, 1, 1), D(2024, 5, 1)).ToArray());
        CollectionAssert.AreEqual(new[] { D(2023, 1, 31), D(2023, 2, 28), D(2023, 3, 31) },
            Expand(Rule(D(2023, 1, 31), RecurrenceFrequency.Monthly), D(2023, 1, 1), D(2023, 4, 1)).ToArray());
        CollectionAssert.AreEqual(new[] { D(2024, 2, 29), D(2025, 2, 28), D(2026, 2, 28), D(2027, 2, 28), D(2028, 2, 29) },
            Expand(Rule(D(2024, 2, 29), RecurrenceFrequency.Yearly), D(2024, 1, 1), D(2029, 1, 1)).ToArray());
        Console.WriteLine("MATH-RS874-RECURRENCE|R01-R03=PASS");
    }

    [TestMethod]
    public void SkipAndRejectUseInWindowMarkersBeforeExclusions()
    {
        var anchor = D(2024, 1, 31);
        var skip = Rule(anchor, RecurrenceFrequency.Monthly, RecurrenceInvalidDatePolicy.Skip);
        var reject = Rule(anchor, RecurrenceFrequency.Monthly, RecurrenceInvalidDatePolicy.Reject);
        CollectionAssert.AreEqual(new[] { anchor, D(2024, 3, 31) }, Expand(skip, D(2024, 1, 1), D(2024, 5, 1)).ToArray());
        Assert.ThrowsExactly<ArgumentException>(() => Expand(reject, D(2024, 1, 1), D(2024, 3, 1)));
        CollectionAssert.AreEqual(new[] { D(2024, 3, 31) }, Expand(reject, D(2024, 3, 1), D(2024, 4, 1), candidates: 3).ToArray());
        Assert.ThrowsExactly<ArgumentException>(() => Expand(reject, D(2024, 2, 1), D(2024, 3, 1), exclusions: [D(2024, 2, 29)]));
        Assert.ThrowsExactly<InvalidOperationException>(() => Expand(skip, D(2024, 1, 1), D(2024, 5, 1), candidates: 3));
        CollectionAssert.AreEqual(new[] { D(2024, 2, 29) },
            Expand(Rule(anchor, RecurrenceFrequency.Monthly), D(2024, 2, 29), D(2024, 3, 31), candidates: 2).ToArray());
        Console.WriteLine("MATH-RS874-RECURRENCE|R04-R05-R18-R19-R20-R25=PASS");
    }

    [TestMethod]
    public void DailyWeeklyAndExclusionsRespectFiniteHalfOpenQuery()
    {
        var daily = Rule(D(2024, 1, 1));
        CollectionAssert.AreEqual(new[] { D(2024, 1, 8), D(2024, 1, 15) },
            Expand(Rule(daily.Anchor, RecurrenceFrequency.Weekly), D(2024, 1, 8), D(2024, 1, 22)).ToArray());
        CollectionAssert.AreEqual(new[] { D(2024, 1, 1), D(2024, 1, 3) },
            Expand(daily, D(2024, 1, 1), D(2024, 1, 4), exclusions: [D(2024, 1, 2), D(2024, 1, 2)]).ToArray());
        Assert.AreEqual(0, Expand(daily, D(2024, 1, 2), D(2024, 1, 2), candidates: 1, results: 0, inputs: 0).Count);
        Assert.AreEqual(0, Expand(daily, D(2023, 12, 1), daily.Anchor, candidates: 1).Count);
        Assert.AreEqual(0, Expand(daily, daily.Anchor, daily.Anchor, candidates: 1, results: 0, inputs: 0).Count);
        Console.WriteLine("MATH-RS874-RECURRENCE|R06-R07-R08-R14-R15-R24=PASS");
    }

    [TestMethod]
    public void CandidateResultAndRawInputBudgetsAreIndependent()
    {
        var daily = Rule(D(2024, 1, 1));
        var end = D(2024, 1, 4);
        Assert.ThrowsExactly<InvalidOperationException>(() => Expand(daily, daily.Anchor, end, results: 2));
        Assert.ThrowsExactly<InvalidOperationException>(() => Expand(daily, daily.Anchor, end, candidates: 2, exclusions: [daily.Anchor, D(2024, 1, 2), D(2024, 1, 3)]));
        CollectionAssert.AreEqual(new[] { D(2024, 1, 3), D(2024, 1, 4) },
            Expand(daily, D(2024, 1, 3), D(2024, 1, 5), candidates: 4, results: 2).ToArray());
        Assert.ThrowsExactly<InvalidOperationException>(() => Expand(daily, D(2024, 1, 3), D(2024, 1, 5), candidates: 3));
        Assert.ThrowsExactly<InvalidOperationException>(() => Expand(daily, daily.Anchor, end, exclusions: [daily.Anchor, daily.Anchor], inputs: 1));
        Assert.AreEqual(0, Expand(daily, daily.Anchor, D(2024, 1, 3), candidates: 2, results: 0,
            exclusions: [daily.Anchor, D(2024, 1, 2)], inputs: 2).Count);
        var snapshot = Expand(daily, daily.Anchor, end);
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<CivilDate>)snapshot)[0] = D(2000, 1, 1));
        Console.WriteLine("MATH-RS874-RECURRENCE|R12-R13-R16-R17-R21-R22=PASS");
    }

    [TestMethod]
    public void InvalidInputsAndExtremeStepsAreExplicit()
    {
        var daily = Rule(D(2024, 1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Expand(daily, D(2024, 1, 2), daily.Anchor));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Rule(daily.Anchor, step: 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Rule(daily.Anchor, step: -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Rule(daily.Anchor, frequency: default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Rule(daily.Anchor, policy: default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Expand(daily, daily.Anchor, daily.Anchor, candidates: 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Expand(daily, daily.Anchor, daily.Anchor, results: -1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Expand(daily, daily.Anchor, daily.Anchor, inputs: -1));
        Assert.ThrowsExactly<ArgumentNullException>(() => Rule(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => CivilRecurrenceOperations.Expand(null!, daily.Anchor, daily.Anchor, [], 1, 0, 0));
        Assert.ThrowsExactly<ArgumentNullException>(() => CivilRecurrenceOperations.Expand(daily, daily.Anchor, daily.Anchor, null!, 1, 0, 0));
        Assert.ThrowsExactly<ArgumentNullException>(() => Expand(daily, daily.Anchor, daily.Anchor, exclusions: [null!]));
        var extreme = Rule(D(9999, 12, 30), step: int.MaxValue);
        CollectionAssert.AreEqual(new[] { extreme.Anchor }, Expand(extreme, extreme.Anchor, D(9999, 12, 31), candidates: 1).ToArray());
        var yearly = Rule(D(9999, 12, 30), RecurrenceFrequency.Yearly, step: int.MaxValue);
        CollectionAssert.AreEqual(new[] { yearly.Anchor }, Expand(yearly, yearly.Anchor, D(9999, 12, 31), candidates: 1).ToArray());
        Console.WriteLine("MATH-RS874-RECURRENCE|R09-R10-R11-R23=PASS");
    }
}
