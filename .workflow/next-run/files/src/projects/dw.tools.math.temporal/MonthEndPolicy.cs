namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit handling of a day absent from the target Gregorian month.</summary>
public enum MonthEndPolicy
{
    Clamp = 1,
    Reject = 2
}
