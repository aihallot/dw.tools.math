using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>A civil representation with a fixed offset. Structural equality is not instant equality.</summary>
public sealed record OffsetCivilDateTime
{
    private const int SecondsPerCoordinateDay = 86400;
    private static readonly int EpochDayNumber = new DateOnly(1970, 1, 1).DayNumber;

    public OffsetCivilDateTime(CivilDateTime localDateTime, FixedUtcOffset offset)
    {
        ArgumentNullException.ThrowIfNull(localDateTime);
        LocalDateTime = localDateTime;
        Offset = offset;
    }

    public CivilDateTime LocalDateTime { get; }
    public FixedUtcOffset Offset { get; }

    /// <summary>Explicit projection to the supported uniform-seconds scale; no zone or leap-second rules are inferred.</summary>
    public TemporalInstant ToInstant(string scaleId)
    {
        ArgumentNullException.ThrowIfNull(scaleId);
        if (!string.Equals(scaleId, TemporalInstant.UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported temporal scale.", nameof(scaleId));
        long wholeSeconds = ((long)LocalDateTime.Date.DayNumber - EpochDayNumber) * SecondsPerCoordinateDay - Offset.Seconds;
        var seconds = TemporalExactPolicy.Add(new ExactRational(wholeSeconds, 1), LocalDateTime.Time.SecondsOfDay);
        return new TemporalInstant(scaleId, seconds);
    }

    /// <summary>Project an admitted instant onto a fixed-offset civil label using mathematical floor.</summary>
    public static OffsetCivilDateTime FromInstant(TemporalInstant instant, FixedUtcOffset offset)
    {
        ArgumentNullException.ThrowIfNull(instant);
        // The shifted coordinate is an internal intermediate, not a newly admitted instant.
        // Its checked addition uses the existing operation budget. Final CivilTime admission
        // independently checks the normalized scalar limit.
        var coordinate = ExactRationalBudget.Add(instant.EpochSeconds, new ExactRational(offset.Seconds, 1), 4096);
        // Denominator width is at most 2048 bits; multiplying by 86400 adds at most 17.
        var dayDivisor = coordinate.Denominator * SecondsPerCoordinateDay;
        var days = BigInteger.DivRem(coordinate.Numerator, dayDivisor, out var remainder);
        if (remainder.Sign < 0)
        {
            days -= BigInteger.One;
            remainder += dayDivisor;
        }

        var dayNumber = days + EpochDayNumber;
        if (dayNumber < DateOnly.MinValue.DayNumber || dayNumber > DateOnly.MaxValue.DayNumber)
            throw new ArgumentOutOfRangeException(nameof(instant), "Instant has no civil projection at the requested offset.");

        var date = CivilDate.FromDayNumber((int)dayNumber);
        var time = new CivilTime(new ExactRational(remainder, coordinate.Denominator));
        return new OffsetCivilDateTime(new CivilDateTime(date, time), offset);
    }
}
