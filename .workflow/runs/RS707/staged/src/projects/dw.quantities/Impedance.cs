namespace dw.quantities;

/// <summary>
/// Exact passive impedance pair in ohms under exp(+j omega t): nonnegative real
/// resistance and signed imaginary reactance. Default is the zero pair.
/// No scalar quantity bridge, phasor inference or general complex arithmetic.
/// </summary>
public readonly record struct Impedance
{
    public Impedance(Resistance real, Reactance imaginary)
    {
        Real = real;
        Imaginary = imaginary;
    }

    public Resistance Real { get; }
    public Reactance Imaginary { get; }
}
