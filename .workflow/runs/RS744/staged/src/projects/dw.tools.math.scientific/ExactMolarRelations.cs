using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact mass/amount relations for one caller-declared specified chemical entity.
/// No implicit molar mass, property lookup, composition inference or provenance authentication.</summary>
public static class ExactMolarRelations
{
    /// <summary>Multiply amount by a positive molar mass reference for the explicitly declared entity.</summary>
    public static Mass MassFromAmount(AmountOfSubstance amount, MolarMassReference molarMass, string entityId)
    {
        RequireEntity(molarMass, entityId);
        return new(ExactPhysicalLawArithmetic.Multiply(amount.BaseValue, molarMass.Value.BaseValue));
    }

    /// <summary>Divide mass by a positive molar mass reference for the explicitly declared entity.</summary>
    public static AmountOfSubstance AmountFromMass(Mass mass, MolarMassReference molarMass, string entityId)
    {
        RequireEntity(molarMass, entityId);
        return new(ExactPhysicalLawArithmetic.Divide(mass.BaseValue, molarMass.Value.BaseValue));
    }

    /// <summary>Derive a positive molar mass from mass and amount of the same caller-declared entity,
    /// retaining the supplied provenance for the derived reference. Zero amount has no unique inverse.</summary>
    public static MolarMassReference MolarMassFromMass(Mass mass, AmountOfSubstance amount, ChemicalDataProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        var value = ExactPhysicalLawArithmetic.PositiveInverse(mass.BaseValue, amount.BaseValue);
        return new(new MolarMass(value), provenance);
    }

    private static void RequireEntity(MolarMassReference molarMass, string entityId)
    {
        ArgumentNullException.ThrowIfNull(molarMass);
        QuantityWithStandardUncertainty.RequireStableToken(entityId, nameof(entityId));
        if (!string.Equals(molarMass.Provenance.EntityId, entityId, StringComparison.Ordinal))
            throw new ArgumentException("The declared chemical entity does not match the molar mass reference.", nameof(entityId));
    }
}
