using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14TeachingDayOperationsTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilDate S(int day) => D(2024, 9, day);
    private const BusinessWeekdays Workdays = BusinessWeekdays.Monday | BusinessWeekdays.Tuesday |
        BusinessWeekdays.Wednesday | BusinessWeekdays.Thursday | BusinessWeekdays.Friday;

    private static BusinessDayCalendar Calendar(BusinessWeekdays weekdays = Workdays,
        params CivilDate[] exclusions) => new(weekdays, exclusions, exclusions.Length);

    private static CivilYearPeriodPolicy Policy(CivilDate start, CivilDate end, params CivilYearPeriod[] periods)
    {
        var years = new CivilYearPolicy(new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "A", "v1"),
            [new CivilYearBoundary("Y", start, end)], 1);
        return new CivilYearPeriodPolicy(years, periods, periods.Length == 0 ? 1 : periods.Length);
    }

    private static CivilYearPeriod P(string label, CivilDate start, CivilDate end,
        CivilYearPeriodKind kind = CivilYearPeriodKind.Teaching) => new("Y", label, kind, start, end);

    private static void Counts(CivilYearPeriodPolicy policy, BusinessDayCalendar calendar,
        CivilDate start, CivilDate end, int budget, int days, int weeks, int blocks)
    {
        Assert.AreEqual(days, TeachingDayOperations.CountDays(policy, calendar, start, end, budget));
        Assert.AreEqual(weeks, TeachingDayOperations.CountWeeks(policy, calendar, start, end,
            TeachingWeekCountMode.DistinctMondayWeeks, budget));
        Assert.AreEqual(blocks, TeachingDayOperations.CountWeeks(policy, calendar, start, end,
            TeachingWeekCountMode.CompleteFiveTeachingDayBlocks, budget));
    }

    [TestMethod]
    public void FullTeachingCoverageRespectsWeekdaysAndCallerExclusions()
    {
        var policy = Policy(S(2), S(10), P("P", S(2), S(10)));
        Counts(policy, Calendar(), S(2), S(9), 7, 5, 1, 1);
        Counts(policy, Calendar(Workdays, S(4)), S(2), S(9), 7, 4, 1, 0);
        Counts(policy, Calendar(Workdays, S(7)), S(2), S(9), 7, 5, 1, 1);
        Counts(policy, Calendar(Workdays, S(4), S(4)), S(2), S(9), 7, 4, 1, 0);
        Counts(policy, Calendar(BusinessWeekdays.None), S(2), S(9), 7, 0, 0, 0);
        Counts(policy, Calendar(), S(6), S(10), 4, 2, 2, 0);
        Console.WriteLine("MATH-RS893-TEACHING-ELIGIBILITY|weekday=true|exclusions=true|modes=true|PASS");
    }

    [TestMethod]
    public void GapsAndOtherPeriodKindsDoNotCreateTeaching()
    {
        var policy = Policy(S(2), S(9), P("P1", S(2), S(4)), P("P2", S(5), S(9)),
            P("S", S(4), S(5), CivilYearPeriodKind.Session),
            P("T", S(4), S(5), CivilYearPeriodKind.Transition));
        Counts(policy, Calendar(), S(2), S(9), 7, 4, 1, 0);
        Counts(policy, Calendar(Workdays, S(5)), S(2), S(9), 7, 3, 1, 0);
        var sparse = Policy(S(2), S(9), P("P1", S(2), S(3)), P("P2", S(6), S(7)));
        Counts(sparse, Calendar(), S(2), S(9), 7, 2, 1, 0);
        Console.WriteLine("MATH-RS893-TEACHING-GAPS|explicitCoverage=true|sessionsIndependent=true|PASS");
    }

    [TestMethod]
    public void AdjacentYearsShareOneMondayBucket()
    {
        var start = D(2024, 12, 30);
        var split = D(2025, 1, 1);
        var end = D(2025, 1, 6);
        var years = new CivilYearPolicy(new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "A", "v1"),
            [new CivilYearBoundary("Y2", split, end), new CivilYearBoundary("Y1", start, split)], 2);
        var policy = new CivilYearPeriodPolicy(years,
            [new CivilYearPeriod("Y2", "P", CivilYearPeriodKind.Teaching, split, end),
             new CivilYearPeriod("Y1", "P", CivilYearPeriodKind.Teaching, start, split)], 2);
        Counts(policy, Calendar(), start, end, 7, 5, 1, 1);
        var longerEnd = D(2025, 1, 7);
        var longer = Policy(start, longerEnd, P("P", start, longerEnd));
        Counts(longer, Calendar(), start, longerEnd, 8, 6, 2, 1);
        Counts(policy, Calendar(), start, end, 7, 5, 1, 1);
        Console.WriteLine("MATH-RS893-TEACHING-WEEKS|crossYear=true|replay=true|PASS");
    }

    [TestMethod]
    public void AggregateBudgetChargesEveryQueryDate()
    {
        var policy = Policy(S(2), S(9), P("P1", S(2), S(4)), P("P2", S(5), S(9)));
        var empty = Policy(S(2), S(9));
        Assert.ThrowsExactly<InvalidOperationException>(() => TeachingDayOperations.CountDays(policy, Calendar(), S(2), S(9), 6));
        Assert.ThrowsExactly<InvalidOperationException>(() => TeachingDayOperations.CountWeeks(policy, Calendar(), S(2), S(9),
            TeachingWeekCountMode.DistinctMondayWeeks, 6));
        Assert.ThrowsExactly<InvalidOperationException>(() => TeachingDayOperations.CountWeeks(empty, Calendar(), S(2), S(9),
            TeachingWeekCountMode.CompleteFiveTeachingDayBlocks, 6));
        Assert.ThrowsExactly<InvalidOperationException>(() => TeachingDayOperations.CountDays(empty, Calendar(), S(2), S(9), 6));
        Assert.ThrowsExactly<InvalidOperationException>(() => TeachingDayOperations.CountDays(policy, Calendar(BusinessWeekdays.None), S(2), S(9), 6));
        Counts(policy, Calendar(), S(2), S(9), 7, 4, 1, 0);
        Counts(empty, Calendar(), S(2), S(9), 7, 0, 0, 0);
        Counts(policy, Calendar(), S(1), S(9), 8, 4, 1, 0);
        Console.WriteLine("MATH-RS893-TEACHING-BUDGET|fullQuery=true|atomicRefusal=true|PASS");
    }

    [TestMethod]
    public void InvalidInputsRefuseEvenForEmptyQueries()
    {
        var policy = Policy(S(2), S(9));
        var calendar = Calendar();
        Counts(policy, calendar, S(2), S(2), 1, 0, 0, 0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TeachingDayOperations.CountDays(policy, calendar, S(3), S(2), 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TeachingDayOperations.CountDays(policy, calendar, S(2), S(2), 0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TeachingDayOperations.CountWeeks(policy, calendar, S(2), S(2), default, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => TeachingDayOperations.CountWeeks(policy, calendar, S(2), S(2), (TeachingWeekCountMode)3, 1));
        var fiscalYears = new CivilYearPolicy(new CivilYearPolicyIdentity(CivilYearPolicyKind.Fiscal, "F", "v1"),
            [new CivilYearBoundary("Y", S(2), S(9))], 1);
        var fiscal = new CivilYearPeriodPolicy(fiscalYears, [], 1);
        Assert.ThrowsExactly<ArgumentException>(() => TeachingDayOperations.CountDays(fiscal, calendar, S(2), S(2), 1));
        Assert.ThrowsExactly<ArgumentException>(() => TeachingDayOperations.CountWeeks(fiscal, calendar, S(2), S(2),
            TeachingWeekCountMode.DistinctMondayWeeks, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => TeachingDayOperations.CountDays(null!, calendar, S(2), S(2), 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => TeachingDayOperations.CountDays(policy, null!, S(2), S(2), 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => TeachingDayOperations.CountDays(policy, calendar, null!, S(2), 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => TeachingDayOperations.CountDays(policy, calendar, S(2), null!, 1));
        Console.WriteLine("MATH-RS893-TEACHING-REFUSAL|domain=true|mode=true|bounds=true|PASS");
    }

    [TestMethod]
    public void ExtremeCivilDatesDoNotRequireUnrepresentableWeekEndpoints()
    {
        var first = D(1, 1, 1);
        var firstEnd = D(1, 1, 2);
        Counts(Policy(first, firstEnd, P("P", first, firstEnd)), Calendar(BusinessWeekdays.All),
            first, firstEnd, 1, 1, 1, 0);
        var last = D(9999, 12, 30);
        var lastEnd = D(9999, 12, 31);
        Counts(Policy(last, lastEnd, P("P", last, lastEnd)), Calendar(BusinessWeekdays.All),
            last, lastEnd, 1, 1, 1, 0);
        Console.WriteLine("MATH-RS893-TEACHING-RANGE|civilOrigin=true|upperBound=true|PASS");
    }
}
