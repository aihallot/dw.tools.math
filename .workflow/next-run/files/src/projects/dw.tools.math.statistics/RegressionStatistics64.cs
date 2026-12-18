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

/// <summary>Observed finite binary logistic fit within the mixed-outcome spanning admission policy.</summary>
public sealed class LogisticRegressionFitResult64
{
    internal LogisticRegressionFitResult64(int observationCount, ImmutableArray<double> coefficients,
        double logLikelihood, double scoreInfinityNorm, double relativeRankThreshold, double scoreTolerance, int iterations)
    {
        ObservationCount = observationCount;
        Coefficients = coefficients;
        LogLikelihood = logLikelihood;
        ScoreInfinityNorm = scoreInfinityNorm;
        RelativeRankThreshold = relativeRankThreshold;
        ScoreTolerance = scoreTolerance;
        Iterations = iterations;
    }

    public int ObservationCount { get; }
    public ImmutableArray<double> Coefficients { get; }
    public double LogLikelihood { get; }
    public double ScoreInfinityNorm { get; }
    public double RelativeRankThreshold { get; }
    public double ScoreTolerance { get; }
    public int Iterations { get; }
}

/// <summary>Bounded unweighted finite binary64 regression via the Numerics QR and solve kernels.</summary>
public static class RegressionStatistics64
{
    /// <summary>Fit caller-supplied predictor columns in their original order, with an optional leading intercept.</summary>
    public static RegressionFitResult64 FitMultiple(double[,] predictors, double[] response,
        bool includeIntercept, double relativeRankThreshold)
    {
        ArgumentNullException.ThrowIfNull(predictors);
        ArgumentNullException.ThrowIfNull(response);
        RequireThreshold(relativeRankThreshold);
        int rows = predictors.GetLength(0);
        RequireRows(rows, response);
        var design = CreateDesign(predictors, includeIntercept, out int columns);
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

    /// <summary>Fit binary outcomes only when exact mixed-outcome design rows span the coefficient coordinates.</summary>
    public static LogisticRegressionFitResult64 FitLogistic(double[,] predictors, int[] response,
        bool includeIntercept, double relativeRankThreshold, double scoreTolerance, int maxIterations)
    {
        ArgumentNullException.ThrowIfNull(predictors);
        ArgumentNullException.ThrowIfNull(response);
        RequireThreshold(relativeRankThreshold);
        if (!double.IsFinite(scoreTolerance) || scoreTolerance < 1e-12 || scoreTolerance > 1e-6)
            throw new ArgumentOutOfRangeException(nameof(scoreTolerance));
        if (maxIterations is < 1 or > 64) throw new ArgumentOutOfRangeException(nameof(maxIterations));
        int rows = predictors.GetLength(0);
        RequireShape(rows, response.Length);
        foreach (int outcome in response)
            if (outcome is not (0 or 1)) throw new ArgumentException("Outcomes must be binary.", nameof(response));
        var design = CreateDesign(predictors, includeIntercept, out int columns);
        RequireMixedSpan(rows, columns, design, response, relativeRankThreshold);
        var coefficients = new double[columns];
        var state = EvaluateLogistic(rows, columns, design, response, coefficients);
        for (int iterations = 0; ; iterations++)
        {
            if (state.ScoreNorm <= scoreTolerance)
                return new(rows, coefficients.ToImmutableArray(), state.LogLikelihood, state.ScoreNorm,
                    relativeRankThreshold, scoreTolerance, iterations);
            if (iterations == maxIterations) throw new ArithmeticException("Logistic iteration budget exhausted.");
            var weighted = new double[rows * columns];
            var right = new double[rows];
            for (int i = 0; i < rows; i++)
            {
                double scale = global::System.Math.Sqrt(state.Weights[i]);
                if (!double.IsFinite(scale) || scale <= 0d) throw new ArithmeticException("Logistic weight refused.");
                right[i] = DescriptiveStatistics64.RequireFinite(state.Residuals[i] / scale);
                for (int j = 0; j < columns; j++)
                    weighted[i * columns + j] = DescriptiveStatistics64.RequireFinite(scale * design[i * columns + j]);
            }
            var increment = SolveDesign(rows, columns, weighted, right, relativeRankThreshold, out _);
            bool accepted = false;
            double step = 1d;
            for (int halving = 0; halving <= 16; halving++, step *= 0.5d)
            {
                var trial = new double[columns];
                LogisticState candidate;
                try
                {
                    for (int j = 0; j < columns; j++)
                        trial[j] = DescriptiveStatistics64.RequireFinite(coefficients[j] + step * increment[j]);
                    candidate = EvaluateLogistic(rows, columns, design, response, trial);
                }
                catch (ArithmeticException)
                {
                    // A nonfinite trial is never accepted; a shorter finite trial may be admissible.
                    continue;
                }
                if (candidate.LogLikelihood < state.LogLikelihood) continue;
                if (trial.AsSpan().SequenceEqual(coefficients))
                    throw new ArithmeticException("Logistic iteration stagnated before the score criterion.");
                coefficients = trial;
                state = candidate;
                accepted = true;
                break;
            }
            if (!accepted) throw new ArithmeticException("Logistic line-search budget exhausted.");
        }
    }

    private static void RequireMixedSpan(int rows, int columns, double[] design, int[] response, double threshold)
    {
        var seen = new bool[rows];
        var witness = new List<double>(rows * columns);
        for (int i = 0; i < rows; i++)
        {
            if (seen[i]) continue;
            bool zero = response[i] == 0, one = response[i] == 1;
            for (int k = i + 1; k < rows; k++)
            {
                if (!design.AsSpan(i * columns, columns).SequenceEqual(design.AsSpan(k * columns, columns))) continue;
                seen[k] = true;
                zero |= response[k] == 0;
                one |= response[k] == 1;
            }
            if (zero && one)
                for (int j = 0; j < columns; j++) witness.Add(design[i * columns + j]);
        }
        int count = witness.Count / columns;
        if (count < columns ||
            !BoundedLinearAlgebra64.FactorQr(FiniteMatrix64.Create(count, columns, witness.ToArray()), threshold).Factored)
            throw new ArithmeticException("The design is outside the mixed-outcome spanning admission subset.");
    }

    private sealed record LogisticState(double LogLikelihood, double ScoreNorm, double[] Residuals, double[] Weights);

    private static LogisticState EvaluateLogistic(int rows, int columns, double[] design, int[] response, double[] coefficients)
    {
        double likelihood = 0d, likelihoodCorrection = 0d;
        var residuals = new double[rows];
        var weights = new double[rows];
        for (int i = 0; i < rows; i++)
        {
            double eta = 0d, correction = 0d;
            for (int j = 0; j < columns; j++)
                DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(design[i * columns + j] * coefficients[j]), ref eta, ref correction);
            eta = DescriptiveStatistics64.RequireFinite(eta + correction);
            double exponential = global::System.Math.Exp(-global::System.Math.Abs(eta));
            double denominator = 1d + exponential;
            double small = exponential / denominator, large = 1d / denominator;
            double p = eta >= 0d ? large : small;
            double complement = eta >= 0d ? small : large;
            residuals[i] = response[i] == 1 ? complement : -p;
            weights[i] = DescriptiveStatistics64.RequireFinite(p * complement);
            if (weights[i] <= 0d) throw new ArithmeticException("Logistic weight underflow.");
            double penalty = response[i] == 1 ? global::System.Math.Max(-eta, 0d) : global::System.Math.Max(eta, 0d);
            double term = DescriptiveStatistics64.RequireFinite(-penalty - double.LogP1(exponential));
            DescriptiveStatistics64.Accumulate(term, ref likelihood, ref likelihoodCorrection);
        }
        double score = 0d;
        for (int j = 0; j < columns; j++)
        {
            double total = 0d, correction = 0d;
            for (int i = 0; i < rows; i++)
                DescriptiveStatistics64.Accumulate(DescriptiveStatistics64.RequireFinite(design[i * columns + j] * residuals[i]), ref total, ref correction);
            score = global::System.Math.Max(score, global::System.Math.Abs(DescriptiveStatistics64.RequireFinite(total + correction)));
        }
        return new(DescriptiveStatistics64.RequireFinite(likelihood + likelihoodCorrection), score, residuals, weights);
    }

