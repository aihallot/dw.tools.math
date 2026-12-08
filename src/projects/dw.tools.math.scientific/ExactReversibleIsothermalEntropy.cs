using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact reversible heat exchange at a fixed positive ordinary absolute temperature.
/// The caller must explicitly declare the reversible isothermal model; no physical path is inferred.</summary>
public static class ExactReversibleIsothermalEntropy
{
    /// <summary>Signed heat into the system, Q = T * deltaS, under the declared model.</summary>
    public static HeatTransfer HeatFromEntropy(AbsoluteTemperature temperature, EntropyChange entropyChange,
        bool isReversibleIsothermal)
    {
        RequireModel(isReversibleIsothermal);
        ExactPhysicalLawArithmetic.RequirePositive(temperature.BaseValue, nameof(temperature));
        return new(ExactPhysicalLawArithmetic.Multiply(temperature.BaseValue, entropyChange.BaseValue));
    }

    /// <summary>Signed entropy change, deltaS = Q / T, at a fixed positive absolute temperature.</summary>
    public static EntropyChange EntropyFromHeat(HeatTransfer heat, AbsoluteTemperature temperature,
        bool isReversibleIsothermal)
    {
        RequireModel(isReversibleIsothermal);
        ExactPhysicalLawArithmetic.RequirePositive(temperature.BaseValue, nameof(temperature));
        return new(ExactPhysicalLawArithmetic.Divide(heat.BaseValue, temperature.BaseValue));
    }

    /// <summary>Unique positive absolute temperature inferred from signed heat and nonzero entropy change.</summary>
    public static AbsoluteTemperature TemperatureFromHeat(HeatTransfer heat, EntropyChange entropyChange,
        bool isReversibleIsothermal)
    {
        RequireModel(isReversibleIsothermal);
        return new(ExactPhysicalLawArithmetic.PositiveInverse(heat.BaseValue, entropyChange.BaseValue));
    }

    private static void RequireModel(bool isReversibleIsothermal)
    {
        if (!isReversibleIsothermal)
            throw new ArgumentException("The selected law requires a declared reversible isothermal process.", nameof(isReversibleIsothermal));
    }
}
