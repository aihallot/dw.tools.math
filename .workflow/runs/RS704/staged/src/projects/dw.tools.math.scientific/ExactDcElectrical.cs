using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact scalar DC laws for caller-declared passive sign convention, two finite
/// ideal resistors, and constant signed energy transfer. No topology or model is inferred.
/// </summary>
public static class ExactDcElectrical
{
    private const int BudgetBits = 4096;

    /// <summary>Signed instantaneous or constant DC power.</summary>
    public static ElectricalPower SignedPower(Voltage voltage, ElectricCurrent current) =>
        new(ExactPhysicalLawArithmetic.Multiply(voltage.BaseValue, current.BaseValue));

    /// <summary>Unique voltage from signed power and nonzero current.</summary>
    public static Voltage VoltageFromPower(ElectricalPower power, ElectricCurrent current) =>
        new(ExactPhysicalLawArithmetic.Divide(power.BaseValue, current.BaseValue));

    /// <summary>Unique current from signed power and nonzero voltage.</summary>
    public static ElectricCurrent CurrentFromPower(ElectricalPower power, Voltage voltage) =>
        new(ExactPhysicalLawArithmetic.Divide(power.BaseValue, voltage.BaseValue));

    /// <summary>Exactly two finite nonnegative resistances in series.</summary>
    public static Resistance SeriesResistance(Resistance first, Resistance second) =>
        new(ExactRationalBudget.Add(first.BaseValue, second.BaseValue, BudgetBits));

    /// <summary>Exactly two finite nonnegative resistances in parallel. An ideal short dominates.</summary>
    public static Resistance ParallelResistance(Resistance first, Resistance second)
    {
        // Admit both operands under the same budget even when a short determines the result.
        var left = ExactPhysicalLawArithmetic.Multiply(first.BaseValue, ExactRational.One);
        var right = ExactPhysicalLawArithmetic.Multiply(second.BaseValue, ExactRational.One);
        if (left.Numerator.IsZero || right.Numerator.IsZero)
            return default;

        var sum = ExactRationalBudget.Add(left, right, BudgetBits);
        var product = ExactPhysicalLawArithmetic.Multiply(left, right);
        return new(ExactPhysicalLawArithmetic.Divide(product, sum));
    }

    /// <summary>Nonnegative resistive dissipation from finite resistance and signed current.</summary>
    public static DissipatedPower DissipationFromCurrent(Resistance resistance, ElectricCurrent current)
    {
        var square = ExactPhysicalLawArithmetic.Multiply(current.BaseValue, current.BaseValue);
        return new(ExactPhysicalLawArithmetic.Multiply(resistance.BaseValue, square));
    }

    /// <summary>Nonnegative resistive dissipation from signed voltage and positive resistance.</summary>
    public static DissipatedPower DissipationFromVoltage(Resistance resistance, Voltage voltage)
    {
        if (resistance.BaseValue.Numerator.IsZero)
            throw new DivideByZeroException("Voltage-based dissipation is undefined at zero resistance.");
        var square = ExactPhysicalLawArithmetic.Multiply(voltage.BaseValue, voltage.BaseValue);
        return new(ExactPhysicalLawArithmetic.Divide(square, resistance.BaseValue));
    }

    /// <summary>Signed energy transferred at constant power over a positive elapsed duration.</summary>
    public static Energy EnergyFromConstantPower(ElectricalPower power, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(ExactPhysicalLawArithmetic.Multiply(power.BaseValue, duration.BaseValue));
    }

    /// <summary>Signed constant power for a specified energy transfer over a positive duration.</summary>
    public static ElectricalPower PowerFromConstantEnergy(Energy energy, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(ExactPhysicalLawArithmetic.Divide(energy.BaseValue, duration.BaseValue));
    }

    /// <summary>Unique positive elapsed duration from signed energy and nonzero constant power.</summary>
    public static Duration DurationFromConstantEnergy(Energy energy, ElectricalPower power) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(energy.BaseValue, power.BaseValue));
}
