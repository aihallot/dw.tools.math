using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact idealized scalar fluid relations. The caller supplies uniform compressive
/// normal force magnitudes, mean sample density, transferred volume or unidirectional mean
/// normal speed. No gauge-pressure, signed flux, mass-flow or equation-of-state model is inferred.
/// </summary>
public static class ExactFluidRelations
{
    /// <summary>Uniform normal compressive pressure magnitude on positive area.</summary>
    public static Pressure NormalPressure(Force force, Area area)
    {
        RequireCompressiveForce(force);
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Divide(force.BaseValue, area.BaseValue));
    }

    /// <summary>Nonnegative normal force magnitude in the signed Force representation.</summary>
    public static Force NormalForceMagnitude(Pressure pressure, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Multiply(pressure.BaseValue, area.BaseValue));
    }

    /// <summary>Unique positive area; zero pressure or nonpositive inferred area refuses.</summary>
    public static Area AreaFromNormalPressure(Force force, Pressure pressure)
    {
        RequireCompressiveForce(force);
        return new(ExactPhysicalLawArithmetic.PositiveInverse(force.BaseValue, pressure.BaseValue));
    }

    /// <summary>Mean mass per positive occupied or sample volume.</summary>
    public static MassDensity MeanMassDensity(Mass mass, Volume volume)
    {
        ExactPhysicalLawArithmetic.RequirePositive(volume.BaseValue, nameof(volume));
        return new(ExactPhysicalLawArithmetic.Divide(mass.BaseValue, volume.BaseValue));
    }

    /// <summary>Nonnegative mass from mean density and positive volume.</summary>
    public static Mass MassFromDensity(MassDensity density, Volume volume)
    {
        ExactPhysicalLawArithmetic.RequirePositive(volume.BaseValue, nameof(volume));
        return new(ExactPhysicalLawArithmetic.Multiply(density.BaseValue, volume.BaseValue));
    }

    /// <summary>Unique positive volume; zero density or nonpositive inferred volume refuses.</summary>
    public static Volume VolumeFromDensity(Mass mass, MassDensity density)
    {
        return new(ExactPhysicalLawArithmetic.PositiveInverse(mass.BaseValue, density.BaseValue));
    }

    /// <summary>Average volumetric throughput magnitude over positive elapsed duration.</summary>
    public static VolumetricFlowRate AverageVolumetricFlow(Volume volume, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(ExactPhysicalLawArithmetic.Divide(volume.BaseValue, duration.BaseValue));
    }

    /// <summary>Nonnegative transported volume from mean flow and positive duration.</summary>
    public static Volume TransportedVolume(VolumetricFlowRate flow, Duration duration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(duration.BaseValue, nameof(duration));
        return new(ExactPhysicalLawArithmetic.Multiply(flow.BaseValue, duration.BaseValue));
    }

    /// <summary>Unique positive duration; zero flow or nonpositive inferred duration refuses.</summary>
    public static Duration ElapsedTimeFromVolumeFlow(Volume volume, VolumetricFlowRate flow)
    {
        return new(ExactPhysicalLawArithmetic.PositiveInverse(volume.BaseValue, flow.BaseValue));
    }

    /// <summary>Unidirectional mean normal flow magnitude through positive area.</summary>
    public static VolumetricFlowRate CrossSectionFlow(Area area, Speed speed)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Multiply(area.BaseValue, speed.BaseValue));
    }

    /// <summary>Mean normal speed magnitude through positive area.</summary>
    public static Speed MeanNormalSpeed(VolumetricFlowRate flow, Area area)
    {
        ExactPhysicalLawArithmetic.RequirePositive(area.BaseValue, nameof(area));
        return new(ExactPhysicalLawArithmetic.Divide(flow.BaseValue, area.BaseValue));
    }

    /// <summary>Unique positive area; zero normal speed or nonpositive inferred area refuses.</summary>
    public static Area AreaFromCrossSectionFlow(VolumetricFlowRate flow, Speed speed)
    {
        return new(ExactPhysicalLawArithmetic.PositiveInverse(flow.BaseValue, speed.BaseValue));
    }

    private static void RequireCompressiveForce(Force force)
    {
        if (force.BaseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(force), "Normal compressive force magnitude must be nonnegative.");
    }
}
