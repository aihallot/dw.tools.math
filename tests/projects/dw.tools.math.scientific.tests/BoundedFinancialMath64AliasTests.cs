using Dw.Tools.Math.Scientific;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class BoundedFinancialMath64AliasTests
{
    private static readonly DateOnly Origin = new(2025, 1, 1);
    private static readonly DateOnly End = Origin.AddDays(365);
    private const FinancialDayCountConvention64 DayCount = FinancialDayCountConvention64.Actual365Fixed;
    private static readonly CancellationToken Cancelled = new(true);

    private static void Same(FinancialMathOutcome64 legacy, FinancialMathOutcome64 alias)
    {
        Assert.AreEqual(legacy, alias);
        Assert.AreEqual(legacy.Value.HasValue ? BitConverter.DoubleToInt64Bits(legacy.Value.Value) : (long?)null,
            alias.Value.HasValue ? BitConverter.DoubleToInt64Bits(alias.Value.Value) : (long?)null);
    }

    private static void Same(FinancialDatedOutcome64 legacy, FinancialDatedOutcome64 alias)
    {
        Assert.AreEqual(legacy, alias);
        Assert.AreEqual(legacy.Value.HasValue ? BitConverter.DoubleToInt64Bits(legacy.Value.Value) : (long?)null,
            alias.Value.HasValue ? BitConverter.DoubleToInt64Bits(alias.Value.Value) : (long?)null);
    }

    [TestMethod]
    public void DiscountPreservesLegacySuccessRefusalAndCancellation()
    {
        Same(M6W02C04Contract.Discount(120d, 0.5d, 1), BoundedFinancialMath64.Discount(120d, 0.5d, 1));
        Same(M6W02C04Contract.Discount(120d, 0.5d, -1), BoundedFinancialMath64.Discount(120d, 0.5d, -1));
        Same(M6W02C04Contract.Discount(double.NaN, 0.5d, 1, Cancelled), BoundedFinancialMath64.Discount(double.NaN, 0.5d, 1, Cancelled));
        Assert.AreEqual(80d, BoundedFinancialMath64.Discount(amount: 120d, effectiveRate: 0.5d, periods: 1).Value!.Value);
    }

    [TestMethod]
    public void SolveIrrPreservesLegacySuccessRefusalAndCancellation()
    {
        double[] flows = [-100d, 150d];
        Same(M6W02C04Contract.SolveIrr(flows, 0d, 1d), BoundedFinancialMath64.SolveIrr(flows, 0d, 1d));
        Same(M6W02C04Contract.SolveIrr(null, 0d, 1d), BoundedFinancialMath64.SolveIrr(null, 0d, 1d));
        Same(M6W02C04Contract.SolveIrr(null, 0d, 1d, Cancelled), BoundedFinancialMath64.SolveIrr(null, 0d, 1d, Cancelled));
        Assert.AreEqual(0.5d, BoundedFinancialMath64.SolveIrr(cashflows: flows, minRate: 0d, maxRate: 1d).Value!.Value);
        CollectionAssert.AreEqual(new double[] { -100d, 150d }, flows);
    }

    [TestMethod]
    public void DiscountDatedPreservesLegacySuccessRefusalAndCancellation()
    {
        Same(M6W02C04Boundary64.DiscountDated(120d, 0.5d, Origin, End, DayCount),
            BoundedDatedFinancialMath64.DiscountDated(120d, 0.5d, Origin, End, DayCount));
        Same(M6W02C04Boundary64.DiscountDated(120d, 0.5d, Origin, End, FinancialDayCountConvention64.Unspecified),
            BoundedDatedFinancialMath64.DiscountDated(120d, 0.5d, Origin, End, FinancialDayCountConvention64.Unspecified));
        Same(M6W02C04Boundary64.DiscountDated(120d, 0.5d, Origin, End, DayCount, Cancelled),
            BoundedDatedFinancialMath64.DiscountDated(120d, 0.5d, Origin, End, DayCount, Cancelled));
        Assert.AreEqual(80d, BoundedDatedFinancialMath64.DiscountDated(amount: 120d, effectiveAnnualRate: 0.5d,
            valuationDate: Origin, paymentDate: End, dayCount: DayCount).Value!.Value);
    }

    [TestMethod]
    public void SolveDatedIrrPreservesLegacySuccessRefusalAndCancellation()
    {
        double[] flows = [-100d, 150d];
        DateOnly[] dates = [Origin, End];
        Same(M6W02C04Boundary64.SolveDatedIrr(flows, dates, 0d, 1d, DayCount),
            BoundedDatedFinancialMath64.SolveDatedIrr(flows, dates, 0d, 1d, DayCount));
        Same(M6W02C04Boundary64.SolveDatedIrr(flows, null, 0d, 1d, DayCount),
            BoundedDatedFinancialMath64.SolveDatedIrr(flows, null, 0d, 1d, DayCount));
        Same(M6W02C04Boundary64.SolveDatedIrr(flows, dates, 0d, 1d, DayCount, Cancelled),
            BoundedDatedFinancialMath64.SolveDatedIrr(flows, dates, 0d, 1d, DayCount, Cancelled));
        Assert.AreEqual(0.5d, BoundedDatedFinancialMath64.SolveDatedIrr(cashflows: flows, dates: dates,
            minRate: 0d, maxRate: 1d, dayCount: DayCount).Value!.Value);
        CollectionAssert.AreEqual(new double[] { -100d, 150d }, flows);
        CollectionAssert.AreEqual(new DateOnly[] { Origin, End }, dates);
    }
}
