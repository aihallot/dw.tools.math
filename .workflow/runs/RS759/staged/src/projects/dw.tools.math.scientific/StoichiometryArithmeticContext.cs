using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Internal per-invocation checked arithmetic policy. Count explicit signed integer
/// negation and each checked rational primitive; admission and sign/zero inspection are not
/// arithmetic calls. Later exact rank and extent increments reuse this context.</summary>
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
}
