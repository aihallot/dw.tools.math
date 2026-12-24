using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// An exact represented quantity and a caller-declared nonnegative standard uncertainty.
/// The kind and provenance are declarations, not authentication. Zero uncertainty does not
/// certify physical exactness, an enclosure, a coverage factor or a probability law.
/// </summary>
public sealed class QuantityWithStandardUncertainty
{
    /// <summary>
    /// Admits equal-dimensional exact quantities within the bounded metrology contract.
    /// Untagged temperature points and intervals are intentionally not admitted.
    /// </summary>
    public QuantityWithStandardUncertainty(Quantity value, Quantity standardUncertainty,
        string quantityKind, string provenance)
    {
        ArgumentNullException.ThrowIfNull(quantityKind);
        ArgumentNullException.ThrowIfNull(provenance);

        RequireStableToken(quantityKind, nameof(quantityKind));
        RequireProvenance(provenance);

        if (value.Dimension != standardUncertainty.Dimension)
            throw new ArgumentException("The uncertainty dimension must equal the value dimension.",
                nameof(standardUncertainty));

        if (standardUncertainty.Value.Numerator.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(standardUncertainty),
                "Standard uncertainty must be nonnegative.");

        RequireDimension(value.Dimension, nameof(value));

        RequireOperandBudget(value.Value);
        RequireOperandBudget(standardUncertainty.Value);
        Value = value;
        StandardUncertainty = standardUncertainty;
        QuantityKind = quantityKind;
        Provenance = provenance;
    }

    /// <summary>The exact represented magnitude in its declared dimension.</summary>
    public Quantity Value { get; }

    /// <summary>The caller-declared standard uncertainty in the same dimension.</summary>
    public Quantity StandardUncertainty { get; }

    /// <summary>The ordinal caller-declared kind token; dimensions alone do not infer a kind.</summary>
    public string QuantityKind { get; }

    /// <summary>The retained caller declaration, not independently authenticated provenance.</summary>
    public string Provenance { get; }

    internal static void RequireStableToken(string token, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(token, parameterName);
        if (token.Length is < 1 or > 128 ||
            token.Any(c => !char.IsAsciiLetterOrDigit(c) && c is not ('.' or '_' or '-')))
            throw new ArgumentException("Expected a stable ASCII identity token.", parameterName);
    }

    internal static void RequireProvenance(string provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        if (string.IsNullOrWhiteSpace(provenance) || provenance.Length > 1024)
            throw new ArgumentException("Expected nonblank bounded caller provenance.", nameof(provenance));
    }

    internal static void RequireDimension(DimensionVector dimension, string parameterName)
    {
        if (dimension == DimensionVector.TemperatureDimension)
            throw new ArgumentException("Untagged pure temperature is ambiguous between point and interval.",
                parameterName);

        if (!InRange(dimension.Length) || !InRange(dimension.Mass) ||
            !InRange(dimension.Time) || !InRange(dimension.ElectricCurrent) ||
            !InRange(dimension.Temperature) || !InRange(dimension.AmountOfSubstance) ||
            !InRange(dimension.LuminousIntensity) || !InRange(dimension.Information))
            throw new ArgumentOutOfRangeException(parameterName, "Dimension exponent outside [-32,32].");
    }

    private static bool InRange(int exponent) => exponent is >= -32 and <= 32;

    internal static void RequireOperandBudget(ExactRational operand)
    {
        if (BigInteger.Abs(operand.Numerator).GetBitLength() > 4096 ||
            operand.Denominator.GetBitLength() > 4096)
            throw new ArithmeticException("Exact measurement operand exceeds the 4096-bit magnitude budget.");
    }
}
