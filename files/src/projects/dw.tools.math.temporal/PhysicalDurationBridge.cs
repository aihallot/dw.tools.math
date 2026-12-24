using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit exact bridge between signed elapsed seconds and nonnegative physical duration.</summary>
/// <remarks>No implicit conversion, rounding, absolute value or calendar/clock interpretation.</remarks>
public static class PhysicalDurationBridge
{
    /// <summary>Admit the elapsed value into the retained nonnegative physical contract.</summary>
    public static Duration ToPhysicalDuration(SignedElapsedDuration elapsed) =>
        new(elapsed.Seconds);

    /// <summary>Admit physical seconds into the bounded exact temporal contract.</summary>
    public static SignedElapsedDuration FromPhysicalDuration(Duration duration) =>
        new(duration.BaseValue);
}
