using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Bounded exact financial year fractions on ordered Gregorian civil dates.</summary>
/// <remarks>No default convention, signed reversal, schedule-dependent rule, clock or valuation policy.</remarks>
public static class FinancialDayCountOperations
{
    private const int MaximumActualDays = 36500;

    /// <summary>Compute an exact year fraction of the interval [start, end) using the specified convention.</summary>
    public static ExactRational YearFraction(CivilDate start, CivilDate end, FinancialDayCountConvention convention)
    {
        ArgumentNullException.ThrowIfNull(start);
        ArgumentNullException.ThrowIfNull(end);
        if (convention is not (FinancialDayCountConvention.Actual360 or FinancialDayCountConvention.Actual365Fixed or
            FinancialDayCountConvention.ActualActualIsda or FinancialDayCountConvention.Thirty360BondBasis or
            FinancialDayCountConvention.ThirtyE360))
            throw new ArgumentOutOfRangeException(nameof(convention));

        int actualDays = end.DayNumber - start.DayNumber;
        if (actualDays < 0)
            throw new ArgumentException("Reversed civil dates are not admitted.", nameof(end));
        if (actualDays > MaximumActualDays)
            throw new ArgumentOutOfRangeException(nameof(end), "The actual civil span exceeds 36500 days.");
        if (actualDays == 0)
            return ExactRational.Zero;

        return convention switch
        {
            FinancialDayCountConvention.Actual360 => new ExactRational(actualDays, 360),
            FinancialDayCountConvention.Actual365Fixed => new ExactRational(actualDays, 365),
            FinancialDayCountConvention.ActualActualIsda => ActualActual(start, end),
            FinancialDayCountConvention.Thirty360BondBasis => Synthetic360(start, end, european: false),
            FinancialDayCountConvention.ThirtyE360 => Synthetic360(start, end, european: true),
            _ => throw new ArgumentOutOfRangeException(nameof(convention))
        };
    }

    private static ExactRational ActualActual(CivilDate start, CivilDate end)
    {
        int commonDays = 0;
        int leapDays = 0;
        int cursor = start.DayNumber;
        for (int year = start.Year; year <= end.Year; year++)
        {
            // The final segment uses the supplied end directly, including year 9999.
            int boundary = year == end.Year ? end.DayNumber : new CivilDate(year + 1, 1, 1).DayNumber;
            int days = boundary - cursor;
            if (DateTime.IsLeapYear(year))
                leapDays += days;
            else
                commonDays += days;
            cursor = boundary;
        }
        return new ExactRational(commonDays, 365) + new ExactRational(leapDays, 366);
    }

    private static ExactRational Synthetic360(CivilDate start, CivilDate end, bool european)
    {
        int first = global::System.Math.Min(start.Day, 30);
        int last = end.Day;
        if (last == 31 && (european || start.Day >= 30))
            last = 30;
        int days = 360 * (end.Year - start.Year) + 30 * (end.Month - start.Month) + last - first;
        return new ExactRational(days, 360);
    }
}
