using System.Collections.Immutable;
using Dw.Tools.Math.Numerics;

namespace Dw.Tools.Math.Statistics;

/// <summary>Finite least-squares fit, without statistical inference or a certified error bound.</summary>
public sealed class RegressionFitResult64
{
    internal RegressionFitResult64(int observationCount, ImmutableArray<double> coefficients,
        double residualSumOfSquares, double relativeRankThreshold, double observedQrThreshold)
    {
        ObservationCount = observationCount;
        Coefficients = coefficients;
        ResidualSumOfSquares = residualSumOfSquares;
        RelativeRankThreshold = relativeRankThreshold;
        ObservedQrThreshold = observedQrThreshold;
    }

    public int ObservationCount { get; }
    public ImmutableArray<double> Coefficients { get; }
    public double ResidualSumOfSquares { get; }
    public double RelativeRankThreshold { get; }
    public double ObservedQrThreshold { get; }
}

/// <summary>Bounded unweighted finite binary64 least squares via the Numerics QR and solve kernels.</summary>
public static class RegressionStatistics64
{
    /// <summary>Fit caller-supplied predictor columns in their original order, with an optional leading intercept.</summary>
    public static RegressionFitResult64 FitMultiple(double[,] predictors, double[] response,
        bool includeIntercept, double relativeRankThreshold)
    {
        ArgumentNullException.ThrowIfNull(predictors);
        ArgumentNullException.ThrowIfNull(response);
        RequireThreshold(relativeRankThreshold);
        int rows = predictors.GetLength(0), predictorCount = predictors.GetLength(1);
        RequireRows(rows, response);
        if (predictorCount < 1 || predictorCount > BoundedLinearAlgebra64.MaximumDimension - (includeIntercept ? 1 : 0))
            throw new ArgumentOutOfRangeException(nameof(predictors));
        int columns = predictorCount + (includeIntercept ? 1 : 0);
        if (rows < columns) throw new ArgumentException("The design must have at least as many rows as columns.", nameof(predictors));
        var design = new double[rows * columns];
        for (int i = 0; i < rows; i++)
        {
            if (includeIntercept) design[i * columns] = 1d;
            for (int j = 0; j < predictorCount; j++)
            {
                double value = predictors[i, j];
                if (!double.IsFinite(value)) throw new ArgumentException("Predictors must be finite.", nameof(predictors));
                design[i * columns + j + (includeIntercept ? 1 : 0)] = value;
            }
        }
        return Fit(rows, columns, design, response, relativeRankThreshold);
    }

    /// <summary>Fit ordinary ascending monomials, including the intercept, of explicit degree one through three.</summary>
    public static RegressionFitResult64 FitPolynomial(double[] x, double[] response,
        int degree, double relativeRankThreshold)
    {
        ArgumentNullException.ThrowIfNull(x);
        ArgumentNullException.ThrowIfNull(response);
        RequireThreshold(relativeRankThreshold);
        if (degree is < 1 or > 3) throw new ArgumentOutOfRangeException(nameof(degree));
        RequireRows(x.Length, response);
        int rows = x.Length, columns = degree + 1;
        if (rows < columns) throw new ArgumentException("The design must have at least as many rows as columns.", nameof(x));
        foreach (double value in x)
            if (!double.IsFinite(value)) throw new ArgumentException("Predictors must be finite.", nameof(x));
        var design = new double[rows * columns];
        for (int i = 0; i < rows; i++)
        {
            design[i * columns] = 1d;
            for (int j = 1; j < columns; j++)
                design[i * columns + j] = DescriptiveStatistics64.RequireFinite(design[i * columns + j - 1] * x[i]);
        }
        return Fit(rows, columns, design, response, relativeRankThreshold);
    }

    private static void RequireRows(int rows, double[] response)
    {
        if (rows < 2 || rows > BoundedLinearAlgebra64.MaximumDimension)
            throw new ArgumentOutOfRangeException(nameof(rows), "Only 2 through 16 rows are admitted.");
        if (response.Length != rows) throw new ArgumentException("Response length must match the design.", nameof(response));
        foreach (double value in response)
            if (!double.IsFinite(value)) throw new ArgumentException("Responses must be finite.", nameof(response));
    }

    private static void RequireThreshold(double relativeRankThreshold)
    {
        if (!double.IsFinite(relativeRankThreshold) || relativeRankThreshold <= 0d || relativeRankThreshold > 1e-6)
            throw new ArgumentOutOfRangeException(nameof(relativeRankThreshold));
    }

    private static RegressionFitResult64 Fit(int rows, int columns, double[] design,
        double[] response, double relativeRankThreshold)
    {
        var qr = BoundedLinearAlgebra64.FactorQr(FiniteMatrix64.Create(rows, columns, design), relativeRankThreshold);
        if (!qr.Factored) throw new ArithmeticException("The bounded QR factorization refused the design: " + qr.Status);
        var q = qr.Q!;
        var r = qr.R!;
        var leading = new double[columns * columns];
        var projected = new double[columns];
        for (int i = 0; i < columns; i++)
        {
            double sum = 0d, correction = 0d;
            for (int k = 0; k < rows; k++)
                DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(q.At(k, i) * response[k]), ref sum, ref correction);
            projected[i] = DescriptiveStatistics64.RequireFinite(sum + correction);
            for (int j = 0; j < columns; j++) leading[i * columns + j] = r.At(i, j);
        }
        var solve = BoundedLinearAlgebra64.Solve(FiniteMatrix64.Create(columns, columns, leading),
            FiniteVector64.Create(projected), relativeRankThreshold);
        if (!solve.HasUniqueSolution) throw new ArithmeticException("The bounded leading R solve refused the design: " + solve.Status);
        var coefficients = new double[columns];
        for (int i = 0; i < columns; i++) coefficients[i] = DescriptiveStatistics64.RequireFinite(solve.Solution!.At(i));
        double squaredSum = 0d, squaredCorrection = 0d;
        for (int i = 0; i < rows; i++)
        {
            double fitted = 0d, correction = 0d;
            for (int j = 0; j < columns; j++)
                DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(design[i * columns + j] * coefficients[j]), ref fitted, ref correction);
            double residual = DescriptiveStatistics64.RequireFinite(response[i] - DescriptiveStatistics64.RequireFinite(fitted + correction));
            DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(residual * residual), ref squaredSum, ref squaredCorrection);
        }
        return new(rows, coefficients.ToImmutableArray(), DescriptiveStatistics64.RequireFinite(squaredSum + squaredCorrection),
            relativeRankThreshold, DescriptiveStatistics64.RequireFinite(qr.RankThreshold));
    }
}
