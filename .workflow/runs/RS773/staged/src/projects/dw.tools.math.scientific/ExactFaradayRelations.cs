using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact charge-transfer magnitudes for a caller-declared specified entity.
/// No inferred direction, reaction extent, efficiency, material yield or data authentication.</summary>
public static class ExactFaradayRelations
{
    /// <summary>Return the nonnegative charge magnitude for the amount and declared integer electron count.</summary>
    public static ElectricCharge ChargeMagnitudeFromAmount(
        AmountOfSubstance amount, ElectronStoichiometry electronStoichiometry, ChemicalDataProvenance provenance)
    {
        var count = AdmitOperands(amount.BaseValue, electronStoichiometry, provenance);
        return new(ExactPhysicalLawArithmetic.Multiply(Factor(count), amount.BaseValue));
    }

    /// <summary>Return the nonnegative amount from an explicitly nonnegative charge magnitude.</summary>
    public static AmountOfSubstance AmountFromChargeMagnitude(
        ElectricCharge charge, ElectronStoichiometry electronStoichiometry, ChemicalDataProvenance provenance)
    {
        var count = AdmitOperands(charge.BaseValue, electronStoichiometry, provenance);
        if (charge.BaseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(charge), "A charge magnitude must be nonnegative.");

        return new(ExactPhysicalLawArithmetic.Divide(charge.BaseValue, Factor(count)));
    }

    private static ExactRational AdmitOperands(ExactRational value, ElectronStoichiometry electronStoichiometry,
        ChemicalDataProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        // Reuse checked multiplication admission with identity before domain or zero shortcuts.
        _ = ExactPhysicalLawArithmetic.Multiply(value, ExactRational.One);
        var count = ExactPhysicalLawArithmetic.Multiply(
            new ExactRational(electronStoichiometry.Count, BigInteger.One), ExactRational.One);
        ExactPhysicalLawArithmetic.RequirePositive(count, nameof(electronStoichiometry));
        return count;
    }

    private static ExactRational Factor(ExactRational count) =>
        ExactPhysicalLawArithmetic.Multiply(
            PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value.Value, count);
}
