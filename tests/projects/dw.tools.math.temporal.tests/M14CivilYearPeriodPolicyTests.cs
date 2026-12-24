using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14CivilYearPeriodPolicyTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilYearPolicy Academic() => new(
        new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "A", "v1"),
        [new CivilYearBoundary("Y", D(2024, 9, 2), D(2025, 7, 1))], 1);
    private static CivilYearPolicy Fiscal() => new(
        new CivilYearPolicyIdentity(CivilYearPolicyKind.Fiscal, "F", "v1"),
        [new CivilYearBoundary("F", D(2024, 4, 1), D(2025, 4, 1))], 1);
    private static CivilYearPeriod P(string label, CivilYearPeriodKind kind, CivilDate start, CivilDate end) =>
        new("Y", label, kind, start, end);

    [TestMethod]
    public void AcademicKindsRemainExplicitAndHalfOpen()
    {
        var years = Academic();
        var p1 = P("P1", CivilYearPeriodKind.Teaching, D(2024, 9, 2), D(2024, 12, 21));
        var p2 = P("P2", CivilYearPeriodKind.Teaching, D(2025, 1, 6), D(2025, 6, 1));
        var session = P("S", CivilYearPeriodKind.Session, D(2025, 5, 1), D(2025, 5, 3));
        var transition = P("T", CivilYearPeriodKind.Transition, D(2024, 12, 21), D(2025, 1, 6));
        var gapSession = P("G", CivilYearPeriodKind.Session, D(2024, 12, 24), D(2024, 12, 26));
        var policy = new CivilYearPeriodPolicy(years, [transition, p2, session, p1, gapSession], 5);
        Assert.AreSame(years, policy.Years);
        Assert.AreEqual(p1, policy.FindPeriod(D(2024, 9, 2), CivilYearPeriodKind.Teaching));
        Assert.IsNull(policy.FindPeriod(D(2024, 12, 21), CivilYearPeriodKind.Teaching));
        Assert.AreEqual(transition, policy.FindPeriod(D(2024, 12, 21), CivilYearPeriodKind.Transition));
        Assert.AreEqual(p2, policy.FindPeriod(D(2025, 1, 6), CivilYearPeriodKind.Teaching));
        Assert.AreEqual(p2, policy.FindPeriod(D(2025, 5, 2), CivilYearPeriodKind.Teaching));
        Assert.AreEqual(session, policy.FindPeriod(D(2025, 5, 2), CivilYearPeriodKind.Session));
        Assert.IsNull(policy.FindPeriod(D(2025, 5, 3), CivilYearPeriodKind.Session));
        Assert.AreEqual(gapSession, policy.FindPeriod(D(2024, 12, 25), CivilYearPeriodKind.Session));
        Assert.AreEqual(transition, policy.FindPeriod(D(2024, 12, 25), CivilYearPeriodKind.Transition));
        Assert.IsNull(policy.FindPeriod(D(2024, 12, 25), CivilYearPeriodKind.Teaching));
        Assert.IsNull(policy.FindPeriod(D(2025, 7, 1), CivilYearPeriodKind.Teaching));
        Assert.AreEqual(2, session.DayCount);
        Console.WriteLine("MATH-RS892-ACADEMIC-PERIODS|kindSpecific=true|halfOpen=true|PASS");
    }

    [TestMethod]
    public void FiscalPeriodsUseCallerBoundariesAndGaps()
    {
        var a = new CivilYearPeriod("F", "Q-A", CivilYearPeriodKind.Fiscal, D(2024, 4, 1), D(2024, 5, 6));
        var b = new CivilYearPeriod("F", "Q-B", CivilYearPeriodKind.Fiscal, D(2024, 5, 6), D(2024, 6, 1));
        var c = new CivilYearPeriod("F", "Q-C", CivilYearPeriodKind.Fiscal, D(2024, 6, 3), D(2024, 7, 1));
        var policy = new CivilYearPeriodPolicy(Fiscal(), [c, a, b], 3);
        Assert.AreEqual(35, a.DayCount);
        Assert.AreEqual(a, policy.FindPeriod(D(2024, 5, 5), CivilYearPeriodKind.Fiscal));
        Assert.AreEqual(b, policy.FindPeriod(D(2024, 5, 6), CivilYearPeriodKind.Fiscal));
        Assert.IsNull(policy.FindPeriod(D(2024, 6, 2), CivilYearPeriodKind.Fiscal));
        Assert.AreEqual(c, policy.FindPeriod(D(2024, 6, 3), CivilYearPeriodKind.Fiscal));
        Console.WriteLine("MATH-RS892-FISCAL-PERIODS|callerBoundaries=true|gaps=true|PASS");
    }

    [TestMethod]
    public void SnapshotOrderingAndCompositeIdentityAreDeterministic()
    {
        var years = new CivilYearPolicy(Academic().Identity,
            [new CivilYearBoundary("Y2", D(2025, 7, 1), D(2026, 7, 1)), Academic().Years[0]], 2);
        var first = P("same", CivilYearPeriodKind.Teaching, D(2024, 9, 2), D(2024, 10, 1));
        var next = P("next", CivilYearPeriodKind.Teaching, D(2024, 10, 1), D(2024, 12, 21));
        var session = P("same", CivilYearPeriodKind.Session, D(2024, 9, 2), D(2024, 9, 3));
        var later = new CivilYearPeriod("Y2", "same", CivilYearPeriodKind.Teaching, D(2025, 9, 2), D(2025, 10, 1));
        var input = new List<CivilYearPeriod> { later, session, next, first };
        var policy = new CivilYearPeriodPolicy(years, input, 4);
        input.Clear();
        CollectionAssert.AreEqual(new[] { first, next, session, later }, policy.Periods.ToArray());
        Assert.AreEqual(next, policy.FindPeriod(D(2024, 10, 1), CivilYearPeriodKind.Teaching));
        Assert.AreEqual(later, policy.FindPeriod(D(2025, 9, 2), CivilYearPeriodKind.Teaching));
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<CivilYearPeriod>)policy.Periods)[0] = later);
        Console.WriteLine("MATH-RS892-PERIOD-SNAPSHOT|ordered=true|compositeIdentity=true|immutable=true|PASS");
    }

    [TestMethod]
    public void OverlapAndContainmentRefuse()
    {
        var years = Academic();
        var first = P("P", CivilYearPeriodKind.Teaching, D(2024, 9, 2), D(2024, 12, 21));
        var overlapping = P("Q", CivilYearPeriodKind.Teaching, D(2024, 12, 20), D(2025, 1, 6));
        var transition = P("T", CivilYearPeriodKind.Transition, D(2024, 12, 20), D(2025, 1, 6));
        var duplicate = P("P", CivilYearPeriodKind.Teaching, D(2025, 1, 6), D(2025, 2, 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years, [overlapping, first], 2));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years, [transition, first], 2));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years, [duplicate, first], 2));
        var s1 = P("S1", CivilYearPeriodKind.Session, D(2025, 5, 1), D(2025, 5, 3));
        var s2 = P("S2", CivilYearPeriodKind.Session, D(2025, 5, 2), D(2025, 5, 4));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years, [s1, s2], 2));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years,
            [P("early", CivilYearPeriodKind.Teaching, D(2024, 9, 1), D(2024, 10, 1))], 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years,
            [P("late", CivilYearPeriodKind.Teaching, D(2025, 6, 30), D(2025, 7, 2))], 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years,
            [new CivilYearPeriod("y", "P", CivilYearPeriodKind.Teaching, D(2024, 9, 2), D(2024, 9, 3))], 1));
        var f1 = new CivilYearPeriod("F", "F1", CivilYearPeriodKind.Fiscal, D(2024, 4, 1), D(2024, 6, 2));
        var f2 = new CivilYearPeriod("F", "F2", CivilYearPeriodKind.Fiscal, D(2024, 6, 1), D(2024, 7, 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(Fiscal(), [f1, f2], 2));
        Console.WriteLine("MATH-RS892-PERIOD-REFUSAL|overlap=true|duplicate=true|containment=true|PASS");
    }

    [TestMethod]
    public void KindAndBudgetValidationPrecedeLookup()
    {
        var years = Academic();
        var period = P("P", CivilYearPeriodKind.Teaching, D(2024, 9, 2), D(2024, 9, 3));
        var empty = new CivilYearPeriodPolicy(years, [], 1);
        Assert.AreEqual(0, empty.Periods.Count);
        Assert.IsNull(empty.FindPeriod(D(2024, 9, 2), CivilYearPeriodKind.Teaching));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPeriodPolicy(years, [], 0));
        Assert.ThrowsExactly<InvalidOperationException>(() => new CivilYearPeriodPolicy(years, [period, period], 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => empty.FindPeriod(D(2024, 1, 1), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => empty.FindPeriod(D(2024, 1, 1), (CivilYearPeriodKind)5));
        Assert.ThrowsExactly<ArgumentException>(() => empty.FindPeriod(D(2024, 1, 1), CivilYearPeriodKind.Fiscal));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(years,
            [P("F", CivilYearPeriodKind.Fiscal, D(2024, 9, 2), D(2024, 9, 3))], 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(Fiscal(),
            [new CivilYearPeriod("F", "P", CivilYearPeriodKind.Teaching, D(2024, 4, 1), D(2024, 4, 2))], 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(Fiscal(), [], 1)
            .FindPeriod(D(2024, 1, 1), CivilYearPeriodKind.Teaching));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPeriodPolicy(null!, [], 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPeriodPolicy(years, null!, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPeriodPolicy(years, [null!], 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => empty.FindPeriod(null!, CivilYearPeriodKind.Teaching));
        Console.WriteLine("MATH-RS892-PERIOD-BOUNDARIES|kind=true|budget=true|nulls=true|PASS");
    }

    [TestMethod]
    public void PeriodValueValidatesLabelsAndPositiveCivilBounds()
    {
        var start = D(2024, 9, 2);
        var end = D(2024, 9, 3);
        var value = new CivilYearPeriod(" Y ", " P ", CivilYearPeriodKind.Teaching, start, end);
        Assert.AreEqual(" Y ", value.YearLabel);
        Assert.AreEqual(" P ", value.Label);
        Assert.AreEqual(CivilYearPeriodKind.Teaching, value.Kind);
        Assert.AreEqual(start, value.StartInclusive);
        Assert.AreEqual(end, value.EndExclusive);
        Assert.AreEqual(1, value.DayCount);
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPeriod(null!, "P", CivilYearPeriodKind.Teaching, start, end));
        Assert.ThrowsExactly<ArgumentNullException>(() => P(null!, CivilYearPeriodKind.Teaching, start, end));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriod(" ", "P", CivilYearPeriodKind.Teaching, start, end));
        Assert.ThrowsExactly<ArgumentException>(() => P("", CivilYearPeriodKind.Teaching, start, end));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => P("P", default, start, end));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => P("P", (CivilYearPeriodKind)5, start, end));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => P("P", CivilYearPeriodKind.Teaching, start, start));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => P("P", CivilYearPeriodKind.Teaching, end, start));
        Assert.ThrowsExactly<ArgumentNullException>(() => P("P", CivilYearPeriodKind.Teaching, null!, end));
        Assert.ThrowsExactly<ArgumentNullException>(() => P("P", CivilYearPeriodKind.Teaching, start, null!));
        Console.WriteLine("MATH-RS892-PERIOD-VALUE|labels=true|civilBounds=true|PASS");
    }
}
