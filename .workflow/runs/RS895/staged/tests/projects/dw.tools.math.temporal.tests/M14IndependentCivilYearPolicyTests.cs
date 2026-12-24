using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentCivilYearPolicyTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static CivilYearBoundary Y(string label, CivilDate start, CivilDate end) => new(label, start, end);
    private static CivilYearPolicyIdentity A(string version = "v1") => new(CivilYearPolicyKind.Academic, "P", version);
    private static CivilYearPolicyIdentity F(string version = "v1") => new(CivilYearPolicyKind.Fiscal, "F", version);
    private static void Pass(string id) => Console.WriteLine("MATH-RS895-REFERENCE|id=" + id + "|PASS");
    private static void Boundary(string id) => Console.WriteLine("MATH-RS895-BOUNDARY|id=" + id + "|PASS");

    [TestMethod]
    public void FrozenAcademicAndFiscalYearLiterals()
    {
        var ay = Y("AY-X", D(2024,9,2), D(2025,7,1));
        var academic = new CivilYearPolicy(A(), [ay], 1);
        Assert.AreEqual("AY-X", academic.FindYear(D(2024,9,2))?.Label); Pass("A01");
        Assert.AreEqual("AY-X", academic.FindYear(D(2025,6,30))?.Label); Pass("A02");
        Assert.IsNull(academic.FindYear(D(2025,7,1))); Pass("A03");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicy(A(),
            [ay, Y("other", D(2025,6,30), D(2026,7,1))], 2)); Pass("A06");
        Assert.AreEqual("cohort-X", Y("cohort-X", D(2024,2,29), D(2025,2,28)).Label); Pass("A07");
        var fy = Y("FY-X", D(2024,4,1), D(2025,4,1));
        var next = Y("FY-Y", D(2025,4,1), D(2026,4,1));
        var fiscal = new CivilYearPolicy(F(), [fy,next], 2);
        Assert.AreEqual("FY-X", fiscal.FindYear(D(2025,3,31))?.Label); Pass("F01");
        Assert.AreEqual("FY-Y", fiscal.FindYear(D(2025,4,1))?.Label); Pass("F02");
        Assert.AreEqual(366, Y("leap", D(2023,7,1), D(2024,7,1)).DayCount); Pass("F03");
        Assert.AreEqual(365, Y("ordinary", D(2024,7,1), D(2025,7,1)).DayCount); Pass("F04");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Y("empty", D(2024,4,1), D(2024,4,1))); Pass("F08");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Y("beyond", D(9999,12,31), D(10000,1,1))); Pass("F10");
    }

    [TestMethod]
    public void ExplicitSnapshotSelectionBoundary()
    {
        var old = new CivilYearPolicy(A(), [Y("old", D(2024,9,2), D(2025,7,1))], 1);
        var newer = new CivilYearPolicy(A("v2"), [Y("new", D(2024,9,9), D(2025,7,1))], 1);
        Assert.AreNotEqual(old.Identity, newer.Identity);
        Assert.AreEqual("old", old.FindYear(D(2024,9,2))?.Label);
        Assert.IsNull(newer.FindYear(D(2024,9,2)));
        var constructors = typeof(CivilYearPolicy).GetConstructors();
        Assert.HasCount(1, constructors);
        var parameters = constructors[0].GetParameters();
        Assert.HasCount(3, parameters);
        Assert.AreEqual(typeof(CivilYearPolicyIdentity), parameters[0].ParameterType);
        Assert.IsFalse(parameters[0].IsOptional);
        Boundary("A08");
        var fiscal = new CivilYearPolicy(F(), [Y("FY-X", D(2024,4,1), D(2025,4,1))], 1);
        Assert.AreNotEqual(F("v9"), fiscal.Identity);
        Assert.AreEqual(F(), fiscal.Identity);
        Assert.IsNull(fiscal.FindYear(D(2025,4,1)));
        Boundary("F09");
    }

    [TestMethod]
    public void FrozenIdentityAndInputLimits()
    {
        foreach (var kind in new[] { (CivilYearPolicyKind)0, (CivilYearPolicyKind)3 })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPolicyIdentity(kind, "P", "v1"));
        Pass("Y01");
        Assert.AreNotEqual(A(), A("v2")); Pass("Y02");
        Assert.AreNotEqual(A(), new CivilYearPolicyIdentity(CivilYearPolicyKind.Fiscal, "P", "v1"));
        Assert.AreNotEqual(A(), new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "p", "v1")); Pass("Y03");
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, null!, "v1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "P", null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => Y(null!, D(2024,1,1), D(2024,2,1)));
        foreach (string value in new[] { "", " " })
        {
            Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, value, "v1"));
            Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicyIdentity(CivilYearPolicyKind.Academic, "P", value));
            Assert.ThrowsExactly<ArgumentException>(() => Y(value, D(2024,1,1), D(2024,2,1)));
        }
        Pass("Y04");
        var y1 = Y("Y1", D(2024,7,1), D(2025,7,1));
        var y2 = Y("Y2", D(2025,7,1), D(2026,7,1));
        var sorted = new CivilYearPolicy(A(), [y2,y1], 2);
        CollectionAssert.AreEqual(new[] { "Y1", "Y2" }, sorted.Years.Select(y => y.Label).ToArray());
        Assert.AreEqual("Y2", sorted.FindYear(D(2025,7,1))?.Label); Pass("Y05");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPolicy(A(), [y1,Y("Y1", D(2025,7,1), D(2026,7,1))], 2)); Pass("Y06");
        var gap = new CivilYearPolicy(A(), [Y("one", D(2024,1,1), D(2024,4,1)),Y("two", D(2024,4,3), D(2024,7,1))], 2);
        Assert.IsNull(gap.FindYear(D(2024,4,2))); Pass("Y07");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPolicy(A(), [y1], 0));
        Assert.ThrowsExactly<InvalidOperationException>(() => new CivilYearPolicy(A(), [y1,y2], 1)); Pass("Y08");
        var source = new List<CivilYearBoundary> { y1 };
        var snapshot = new CivilYearPolicy(A(), source, 1);
        source.Clear();
        Assert.HasCount(1, snapshot.Years);
        Assert.AreEqual("Y1", snapshot.FindYear(D(2024,7,1))?.Label); Pass("Y09");
        var last = Y("last", D(9999,12,30), D(9999,12,31));
        Assert.AreEqual(1, last.DayCount);
        Assert.IsNull(new CivilYearPolicy(A(), [last], 1).FindYear(D(9999,12,31))); Pass("Y10");
    }

    [TestMethod]
    public void IndependentGregorianDayScanAgreesWithLookup()
    {
        var intervals = new[] {
            (Label:"a", Start:new DateOnly(2023,12,28), End:new DateOnly(2024,2,29)),
            (Label:"b", Start:new DateOnly(2024,3,2), End:new DateOnly(2024,4,4)),
            (Label:"c", Start:new DateOnly(2024,4,4), End:new DateOnly(2024,5,1)) };
        var policy = new CivilYearPolicy(A(), intervals.Reverse().Select(x =>
            Y(x.Label,D(x.Start.Year,x.Start.Month,x.Start.Day),D(x.End.Year,x.End.Month,x.End.Day))).ToArray(), 3);
        int comparisons = 0;
        for (var date = new DateOnly(2023,12,25); date <= new DateOnly(2024,5,3); date = date.AddDays(1))
        {
            string? expected = null;
            foreach (var interval in intervals)
                if (date >= interval.Start && date < interval.End)
                    expected = interval.Label;
            Assert.AreEqual(expected, policy.FindYear(D(date.Year,date.Month,date.Day))?.Label);
            comparisons++;
        }
        foreach (var interval in intervals)
        {
            int expected = 0;
            for (var date = interval.Start; date < interval.End; date = date.AddDays(1)) expected++;
            Assert.AreEqual(expected, policy.Years.Single(y => y.Label == interval.Label).DayCount);
        }
        Console.WriteLine("MATH-RS895-INDEPENDENT-SCAN|comparisons=" + comparisons + "|PASS");
    }
}
