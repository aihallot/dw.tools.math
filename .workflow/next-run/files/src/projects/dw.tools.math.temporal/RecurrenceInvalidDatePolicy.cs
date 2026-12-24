namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit handling of an anchor day absent from a target month.</summary>
public enum RecurrenceInvalidDatePolicy
{
    Clamp = 1,
    Skip = 2,
    Reject = 3
}
