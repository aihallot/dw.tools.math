using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Immutable species-identity and exact nonnegative amount declaration.
/// Admission against an equation's left species occurs at the limiting-extent boundary.
/// Successful remaining/produced entries use the corresponding equation identity.</summary>
public sealed class StoichiometricAmount
{
    public StoichiometricAmount(string? entityId, AmountOfSubstance amount)
    {
        EntityId = entityId;
        Amount = amount;
    }

    public string? EntityId { get; }
    public AmountOfSubstance Amount { get; }
}
