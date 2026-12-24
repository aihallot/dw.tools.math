using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact first-law balance with heat into the system and work by the system positive.</summary>
public static class ExactThermalBalance
{
    public static InternalEnergyChange EnergyChange(HeatTransfer heat, WorkBySystem work) =>
        new(ExactPhysicalLawArithmetic.Subtract(heat.BaseValue, work.BaseValue));

    public static HeatTransfer HeatFromBalance(InternalEnergyChange change, WorkBySystem work) =>
        new(ExactPhysicalLawArithmetic.Add(change.BaseValue, work.BaseValue));

    public static WorkBySystem WorkFromBalance(HeatTransfer heat, InternalEnergyChange change) =>
        new(ExactPhysicalLawArithmetic.Subtract(heat.BaseValue, change.BaseValue));
}
