using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded exact scalar relations for one caller-specified periodic mode and the ordinary phase-index model.
/// These are algebraic relations, not a propagation or dispersion solver.</summary>
public static class ExactWaveRelations
{
    /// <summary>Positive phase-speed magnitude for a positive wavelength and ordinary cycle frequency.</summary>
    public static Speed SpeedFromWavelength(Wavelength wavelength, Frequency frequency)
    {
        ExactPhysicalLawArithmetic.RequirePositive(wavelength.BaseValue, nameof(wavelength));
        ExactPhysicalLawArithmetic.RequirePositive(frequency.BaseValue, nameof(frequency));
        return new(ExactPhysicalLawArithmetic.Multiply(wavelength.BaseValue, frequency.BaseValue));
    }

    /// <summary>Unique positive wavelength from positive phase speed and ordinary cycle frequency.</summary>
    public static Wavelength WavelengthFromSpeed(Speed speed, Frequency frequency)
    {
        ExactPhysicalLawArithmetic.RequirePositive(speed.BaseValue, nameof(speed));
        ExactPhysicalLawArithmetic.RequirePositive(frequency.BaseValue, nameof(frequency));
        return new(ExactPhysicalLawArithmetic.PositiveInverse(speed.BaseValue, frequency.BaseValue));
    }

    /// <summary>Unique positive ordinary cycle frequency from positive phase speed and wavelength.</summary>
    public static Frequency FrequencyFromSpeed(Speed speed, Wavelength wavelength)
    {
        ExactPhysicalLawArithmetic.RequirePositive(speed.BaseValue, nameof(speed));
        ExactPhysicalLawArithmetic.RequirePositive(wavelength.BaseValue, nameof(wavelength));
        return new(ExactPhysicalLawArithmetic.PositiveInverse(speed.BaseValue, wavelength.BaseValue));
    }

    /// <summary>Ordinary medium phase speed c0/n for n at least one; not a universal bound on phase velocity.</summary>
    public static Speed OrdinaryMediumSpeed(RefractiveIndex index)
    {
        var admitted = ExactPhysicalLawArithmetic.Multiply(index.BaseValue, ExactRational.One);
        if (admitted < ExactRational.One)
            throw new ArgumentOutOfRangeException(nameof(index), "The ordinary medium model requires index at least one.");
        return new(ExactPhysicalLawArithmetic.PositiveInverse(VacuumSpeed(), admitted));
    }

    /// <summary>Ordinary medium phase index c0/v for positive phase speed at most c0.</summary>
    public static RefractiveIndex OrdinaryMediumIndex(Speed speed)
    {
        ExactPhysicalLawArithmetic.RequirePositive(speed.BaseValue, nameof(speed));
        var index = ExactPhysicalLawArithmetic.PositiveInverse(VacuumSpeed(), speed.BaseValue);
        if (index < ExactRational.One)
            throw new ArgumentOutOfRangeException(nameof(speed), "The ordinary medium model requires phase speed at most the vacuum light speed.");
        return new(index);
    }

    private static ExactRational VacuumSpeed() =>
        PhysicalConstantCatalog.GetById("si.speed-of-light").Measurement.Value.Value;
}
