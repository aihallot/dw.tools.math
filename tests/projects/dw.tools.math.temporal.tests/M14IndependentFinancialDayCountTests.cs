using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14IndependentFinancialDayCountTests
{
    private static CivilDate Civil(DateOnly date) => new(date.Year, date.Month, date.Day);
    private static CivilDate D(int y, int m, int d) => new(y, m, d);
    private static void Pass(string id) => Console.WriteLine("MATH-RS913-REFERENCE|id=" + id + "|PASS");
    private static void Boundary(string id) => Console.WriteLine("MATH-RS913-SELECTION-BOUNDARY|id=" + id + "|PASS");

    // Compare the fraction's integers directly against independently supplied ratios.
    private static void Fraction(CivilDate start, CivilDate end, FinancialDayCountConvention convention,
        long numerator, long denominator, string context)
    {
        var actual = FinancialDayCountOperations.YearFraction(start, end, convention);
        Assert.IsTrue(actual.Denominator > BigInteger.Zero, context);
        Assert.AreEqual(BigInteger.One, BigInteger.GreatestCommonDivisor(BigInteger.Abs(actual.Numerator), actual.Denominator), context);
        Assert.AreEqual(new BigInteger(numerator) * actual.Denominator,
            actual.Numerator * denominator, context);
    }

    [TestMethod]
    [DataRow("D01", FinancialDayCountConvention.Actual360, 2024,2,28, 2024,3,1, 2,360)]
    [DataRow("D02", FinancialDayCountConvention.Actual365Fixed, 2024,2,28, 2024,3,1, 2,365)]
    [DataRow("D03", FinancialDayCountConvention.ActualActualIsda, 2023,12,31, 2024,1,2, 731,133590)]
    [DataRow("D04", FinancialDayCountConvention.ActualActualIsda, 2024,1,1, 2025,1,1, 366,366)]
    [DataRow("D05", FinancialDayCountConvention.ActualActualIsda, 2023,1,1, 2024,1,1, 365,365)]
    [DataRow("D06", FinancialDayCountConvention.ThirtyE360, 2024,1,31, 2024,2,29, 29,360)]
    [DataRow("D07", FinancialDayCountConvention.ThirtyE360, 2024,1,31, 2024,3,31, 60,360)]
    [DataRow("D10", FinancialDayCountConvention.Actual360, 2024,1,1, 2024,1,1, 0,1)]
    [DataRow("DC01", FinancialDayCountConvention.Actual360, 2024,2,29, 2024,3,1, 1,360)]
    [DataRow("DC02", FinancialDayCountConvention.Actual365Fixed, 2024,1,1, 2025,1,1, 366,365)]
    [DataRow("DC03", FinancialDayCountConvention.ActualActualIsda, 2023,12,31, 2024,1,2, 731,133590)]
    [DataRow("DC04", FinancialDayCountConvention.ActualActualIsda, 2024,12,31, 2025,1,2, 731,133590)]
    [DataRow("DC05", FinancialDayCountConvention.ActualActualIsda, 2023,7,1, 2025,7,1, 2,1)]
    [DataRow("DC06", FinancialDayCountConvention.Thirty360BondBasis, 2024,1,29, 2024,1,31, 2,360)]
    [DataRow("DC07", FinancialDayCountConvention.ThirtyE360, 2024,1,29, 2024,1,31, 1,360)]
    [DataRow("DC08", FinancialDayCountConvention.Thirty360BondBasis, 2024,2,29, 2024,3,31, 32,360)]
    [DataRow("DC09", FinancialDayCountConvention.ThirtyE360, 2024,2,29, 2024,3,31, 31,360)]
    [DataRow("DC10", FinancialDayCountConvention.ThirtyE360, 2024,1,30, 2024,1,31, 0,1)]
    [DataRow("DC17", FinancialDayCountConvention.ActualActualIsda, 9999,12,30, 9999,12,31, 1,365)]
    public void FrozenLiteralRatios(string id, FinancialDayCountConvention convention,
        int sy,int sm,int sd,int ey,int em,int ed,int numerator,int denominator)
    {
        Fraction(D(sy,sm,sd), D(ey,em,ed), convention, numerator, denominator, id);
        Pass(id);
    }

    private static readonly FinancialDayCountConvention[] Conventions =
    [
        FinancialDayCountConvention.Actual360,
        FinancialDayCountConvention.Actual365Fixed,
        FinancialDayCountConvention.ActualActualIsda,
        FinancialDayCountConvention.Thirty360BondBasis,
        FinancialDayCountConvention.ThirtyE360
    ];

    [TestMethod]
    public void FrozenRefusalsAndActualDayBudget()
    {
        var early = new DateOnly(1,1,1);
        var limit = early.AddDays(36500);
        var beyond = early.AddDays(36501);
        foreach (var convention in Conventions)
            Fraction(D(2000,2,29), D(2000,2,29), convention, 0,1,"DC11");
        Pass("DC11");
        foreach (var convention in Conventions)
            Assert.ThrowsExactly<ArgumentException>(() => FinancialDayCountOperations.YearFraction(D(2000,3,1), D(2000,2,29), convention));
        Pass("DC12");
        foreach (int invalid in new[] { int.MinValue, -1, 0, 6, int.MaxValue })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(D(2000,2,29), D(2000,2,29), (FinancialDayCountConvention)invalid));
        Pass("DC13");
        Assert.ThrowsExactly<ArgumentNullException>(() => FinancialDayCountOperations.YearFraction(null!, D(2000,2,29), FinancialDayCountConvention.Actual360));
        Assert.ThrowsExactly<ArgumentNullException>(() => FinancialDayCountOperations.YearFraction(D(2000,2,29), null!, FinancialDayCountConvention.Actual365Fixed));
        Pass("DC14");
        Fraction(Civil(early), Civil(limit), FinancialDayCountConvention.Actual360, 36500,360,"DC15");
        Pass("DC15");
        foreach (var convention in Conventions)
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(Civil(early), Civil(beyond), convention));
        Pass("DC16");
    }

    [TestMethod]
    public void ExplicitConventionSelectionBoundaries()
    {
        var methods = typeof(FinancialDayCountOperations).GetMethods(System.Reflection.BindingFlags.DeclaredOnly |
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
        Assert.HasCount(1, methods);
        Assert.AreEqual("YearFraction", methods[0].Name);
        var parameters = methods[0].GetParameters();
        CollectionAssert.AreEqual(new[] { typeof(CivilDate),typeof(CivilDate),typeof(FinancialDayCountConvention) },
            parameters.Select(p => p.ParameterType).ToArray());
        Assert.IsFalse(Enum.GetNames<FinancialDayCountConvention>().Any(n => n.Contains("Icma", StringComparison.OrdinalIgnoreCase)));
        Boundary("D08");
        Assert.IsFalse(parameters.Any(p => p.IsOptional || p.HasDefaultValue));
        Assert.IsFalse(Enum.IsDefined((FinancialDayCountConvention)0));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(D(2024,1,1), D(2024,2,1), (FinancialDayCountConvention)0));
        Boundary("D09");
        CollectionAssert.AreEqual(new[] { "Actual360","Actual365Fixed","ActualActualIsda","Thirty360BondBasis","ThirtyE360" },
            Enum.GetNames<FinancialDayCountConvention>());
        CollectionAssert.AreEqual(new[] { 1,2,3,4,5 }, Enum.GetValues<FinancialDayCountConvention>().Select(x => (int)x).ToArray());
        Boundary("DC18");
    }

    // Independent day-by-day BCL enumeration and a synthetic month-coordinate oracle.
    // No product day-number, day-count helper, rational arithmetic or year-partition routine.
    private static (long Numerator, long Denominator) Expected(DateOnly start, DateOnly end, FinancialDayCountConvention convention)
    {
        if (convention is FinancialDayCountConvention.Thirty360BondBasis or FinancialDayCountConvention.ThirtyE360)
        {
            long first = 30L * (12L * (start.Year - 1) + start.Month - 1) + (start.Day == 31 ? 30 : start.Day);
            int lastDay = end.Day;
            if (end.Day == 31 &&
                (convention == FinancialDayCountConvention.ThirtyE360 || start.Day == 30 || start.Day == 31))
                lastDay = 30;
            long last = 30L * (12L * (end.Year - 1) + end.Month - 1) + lastDay;
            return start == end ? (0,360) : (last - first,360);
        }

        long count = 0;
        long weighted = 0;
        for (var day = start; day < end; day = day.AddDays(1))
        {
            count++;
            weighted += DateTime.IsLeapYear(day.Year) ? 365 : 366;
        }
        return convention switch
        {
            FinancialDayCountConvention.Actual360 => (count,360),
            FinancialDayCountConvention.Actual365Fixed => (count,365),
            FinancialDayCountConvention.ActualActualIsda => (weighted,365L*366),
            _ => throw new InvalidOperationException("The independent oracle requires an admitted convention.")
        };
    }

    [TestMethod]
    public void IndependentCalendarGridAndCrossYearScan()
    {
        int comparisons = 0;
        void Compare(DateOnly start, DateOnly end)
        {
            foreach (var convention in Conventions)
            {
                var expected = Expected(start,end,convention);
                Fraction(Civil(start),Civil(end),convention,expected.Numerator,expected.Denominator,
                    $"{convention}: {start:yyyy-MM-dd} to {end:yyyy-MM-dd}");
                comparisons++;
            }
        }
        foreach (int year in new[] { 1,1900,1999,2000,2024,9999 })
        {
            DateOnly[] dates = [new(year,1,29),new(year,1,30),new(year,1,31),
                new(year,2,DateTime.DaysInMonth(year,2)),new(year,3,31)];
            for (int i=0;i<dates.Length;i++)
                for (int j=i;j<dates.Length;j++)
                    Compare(dates[i],dates[j]);
        }
        Compare(new(1899,12,31),new(1900,3,1));
        Compare(new(1999,12,31),new(2000,3,1));
        Compare(new(2023,7,1),new(2025,7,1));
        Compare(new(9998,12,31),new(9999,12,31));
        Compare(new(1,1,1),new DateOnly(1,1,1).AddDays(36500));
        Assert.AreEqual(475,comparisons);
        Console.WriteLine("MATH-RS913-INDEPENDENT-SCAN|comparisons=" + comparisons + "|PASS");
    }
}
