using System.Collections.Immutable;
using System.Numerics;

namespace Dw.Tools.Math.Scientific;

/// <summary>Exact primitive positive balance of an admitted caller-declared equation.
/// Coefficients follow the original species order. Rank and nullity are exposed only
/// with a complete verified success; refusal never publishes a partial candidate.</summary>
public sealed class StoichiometricBalance
{
    internal StoichiometricBalance(StoichiometryStatus status,
        ImmutableArray<BigInteger> coefficients = default, int? rank = null)
    {
        Status = status;
        if (status == StoichiometryStatus.Success)
        {
            if (coefficients.IsDefaultOrEmpty || rank is null || rank.Value < 1 ||
                coefficients.Length - rank.Value != 1 || coefficients.Any(value => value.Sign <= 0))
                throw new InvalidOperationException("Successful balance requires a complete positive nullity-one candidate.");
            Coefficients = coefficients;
            Rank = rank;
            Nullity = 1;
        }
        else
        {
            Coefficients = ImmutableArray<BigInteger>.Empty;
            Rank = null;
            Nullity = null;
        }
    }

    public StoichiometryStatus Status { get; }
    public ImmutableArray<BigInteger> Coefficients { get; }
    public int? Rank { get; }
    public int? Nullity { get; }
}
