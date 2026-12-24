using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>A positive, bounded represented molar mass bound to a caller-supplied chemical source/version.
/// Exact representation does not certify the empirical value of a material property.</summary>
public sealed class MolarMassReference
{
    public MolarMassReference(MolarMass value, ChemicalDataProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        ExactPhysicalLawArithmetic.RequirePositive(value.BaseValue, nameof(value));
        QuantityWithStandardUncertainty.RequireOperandBudget(value.BaseValue);
        Value = value;
        Provenance = provenance;
    }

    public MolarMass Value { get; }
    public ChemicalDataProvenance Provenance { get; }
}
