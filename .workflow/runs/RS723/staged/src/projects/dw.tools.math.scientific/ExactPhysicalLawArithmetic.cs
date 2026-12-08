using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Internal shared admission and exact arithmetic for bounded named physical laws.</summary>
internal static class ExactPhysicalLawArithmetic
{
    private const int BudgetBits = 4096;

    internal static void RequirePositive(ExactRational value, string parameterName)
    {
        if (value.Numerator.Sign <= 0)
            throw new ArgumentOutOfRangeException(parameterName, "The selected physical model requires a positive input.");
    }

    internal static ExactRational Multiply(ExactRational left, ExactRational right) =>
        ExactRationalBudget.Multiply(left, right, BudgetBits);

    internal static ExactRational Divide(ExactRational numerator, ExactRational divisor)
    {
        if (divisor.Numerator.IsZero)
            throw new DivideByZeroException("The selected inverse or quotient has a zero divisor.");
        // Check before constructing the reciprocal, then delegate the bounded product.
        if (BigInteger.Abs(divisor.Numerator).GetBitLength() > BudgetBits ||
            divisor.Denominator.GetBitLength() > BudgetBits)
            throw new ArithmeticException("Exact physical-law divisor exceeds the 4096-bit magnitude budget.");
        return Multiply(numerator, new ExactRational(divisor.Denominator, divisor.Numerator));
    }

    internal static ExactRational Add(ExactRational left, ExactRational right) =>
        ExactRationalBudget.Add(left, right, BudgetBits);

    internal static ExactRational Subtract(ExactRational left, ExactRational right) =>
        Add(left, Multiply(right, new ExactRational(-1, 1)));

    internal static ExactRational PositiveInverse(ExactRational numerator, ExactRational divisor)
    {
        var result = Divide(numerator, divisor);
        if (result.Numerator.Sign <= 0)
            throw new ArgumentException("The selected inverse requires a strictly positive result.");
        return result;
    }
}
