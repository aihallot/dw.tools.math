using System.Numerics;

namespace dw.quantities;

/// <summary>
/// Bounded integer floor square root and exact nonnegative rational-square recognition.
/// No floating-point conversion, factorization, or symbolic equation solving.
/// </summary>
public static class ExactSquareRoot
{
    /// <summary>
    /// Returns the unique nonnegative integer r with r*r &lt;= value &lt; (r+1)*(r+1).
    /// Input is limited to 8192 bits; scratch products are bounded by 8193 bits.
    /// </summary>
    public static BigInteger FloorInteger(BigInteger value)
    {
        if (value.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(value), "Square-root input must be nonnegative.");
        long bits = value.GetBitLength();
        if (bits > 8192)
            throw new ArithmeticException("Integer square-root input exceeds 8192 bits.");

        // Extracted from the existing symbolic perfect-square bisection; on a
        // non-square the final upper bound is the floor instead of a refusal.
        var low = BigInteger.Zero;
        var high = BigInteger.One << (int)((bits + 1) / 2);
        while (low <= high)
        {
            var mid = (low + high) >> 1;
            var square = mid * mid;
            if (square == value)
                return mid;
            if (square < value)
                low = mid + BigInteger.One;
            else
                high = mid - BigInteger.One;
        }
        return high;
    }

    /// <summary>
    /// True exactly when the normalized nonnegative rational radicand has a rational
    /// principal root. False means non-square, with zero in the out parameter.
    /// Negative input or operands above 4096 bits refuse by exception.
    /// </summary>
    public static bool TryGetRational(ExactRational radicand, out ExactRational root)
    {
        root = ExactRational.Zero;
        if (radicand.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(radicand), "Square-root input must be nonnegative.");
        if (radicand.Numerator.GetBitLength() > 4096 || radicand.Denominator.GetBitLength() > 4096)
            throw new ArithmeticException("Rational square-root input exceeds 4096 bits.");

        var n = FloorInteger(radicand.Numerator);
        if (n * n != radicand.Numerator)
            return false;
        var d = FloorInteger(radicand.Denominator);
        if (d * d != radicand.Denominator)
            return false;

        root = new ExactRational(n, d);
        return true;
    }
}
