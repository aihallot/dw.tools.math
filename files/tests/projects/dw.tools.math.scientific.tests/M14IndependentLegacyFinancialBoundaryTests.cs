using Dw.Tools.Math.Scientific;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M14IndependentLegacyFinancialBoundaryTests
{
    private static void Refused(FinancialDatedOutcome64 result, FinancialDatedStatus64 status)
    {
        Assert.AreEqual(status,result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Value);
        Assert.IsNull(result.ElapsedDays);
        Assert.AreEqual(FinancialDayCountConvention64.Unspecified,result.DayCount);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }

    [TestMethod]
    public void D11_ReversedDatesRetainLegacyRefusal()
    {
        var start = new DateOnly(2024,3,1);
        var end = new DateOnly(2024,2,29);
        Refused(M6W02C04Boundary64.DiscountDated(100d,0.1d,start,end,FinancialDayCountConvention64.Actual360),FinancialDatedStatus64.InvalidDates);
        Refused(BoundedDatedFinancialMath64.DiscountDated(100d,0.1d,start,end,FinancialDayCountConvention64.Actual360),FinancialDatedStatus64.InvalidDates);
        Console.WriteLine("MATH-RS913-REFERENCE|id=D11|PASS");
    }

    [TestMethod]
    public void D12_ExplicitDayCountRemainsRequired()
    {
        var start = new DateOnly(2024,1,1);
        var end = new DateOnly(2025,1,1);
        Refused(M6W02C04Boundary64.DiscountDated(100d,0.1d,start,end,FinancialDayCountConvention64.Unspecified),FinancialDatedStatus64.DayCountRequired);
        Refused(BoundedDatedFinancialMath64.DiscountDated(100d,0.1d,start,end,FinancialDayCountConvention64.Unspecified),FinancialDatedStatus64.DayCountRequired);
        Console.WriteLine("MATH-RS913-REFERENCE|id=D12|PASS");
    }
}
