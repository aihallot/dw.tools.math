namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Stable developer-facing entry point for bounded effective per-period financial arithmetic.
/// The historical entry point remains supported; all policies and results are unchanged.
/// </summary>
public static class BoundedFinancialMath64
{
    public static FinancialMathOutcome64 Discount(
        double amount, double effectiveRate, int periods,
        CancellationToken cancellationToken = default) =>
        M6W02C04Contract.Discount(amount, effectiveRate, periods, cancellationToken);

    public static FinancialMathOutcome64 SolveIrr(
        double[]? cashflows, double minRate, double maxRate,
        CancellationToken cancellationToken = default) =>
        M6W02C04Contract.SolveIrr(cashflows, minRate, maxRate, cancellationToken);
}

/// <summary>
/// Stable developer-facing entry point for bounded actual-day financial arithmetic.
/// The caller must explicitly select the supported day-count convention.
/// </summary>
public static class BoundedDatedFinancialMath64
{
    public static FinancialDatedOutcome64 DiscountDated(
        double amount, double effectiveAnnualRate,
        DateOnly valuationDate, DateOnly paymentDate,
        FinancialDayCountConvention64 dayCount,
        CancellationToken cancellationToken = default) =>
        M6W02C04Boundary64.DiscountDated(amount, effectiveAnnualRate, valuationDate, paymentDate, dayCount, cancellationToken);

    public static FinancialDatedOutcome64 SolveDatedIrr(
        double[]? cashflows, DateOnly[]? dates,
        double minRate, double maxRate,
        FinancialDayCountConvention64 dayCount,
        CancellationToken cancellationToken = default) =>
        M6W02C04Boundary64.SolveDatedIrr(cashflows, dates, minRate, maxRate, dayCount, cancellationToken);
}
