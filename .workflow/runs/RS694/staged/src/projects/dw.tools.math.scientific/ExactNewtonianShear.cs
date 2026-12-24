using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact fixed-state steady planar laminar Newtonian shear magnitudes,
/// with a uniform linear velocity gradient between parallel plates.
/// No general viscous-flow, signed traction or turbulence model is inferred.
/// </summary>
public static class ExactNewtonianShear
{
    /// <summary>Magnitude of the uniform linear velocity gradient for positive plate gap.</summary>
    public static ShearRate ShearRateFromPlateMotion(Speed speed, Distance gap)
    {
        ExactPhysicalLawArithmetic.RequirePositive(gap.BaseValue, nameof(gap));
        return new(ExactPhysicalLawArithmetic.Divide(speed.BaseValue, gap.BaseValue));
    }

    /// <summary>Relative plate speed magnitude for positive gap.</summary>
    public static Speed PlateSpeed(ShearRate rate, Distance gap)
    {
        ExactPhysicalLawArithmetic.RequirePositive(gap.BaseValue, nameof(gap));
        return new(ExactPhysicalLawArithmetic.Multiply(rate.BaseValue, gap.BaseValue));
    }

    /// <summary>Unique positive gap; zero shear rate or nonpositive inferred gap refuses.</summary>
    public static Distance GapFromPlateMotion(Speed speed, ShearRate rate)
    {
        return new(ExactPhysicalLawArithmetic.PositiveInverse(speed.BaseValue, rate.BaseValue));
    }

    /// <summary>Tangential traction magnitude for positive Newtonian viscosity.</summary>
    public static ShearStress StressFromShearRate(DynamicViscosity viscosity, ShearRate rate)
    {
        ExactPhysicalLawArithmetic.RequirePositive(viscosity.BaseValue, nameof(viscosity));
        return new(ExactPhysicalLawArithmetic.Multiply(viscosity.BaseValue, rate.BaseValue));
    }

    /// <summary>Shear-rate magnitude for positive Newtonian viscosity.</summary>
    public static ShearRate ShearRateFromStress(ShearStress stress, DynamicViscosity viscosity)
    {
        ExactPhysicalLawArithmetic.RequirePositive(viscosity.BaseValue, nameof(viscosity));
        return new(ExactPhysicalLawArithmetic.Divide(stress.BaseValue, viscosity.BaseValue));
    }

    /// <summary>Unique positive viscosity; zero shear rate or nonpositive inferred viscosity refuses.</summary>
    public static DynamicViscosity ViscosityFromStress(ShearStress stress, ShearRate rate)
    {
        return new(ExactPhysicalLawArithmetic.PositiveInverse(stress.BaseValue, rate.BaseValue));
    }

    /// <summary>Nonnegative tangential plate force magnitude in the signed Force representation.</summary>
    public static Force PlateForceMagnitude(ShearStress stress, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Multiply(stress.BaseValue, area.BaseValue));
    }

    /// <summary>Uniform tangential traction from nonnegative force magnitude and positive area.</summary>
    public static ShearStress ShearStressFromPlateForce(Force force, Area area)
    {
        if (force.BaseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(force), "Tangential force magnitude must be nonnegative.");
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Divide(force.BaseValue, area.BaseValue));
    }
}
