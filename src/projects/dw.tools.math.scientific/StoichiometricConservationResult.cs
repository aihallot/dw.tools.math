using System.Collections.Immutable;
using System.Numerics;

namespace Dw.Tools.Math.Scientific;

/// <summary>Typed bounded stoichiometry outcomes. Mathematical balance and extent statuses
/// are reserved for later named methods; they are not claims of implemented solvers.</summary>
public enum StoichiometryStatus
{
    Success = 1,
    InvalidDeclaration = 2,
    UnsupportedModel = 3,
    ResourceLimit = 4,
    Cancelled = 5,
    InvalidBalance = 6,
    InvalidAmount = 7,
    NoNonzeroBalance = 8,
    Underdetermined = 9,
    NoStrictlyPositiveBalance = 10
}

/// <summary>Exact signed residuals in component order followed by charge, only on success.
/// Success means the observation completed, not necessarily that conservation holds.
/// On refusal the residual array is empty and IsBalanced is null.</summary>
public sealed class StoichiometricConservationResult
{
    internal StoichiometricConservationResult(StoichiometryStatus status,
        ImmutableArray<BigInteger> residuals = default)
    {
        Status = status;
        if (status == StoichiometryStatus.Success)
        {
            if (residuals.IsDefaultOrEmpty)
                throw new InvalidOperationException("Successful conservation requires complete residuals.");
            Residuals = residuals;
            IsBalanced = residuals.All(value => value.IsZero);
        }
        else
        {
            Residuals = ImmutableArray<BigInteger>.Empty;
            IsBalanced = null;
        }
    }

    public StoichiometryStatus Status { get; }
    public ImmutableArray<BigInteger> Residuals { get; }
    public bool? IsBalanced { get; }
}
