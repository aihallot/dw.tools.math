using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Temporal;

/// <summary>Internal admission policy for already constructed exact temporal scalars.</summary>
internal static class TemporalExactPolicy
{
    private const int ValueBits = 2048;
    private const int OperationBits = 4096;

    internal static ExactRational Admit(ExactRational value)
    {
        if (BigInteger.Abs(value.Numerator).GetBitLength() > ValueBits ||
            value.Denominator.GetBitLength() > ValueBits)
            throw new ArithmeticException("Exact temporal value exceeds the 2048-bit normalized scalar budget.");
        return value;
    }

    internal static ExactRational Add(ExactRational left, ExactRational right) =>
        Admit(ExactRationalBudget.Add(Admit(left), Admit(right), OperationBits));

    internal static ExactRational Subtract(ExactRational left, ExactRational right)
    {
        Admit(left);
        Admit(right);
        var negative = ExactRationalBudget.Multiply(right, new ExactRational(-1, 1), OperationBits);
        return Add(left, negative);
    }

    // Cross products are bounded by twice the admitted normalized operand width.
    internal static int Compare(ExactRational left, ExactRational right) =>
        Admit(left).CompareTo(Admit(right));
}
