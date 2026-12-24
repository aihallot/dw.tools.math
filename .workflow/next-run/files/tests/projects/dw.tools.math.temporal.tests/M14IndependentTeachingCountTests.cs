using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentTeachingCountTests
{
    private static CivilDate D(int y, int m, int d) => new(y,m,d);
    private static CivilDate S(int day) => D(2024,9,day);
    private const BusinessWeekdays Workdays = BusinessWeekdays.Monday | BusinessWeekdays.Tuesday |
        BusinessWeekdays.Wednesday | BusinessWeekdays.Thursday | BusinessWeekdays.Friday;
    private const TeachingWeekCountMode Weeks = TeachingWeekCountMode.DistinctMondayWeeks;
    private const TeachingWeekCountMode Blocks = TeachingWeekCountMode.CompleteFiveTeachingDayBlocks;
    private static CivilYearPolicyIdentity A() => new(CivilYearPolicyKind.Academic,"A","v1");
    private static BusinessDayCalendar C(BusinessWeekdays mask = Workdays, params CivilDate[] excluded)
        => new(mask,excluded,excluded.Length);
    private static CivilYearPeriod P(CivilDate start,CivilDate end,string label="P",string year="Y",
        CivilYearPeriodKind kind=CivilYearPeriodKind.Teaching) => new(year,label,kind,start,end);
    private static CivilYearPeriodPolicy Policy(CivilDate start,CivilDate end,params CivilYearPeriod[] periods)
        => new(new CivilYearPolicy(A(),[new("Y",start,end)],1),periods,System.Math.Max(1,periods.Length));
    private static int Days(CivilYearPeriodPolicy policy,BusinessDayCalendar calendar,CivilDate start,CivilDate end,int budget)
        => TeachingDayOperations.CountDays(policy,calendar,start,end,budget);
    private static int Count(CivilYearPeriodPolicy policy,BusinessDayCalendar calendar,CivilDate start,CivilDate end,
        TeachingWeekCountMode mode,int budget) => TeachingDayOperations.CountWeeks(policy,calendar,start,end,mode,budget);
    private static void Match(CivilYearPeriodPolicy policy,BusinessDayCalendar calendar,CivilDate start,CivilDate end,
        int budget,int days,int weeks,int blocks)
    {
        Assert.AreEqual(days,Days(policy,calendar,start,end,budget));
        Assert.AreEqual(weeks,Count(policy,calendar,start,end,Weeks,budget));
        Assert.AreEqual(blocks,Count(policy,calendar,start,end,Blocks,budget));
    }
    private static void Pass(string id) => Console.WriteLine("MATH-RS897-REFERENCE|id="+id+"|PASS");

    [TestMethod]
    public void FrozenTeachingEligibilityAndWeekModes()
    {
        var policy=Policy(S(2),S(10),P(S(2),S(10)));
        Assert.AreEqual(5,Days(policy,C(),S(2),S(9),7)); Pass("T01");
        Assert.AreEqual(4,Days(policy,C(Workdays,S(4)),S(2),S(9),7)); Pass("T02");
        Assert.AreEqual(5,Days(policy,C(Workdays,S(7)),S(2),S(9),7)); Pass("T03");
        Assert.AreEqual(4,Days(policy,C(Workdays,S(4),S(4)),S(2),S(9),7)); Pass("T04");
        Assert.AreEqual(2,Days(policy,C(),S(6),S(10),4)); Pass("T05");
        Assert.AreEqual(2,Count(policy,C(),S(6),S(10),Weeks,4)); Pass("T06");
        Assert.AreEqual(0,Count(policy,C(),S(6),S(10),Blocks,4)); Pass("T07");
        Assert.AreEqual(0,Days(policy,C(BusinessWeekdays.None),S(2),S(9),7)); Pass("T08");
        Assert.ThrowsExactly<InvalidOperationException>(()=>Days(policy,C(),S(2),S(9),6)); Pass("T09");
        Assert.AreEqual(5,Days(policy,C(),S(2),S(9),7)); Pass("T10");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Count(policy,C(),S(2),S(9),default,7)); Pass("T11");
        var calendar=C(Workdays,S(4));
        int first=Count(policy,calendar,S(2),S(9),Weeks,7);
        Assert.AreEqual(1,first);
        Assert.AreEqual(first,Count(policy,calendar,S(2),S(9),Weeks,7)); Pass("T12");
    }

    [TestMethod]
    public void FrozenGapsAndCrossYearWitnesses()
    {
        var p1=P(S(2),S(4),"P1");
        var p2=P(S(5),S(9),"P2");
        var gap=Policy(S(2),S(9),p1,p2);
        Assert.AreEqual(4,Days(gap,C(),S(2),S(9),7)); Pass("D01");
        var session=Policy(S(2),S(9),p1,p2,P(S(4),S(5),"S",kind:CivilYearPeriodKind.Session));
        Assert.AreEqual(4,Days(session,C(),S(2),S(9),7)); Pass("D02");
        Assert.AreEqual(3,Days(gap,C(Workdays,S(5)),S(2),S(9),7)); Pass("D03");
        var start=D(2024,12,30); var split=D(2025,1,1); var end=D(2025,1,6);
        var years=new CivilYearPolicy(A(),[new("Y2",split,end),new("Y1",start,split)],2);
        var cross=new CivilYearPeriodPolicy(years,[P(start,split,year:"Y1"),P(split,end,year:"Y2")],2);
        Match(cross,C(),start,end,7,5,1,1); Pass("D04");
        var longEnd=D(2025,1,7);
        Match(Policy(start,longEnd,P(start,longEnd)),C(),start,longEnd,8,6,2,1); Pass("D05");
        var sparse=Policy(S(2),S(9),P(S(2),S(3),"one"),P(S(6),S(7),"two"));
        Match(sparse,C(),S(2),S(9),7,2,1,0); Pass("D06");
        Assert.ThrowsExactly<InvalidOperationException>(()=>Days(gap,C(),S(2),S(9),6));
        Assert.ThrowsExactly<InvalidOperationException>(()=>Count(gap,C(),S(2),S(9),Weeks,6));
        Assert.AreEqual(4,Days(gap,C(),S(2),S(9),7)); Pass("D07");
        var empty=Policy(S(2),S(9));
        Assert.ThrowsExactly<InvalidOperationException>(()=>Days(empty,C(),S(2),S(9),6));
        Assert.ThrowsExactly<InvalidOperationException>(()=>Count(empty,C(),S(2),S(9),Blocks,6));
        Match(empty,C(),S(2),S(9),7,0,0,0); Pass("D08");
    }

    [TestMethod]
    public void FrozenRefusalsAndCivilLimits()
    {
        var policy=Policy(S(2),S(9));
        Match(policy,C(),S(2),S(2),1,0,0,0);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Days(policy,C(),S(3),S(2),1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(()=>Count(policy,C(),S(2),S(2),(TeachingWeekCountMode)3,1)); Pass("D09");
        var fiscal=new CivilYearPeriodPolicy(new CivilYearPolicy(new(CivilYearPolicyKind.Fiscal,"F","v1"),
            [new("Y",S(2),S(9))],1),[],1);
        Assert.ThrowsExactly<ArgumentException>(()=>Days(fiscal,C(),S(2),S(2),1));
        Assert.ThrowsExactly<ArgumentException>(()=>Count(fiscal,C(),S(2),S(2),Weeks,1));
        Assert.ThrowsExactly<ArgumentException>(()=>Count(fiscal,C(),S(2),S(2),Blocks,1)); Pass("D10");
        var first=D(1,1,1); var firstEnd=D(1,1,2);
        Match(Policy(first,firstEnd,P(first,firstEnd)),C(BusinessWeekdays.All),first,firstEnd,1,1,1,0); Pass("D11");
        var last=D(9999,12,30); var lastEnd=D(9999,12,31);
        Match(Policy(last,lastEnd,P(last,lastEnd)),C(BusinessWeekdays.All),last,lastEnd,1,1,1,0); Pass("D12");
    }

    [TestMethod]
    public void IndependentGregorianEligibilityAndMondayBuckets()
    {
        static CivilDate Civil(DateOnly d)=>new(d.Year,d.Month,d.Day);
        var origin=new DateOnly(2024,12,23);
        var finish=new DateOnly(2025,1,13);
        var ranges=new[]{(Start:origin,End:origin.AddDays(5)),(Start:origin.AddDays(8),End:finish)};
        var policy=Policy(Civil(origin),Civil(finish),
            P(Civil(ranges[0].Start),Civil(ranges[0].End),"one"),
            P(Civil(ranges[1].Start),Civil(ranges[1].End),"two"));
        var excluded=new[]{origin.AddDays(2),origin.AddDays(9),origin.AddDays(13)};
        var masks=new[]{BusinessWeekdays.None,Workdays,BusinessWeekdays.All,BusinessWeekdays.Monday|BusinessWeekdays.Sunday};
        int scenarios=0;
        foreach(var mask in masks)
        for(int i=0;i<=21;i++)
        for(int j=i;j<=21;j++)
        {
            var start=origin.AddDays(i); var end=origin.AddDays(j);
            int days=0;
            var mondays=new HashSet<DateOnly>();
            for(var day=start;day<end;day=day.AddDays(1))
            {
                var weekday=day.DayOfWeek switch
                {
                    DayOfWeek.Monday=>BusinessWeekdays.Monday, DayOfWeek.Tuesday=>BusinessWeekdays.Tuesday,
                    DayOfWeek.Wednesday=>BusinessWeekdays.Wednesday, DayOfWeek.Thursday=>BusinessWeekdays.Thursday,
                    DayOfWeek.Friday=>BusinessWeekdays.Friday, DayOfWeek.Saturday=>BusinessWeekdays.Saturday,
                    _=>BusinessWeekdays.Sunday
                };
                if((mask&weekday)==0 || excluded.Contains(day) || !ranges.Any(r=>day>=r.Start && day<r.End)) continue;
                days++;
                var monday=day;
                while(monday.DayOfWeek!=DayOfWeek.Monday) monday=monday.AddDays(-1);
                mondays.Add(monday);
            }
            Match(policy,C(mask,excluded.Select(Civil).ToArray()),Civil(start),Civil(end),System.Math.Max(1,j-i),days,mondays.Count,days/5);
            scenarios++;
        }
        Console.WriteLine("MATH-RS897-INDEPENDENT-SCAN|scenarios="+scenarios+"|PASS");
    }
}
