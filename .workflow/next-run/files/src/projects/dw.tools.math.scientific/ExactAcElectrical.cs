using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded exact sinusoidal steady-state passive series RLC relations under exp(+j omega t).
/// Angular frequency is explicitly supplied in rad/s; no phase, RMS, amplitude,
/// Hz conversion, arbitrary circuit topology or approximate phasor is inferred.
/// </summary>
public static class ExactAcElectrical
{
    private const int BudgetBits = 4096;

    /// <summary>Strictly positive inductive reactance XL = omega L.</summary>
    public static Reactance InductiveReactance(AngularFrequency angularFrequency, Inductance inductance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(angularFrequency.BaseValue, nameof(angularFrequency));
        ExactPhysicalLawArithmetic.RequirePositive(inductance.BaseValue, nameof(inductance));
        return new(ExactPhysicalLawArithmetic.Multiply(angularFrequency.BaseValue, inductance.BaseValue));
    }

    /// <summary>Strictly positive capacitive reactance magnitude XC = 1/(omega C), not signed -XC.</summary>
    public static Reactance CapacitiveReactanceMagnitude(AngularFrequency angularFrequency, Capacitance capacitance)
    {
        ExactPhysicalLawArithmetic.RequirePositive(angularFrequency.BaseValue, nameof(angularFrequency));
        ExactPhysicalLawArithmetic.RequirePositive(capacitance.BaseValue, nameof(capacitance));
        var product = ExactPhysicalLawArithmetic.Multiply(angularFrequency.BaseValue, capacitance.BaseValue);
        return new(ExactPhysicalLawArithmetic.Divide(ExactRational.One, product));
    }

    /// <summary>Signed series reactance XL-XC from two strictly positive component magnitudes.</summary>
    public static Reactance SeriesReactance(Reactance inductive, Reactance capacitiveMagnitude)
    {
        ExactPhysicalLawArithmetic.RequirePositive(inductive.BaseValue, nameof(inductive));
        ExactPhysicalLawArithmetic.RequirePositive(capacitiveMagnitude.BaseValue, nameof(capacitiveMagnitude));
        var negativeCapacitive = ExactPhysicalLawArithmetic.Multiply(capacitiveMagnitude.BaseValue, new ExactRational(-1, 1));
        return new(ExactRationalBudget.Add(inductive.BaseValue, negativeCapacitive, BudgetBits));
    }

    /// <summary>Exact passive series pair for finite R >= 0 and positive L, C and angular frequency.</summary>
    public static Impedance SeriesRlcImpedance(Resistance resistance, Inductance inductance,
        Capacitance capacitance, AngularFrequency angularFrequency)
    {
        var real = ExactPhysicalLawArithmetic.Multiply(resistance.BaseValue, ExactRational.One);
        var inductive = InductiveReactance(angularFrequency, inductance);
        var capacitive = CapacitiveReactanceMagnitude(angularFrequency, capacitance);
        return new(new Resistance(real), SeriesReactance(inductive, capacitive));
    }

    /// <summary>Exact nonnegative squared impedance magnitude in square ohms.</summary>
    public static ExactRational MagnitudeSquared(Impedance impedance)
    {
        var real = impedance.Real.BaseValue;
        var imaginary = impedance.Imaginary.BaseValue;
        var realSquared = ExactPhysicalLawArithmetic.Multiply(real, real);
        var imaginarySquared = ExactPhysicalLawArithmetic.Multiply(imaginary, imaginary);
        return ExactRationalBudget.Add(realSquared, imaginarySquared, BudgetBits);
    }

    /// <summary>
    /// Recognizes the exact nonnegative rational principal magnitude in ohms.
    /// False with canonical zero means nonrational root only; resource refusal throws.
    /// The scalar result is a magnitude, not the real resistance component.
    /// </summary>
    public static bool TryGetRationalMagnitude(Impedance impedance, out ExactRational magnitude)
    {
        magnitude = default;
        return ExactSquareRoot.TryGetRational(MagnitudeSquared(impedance), out magnitude);
    }
}
