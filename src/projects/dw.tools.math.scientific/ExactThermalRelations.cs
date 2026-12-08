using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact laws for caller-declared constant process-specific capacity and sensible heat without phase transition.</summary>
public static class ExactThermalRelations
{
    public static HeatCapacity CapacityFromMass(Mass mass, SpecificHeatCapacity specificCapacity)
    {
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        ExactPhysicalLawArithmetic.RequirePositive(specificCapacity.BaseValue, nameof(specificCapacity));
        return new(ExactPhysicalLawArithmetic.Multiply(mass.BaseValue, specificCapacity.BaseValue));
    }

    public static Mass MassFromCapacity(HeatCapacity capacity, SpecificHeatCapacity specificCapacity)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacity.BaseValue, nameof(capacity));
        ExactPhysicalLawArithmetic.RequirePositive(specificCapacity.BaseValue, nameof(specificCapacity));
        return new(ExactPhysicalLawArithmetic.PositiveInverse(capacity.BaseValue, specificCapacity.BaseValue));
    }

    public static SpecificHeatCapacity SpecificCapacityFromMass(HeatCapacity capacity, Mass mass)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacity.BaseValue, nameof(capacity));
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        return new(ExactPhysicalLawArithmetic.PositiveInverse(capacity.BaseValue, mass.BaseValue));
    }

    public static HeatTransfer SensibleHeat(HeatCapacity capacity, TemperatureInterval interval)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacity.BaseValue, nameof(capacity));
        return new(ExactPhysicalLawArithmetic.Multiply(capacity.BaseValue, interval.BaseValue));
    }

    public static TemperatureInterval IntervalFromHeat(HeatTransfer heat, HeatCapacity capacity)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacity.BaseValue, nameof(capacity));
        return new(ExactPhysicalLawArithmetic.Divide(heat.BaseValue, capacity.BaseValue));
    }

    public static HeatCapacity CapacityFromHeat(HeatTransfer heat, TemperatureInterval interval) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(heat.BaseValue, interval.BaseValue));

    /// <summary>Signed sensible heat for two ordinary absolute endpoints and a supplied constant capacity; no phase transition.</summary>
    public static HeatTransfer Calorimetry(Mass mass, SpecificHeatCapacity specificCapacity,
        AbsoluteTemperature initial, AbsoluteTemperature final)
    {
        var capacity = CapacityFromMass(mass, specificCapacity);
        var interval = new TemperatureInterval(ExactPhysicalLawArithmetic.Subtract(final.BaseValue, initial.BaseValue));
        return SensibleHeat(capacity, interval);
    }
}
