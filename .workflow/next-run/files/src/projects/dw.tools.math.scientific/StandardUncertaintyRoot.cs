using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Principal nonnegative standard uncertainty of an admitted first-order variance.
/// A non-square radicand remains an exact radical; no physical exactness, coverage,
/// or confidence interval follows from this mathematical representation.
/// </summary>
public sealed class StandardUncertaintyRoot
{
    private StandardUncertaintyRoot(LinearizedVarianceResult propagation, Quantity? exactRationalValue)
    {
        Propagation = propagation;
        ExactRationalValue = exactRationalValue;
    }

    public LinearizedVarianceResult Propagation { get; }

    /// <summary>Exact radicand in the doubled output dimension.</summary>
    public Quantity Radicand => Propagation.Variance;

    public DimensionVector Dimension => Propagation.OutputDimension;
    public string QuantityKind => Propagation.OutputQuantityKind;

    /// <summary>Exact root in output dimension, or null for a non-rational radical.</summary>
    public Quantity? ExactRationalValue { get; }
    public bool IsRational => ExactRationalValue.HasValue;

    /// <summary>Retains the complete admitted propagation result and its model provenance.</summary>
    public static StandardUncertaintyRoot FromVariance(LinearizedVarianceResult propagation)
    {
        ArgumentNullException.ThrowIfNull(propagation);
        var radicand = propagation.Variance.Value;
        Quantity? exact = ExactSquareRoot.TryGetRational(radicand, out var root)
            ? new Quantity(root, propagation.OutputDimension)
            : null;
        return new(propagation, exact);
    }

    /// <summary>
    /// Explicit invariant decimal-place presentation, 0..100 places, using the existing
    /// rounding modes. Integer comparisons round the mathematical root once; no binary64
    /// conversion or numerical error interval is inferred. RoundedValue is not a replacement
    /// for the exact radical. Scaling the 4096-bit radicand by at most 10^200 keeps integer
    /// operands below 8192 bits, including the midpoint comparison.
    /// </summary>
    public StandardUncertaintyPresentation ReportDecimalPlaces(int decimalPlaces, DecimalRoundingMode rounding)
    {
        if (decimalPlaces is < 0 or > ExactDecimalFormatter.MaximumDecimalPlaces)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));
        if (!Enum.IsDefined(rounding))
            throw new ArgumentOutOfRangeException(nameof(rounding));

        var radicand = Radicand.Value;
        var scale = BigInteger.Pow(10, decimalPlaces);
        var numerator = radicand.Numerator * scale * scale;
        var denominator = radicand.Denominator;
        // floor(sqrt(floor(n/d))) equals floor(sqrt(n/d)) for n >= 0, d > 0.
        var floor = ExactSquareRoot.FloorInteger(numerator / denominator);
        bool exactAtResolution = floor * floor * denominator == numerator;
        var rounded = floor;
        if (!exactAtResolution)
        {
            bool increment;
            switch (rounding)
            {
                case DecimalRoundingMode.Ceiling:
                    increment = true;
                    break;
                case DecimalRoundingMode.TowardZero:
                case DecimalRoundingMode.Floor:
                    increment = false;
                    break;
                case DecimalRoundingMode.HalfEven:
                case DecimalRoundingMode.HalfAwayFromZero:
                    var midpointTwice = (floor << 1) + BigInteger.One;
                    int comparison = (numerator << 2).CompareTo(midpointTwice * midpointTwice * denominator);
                    increment = comparison > 0 || (comparison == 0 &&
                        (rounding == DecimalRoundingMode.HalfAwayFromZero || !floor.IsEven));
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(rounding));
            }
            if (increment)
                rounded += BigInteger.One;
        }

        var roundedValue = new ExactRational(rounded, scale);
        // The value is already exactly on the requested decimal lattice.
        // Reuse the reporting formatter solely for invariant text and trailing zeros.
        var display = MeasurementReporting.ReportDecimalPlaces(roundedValue, decimalPlaces, rounding);
        return new(this, new Quantity(roundedValue, Dimension), display.Lexeme,
            decimalPlaces, rounding, exactAtResolution);
    }
}

/// <summary>
/// Explicit rounded numerical presentation of the retained exact root. IsExact concerns
/// equality to that mathematical root, not physical measurement exactness.
/// </summary>
public sealed class StandardUncertaintyPresentation
{
    internal StandardUncertaintyPresentation(StandardUncertaintyRoot root, Quantity roundedValue,
        string lexeme, int decimalPlaces, DecimalRoundingMode rounding, bool isExact)
    {
        Root = root;
        RoundedValue = roundedValue;
        Lexeme = lexeme;
        DecimalPlaces = decimalPlaces;
        Rounding = rounding;
        IsExact = isExact;
    }

    public StandardUncertaintyRoot Root { get; }
    public Quantity RoundedValue { get; }
    public string Lexeme { get; }
    public int DecimalPlaces { get; }
    public DecimalRoundingMode Rounding { get; }
    public bool IsExact { get; }
}
