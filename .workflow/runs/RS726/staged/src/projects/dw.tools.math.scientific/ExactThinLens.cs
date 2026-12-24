using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact scalar thin paraxial lens laws for caller-declared ideal geometry:
/// positive real object distance, signed nonzero focal and image distances. No ray tracing or infinity sentinel.</summary>
public static class ExactThinLens
{
    /// <summary>Signed finite image distance, f*d_o/(d_o-f). Object at focus has no finite solution.</summary>
    public static ImageDistance ImageFromObject(FocalLength focal, ObjectDistance objectDistance)
    {
        RequireNonzero(focal.BaseValue, nameof(focal));
        ExactPhysicalLawArithmetic.RequirePositive(objectDistance.BaseValue, nameof(objectDistance));
        var numerator = ExactPhysicalLawArithmetic.Multiply(focal.BaseValue, objectDistance.BaseValue);
        var denominator = ExactPhysicalLawArithmetic.Subtract(objectDistance.BaseValue, focal.BaseValue);
        return new(ExactPhysicalLawArithmetic.Divide(numerator, denominator));
    }

    /// <summary>Signed finite focal length, d_o*d_i/(d_o+d_i). Opposite distances have no finite focal solution.</summary>
    public static FocalLength FocalFromDistances(ObjectDistance objectDistance, ImageDistance imageDistance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(objectDistance.BaseValue, nameof(objectDistance));
        RequireNonzero(imageDistance.BaseValue, nameof(imageDistance));
        var numerator = ExactPhysicalLawArithmetic.Multiply(objectDistance.BaseValue, imageDistance.BaseValue);
        var denominator = ExactPhysicalLawArithmetic.Add(objectDistance.BaseValue, imageDistance.BaseValue);
        return new(ExactPhysicalLawArithmetic.Divide(numerator, denominator));
    }

    /// <summary>Unique positive finite real object distance, f*d_i/(d_i-f); virtual-object solutions refuse.</summary>
    public static ObjectDistance ObjectFromImage(FocalLength focal, ImageDistance imageDistance)
    {
        RequireNonzero(focal.BaseValue, nameof(focal));
        RequireNonzero(imageDistance.BaseValue, nameof(imageDistance));
        var numerator = ExactPhysicalLawArithmetic.Multiply(focal.BaseValue, imageDistance.BaseValue);
        var denominator = ExactPhysicalLawArithmetic.Subtract(imageDistance.BaseValue, focal.BaseValue);
        return new(ExactPhysicalLawArithmetic.PositiveInverse(numerator, denominator));
    }

    /// <summary>Signed transverse magnification -d_i/d_o for the declared paraxial image geometry.</summary>
    public static TransverseMagnification MagnificationFromDistances(ObjectDistance objectDistance, ImageDistance imageDistance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(objectDistance.BaseValue, nameof(objectDistance));
        RequireNonzero(imageDistance.BaseValue, nameof(imageDistance));
        var ratio = ExactPhysicalLawArithmetic.Divide(imageDistance.BaseValue, objectDistance.BaseValue);
        return new(ExactPhysicalLawArithmetic.Multiply(ratio, new ExactRational(-1, 1)));
    }

    private static void RequireNonzero(ExactRational value, string parameterName)
    {
        if (value.Numerator.IsZero)
            throw new ArgumentOutOfRangeException(parameterName, "The selected finite thin-lens model requires a nonzero distance.");
    }
}
