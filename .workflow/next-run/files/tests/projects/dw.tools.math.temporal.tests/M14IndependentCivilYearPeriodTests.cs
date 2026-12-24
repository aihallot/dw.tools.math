using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentCivilYearPeriodTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private const CivilYearPeriodKind T = CivilYearPeriodKind.Teaching;
    private const CivilYearPeriodKind S = CivilYearPeriodKind.Session;
    private const CivilYearPeriodKind X = CivilYearPeriodKind.Transition;
    private const CivilYearPeriodKind F = CivilYearPeriodKind.Fiscal;
    private static CivilYearPolicy A() => new(new(CivilYearPolicyKind.Academic, "A", "v1"),
        [new("Y", D(2024,9,2), D(2025,7,1))], 1);
    private static CivilYearPolicy Fiscal() => new(new(CivilYearPolicyKind.Fiscal, "F", "v1"),
        [new("FY", D(2024,4,1), D(2025,4,1))], 1);
    private static CivilYearPeriod P(string label, CivilYearPeriodKind kind, CivilDate start, CivilDate end, string year = "Y")
        => new(year, label, kind, start, end);
    private static void Pass(string id) => Console.WriteLine("MATH-RS896-REFERENCE|id=" + id + "|PASS");

    [TestMethod]
    public void FrozenAcademicAndFiscalPeriodLiterals()
    {
        var p1 = P("P1", T, D(2024,9,2), D(2024,12,21));
        var p2 = P("P2", T, D(2025,1,6), D(2025,6,1));
        var s1 = P("S1", S, D(2025,5,1), D(2025,5,3));
        var x = P("transition", X, D(2024,12,21), D(2025,1,6));
        var policy = new CivilYearPeriodPolicy(A(), [s1,p2,x,p1], 4);
        Assert.IsNull(policy.FindPeriod(D(2024,12,25), T)); Pass("A04");
        Assert.AreEqual("P2", policy.FindPeriod(D(2025,1,6), T)?.Label); Pass("A05");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(), [P("early",T,D(2024,9,1),D(2024,10,1))], 1)); Pass("A09");
        Assert.AreEqual("S1", policy.FindPeriod(D(2025,5,2), S)?.Label); Pass("A10");
        Assert.IsNull(policy.FindPeriod(D(2025,5,3), S)); Pass("A11");
        Assert.AreEqual("transition", policy.FindPeriod(D(2024,12,21), X)?.Label);
        Assert.IsNull(policy.FindPeriod(D(2024,12,21), T)); Pass("A12");
        var qa = P("Q-A",F,D(2024,4,1),D(2024,5,6),"FY");
        var qb = P("Q-B",F,D(2024,5,6),D(2024,7,1),"FY");
        Assert.AreEqual("Q-B",new CivilYearPeriodPolicy(Fiscal(),[qa,qb],2).FindPeriod(D(2024,5,6),F)?.Label); Pass("F05");
        var f1=P("first",F,D(2024,4,1),D(2024,6,1),"FY");
        var f2=P("second",F,D(2024,6,3),D(2024,7,1),"FY");
        Assert.IsNull(new CivilYearPeriodPolicy(Fiscal(),[f1,f2],2).FindPeriod(D(2024,6,2),F)); Pass("F06");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(Fiscal(),
            [P("first",F,D(2024,4,1),D(2024,6,2),"FY"),P("second",F,D(2024,6,1),D(2024,7,1),"FY")],2)); Pass("F07");
    }

    [TestMethod]
    public void FrozenKindContainmentAndOverlapLimits()
    {
        var first=P("P",T,D(2024,9,2),D(2024,12,21));
        var later=P("P2",T,D(2025,1,6),D(2025,6,1));
        var session=P("S",S,D(2025,5,1),D(2025,5,3));
        var gap=P("gap",S,D(2024,12,24),D(2024,12,26));
        var policy=new CivilYearPeriodPolicy(A(),[first,later,session,gap],4);
        Assert.IsNull(policy.FindPeriod(D(2024,12,21),T)); Pass("P01");
        Assert.AreEqual("P2",policy.FindPeriod(D(2025,5,2),T)?.Label);
        Assert.AreEqual("S",policy.FindPeriod(D(2025,5,2),S)?.Label); Pass("P02");
        Assert.AreEqual("gap",policy.FindPeriod(D(2024,12,25),S)?.Label);
        Assert.IsNull(policy.FindPeriod(D(2024,12,25),T)); Pass("P03");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(),[first,P("X",X,D(2024,12,20),D(2025,1,6))],2)); Pass("P04");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(),[session,P("S2",S,D(2025,5,2),D(2025,5,4))],2)); Pass("P05");
        var a=P("P1",T,D(2024,9,2),D(2024,10,1));
        var b=P("P2",T,D(2024,10,1),D(2024,12,21));
        Assert.AreEqual("P2",new CivilYearPeriodPolicy(A(),[b,a],2).FindPeriod(D(2024,10,1),T)?.Label); Pass("P06");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(),[P("unknown",T,D(2024,9,2),D(2024,9,3),"missing")],1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(),[P("late",T,D(2025,6,30),D(2025,7,2))],1)); Pass("P07");
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(Fiscal(),[P("bad",T,D(2024,4,1),D(2024,4,2),"FY")],1));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(),[P("bad",F,D(2024,9,2),D(2024,9,3))],1)); Pass("P08");
    }

    [TestMethod]
    public void FrozenIdentityBudgetAndSnapshotLimits()
    {
        var a=P("same",T,D(2024,9,2),D(2024,10,1));
        var b=P("same",T,D(2024,10,1),D(2024,12,21));
        Assert.ThrowsExactly<ArgumentException>(() => new CivilYearPeriodPolicy(A(),[a,b],2));
        var years=new CivilYearPolicy(A().Identity,[A().Years[0],new("Y2",D(2025,7,1),D(2026,7,1))],2);
        var later=P("same",T,D(2025,9,2),D(2025,10,1),"Y2");
        var session=P("same",S,D(2024,9,2),D(2024,9,3));
        var composite=new CivilYearPeriodPolicy(years,[later,session,a],3);
        Assert.AreEqual(a,composite.FindPeriod(D(2024,9,2),T));
        Assert.AreEqual(session,composite.FindPeriod(D(2024,9,2),S));
        Assert.AreEqual(later,composite.FindPeriod(D(2025,9,2),T)); Pass("P09");
        var empty=new CivilYearPeriodPolicy(A(),[],1);
        Assert.IsNull(empty.FindPeriod(D(2024,9,2),T));
        Assert.ThrowsExactly<InvalidOperationException>(() => new CivilYearPeriodPolicy(A(),[a,b],1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new CivilYearPeriodPolicy(A(),[],0)); Pass("P10");
        var source=new List<CivilYearPeriod>{a};
        var snapshot=new CivilYearPeriodPolicy(A(),source,1);
        source.Clear();
        Assert.AreEqual(a,snapshot.FindPeriod(D(2024,9,2),T));
        Assert.HasCount(1,snapshot.Periods); Pass("P11");
        foreach (var kind in new[]{(CivilYearPeriodKind)0,(CivilYearPeriodKind)5})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => empty.FindPeriod(D(2024,1,1),kind));
        Assert.ThrowsExactly<ArgumentException>(() => empty.FindPeriod(D(2024,1,1),F)); Pass("P12");
    }

    [TestMethod]
    public void IndependentKindSpecificDayScan()
    {
        var rows=new[]{
            (Label:"a",Kind:T,Start:new DateOnly(2024,9,2),End:new DateOnly(2024,9,9)),
            (Label:"b",Kind:T,Start:new DateOnly(2024,9,16),End:new DateOnly(2024,9,23)),
            (Label:"x",Kind:X,Start:new DateOnly(2024,9,9),End:new DateOnly(2024,9,16)),
            (Label:"s",Kind:S,Start:new DateOnly(2024,9,7),End:new DateOnly(2024,9,12))};
        var policy=new CivilYearPeriodPolicy(A(),rows.Reverse().Select(r=>P(r.Label,r.Kind,
            D(r.Start.Year,r.Start.Month,r.Start.Day),D(r.End.Year,r.End.Month,r.End.Day))).ToArray(),4);
        int comparisons=0;
        for(var day=new DateOnly(2024,8,30);day<=new DateOnly(2024,9,25);day=day.AddDays(1))
            foreach(var kind in new[]{T,S,X})
            {
                string? expected=null;
                foreach(var row in rows)
                    if(row.Kind==kind && day>=row.Start && day<row.End) expected=row.Label;
                Assert.AreEqual(expected,policy.FindPeriod(D(day.Year,day.Month,day.Day),kind)?.Label);
                comparisons++;
            }
        foreach(var row in rows)
            Assert.AreEqual(row.End.DayNumber-row.Start.DayNumber,policy.Periods.Single(x=>x.Label==row.Label).DayCount);
        Console.WriteLine("MATH-RS896-INDEPENDENT-SCAN|comparisons="+comparisons+"|PASS");
    }
}
