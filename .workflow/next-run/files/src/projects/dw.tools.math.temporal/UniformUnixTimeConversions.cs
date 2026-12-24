using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Explicit signed Int64 count conversions in the uniform Unix-seconds computational scale.</summary>
/// <remarks>Exact conversion never rounds. Rounded conversion requires a policy and exposes exact loss. No ambient clock, civil range restriction or leap-aware UTC conversion is implied.</remarks>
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

    /// <summary>Convert using a mandatory rounding policy and return exact loss provenance.</summary>
    public static UnixTimeRoundedResult ToCountRounded(TemporalInstant instant, UnixTimeUnit unit, DecimalRoundingMode rounding)
    {
        ArgumentNullException.ThrowIfNull(instant);
        var countsPerSecond = CountsPerSecond(unit);
        if (!Enum.IsDefined(rounding))
            throw new ArgumentOutOfRangeException(nameof(rounding));

        var scaled = ExactRationalBudget.Multiply(instant.EpochSeconds, new ExactRational(countsPerSecond, 1), OperationBits);
        var rounded = ExactRationalBudget.RoundToInteger(scaled, rounding, OperationBits);
        if (rounded < long.MinValue || rounded > long.MaxValue)
            throw new OverflowException("Rounded Unix count exceeds Int64 range.");

        var count = (long)rounded;
        var represented = FromCount(count, unit);
        var error = represented.DifferenceFrom(instant);
        return new UnixTimeRoundedResult(count, unit, rounding, instant, represented, error,
            new ExactRational(1, countsPerSecond));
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
