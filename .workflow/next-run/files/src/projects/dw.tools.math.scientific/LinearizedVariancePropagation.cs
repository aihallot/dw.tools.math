using System.Collections.Immutable;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Exact first-order variance for caller-declared sensitivities and covariance.
/// No automatic differentiation, confidence interval, distribution or nonlinear adequacy claim.
/// </summary>
public sealed class LinearizedVarianceResult
{
    internal LinearizedVarianceResult(ImmutableArray<QuantityWithStandardUncertainty> inputs,
        ImmutableArray<Quantity> covarianceRowMajor, ImmutableArray<Quantity> sensitivities,
        DimensionVector outputDimension, string outputQuantityKind, string modelId,
        string provenance, Quantity variance)
    {
        Inputs = inputs;
        CovarianceRowMajor = covarianceRowMajor;
        Sensitivities = sensitivities;
        OutputDimension = outputDimension;
        OutputQuantityKind = outputQuantityKind;
        ModelId = modelId;
        Provenance = provenance;
        Variance = variance;
    }

    public ImmutableArray<QuantityWithStandardUncertainty> Inputs { get; }

    /// <summary>Immutable row-major square covariance snapshot, of size Inputs.Length squared.</summary>
    public ImmutableArray<Quantity> CovarianceRowMajor { get; }
    public ImmutableArray<Quantity> Sensitivities { get; }
    public DimensionVector OutputDimension { get; }
    public string OutputQuantityKind { get; }
    public string ModelId { get; }
    public string Provenance { get; }

    /// <summary>Nonnegative exact variance in the doubled output dimension, not standard uncertainty.</summary>
    public Quantity Variance { get; }
}

/// <summary>Bounded exact single-output first-order covariance propagation.</summary>
public static class LinearizedVariancePropagation
{
    private const int MaximumInputs = 8;
    private const int BudgetBits = 4096;

    /// <summary>
    /// Requires 1..8 ordered admitted measurements and an explicit, dimensioned square covariance
    /// matrix and sensitivity vector. The complete matrix must be positive semidefinite.
    /// Caller metadata describes the model; it does not authenticate it.
    /// Do not mutate argument arrays during the call. Successful results retain immutable copies.
    /// Invalid contracts refuse with ArgumentException-family exceptions; conservative exact
    /// intermediate budget exhaustion refuses with ArithmeticException, without a partial result.
    /// </summary>
    public static LinearizedVarianceResult Propagate(QuantityWithStandardUncertainty[] inputs,
        Quantity[,] covariance, Quantity[] sensitivities, DimensionVector outputDimension,
        string outputQuantityKind, string modelId, string provenance)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        ArgumentNullException.ThrowIfNull(covariance);
        ArgumentNullException.ThrowIfNull(sensitivities);
        int count = inputs.Length;
        if (count is < 1 or > MaximumInputs)
            throw new ArgumentOutOfRangeException(nameof(inputs), "Expected one to eight input measurements.");
        if (covariance.GetLength(0) != count || covariance.GetLength(1) != count ||
            covariance.GetLowerBound(0) != 0 || covariance.GetLowerBound(1) != 0)
            throw new ArgumentException("Expected a matching zero-based square covariance matrix.", nameof(covariance));
        if (sensitivities.Length != count)
            throw new ArgumentException("Expected one sensitivity per input.", nameof(sensitivities));

        QuantityWithStandardUncertainty.RequireDimension(outputDimension, nameof(outputDimension));
        QuantityWithStandardUncertainty.RequireStableToken(outputQuantityKind, nameof(outputQuantityKind));
        QuantityWithStandardUncertainty.RequireStableToken(modelId, nameof(modelId));
        QuantityWithStandardUncertainty.RequireProvenance(provenance);

        var inputSnapshot = inputs.ToImmutableArray();
        var sensitivitySnapshot = sensitivities.ToImmutableArray();
        var covarianceSnapshot = ImmutableArray.CreateBuilder<Quantity>(count * count);
        for (int i = 0; i < count; i++)
        {
            var input = inputSnapshot[i];
            if (input is null)
                throw new ArgumentException("Input measurements cannot contain null.", nameof(inputs));
            var sensitivity = sensitivitySnapshot[i];
            if (sensitivity.Dimension != outputDimension - input.Value.Dimension)
                throw new ArgumentException("Sensitivity dimension must equal output minus input dimension.", nameof(sensitivities));
            QuantityWithStandardUncertainty.RequireOperandBudget(sensitivity.Value);
        }

