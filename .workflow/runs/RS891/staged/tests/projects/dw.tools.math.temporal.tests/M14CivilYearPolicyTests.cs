using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14CivilYearPolicyTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilYearPolicyIdentity Academic() => new(CivilYearPolicyKind.Academic, "P", "v1");
    private static CivilYearBoundary Y(string label, CivilDate start, CivilDate end) => new(label, start, end);

    [TestMethod]
    public void IdentityIsExplicitOrdinalAndValidated()
    {
        var identity = Academic();
        Assert.AreEqual(CivilYearPolicyKind.Academic, identity.Kind);
        Assert.AreEqual("P", identity.PolicyId);
        Assert.AreEqual("v1", identity.Version);
        Assert.AreEqual(identity, Academic());
        Assert.AreNotEqual(identity, new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "P", "v2"));
        Assert.AreNotEqual(identity, new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "p", "v1"));
        Assert.AreNotEqual(identity, new CivilYearPolicyIdentity(CivilYearPolicyKind.Fiscal, "P", "v1"));
        Assert.AreEqual(" P ", new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, " P ", "v1").PolicyId);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPolicyIdentity(default, "P", "v1"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPolicyIdentity((CivilYearPolicyKind)3, "P", "v1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, null!, "v1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "P", null!));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "", "v1"));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "P", " "));
        Console.WriteLine("MATH-RS891-YEAR-IDENTITY|explicitOrdinal=true|PASS");
    }

    [TestMethod]
    public void AcademicYearHasExplicitLabelAndHalfOpenLookup()
    {
        var year = Y("AY-X", D(2024, 9, 2), D(2025, 7, 1));
        var policy = new CivilYearPolicy(Academic(), [year], 1);
        Assert.AreEqual(year, policy.FindYear(D(2024, 9, 2)));
        Assert.AreEqual(year, policy.FindYear(D(2025, 6, 30)));
        Assert.IsNull(policy.FindYear(D(2025, 7, 1)));
        Assert.IsNull(policy.FindYear(D(2024, 9, 1)));
        var cohort = Y("cohort-X", D(2024, 2, 29), D(2025, 2, 28));
        Assert.AreEqual("cohort-X", cohort.Label);
        Assert.AreEqual(365, cohort.DayCount);
        Assert.AreEqual(Academic(), policy.Identity);
        Console.WriteLine("MATH-RS891-ACADEMIC|halfOpen=true|explicitLabel=true|PASS");
    }

    [TestMethod]
    public void FiscalYearsSortAndRetainExactCivilDayCounts()
    {
        var id = new CivilYearPolicyIdentity(CivilYearPolicyKind.Fiscal, "F", "v1");
        var first = Y("FY-X", D(2024, 4, 1), D(2025, 4, 1));
        var second = Y("FY-Y", D(2025, 4, 1), D(2026, 4, 1));
        var policy = new CivilYearPolicy(id, [second, first], 2);
        Assert.AreEqual(first, policy.Years[0]);
        Assert.AreEqual(second, policy.Years[1]);
        Assert.AreEqual(first, policy.FindYear(D(2025, 3, 31)));
        Assert.AreEqual(second, policy.FindYear(D(2025, 4, 1)));
        Assert.AreEqual(366, Y("L", D(2023, 7, 1), D(2024, 7, 1)).DayCount);
        Assert.AreEqual(365, Y("N", D(2024, 7, 1), D(2025, 7, 1)).DayCount);
        Console.WriteLine("MATH-RS891-FISCAL|adjacency=true|exactDayCounts=true|PASS");
    }

    [TestMethod]
    public void GapAndDefensiveSnapshotRemainExplicit()
    {
        var first = Y("Y1", D(2024, 1, 1), D(2024, 4, 1));
        var second = Y("Y2", D(2024, 4, 3), D(2024, 7, 1));
        var source = new List<CivilYearBoundary> { second, first };
        var policy = new CivilYearPolicy(Academic(), source, 2);
        source.Clear();
        Assert.AreEqual(2, policy.Years.Count);
        Assert.AreEqual(first, policy.FindYear(D(2024, 3, 31)));
        Assert.IsNull(policy.FindYear(D(2024, 4, 1)));
        Assert.IsNull(policy.FindYear(D(2024, 4, 2)));
        Assert.AreEqual(second, policy.FindYear(D(2024, 4, 3)));
        Assert.ThrowsExactly<NotSupportedException>(() => ((IList<CivilYearBoundary>)policy.Years)[0] = second);
        Console.WriteLine("MATH-RS891-SNAPSHOT|gaps=true|immutable=true|PASS");
    }

    [TestMethod]
    public void InvalidBoundariesAndPolicyInputsRefuse()
    {
        var start = D(2024, 1, 1);
        var end = D(2024, 2, 1);
        var first = Y("Y", start, end);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Y("Y", start, start));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Y("Y", end, start));
        Assert.ThrowsExactly<ArgumentNullException>(() => Y(null!, start, end));
        Assert.ThrowsExactly<ArgumentException>(() => Y(" ", start, end));
        Assert.ThrowsExactly<ArgumentNullException>(() => Y("Y", null!, end));
        Assert.ThrowsExactly<ArgumentNullException>(() => Y("Y", start, null!));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicy(Academic(), [], 1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicy(Academic(), [first, Y("Z", D(2024, 1, 31), D(2024, 3, 1))], 2));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicy(Academic(), [first, Y("Y", end, D(2024, 3, 1))], 2));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPolicy(Academic(), [first], 0));
        Assert.ThrowsExactly<InvalidOperationException>(() => new CivilYearPolicy(Academic(), [first, first], 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicy(null!, [first], 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicy(Academic(), null!, 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicy(Academic(), [null!], 1));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicy(Academic(), [first], 1).FindYear(null!));
        Console.WriteLine("MATH-RS891-YEAR-REFUSAL|overlap=true|duplicate=true|budget=true|PASS");
    }

    [TestMethod]
    public void FiniteUpperBoundaryRemainsExclusive()
    {
        var year = Y("last", D(9999, 12, 30), D(9999, 12, 31));
        var policy = new CivilYearPolicy(Academic(), [year], 1);
        Assert.AreEqual(1, year.DayCount);
        Assert.AreEqual(year, policy.FindYear(D(9999, 12, 30)));
        Assert.IsNull(policy.FindYear(D(9999, 12, 31)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => D(10000, 1, 1));
        Console.WriteLine("MATH-RS891-YEAR-RANGE|finite=true|PASS");
    }
}
