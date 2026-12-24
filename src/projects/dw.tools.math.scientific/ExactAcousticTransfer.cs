using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact scalar relations for supplied nonnegative period-averaged acoustic intensity
/// normal to a positive area, with uniform intensity or a caller-declared spatial average.
/// No propagation, pressure, direction or logarithmic-level model is inferred.</summary>
public static class ExactAcousticTransfer
{
    /// <summary>Average acoustic power from average normal intensity and positive area.</summary>
    public static AcousticPower PowerFromIntensity(AcousticIntensity intensity, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Multiply(intensity.BaseValue, area.BaseValue));
    }

    /// <summary>Average normal intensity from average acoustic power and positive area.</summary>
    public static AcousticIntensity IntensityFromPower(AcousticPower power, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Divide(power.BaseValue, area.BaseValue));
    }

    /// <summary>Unique positive area from average acoustic power and nonzero average normal intensity.</summary>
    public static Area AreaFromPower(AcousticPower power, AcousticIntensity intensity) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(power.BaseValue, intensity.BaseValue));
}
