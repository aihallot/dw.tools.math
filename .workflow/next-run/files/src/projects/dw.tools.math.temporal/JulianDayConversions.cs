using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Exact Julian and modified Julian day coordinates in the uniform computational scale.</summary>
/// <remarks>No astronomical time-scale conversion, Julian calendar conversion or civil range restriction is implied.</remarks>
public static class JulianDayConversions
{
    private const int OperationBits = 4096;
    private static readonly ExactRational JulianEpoch = new(4881175, 2);
    private static readonly ExactRational ModifiedJulianEpoch = new(40587, 1);
    private static readonly ExactRational SecondsPerDay = new(86400, 1);
    private static readonly ExactRational DaysPerSecond = new(1, 86400);

    /// <summary>Import an exact uniform Julian day with mandatory scale identity.</summary>
    public static TemporalInstant FromUniformJulianDayExact(ExactRational julianDay, string scaleId) =>
        FromDay(julianDay, JulianEpoch, scaleId);

    /// <summary>Export the exact uniform Julian day coordinate.</summary>
    public static ExactRational ToUniformJulianDayExact(TemporalInstant instant) =>
        ToDay(instant, JulianEpoch);

    /// <summary>Import an exact uniform modified Julian day with mandatory scale identity.</summary>
    public static TemporalInstant FromUniformModifiedJulianDayExact(ExactRational modifiedJulianDay, string scaleId) =>
        FromDay(modifiedJulianDay, ModifiedJulianEpoch, scaleId);

    /// <summary>Export the exact uniform modified Julian day coordinate.</summary>
    public static ExactRational ToUniformModifiedJulianDayExact(TemporalInstant instant) =>
        ToDay(instant, ModifiedJulianEpoch);

    private static TemporalInstant FromDay(ExactRational day, ExactRational origin, string scaleId)
    {
        ArgumentNullException.ThrowIfNull(scaleId);
        if (!string.Equals(scaleId, TemporalInstant.UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported temporal scale.", nameof(scaleId));

        TemporalExactPolicy.Admit(day);
        var displacement = ExactRationalBudget.Add(day, new ExactRational(-origin.Numerator, origin.Denominator), OperationBits);
        var seconds = ExactRationalBudget.Multiply(displacement, SecondsPerDay, OperationBits);
        return new TemporalInstant(scaleId, seconds);
    }

    private static ExactRational ToDay(TemporalInstant instant, ExactRational origin)
    {
        ArgumentNullException.ThrowIfNull(instant);
        var displacement = ExactRationalBudget.Multiply(instant.EpochSeconds, DaysPerSecond, OperationBits);
        return TemporalExactPolicy.Admit(ExactRationalBudget.Add(displacement, origin, OperationBits));
    }
}