        for (int i = 0; i < count; i++)
        {
            for (int j = 0; j < count; j++)
            {
                var cell = covariance[i, j];
                if (cell.Dimension != inputSnapshot[i].Value.Dimension + inputSnapshot[j].Value.Dimension)
                    throw new ArgumentException("Covariance dimension must equal the sum of input dimensions.", nameof(covariance));
                QuantityWithStandardUncertainty.RequireOperandBudget(cell.Value);
                covarianceSnapshot.Add(cell);
            }
        }

        var cells = covarianceSnapshot.MoveToImmutable();
        var matrix = new ExactRational[count, count];
        for (int i = 0; i < count; i++)
        {
            for (int j = 0; j < count; j++)
            {
                var cell = cells[i * count + j].Value;
                if (cell != cells[j * count + i].Value)
                    throw new ArgumentException("Covariance must be symmetric.", nameof(covariance));
                matrix[i, j] = cell;
            }
            var diagonal = matrix[i, i];
            if (diagonal.Numerator.Sign < 0)
                throw new ArgumentException("Covariance diagonal must be nonnegative.", nameof(covariance));
            var uncertainty = inputSnapshot[i].StandardUncertainty.Value;
            if (diagonal != Multiply(uncertainty, uncertainty))
                throw new ArgumentException("Covariance diagonal must equal squared declared standard uncertainty.",
                    nameof(covariance));
        }

        if (!IsPositiveSemidefinite(matrix, count))
            throw new ArgumentException("The complete covariance matrix must be positive semidefinite.", nameof(covariance));

        var variance = ExactRational.Zero;
        for (int i = 0; i < count; i++)
        {
            var left = sensitivitySnapshot[i].Value;
            if (left.Numerator.IsZero)
                continue;
            for (int j = 0; j < count; j++)
            {
                var right = sensitivitySnapshot[j].Value;
                var cell = cells[i * count + j].Value;
                if (right.Numerator.IsZero || cell.Numerator.IsZero)
                    continue;
                variance = ExactRationalBudget.Add(variance, Multiply(Multiply(left, cell), right), BudgetBits);
            }
        }

        if (variance.Numerator.Sign < 0)
            throw new ArithmeticException("An admitted covariance cannot produce a negative variance.");

        return new(inputSnapshot, cells, sensitivitySnapshot, outputDimension, outputQuantityKind,
            modelId, provenance, new Quantity(variance, outputDimension + outputDimension));
    }

    // Exact symmetric Schur complements; a zero diagonal pivot in a PSD block has a zero row.
    // The local work matrix may be overwritten, while the original covariance snapshot is retained.
    private static bool IsPositiveSemidefinite(ExactRational[,] matrix, int count)
    {
        for (int k = 0; k < count; k++)
        {
            var pivot = matrix[k, k];
            if (pivot.Numerator.Sign < 0)
                return false;
            if (pivot.Numerator.IsZero)
            {
                for (int j = k + 1; j < count; j++)
                    if (!matrix[k, j].Numerator.IsZero)
                        return false;
                continue;
            }

            var reciprocal = new ExactRational(pivot.Denominator, pivot.Numerator);
            for (int i = k + 1; i < count; i++)
            {
                if (matrix[i, k].Numerator.IsZero)
                    continue;
                var factor = Multiply(matrix[i, k], reciprocal);
                for (int j = i; j < count; j++)
                {
                    if (matrix[k, j].Numerator.IsZero)
                        continue;
                    var correction = Multiply(factor, matrix[k, j]);
                    var negated = new ExactRational(-correction.Numerator, correction.Denominator);
                    var reduced = ExactRationalBudget.Add(matrix[i, j], negated, BudgetBits);
                    matrix[i, j] = reduced;
                    matrix[j, i] = reduced;
                }
            }
        }
        return true;
    }

    private static ExactRational Multiply(ExactRational left, ExactRational right) =>
        ExactRationalBudget.Multiply(left, right, BudgetBits);
}
