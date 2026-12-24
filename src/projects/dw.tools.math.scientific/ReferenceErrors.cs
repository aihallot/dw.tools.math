using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Absolute and reference-relative errors, distinct from uncertainty and symmetric tolerance.
/// A zero reference leaves relative error undefined, including when both values are zero.
/// </summary>
public sealed class ReferenceErrorResult
{
    internal ReferenceErrorResult(QuantityWithStandardUncertainty estimate,
        QuantityWithStandardUncertainty reference, Quantity absoluteError, ExactRational? relativeError)
    {
        Estimate = estimate;
        Reference = reference;
        AbsoluteError = absoluteError;
        RelativeError = relativeError;
    }

    public QuantityWithStandardUncertainty Estimate { get; }
    public QuantityWithStandardUncertainty Reference { get; }
    public Quantity AbsoluteError { get; }

    /// <summary>Dimensionless absolute error divided by the absolute reference, or null when undefined.</summary>
    public ExactRational? RelativeError { get; }
    public bool RelativeErrorDefined => RelativeError.HasValue;
}

public static class ReferenceErrors
{
    /// <summary>
    /// Compares the exact represented values; reference designation is explicit in the argument order.
    /// Requires equal dimensions and ordinal declared kinds. Uncertainties are retained on the
    /// operands but are not used in the error calculation. Conservative exact intermediate budget: 4096 bits.
    /// </summary>
    public static ReferenceErrorResult Calculate(QuantityWithStandardUncertainty estimate,
        QuantityWithStandardUncertainty reference)
    {
        ArgumentNullException.ThrowIfNull(estimate);
        ArgumentNullException.ThrowIfNull(reference);
        if (estimate.Value.Dimension != reference.Value.Dimension)
            throw new ArgumentException("Reference dimension must equal the estimate dimension.", nameof(reference));
        if (!string.Equals(estimate.QuantityKind, reference.QuantityKind, StringComparison.Ordinal))
            throw new ArgumentException("Reference kind must equal the estimate kind.", nameof(reference));

        var referenceValue = reference.Value.Value;
        var negated = new ExactRational(-referenceValue.Numerator, referenceValue.Denominator);
        var absolute = ExactRationalBudget.Add(estimate.Value.Value, negated, 4096).Abs();
        ExactRational? relative = null;
        if (!referenceValue.Numerator.IsZero)
        {
            var magnitude = referenceValue.Abs();
            var reciprocal = new ExactRational(magnitude.Denominator, magnitude.Numerator);
            relative = ExactRationalBudget.Multiply(absolute, reciprocal, 4096);
        }

        return new(estimate, reference, new Quantity(absolute, estimate.Value.Dimension), relative);
    }
}