    private static double[] CreateDesign(double[,] predictors, bool includeIntercept, out int columns)
    {
        int rows = predictors.GetLength(0), predictorCount = predictors.GetLength(1);
        if (predictorCount < 1 || predictorCount > BoundedLinearAlgebra64.MaximumDimension - (includeIntercept ? 1 : 0))
            throw new ArgumentOutOfRangeException(nameof(predictors));
        columns = predictorCount + (includeIntercept ? 1 : 0);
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
        return design;
    }

    private static void RequireRows(int rows, double[] response)
    {
        RequireShape(rows, response.Length);
        foreach (double value in response)
            if (!double.IsFinite(value)) throw new ArgumentException("Responses must be finite.", nameof(response));
    }

    private static void RequireShape(int rows, int responseLength)
    {
        if (rows < 2 || rows > BoundedLinearAlgebra64.MaximumDimension)
            throw new ArgumentOutOfRangeException(nameof(rows), "Only 2 through 16 rows are admitted.");
        if (responseLength != rows) throw new ArgumentException("Response length must match the design.", "response");
    }

    private static void RequireThreshold(double relativeRankThreshold)
    {
        if (!double.IsFinite(relativeRankThreshold) || relativeRankThreshold <= 0d || relativeRankThreshold > 1e-6)
            throw new ArgumentOutOfRangeException(nameof(relativeRankThreshold));
    }

    private static RegressionFitResult64 Fit(int rows, int columns, double[] design,
        double[] response, double relativeRankThreshold)
    {
        var coefficients = SolveDesign(rows, columns, design, response, relativeRankThreshold, out double qrThreshold);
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
            relativeRankThreshold, qrThreshold);
    }

    private static double[] SolveDesign(int rows, int columns, double[] design, double[] response,
        double relativeRankThreshold, out double qrThreshold)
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
        qrThreshold = DescriptiveStatistics64.RequireFinite(qr.RankThreshold);
        return coefficients;
    }
}
