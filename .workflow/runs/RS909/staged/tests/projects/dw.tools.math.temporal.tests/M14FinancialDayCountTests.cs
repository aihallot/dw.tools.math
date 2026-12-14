using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14FinancialDayCountTests
{
    private static CivilDate D(int y, int m, int d) => new(y, m, d);

    [TestMethod]
    [DataRow("D01", FinancialDayCountConvention.Actual360, 2024, 2, 28, 2024, 3, 1, 1, 180)]
    [DataRow("D02", FinancialDayCountConvention.Actual365Fixed, 2024, 2, 28, 2024, 3, 1, 2, 365)]
    [DataRow("D03", FinancialDayCountConvention.ActualActualIsda, 2023, 12, 31, 2024, 1, 2, 731, 133590)]
    [DataRow("D04", FinancialDayCountConvention.ActualActualIsda, 2024, 1, 1, 2025, 1, 1, 1, 1)]
    [DataRow("D05", FinancialDayCountConvention.ActualActualIsda, 2023, 1, 1, 2024, 1, 1, 1, 1)]
    [DataRow("D06", FinancialDayCountConvention.ThirtyE360, 2024, 1, 31, 2024, 2, 29, 29, 360)]
    [DataRow("D07", FinancialDayCountConvention.ThirtyE360, 2024, 1, 31, 2024, 3, 31, 1, 6)]
    [DataRow("D10", FinancialDayCountConvention.Actual360, 2024, 1, 1, 2024, 1, 1, 0, 1)]
    [DataRow("DC01", FinancialDayCountConvention.Actual360, 2024, 2, 29, 2024, 3, 1, 1, 360)]
    [DataRow("DC02", FinancialDayCountConvention.Actual365Fixed, 2024, 1, 1, 2025, 1, 1, 366, 365)]
    [DataRow("DC03", FinancialDayCountConvention.ActualActualIsda, 2023, 12, 31, 2024, 1, 2, 731, 133590)]
    [DataRow("DC04", FinancialDayCountConvention.ActualActualIsda, 2024, 12, 31, 2025, 1, 2, 731, 133590)]
    [DataRow("DC05", FinancialDayCountConvention.ActualActualIsda, 2023, 7, 1, 2025, 7, 1, 2, 1)]
    [DataRow("DC06", FinancialDayCountConvention.Thirty360BondBasis, 2024, 1, 29, 2024, 1, 31, 2, 360)]
    [DataRow("DC07", FinancialDayCountConvention.ThirtyE360, 2024, 1, 29, 2024, 1, 31, 1, 360)]
    [DataRow("DC08", FinancialDayCountConvention.Thirty360BondBasis, 2024, 2, 29, 2024, 3, 31, 32, 360)]
    [DataRow("DC09", FinancialDayCountConvention.ThirtyE360, 2024, 2, 29, 2024, 3, 31, 31, 360)]
    [DataRow("DC10", FinancialDayCountConvention.ThirtyE360, 2024, 1, 30, 2024, 1, 31, 0, 1)]
    [DataRow("DC17", FinancialDayCountConvention.ActualActualIsda, 9999, 12, 30, 9999, 12, 31, 1, 365)]
    public void LiteralYearFractions(string id, FinancialDayCountConvention convention,
        int sy, int sm, int sd, int ey, int em, int ed, int numerator, int denominator)
    {
        var actual = FinancialDayCountOperations.YearFraction(D(sy, sm, sd), D(ey, em, ed), convention);
        Assert.AreEqual(new ExactRational(numerator, denominator), actual, id);
        Console.WriteLine("MATH-RS909-REFERENCE|id=" + id + "|PASS");
    }

    [TestMethod]
    public void AllSupportedConventionsRequireOrderedEndpointsAndReturnCanonicalZero()
    {
        var start = D(2024, 1, 30);
        var end = D(2024, 1, 31);
        foreach (var convention in Enum.GetValues<FinancialDayCountConvention>())
        {
            var zero = FinancialDayCountOperations.YearFraction(start, start, convention);
            Assert.AreEqual(ExactRational.Zero, zero);
            Assert.AreEqual(System.Numerics.BigInteger.One, zero.Denominator);
            Assert.ThrowsExactly<ArgumentException>(() => FinancialDayCountOperations.YearFraction(end, start, convention));
        }
        Console.WriteLine("MATH-RS909-BOUNDARY|DC11,DC12|PASS");
    }

    [TestMethod]
    public void UnknownConventionPrecedesZeroOrReversalAndNullPrecedesConvention()
    {
        var start = D(2024, 1, 1);
        var end = D(2024, 1, 2);
        foreach (var convention in new[] { (FinancialDayCountConvention)0, (FinancialDayCountConvention)6, (FinancialDayCountConvention)(-1) })
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(start, start, convention));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(end, start, convention));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(start, end, convention));
            Assert.ThrowsExactly<ArgumentNullException>(() => FinancialDayCountOperations.YearFraction(null!, end, convention));
            Assert.ThrowsExactly<ArgumentNullException>(() => FinancialDayCountOperations.YearFraction(start, null!, convention));
        }
        Console.WriteLine("MATH-RS909-BOUNDARY|DC13,DC14|PASS");
    }

    [TestMethod]
    public void ActualSpanBudgetIsAppliedBeforeSyntheticAdjustment()
    {
        var first = D(1, 1, 1);
        var limit = first.AddDays(36500);
        var beyond = first.AddDays(36501);
        Assert.AreEqual(new ExactRational(1825, 18),
            FinancialDayCountOperations.YearFraction(first, limit, FinancialDayCountConvention.Actual360));
        foreach (var convention in Enum.GetValues<FinancialDayCountConvention>())
        {
            Assert.IsTrue(FinancialDayCountOperations.YearFraction(first, limit, convention) >= ExactRational.Zero);
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => FinancialDayCountOperations.YearFraction(first, beyond, convention));
        }
        Console.WriteLine("MATH-RS909-BOUNDARY|DC15,DC16|PASS");
    }

    [TestMethod]
    public void ExplicitVariantSelectionHasNoScheduleOrDefaultFallback()
    {
        CollectionAssert.AreEqual(new[] { "Actual360", "Actual365Fixed", "ActualActualIsda", "Thirty360BondBasis", "ThirtyE360" },
            Enum.GetNames<FinancialDayCountConvention>());
        var method = typeof(FinancialDayCountOperations).GetMethod(nameof(FinancialDayCountOperations.YearFraction))!;
        Assert.AreEqual(typeof(ExactRational), method.ReturnType);
        CollectionAssert.AreEqual(new[] { typeof(CivilDate), typeof(CivilDate), typeof(FinancialDayCountConvention) },
            method.GetParameters().Select(parameter => parameter.ParameterType).ToArray());
        Assert.IsFalse(method.GetParameters().Any(parameter => parameter.IsOptional));
        Console.WriteLine("MATH-RS909-SELECTION-BOUNDARY|D08,D09,DC18|PASS");
    }

    [TestMethod]
    public void GregorianCenturyAndLastYearRemainExact()
    {
        Assert.AreEqual(new ExactRational(1, 365),
            FinancialDayCountOperations.YearFraction(D(1900, 2, 28), D(1900, 3, 1), FinancialDayCountConvention.ActualActualIsda));
        Assert.AreEqual(new ExactRational(2, 366),
            FinancialDayCountOperations.YearFraction(D(2000, 2, 28), D(2000, 3, 1), FinancialDayCountConvention.ActualActualIsda));
        Assert.AreEqual(new ExactRational(2, 365),
            FinancialDayCountOperations.YearFraction(D(9998, 12, 31), D(9999, 1, 2), FinancialDayCountConvention.ActualActualIsda));
        Assert.AreEqual(new ExactRational(60, 360),
            FinancialDayCountOperations.YearFraction(D(2024, 1, 31), D(2024, 3, 31), FinancialDayCountConvention.Thirty360BondBasis));
    }
}
