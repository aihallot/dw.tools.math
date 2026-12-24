using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Exact uniform NTP computational coordinate conversions with a mandatory era.</summary>
/// <remarks>No clock-based era inference, protocol sentinel interpretation, rounding or UTC-scale conversion.</remarks>
public static class NtpFieldConversions
{
    private const int OperationBits = 4096;
    private const long EraSize = 4294967296L;
    private const long EpochDisplacement = 2208988800L;

    /// <summary>Import an explicitly era-qualified NTP coordinate in the admitted uniform scale.</summary>
    public static TemporalInstant FromUniformNtpExact(UniformNtpFields fields, string scaleId)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(scaleId);
        if (!string.Equals(scaleId, TemporalInstant.UniformUnixSecondsScaleId, StringComparison.Ordinal))
            throw new ArgumentException("Unsupported temporal scale.", nameof(scaleId));

        // The declared field widths bound these BigInteger operations independently.
        // The earliest Unix-relative whole second is below Int64.MinValue.
        var whole = (BigInteger)fields.Era * EraSize + fields.Seconds - EpochDisplacement;
        var coordinate = ExactRationalBudget.Add(new ExactRational(whole, 1),
            new ExactRational(fields.Fraction, EraSize), OperationBits);
        return new TemporalInstant(scaleId, coordinate);
    }

    /// <summary>Export only exactly representable coordinates within the signed era range.</summary>
    public static UniformNtpFields ToUniformNtpExact(TemporalInstant instant)
    {
        ArgumentNullException.ThrowIfNull(instant);
        var shifted = ExactRationalBudget.Add(instant.EpochSeconds,
            new ExactRational(EpochDisplacement, 1), OperationBits);
        var scaled = ExactRationalBudget.Multiply(shifted, new ExactRational(EraSize, 1), OperationBits);
        if (!scaled.Denominator.IsOne)
            throw new ArithmeticException("Instant is not exactly representable in NTP fractional fields.");

        // Do not narrow the combined coordinate to Int64. Reuse mathematical floor
        // decomposition, as in the retained civil projection, for negative coordinates.
        var whole = FloorDivRem(scaled.Numerator, EraSize, out var fraction);
        var era = FloorDivRem(whole, EraSize, out var seconds);
        if (era < int.MinValue || era > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(instant), "NTP era is outside the admitted signed Int32 range.");

        return new UniformNtpFields(checked((int)era), checked((uint)seconds), checked((uint)fraction));
    }

    // The divisor is the positive, fixed 32-bit field radix. The remainder is
    // nonnegative even for negative coordinates; all operands were budgeted above.
    private static BigInteger FloorDivRem(BigInteger value, long divisor, out BigInteger remainder)
    {
        var quotient = BigInteger.DivRem(value, divisor, out remainder);
        if (remainder.Sign < 0)
        {
            quotient -= BigInteger.One;
            remainder += divisor;
        }
        return quotient;
    }
}
