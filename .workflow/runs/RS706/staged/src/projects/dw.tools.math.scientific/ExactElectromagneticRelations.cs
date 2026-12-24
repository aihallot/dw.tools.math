using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact collinear electric force and potential drop, uniform oriented field flux,
/// and average induced emf. The caller declares axes, surface normals and linked-flux
/// orientation; no turn count, geometry, field integration or passive terminal voltage is inferred.
/// </summary>
public static class ExactElectromagneticRelations
{
    /// <summary>Signed collinear electric force on a specified charge.</summary>
    public static Force ElectricForce(ElectricFieldStrength field, ElectricCharge charge) =>
        new(ExactPhysicalLawArithmetic.Multiply(field.BaseValue, charge.BaseValue));

    /// <summary>Unique signed electric field component from force and nonzero charge.</summary>
    public static ElectricFieldStrength ElectricFieldFromForce(Force force, ElectricCharge charge) =>
        new(ExactPhysicalLawArithmetic.Divide(force.BaseValue, charge.BaseValue));

    /// <summary>Unique signed charge from electric force and nonzero collinear field.</summary>
    public static ElectricCharge ChargeFromElectricForce(Force force, ElectricFieldStrength field) =>
        new(ExactPhysicalLawArithmetic.Divide(force.BaseValue, field.BaseValue));

    /// <summary>Start potential minus end potential for a uniform field and oriented displacement.</summary>
    public static Voltage UniformPotentialDrop(ElectricFieldStrength field, Displacement displacement) =>
        new(ExactPhysicalLawArithmetic.Multiply(field.BaseValue, displacement.BaseValue));

    /// <summary>Unique signed uniform field component for nonzero oriented displacement.</summary>
    public static ElectricFieldStrength ElectricFieldFromPotentialDrop(Voltage voltage, Displacement displacement) =>
        new(ExactPhysicalLawArithmetic.Divide(voltage.BaseValue, displacement.BaseValue));

    /// <summary>Unique signed displacement for nonzero uniform field component.</summary>
    public static Displacement DisplacementFromPotentialDrop(Voltage voltage, ElectricFieldStrength field) =>
        new(ExactPhysicalLawArithmetic.Divide(voltage.BaseValue, field.BaseValue));

    /// <summary>Signed electric field flux through a positive planar area with uniform normal field.</summary>
    public static ElectricFlux UniformElectricFlux(ElectricFieldStrength normalField, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Multiply(normalField.BaseValue, area.BaseValue));
    }

    /// <summary>Signed uniform normal electric field for positive planar area.</summary>
    public static ElectricFieldStrength ElectricFieldFromFlux(ElectricFlux flux, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Divide(flux.BaseValue, area.BaseValue));
    }

    /// <summary>Unique positive area for signed flux and nonzero uniform normal electric field.</summary>
    public static Area AreaFromElectricFlux(ElectricFlux flux, ElectricFieldStrength normalField) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(flux.BaseValue, normalField.BaseValue));

    /// <summary>Signed magnetic flux through one positive planar area with uniform normal field.</summary>
    public static MagneticFlux UniformMagneticFlux(MagneticFluxDensity normalField, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Multiply(normalField.BaseValue, area.BaseValue));
    }

    /// <summary>Signed uniform normal magnetic flux density for positive planar area.</summary>
    public static MagneticFluxDensity MagneticFluxDensityFromFlux(MagneticFlux flux, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Divide(flux.BaseValue, area.BaseValue));
    }

    /// <summary>Unique positive area for signed flux and nonzero uniform normal magnetic flux density.</summary>
    public static Area AreaFromMagneticFlux(MagneticFlux flux, MagneticFluxDensity normalField) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(flux.BaseValue, normalField.BaseValue));

    /// <summary>Signed induced emf is minus the average change in already linked flux over positive elapsed duration.</summary>
    public static Voltage AverageInducedEmf(FluxLinkage linkageChange, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(Negate(ExactPhysicalLawArithmetic.Divide(linkageChange.BaseValue, duration.BaseValue)));
    }

    /// <summary>Signed linked-flux change from average induced emf over positive elapsed duration.</summary>
    public static FluxLinkage FluxLinkageChangeFromEmf(Voltage emf, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(Negate(ExactPhysicalLawArithmetic.Multiply(emf.BaseValue, duration.BaseValue)));
    }

    /// <summary>Unique positive elapsed duration from signed linked-flux change and nonzero average induced emf.</summary>
    public static Duration DurationFromInducedEmf(FluxLinkage linkageChange, Voltage emf) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(linkageChange.BaseValue, Negate(emf.BaseValue)));

    private static ExactRational Negate(ExactRational value) =>
        ExactPhysicalLawArithmetic.Multiply(value, new ExactRational(-1, 1));
}
