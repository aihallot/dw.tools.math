using System.Numerics;

namespace dw.quantities;

/// <summary>Preserves the exact IEEE 754 binary64 value, without a decimal round-trip.</summary>
public static class ExactBinaryNumber
{
    public static ExactRational FromDouble(double value)
    {
        if (!double.IsFinite(value)) throw new ArgumentOutOfRangeException(nameof(value));
        var bits = BitConverter.DoubleToUInt64Bits(value);
        var exponent = (int)((bits >> 52) & 0x7ff);
        var fraction = bits & 0x000f_ffff_ffff_ffff;
        var magnitude = exponent == 0 ? fraction : fraction | (1UL << 52);
        if (magnitude == 0) return ExactRational.Zero;
        var power = exponent == 0 ? -1074 : exponent - 1023 - 52;
        if (power < 0)
        {
            var removable = Math.Min(-power, BitOperations.TrailingZeroCount(magnitude));
            magnitude >>= removable;
            power += removable;
        }
        var significand = new BigInteger(magnitude);
        if ((bits >> 63) != 0) significand = -significand;
        return power >= 0
            ? new ExactRational(significand << power, BigInteger.One)
            : new ExactRational(significand, BigInteger.One << -power);
    }
}
