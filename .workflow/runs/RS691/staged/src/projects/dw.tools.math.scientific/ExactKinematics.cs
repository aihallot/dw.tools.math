using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Exact bounded scalar average kinematics. The caller supplies path magnitudes or signed
/// components in a common declared frame and axis, and positive elapsed intervals.
/// These relations do not reconstruct a trajectory or authenticate physical assumptions.
/// </summary>
public static class ExactKinematics
{
    /// <summary>Average path speed, not signed displacement velocity.</summary>
    public static Speed AverageSpeed(Distance distance, Duration elapsedTime)
    {
        ExactPhysicalLawArithmetic.RequirePositive(elapsedTime.BaseValue, nameof(elapsedTime));
        return new(ExactPhysicalLawArithmetic.Divide(distance.BaseValue, elapsedTime.BaseValue));
    }

    /// <summary>Path length from average speed and positive elapsed duration.</summary>
    public static Distance PathDistance(Speed speed, Duration elapsedTime)
    {
        ExactPhysicalLawArithmetic.RequirePositive(elapsedTime.BaseValue, nameof(elapsedTime));
        return new(ExactPhysicalLawArithmetic.Multiply(speed.BaseValue, elapsedTime.BaseValue));
    }

    /// <summary>Unique positive duration; zero speed and nonpositive derived duration refuse.</summary>
    public static Duration ElapsedTimeFromDistance(Distance distance, Speed speed) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(distance.BaseValue, speed.BaseValue));

    /// <summary>Signed displacement per positive elapsed duration.</summary>
    public static Velocity AverageVelocity(Displacement displacement, Duration elapsedTime)
    {
        ExactPhysicalLawArithmetic.RequirePositive(elapsedTime.BaseValue, nameof(elapsedTime));
        return new(ExactPhysicalLawArithmetic.Divide(displacement.BaseValue, elapsedTime.BaseValue));
    }

    /// <summary>Signed displacement from average signed velocity and positive duration.</summary>
    public static Displacement DisplacementFromVelocity(Velocity velocity, Duration elapsedTime)
    {
        ExactPhysicalLawArithmetic.RequirePositive(elapsedTime.BaseValue, nameof(elapsedTime));
        return new(ExactPhysicalLawArithmetic.Multiply(velocity.BaseValue, elapsedTime.BaseValue));
    }

    /// <summary>Unique positive duration from signed displacement and nonzero average velocity.</summary>
    public static Duration ElapsedTimeFromDisplacement(Displacement displacement, Velocity velocity) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(displacement.BaseValue, velocity.BaseValue));

    /// <summary>Signed change in velocity per positive elapsed duration; not absolute velocity.</summary>
    public static Acceleration AverageAccelerationFromVelocityChange(Velocity velocityChange, Duration elapsedTime)
    {
        ExactPhysicalLawArithmetic.RequirePositive(elapsedTime.BaseValue, nameof(elapsedTime));
        return new(ExactPhysicalLawArithmetic.Divide(velocityChange.BaseValue, elapsedTime.BaseValue));
    }

    /// <summary>Signed velocity change from average acceleration and positive elapsed duration.</summary>
    public static Velocity VelocityChange(Acceleration acceleration, Duration elapsedTime)
    {
        ExactPhysicalLawArithmetic.RequirePositive(elapsedTime.BaseValue, nameof(elapsedTime));
        return new(ExactPhysicalLawArithmetic.Multiply(acceleration.BaseValue, elapsedTime.BaseValue));
    }

    /// <summary>Unique positive duration from signed velocity change and nonzero average acceleration.</summary>
    public static Duration ElapsedTimeFromVelocityChange(Velocity velocityChange, Acceleration acceleration) =>
        new(ExactPhysicalLawArithmetic.PositiveInverse(velocityChange.BaseValue, acceleration.BaseValue));
}
