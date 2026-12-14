namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit admitted nonnegative civil-date year-fraction conventions.</summary>
public enum FinancialDayCountConvention
{
    Actual360 = 1,
    Actual365Fixed = 2,
    ActualActualIsda = 3,
    Thirty360BondBasis = 4,
    ThirtyE360 = 5
}
