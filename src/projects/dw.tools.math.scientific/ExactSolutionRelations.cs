using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact amount concentration and supplied-volume dilution for a caller-declared constituent.
/// No implied volume additivity, activity, reaction, material lookup or provenance authentication.</summary>
public static class ExactSolutionRelations
{
    /// <summary>Amount of the specified constituent in a positive supplied solution volume.</summary>
    public static AmountOfSubstance AmountFromConcentration(AmountConcentration concentration, Volume solutionVolume, ChemicalDataProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        RequireSolutionVolume(solutionVolume, nameof(solutionVolume));
        return new(ExactPhysicalLawArithmetic.Multiply(concentration.BaseValue, solutionVolume.BaseValue));
    }

    /// <summary>Amount per positive supplied solution volume for the declared constituent.</summary>
    public static AmountConcentration ConcentrationFromAmount(AmountOfSubstance amount, Volume solutionVolume, ChemicalDataProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        RequireSolutionVolume(solutionVolume, nameof(solutionVolume));
        return new(ExactPhysicalLawArithmetic.Divide(amount.BaseValue, solutionVolume.BaseValue));
    }

    /// <summary>Infer the unique strictly positive solution volume; zero concentration is not invertible.</summary>
    public static Volume VolumeFromAmount(AmountOfSubstance amount, AmountConcentration concentration, ChemicalDataProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        return new(ExactPhysicalLawArithmetic.PositiveInverse(amount.BaseValue, concentration.BaseValue));
    }

    /// <summary>Final concentration under declared conservation of one constituent without reaction or loss.
    /// Both positive solution volumes are supplied. Source versions may differ.
    /// The caller retains both provenance declarations; the returned magnitude does not authenticate them.</summary>
    public static AmountConcentration Dilute(
        AmountConcentration initialConcentration,
        Volume initialVolume,
        Volume finalVolume,
        ChemicalDataProvenance initialProvenance,
        ChemicalDataProvenance finalProvenance,
        bool soluteConserved)
    {
        ArgumentNullException.ThrowIfNull(initialProvenance);
        ArgumentNullException.ThrowIfNull(finalProvenance);
        if (!soluteConserved)
            throw new ArgumentException("Dilution requires declared conservation of the specified solute.", nameof(soluteConserved));
        if (!string.Equals(initialProvenance.EntityId, finalProvenance.EntityId, StringComparison.Ordinal))
            throw new ArgumentException("Dilution requires the same ordinal constituent identity.", nameof(finalProvenance));
        RequireSolutionVolume(initialVolume, nameof(initialVolume));
        RequireSolutionVolume(finalVolume, nameof(finalVolume));
        // Preserve the checked intermediate policy even for ordering.
        if (finalVolume != initialVolume &&
            ExactPhysicalLawArithmetic.Subtract(finalVolume.BaseValue, initialVolume.BaseValue).Numerator.Sign < 0)
            throw new ArgumentException("Final solution volume must not be smaller than initial solution volume.", nameof(finalVolume));
        var amount = ExactPhysicalLawArithmetic.Multiply(initialConcentration.BaseValue, initialVolume.BaseValue);
        return new(ExactPhysicalLawArithmetic.Divide(amount, finalVolume.BaseValue));
    }

    private static void RequireSolutionVolume(Volume volume, string parameterName)
    {
        ExactPhysicalLawArithmetic.RequirePositive(volume.BaseValue, parameterName);
        QuantityWithStandardUncertainty.RequireOperandBudget(volume.BaseValue);
    }
}
