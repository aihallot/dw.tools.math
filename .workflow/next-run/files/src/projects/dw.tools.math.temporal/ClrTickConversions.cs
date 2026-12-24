using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Exact CLR-style civil and signed elapsed tick coordinates at 100 ns resolution.</summary>
/// <remarks>Civil ticks use the explicitly supported uniform scale and zero offset; no DateTimeKind, zone, leap or ambient clock inference is performed.</remarks>
public static class ClrTickConversions
{
    private const long TicksPerSecond = 10000000L;
    private const long EpochTicks = 621355968000000000L;
    private const long MaximumCivilTicks = 3155378975999999999L;
    private const int OperationBits = 4096;
    private static readonly ExactRational MinimumCivilCoordinate = new(-62135596800L, 1);
    private static readonly ExactRational MaximumCivilCoordinate = new(2534023007999999999L, TicksPerSecond);

    /// <summary>Import an exact civil tick count using the uniform civil origin and explicit scale.</summary>
    public static TemporalInstant FromUniformCivilTicks(long ticks, string scaleId)
    {
        ArgumentNullException.ThrowIfNull(scaleId);
        if (!string.Equals(scaleId, TemporalInstant.UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported temporal scale.", nameof(scaleId));
        if (ticks < 0 || ticks > MaximumCivilTicks)
            throw new ArgumentOutOfRangeException(nameof(ticks), "Civil ticks are outside the admitted range.");

        return new TemporalInstant(scaleId, new ExactRational(checked(ticks - EpochTicks), TicksPerSecond));
    }

    /// <summary>Export a civil coordinate only when it is in range and exactly representable in ticks.</summary>
    public static long ToUniformCivilTicksExact(TemporalInstant instant)
    {
        ArgumentNullException.ThrowIfNull(instant);
        var coordinate = instant.EpochSeconds;
        if (TemporalExactPolicy.Compare(coordinate, MinimumCivilCoordinate) < 0 ||
            TemporalExactPolicy.Compare(coordinate, MaximumCivilCoordinate) > 0)
            throw new ArgumentOutOfRangeException(nameof(instant), "Instant is outside the admitted civil tick range.");

        var result = ExactRationalBudget.TryScaleToInt64(coordinate, TicksPerSecond, OperationBits);
        return result.Status switch
        {
            ExactInt64ScaleStatus.Success => checked(result.Value!.Value + EpochTicks),
            ExactInt64ScaleStatus.NonIntegral => throw new ArithmeticException("Instant is not exactly representable in civil ticks."),
            ExactInt64ScaleStatus.ResourceLimit => throw new ArithmeticException("Civil tick scaling exceeds the operation budget."),
            ExactInt64ScaleStatus.Overflow => throw new OverflowException("Civil-relative tick count exceeds Int64 range."),
            _ => throw new InvalidOperationException("Unknown exact scaling status."),
        };
    }

    /// <summary>Import signed elapsed ticks without applying a civil epoch.</summary>
    public static SignedElapsedDuration FromElapsedTicks(long ticks) =>
        new(new ExactRational(ticks, TicksPerSecond));

    /// <summary>Export signed elapsed ticks using the existing exact scaling status and absent-value contract.</summary>
    public static ExactInt64ScaleResult ToElapsedTicksExact(SignedElapsedDuration duration) =>
        ExactRationalBudget.TryScaleToInt64(duration.Seconds, TicksPerSecond, OperationBits);
}
