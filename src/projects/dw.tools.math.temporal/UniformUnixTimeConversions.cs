using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Exact signed Int64 count conversions in the uniform Unix-seconds computational scale.</summary>
/// <remarks>No rounding, ambient clock, civil range restriction or leap-aware UTC conversion is implied.</remarks>
public static class UniformUnixTimeConversions
{
    private const int OperationBits = 4096;

    /// <summary>Construct an instant from an exact count with mandatory resolution.</summary>
    public static TemporalInstant FromCount(long count, UnixTimeUnit unit) =>
        new(TemporalInstant.UniformUnixSecondsScaleId, new ExactRational(count, CountsPerSecond(unit)));

    /// <summary>Return the existing checked integral scaling result; refusal never carries a count.</summary>
    public static ExactInt64ScaleResult ToCountExact(TemporalInstant instant, UnixTimeUnit unit)
    {
        ArgumentNullException.ThrowIfNull(instant);
        return ExactRationalBudget.TryScaleToInt64(instant.EpochSeconds, CountsPerSecond(unit), OperationBits);
    }

    private static long CountsPerSecond(UnixTimeUnit unit) => unit switch
    {
        UnixTimeUnit.Seconds => 1L,
        UnixTimeUnit.Milliseconds => 1000L,
        UnixTimeUnit.Microseconds => 1000000L,
        UnixTimeUnit.Nanoseconds => 1000000000L,
        _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, "Unsupported Unix count resolution."),
    };
}
