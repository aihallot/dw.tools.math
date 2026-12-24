using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Caller-declared exact dimensionless reaction quotient.
/// Default and nonpositive declarations are refused by the selected equilibrium law.</summary>
public readonly record struct ReactionQuotient
{
    public ReactionQuotient(ExactRational value) => BaseValue = value;

    public ExactRational BaseValue { get; }
}
