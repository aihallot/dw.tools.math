using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact classical particle laws for positive fixed inertial mass in a caller-declared
/// common inertial frame. Force, acceleration, momentum and velocity are signed axis components.
/// Kinetic energy uses nonnegative speed, not signed velocity or arbitrary reference-relative energy.
/// </summary>
public static class ExactParticleMechanics
{
    private static readonly ExactRational Two = new(2, 1);
    private static readonly ExactRational Half = new(1, 2);

    /// <summary>Signed net force for fixed positive inertial mass.</summary>
    public static Force NetForce(Mass mass, Acceleration acceleration)
    {
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        return new(ExactPhysicalLawArithmetic.Multiply(mass.BaseValue, acceleration.BaseValue));
    }

    /// <summary>Signed acceleration for fixed positive inertial mass.</summary>
    public static Acceleration AccelerationFromNetForce(Force force, Mass mass)
    {
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        return new(ExactPhysicalLawArithmetic.Divide(force.BaseValue, mass.BaseValue));
    }

    /// <summary>Unique positive mass; zero acceleration or nonpositive inferred mass refuses.</summary>
    public static Mass MassFromNetForce(Force force, Acceleration acceleration) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(force.BaseValue, acceleration.BaseValue));

    /// <summary>Signed momentum for fixed positive inertial mass.</summary>
    public static Momentum LinearMomentum(Mass mass, Velocity velocity)
    {
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        return new(ExactPhysicalLawArithmetic.Multiply(mass.BaseValue, velocity.BaseValue));
    }

    /// <summary>Signed velocity for fixed positive inertial mass.</summary>
    public static Velocity VelocityFromMomentum(Momentum momentum, Mass mass)
    {
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        return new(ExactPhysicalLawArithmetic.Divide(momentum.BaseValue, mass.BaseValue));
    }

    /// <summary>Unique positive mass; zero velocity or nonpositive inferred mass refuses.</summary>
    public static Mass MassFromMomentum(Momentum momentum, Velocity velocity) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(momentum.BaseValue, velocity.BaseValue));

    /// <summary>Nonnegative classical translational kinetic energy in the declared frame.</summary>
    public static Energy KineticEnergy(Mass mass, Speed speed)
    {
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        var squared = ExactPhysicalLawArithmetic.Multiply(speed.BaseValue, speed.BaseValue);
        var product = ExactPhysicalLawArithmetic.Multiply(mass.BaseValue, squared);
        return new(ExactPhysicalLawArithmetic.Multiply(product, Half));
    }

    /// <summary>
    /// True only for an exact rational principal speed. False means a nonrational root;
    /// the out value is typed zero, not a physical result. Invalid domain and budget throw.
    /// </summary>
    public static bool TryGetSpeedFromKineticEnergy(Energy energy, Mass mass, out Speed speed)
    {
        speed = default;
        RequireKineticEnergy(energy);
        ExactPhysicalLawArithmetic.RequirePositive(mass.BaseValue, nameof(mass));
        var doubled = ExactPhysicalLawArithmetic.Multiply(energy.BaseValue, Two);
        var radicand = ExactPhysicalLawArithmetic.Divide(doubled, mass.BaseValue);
        if (!ExactSquareRoot.TryGetRational(radicand, out var root))
            return false;
        speed = new Speed(root);
        return true;
    }

    /// <summary>Unique positive mass from nonnegative energy and nonzero speed.</summary>
    public static Mass MassFromKineticEnergy(Energy energy, Speed speed)
    {
        RequireKineticEnergy(energy);
        if (speed.BaseValue.Numerator.IsZero)
            throw new DivideByZeroException("Zero speed cannot identify inertial mass.");
        var squared = ExactPhysicalLawArithmetic.Multiply(speed.BaseValue, speed.BaseValue);
        var doubled = ExactPhysicalLawArithmetic.Multiply(energy.BaseValue, Two);
        return new(ExactPhysicalLawArithmetic.PositiveInverse(doubled, squared));
    }

    private static void RequireKineticEnergy(Energy energy)
    {
        if (energy.BaseValue.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(energy), "Kinetic energy must be nonnegative.");
    }
}
