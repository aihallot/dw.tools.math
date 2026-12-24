using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Internal per-invocation checked arithmetic policy. Count explicit signed integer
/// negation and each checked rational primitive; admission and sign/zero inspection are not
/// arithmetic calls. Conservation, exact rank/normalization and extent share this context.</summary>
internal sealed class StoichiometryArithmeticContext
{
    internal const int MaximumBits = 4096;
    internal const int MaximumOperations = 65536;
    private readonly int _maximumOperations;
    private readonly CancellationToken _cancellationToken;
    private int _operations;

    internal StoichiometryArithmeticContext(int maximumOperations, CancellationToken cancellationToken)
    {
        _maximumOperations = maximumOperations;
        _cancellationToken = cancellationToken;
    }

    internal static bool IsWithin(BigInteger value) => BigInteger.Abs(value).GetBitLength() <= MaximumBits;

    internal static bool IsWithin(ExactRational value) =>
        IsWithin(value.Numerator) && IsWithin(value.Denominator);

    internal void CheckCancellation() => _cancellationToken.ThrowIfCancellationRequested();

    private void BeforeOperation()
    {
        CheckCancellation();
        if (_operations >= _maximumOperations)
            throw new ArithmeticException("Stoichiometric arithmetic operation budget exhausted.");
        _operations++;
    }

    private static void RequireWithin(BigInteger value)
    {
        if (!IsWithin(value))
            throw new ArithmeticException("Stoichiometric integer exceeds the magnitude budget.");
    }

    internal BigInteger NegateInteger(BigInteger value)
    {
        BeforeOperation();
        RequireWithin(value);
        return BigInteger.Negate(value);
    }

    internal BigInteger MultiplyInteger(BigInteger left, BigInteger right)
    {
        BeforeOperation();
        RequireWithin(left);
        RequireWithin(right);
        return ExactPhysicalLawArithmetic.Multiply(new ExactRational(left, BigInteger.One),
            new ExactRational(right, BigInteger.One)).Numerator;
    }

    internal BigInteger AddInteger(BigInteger left, BigInteger right)
    {
        BeforeOperation();
        RequireWithin(left);
        RequireWithin(right);
        return ExactPhysicalLawArithmetic.Add(new ExactRational(left, BigInteger.One),
            new ExactRational(right, BigInteger.One)).Numerator;
    }

    private static void RequireWithin(ExactRational value)
    {
        RequireWithin(value.Numerator);
        RequireWithin(value.Denominator);
    }

    internal ExactRational MultiplyRational(ExactRational left, ExactRational right)
    {
        BeforeOperation();
        RequireWithin(left);
        RequireWithin(right);
        return ExactPhysicalLawArithmetic.Multiply(left, right);
    }

    internal ExactRational DivideRational(ExactRational numerator, ExactRational divisor)
    {
        BeforeOperation();
        RequireWithin(numerator);
        RequireWithin(divisor);
        return ExactPhysicalLawArithmetic.Divide(numerator, divisor);
    }

    internal ExactRational AddRational(ExactRational left, ExactRational right)
    {
        BeforeOperation();
        RequireWithin(left);
        RequireWithin(right);
        return ExactPhysicalLawArithmetic.Add(left, right);
    }

    // Subtraction is two counted checked primitives, never unbudgeted rational arithmetic.
    internal ExactRational SubtractRational(ExactRational left, ExactRational right) =>
        AddRational(left, MultiplyRational(right, new ExactRational(-1, 1)));

    internal BigInteger GreatestCommonDivisor(BigInteger left, BigInteger right)
    {
        BeforeOperation();
        RequireWithin(left);
        RequireWithin(right);
        return BigInteger.GreatestCommonDivisor(left, right);
    }

    internal BigInteger DivideExactInteger(BigInteger numerator, BigInteger divisor)
    {
        BeforeOperation();
        RequireWithin(numerator);
        RequireWithin(divisor);
        if (divisor.IsZero)
            throw new InvalidOperationException("An exact normalization divisor cannot be zero.");
        var quotient = BigInteger.DivRem(numerator, divisor, out var remainder);
        if (!remainder.IsZero)
            throw new InvalidOperationException("Exact normalization requires an integral quotient.");
        RequireWithin(quotient);
        return quotient;
    }

    // Exact ordering through two checked cross-products and one counted comparison.
    // Never call the unbudgeted ExactRational.CompareTo in this calculation.
    internal int CompareRational(ExactRational left, ExactRational right)
    {
        RequireWithin(left);
        RequireWithin(right);
        var leftProduct = MultiplyInteger(left.Numerator, right.Denominator);
        var rightProduct = MultiplyInteger(right.Numerator, left.Denominator);
        BeforeOperation();
        return leftProduct.CompareTo(rightProduct);
    }
}
