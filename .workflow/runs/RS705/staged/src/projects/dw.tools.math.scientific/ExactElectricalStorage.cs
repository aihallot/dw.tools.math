using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact constant charge transport, positive linear storage and ideal series RC
/// time constant laws. Orientation and passive terminal convention are caller declarations.
/// No signed inverse from energy alone, transient response or topology is inferred.
/// </summary>
public static class ExactElectricalStorage
{
    /// <summary>Constant signed transported charge over positive elapsed duration.</summary>
    public static ElectricCharge TransportedCharge(ElectricCurrent current, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(ExactPhysicalLawArithmetic.Multiply(current.BaseValue, duration.BaseValue));
    }

    /// <summary>Signed average current over a positive elapsed duration.</summary>
    public static ElectricCurrent CurrentFromTransportedCharge(ElectricCharge charge, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(ExactPhysicalLawArithmetic.Divide(charge.BaseValue, duration.BaseValue));
    }

    /// <summary>Unique positive elapsed duration from signed charge and nonzero current.</summary>
    public static Duration DurationFromTransportedCharge(ElectricCharge charge, ElectricCurrent current) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(charge.BaseValue, current.BaseValue));

    /// <summary>Signed plate charge for positive fixed linear capacitance.</summary>
    public static ElectricCharge CapacitorCharge(Capacitance capacitance, Voltage voltage)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacitance.BaseValue, nameof(capacitance));
        return new(ExactPhysicalLawArithmetic.Multiply(capacitance.BaseValue, voltage.BaseValue));
    }

    /// <summary>Signed voltage for positive fixed linear capacitance.</summary>
    public static Voltage VoltageFromCapacitorCharge(ElectricCharge charge, Capacitance capacitance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacitance.BaseValue, nameof(capacitance));
        return new(ExactPhysicalLawArithmetic.Divide(charge.BaseValue, capacitance.BaseValue));
    }

    /// <summary>Unique positive capacitance from signed charge and nonzero voltage.</summary>
    public static Capacitance CapacitanceFromChargeAndVoltage(ElectricCharge charge, Voltage voltage) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(charge.BaseValue, voltage.BaseValue));

    /// <summary>Signed linkage for positive fixed linear self-inductance.</summary>
    public static FluxLinkage InductorFluxLinkage(Inductance inductance, ElectricCurrent current)
    {
        ExactPhysicalLawArithmetic.RequirePositive(inductance.BaseValue, nameof(inductance));
        return new(ExactPhysicalLawArithmetic.Multiply(inductance.BaseValue, current.BaseValue));
    }

    /// <summary>Signed current for positive fixed linear self-inductance.</summary>
    public static ElectricCurrent CurrentFromFluxLinkage(FluxLinkage linkage, Inductance inductance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(inductance.BaseValue, nameof(inductance));
        return new(ExactPhysicalLawArithmetic.Divide(linkage.BaseValue, inductance.BaseValue));
    }

    /// <summary>Unique positive self-inductance from linkage and nonzero current.</summary>
    public static Inductance InductanceFromFluxLinkage(FluxLinkage linkage, ElectricCurrent current) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(linkage.BaseValue, current.BaseValue));

    /// <summary>Passive terminal voltage for a signed current ramp and positive fixed inductance.</summary>
    public static Voltage InductorVoltage(Inductance inductance, ElectricCurrentRate currentRate)
    {
        ExactPhysicalLawArithmetic.RequirePositive(inductance.BaseValue, nameof(inductance));
        return new(ExactPhysicalLawArithmetic.Multiply(inductance.BaseValue, currentRate.BaseValue));
    }

    /// <summary>Signed current rate for positive fixed inductance under the passive convention.</summary>
    public static ElectricCurrentRate CurrentRateFromInductorVoltage(Voltage voltage, Inductance inductance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(inductance.BaseValue, nameof(inductance));
        return new(ExactPhysicalLawArithmetic.Divide(voltage.BaseValue, inductance.BaseValue));
    }

    /// <summary>Unique positive self-inductance for signed terminal voltage and nonzero current rate.</summary>
    public static Inductance InductanceFromVoltageAndRate(Voltage voltage, ElectricCurrentRate currentRate) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(voltage.BaseValue, currentRate.BaseValue));

    /// <summary>Positive ideal series RC time constant.</summary>
    public static Duration RcTimeConstant(Resistance resistance, Capacitance capacitance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(resistance.BaseValue, nameof(resistance));
        ExactPhysicalLawArithmetic.RequirePositive(capacitance.BaseValue, nameof(capacitance));
        return new(ExactPhysicalLawArithmetic.Multiply(resistance.BaseValue, capacitance.BaseValue));
    }

    /// <summary>Unique positive resistance from positive time constant and nonzero capacitance.</summary>
    public static Resistance ResistanceFromRcTimeConstant(Duration timeConstant, Capacitance capacitance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(timeConstant.BaseValue, nameof(timeConstant));
        return new(ExactPhysicalLawArithmetic.PositiveInverse(timeConstant.BaseValue, capacitance.BaseValue));
    }

    /// <summary>Unique positive capacitance from positive time constant and nonzero resistance.</summary>
    public static Capacitance CapacitanceFromRcTimeConstant(Duration timeConstant, Resistance resistance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(timeConstant.BaseValue, nameof(timeConstant));
        return new(ExactPhysicalLawArithmetic.PositiveInverse(timeConstant.BaseValue, resistance.BaseValue));
    }

    /// <summary>Nonnegative energy stored by positive linear capacitance at signed voltage.</summary>
    public static Energy CapacitorStoredEnergy(Capacitance capacitance, Voltage voltage)
    {
        ExactPhysicalLawArithmetic.RequirePositive(capacitance.BaseValue, nameof(capacitance));
        return new(StoredEnergy(capacitance.BaseValue, voltage.BaseValue));
    }

    /// <summary>Nonnegative energy stored by positive linear self-inductance at signed current.</summary>
    public static Energy InductorStoredEnergy(Inductance inductance, ElectricCurrent current)
    {
        ExactPhysicalLawArithmetic.RequirePositive(inductance.BaseValue, nameof(inductance));
        return new(StoredEnergy(inductance.BaseValue, current.BaseValue));
    }

    private static ExactRational StoredEnergy(ExactRational element, ExactRational component)
    {
        var square = ExactPhysicalLawArithmetic.Multiply(component, component);
        var product = ExactPhysicalLawArithmetic.Multiply(element, square);
        return ExactPhysicalLawArithmetic.Multiply(product, new ExactRational(1, 2));
    }
}
