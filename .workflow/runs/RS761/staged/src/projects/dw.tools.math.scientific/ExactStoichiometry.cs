using System.Collections.Immutable;
using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Named bounded exact conservation, balancing and limiting extent on admitted caller declarations.
/// Does not select a reaction, infer properties or predict physical feasibility or yield.</summary>
public static class ExactStoichiometry
{
    /// <summary>Checks supplied strictly positive integer magnitudes, with left columns negative
    /// and right columns positive. Scaled vectors are allowed. Nonzero residuals are a completed
    /// observation, not an execution refusal.</summary>
    public static StoichiometricConservationResult CheckConservation(ChemicalEquation? equation,
        ImmutableArray<BigInteger> coefficients, int maximumOperations = StoichiometryArithmeticContext.MaximumOperations,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested) return Refuse(StoichiometryStatus.Cancelled);
        if (equation is null || coefficients.IsDefault ||
            maximumOperations is < 1 or > StoichiometryArithmeticContext.MaximumOperations)
            return Refuse(StoichiometryStatus.InvalidDeclaration);
        if (coefficients.Length > ChemicalEquation.MaximumSpecies)
            return Refuse(StoichiometryStatus.ResourceLimit);
        if (coefficients.Length != equation.Species.Length)
            return Refuse(StoichiometryStatus.InvalidDeclaration);

        // A zero or negative coefficient must not hide an oversized operand elsewhere.
        foreach (var coefficient in coefficients)
        {
            if (cancellationToken.IsCancellationRequested) return Refuse(StoichiometryStatus.Cancelled);
            if (!StoichiometryArithmeticContext.IsWithin(coefficient))
                return Refuse(StoichiometryStatus.ResourceLimit);
        }
        foreach (var coefficient in coefficients)
        {
            if (cancellationToken.IsCancellationRequested) return Refuse(StoichiometryStatus.Cancelled);
            if (coefficient.Sign <= 0) return Refuse(StoichiometryStatus.InvalidBalance);
        }

        var context = new StoichiometryArithmeticContext(maximumOperations, cancellationToken);
        try
        {
            var residuals = ComputeResiduals(equation, coefficients, context);
            context.CheckCancellation();
            return new StoichiometricConservationResult(StoichiometryStatus.Success, residuals);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return Refuse(StoichiometryStatus.Cancelled);
        }
        catch (ArithmeticException error) when (error.GetType() == typeof(ArithmeticException))
        {
            return Refuse(StoichiometryStatus.ResourceLimit);
        }
    }

    /// <summary>Finds the primitive strictly positive balance only for an exact nullity-one
    /// homogeneous signed component/charge matrix. Higher nullity is conservatively refused,
    /// without a feasibility search. All arithmetic and final residual verification share one budget.</summary>
    public static StoichiometricBalance Balance(ChemicalEquation? equation,
        int maximumOperations = StoichiometryArithmeticContext.MaximumOperations,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
        if (equation is null || maximumOperations is < 1 or > StoichiometryArithmeticContext.MaximumOperations)
            return new(StoichiometryStatus.InvalidDeclaration);

        var context = new StoichiometryArithmeticContext(maximumOperations, cancellationToken);
        try
        {
            return BalanceCore(equation, context);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return new(StoichiometryStatus.Cancelled);
        }
        catch (ArithmeticException error) when (error.GetType() == typeof(ArithmeticException))
        {
            return new(StoichiometryStatus.ResourceLimit);
        }
    }

    private static StoichiometricBalance BalanceCore(ChemicalEquation equation,
        StoichiometryArithmeticContext context)
    {
        context.CheckCancellation();
        // ChemicalEquation is already admitted: at most 17 rows x 16 columns.
        int rowCount = equation.ComponentIds.Length + 1;
        int columnCount = equation.Species.Length;
        var matrix = new ExactRational[rowCount, columnCount];
        for (int row = 0; row < rowCount; row++)
        {
            context.CheckCancellation();
            for (int column = 0; column < columnCount; column++)
                matrix[row, column] = new ExactRational(SignedCount(equation, row, column, context), BigInteger.One);
        }

        // Deterministic Gauss-Jordan elimination: leftmost available column, first nonzero remaining row.
        // Earlier pivot columns remain reduced; zero factors are skipped, not rounded.
        var pivotColumns = new int[columnCount];
        var isPivot = new bool[columnCount];
        int rank = 0;
        for (int column = 0; column < columnCount && rank < rowCount; column++)
        {
            context.CheckCancellation();
            int pivotRow = rank;
            while (pivotRow < rowCount && matrix[pivotRow, column].Numerator.IsZero)
                pivotRow++;
            if (pivotRow == rowCount) continue;
            if (pivotRow != rank)
            {
                for (int k = 0; k < columnCount; k++)
                    (matrix[rank, k], matrix[pivotRow, k]) = (matrix[pivotRow, k], matrix[rank, k]);
            }
            var pivot = matrix[rank, column];
            for (int k = column; k < columnCount; k++)
                matrix[rank, k] = context.DivideRational(matrix[rank, k], pivot);

            for (int row = 0; row < rowCount; row++)
            {
                context.CheckCancellation();
                if (row == rank) continue;
                var factor = matrix[row, column];
                if (factor.Numerator.IsZero) continue;
                for (int k = column; k < columnCount; k++)
                    matrix[row, k] = context.SubtractRational(matrix[row, k],
                        context.MultiplyRational(factor, matrix[rank, k]));
            }
            pivotColumns[rank] = column;
            isPivot[column] = true;
            rank++;
        }

        context.CheckCancellation();
        int nullity = columnCount - rank;
        if (nullity == 0) return new(StoichiometryStatus.NoNonzeroBalance);
        if (nullity != 1) return new(StoichiometryStatus.Underdetermined);

        // Fix the sole free coordinate at +1, which selects the only possible positive orientation.
        int free = Array.IndexOf(isPivot, false);
        if (free < 0) throw new InvalidOperationException("Nullity-one reduction requires exactly one free column.");
        var vector = new ExactRational[columnCount];
        vector[free] = ExactRational.One;
        for (int row = 0; row < rank; row++)
            vector[pivotColumns[row]] = context.MultiplyRational(matrix[row, free], new ExactRational(-1, 1));
        context.CheckCancellation();
        if (vector.Any(value => value.Numerator.Sign <= 0))
            return new(StoichiometryStatus.NoStrictlyPositiveBalance);

        // Clear reduced positive denominators by LCM with division before multiplication.
        var lcm = BigInteger.One;
        foreach (var coordinate in vector)
        {
            var divisor = context.GreatestCommonDivisor(lcm, coordinate.Denominator);
            lcm = context.MultiplyInteger(context.DivideExactInteger(lcm, divisor), coordinate.Denominator);
        }

        var integral = new BigInteger[columnCount];
        var gcd = BigInteger.Zero;
        for (int column = 0; column < columnCount; column++)
        {
            integral[column] = context.MultiplyInteger(vector[column].Numerator,
                context.DivideExactInteger(lcm, vector[column].Denominator));
            gcd = context.GreatestCommonDivisor(gcd, integral[column]);
        }
        var primitive = ImmutableArray.CreateBuilder<BigInteger>(columnCount);
        foreach (var coefficient in integral)
            primitive.Add(context.DivideExactInteger(coefficient, gcd));
        var result = primitive.MoveToImmutable();

        // Verify against the original admitted rows, not against the reduced matrix.
        // Reuse the conservation kernel and the same operation/cancellation budget.
        var residuals = ComputeResiduals(equation, result, context);
        if (residuals.Any(value => !value.IsZero))
            throw new InvalidOperationException("Internally generated primitive balance failed exact conservation.");
        context.CheckCancellation();
        return new StoichiometricBalance(StoichiometryStatus.Success, result, rank);
    }

    /// <summary>Calculates the exact limiting extent for a supplied positive primitive
    /// conserved balance and exactly one nonnegative amount for every left species.
    /// The caller must explicitly declare complete conversion. All balance verification,
    /// rational ordering and amount calculations share one checked budget. No balance
    /// is selected by this method and no physical outcome is predicted.</summary>
    public static LimitingReagentResult CalculateLimitingExtent(ChemicalEquation? equation,
        ImmutableArray<BigInteger> coefficients, ImmutableArray<StoichiometricAmount> availableAmounts,
        bool completeConversion, int maximumOperations = StoichiometryArithmeticContext.MaximumOperations,
        CancellationToken cancellationToken = default)
    {
        if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
        if (equation is null || coefficients.IsDefault || availableAmounts.IsDefault ||
            maximumOperations is < 1 or > StoichiometryArithmeticContext.MaximumOperations)
            return new(StoichiometryStatus.InvalidDeclaration);
        if (coefficients.Length > ChemicalEquation.MaximumSpecies || availableAmounts.Length > ChemicalEquation.MaximumSpecies)
            return new(StoichiometryStatus.ResourceLimit);
        if (coefficients.Length != equation.Species.Length)
            return new(StoichiometryStatus.InvalidDeclaration);

        // Equation admission guarantees nonnull unique identities and both sides.
        // Match available amounts by ordinal identity, independently of their supplied array order.
        var leftIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var species in equation.Species)
        {
            if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
            if (species.Side == StoichiometricSide.Left) leftIds.Add(species.Provenance!.EntityId);
        }
        if (availableAmounts.Length != leftIds.Count) return new(StoichiometryStatus.InvalidAmount);
        var amounts = new Dictionary<string, AmountOfSubstance>(leftIds.Count, StringComparer.Ordinal);
        foreach (var item in availableAmounts)
        {
            if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
            if (item is null || item.EntityId is not { } id || !leftIds.Contains(id) ||
                !amounts.TryAdd(id, item.Amount))
                return new(StoichiometryStatus.InvalidAmount);
        }

        // Check all declared numeric operands before coefficient/model shortcuts.
        foreach (var coefficient in coefficients)
        {
            if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
            if (!StoichiometryArithmeticContext.IsWithin(coefficient))
                return new(StoichiometryStatus.ResourceLimit);
        }
        foreach (var amount in amounts.Values)
        {
            if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
            if (!StoichiometryArithmeticContext.IsWithin(amount.BaseValue))
                return new(StoichiometryStatus.ResourceLimit);
        }
        foreach (var coefficient in coefficients)
        {
            if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
            if (coefficient.Sign <= 0) return new(StoichiometryStatus.InvalidBalance);
        }
        if (cancellationToken.IsCancellationRequested) return new(StoichiometryStatus.Cancelled);
        if (!completeConversion) return new(StoichiometryStatus.UnsupportedModel);

        var context = new StoichiometryArithmeticContext(maximumOperations, cancellationToken);
        try
        {
            // Validate the supplied vector against this exact equation. A conserved but
            // scaled vector is not a canonical extent coordinate. No nullspace search here.
            var gcd = BigInteger.Zero;
            foreach (var coefficient in coefficients)
                gcd = context.GreatestCommonDivisor(gcd, coefficient);
            if (!gcd.IsOne) return new(StoichiometryStatus.InvalidBalance);
            var residuals = ComputeResiduals(equation, coefficients, context);
            if (residuals.Any(value => !value.IsZero)) return new(StoichiometryStatus.InvalidBalance);

            ExactRational? extent = null;
            var limiting = ImmutableArray.CreateBuilder<string>(leftIds.Count);
            for (int column = 0; column < equation.Species.Length; column++)
            {
                context.CheckCancellation();
                var species = equation.Species[column];
                if (species.Side != StoichiometricSide.Left) continue;
                var id = species.Provenance!.EntityId;
                var ratio = context.DivideRational(amounts[id].BaseValue,
                    new ExactRational(coefficients[column], BigInteger.One));
                int comparison = extent is { } previous ? context.CompareRational(ratio, previous) : -1;
                if (comparison < 0)
                {
                    extent = ratio;
                    limiting.Clear();
                    limiting.Add(id);
                }
                else if (comparison == 0)
                    limiting.Add(id);
            }

            var finalExtent = extent ?? throw new InvalidOperationException("Admitted equation requires a left species.");
            var remaining = ImmutableArray.CreateBuilder<StoichiometricAmount>(leftIds.Count);
            var produced = ImmutableArray.CreateBuilder<StoichiometricAmount>(equation.Species.Length - leftIds.Count);
            for (int column = 0; column < equation.Species.Length; column++)
            {
                context.CheckCancellation();
                var species = equation.Species[column];
                var id = species.Provenance!.EntityId;
                var delta = context.MultiplyRational(finalExtent,
                    new ExactRational(coefficients[column], BigInteger.One));
                if (species.Side == StoichiometricSide.Left)
                {
                    var remainder = context.SubtractRational(amounts[id].BaseValue, delta);
                    if (remainder.Numerator.Sign < 0)
                        throw new InvalidOperationException("Internal extent invariant produced a negative remainder.");
                    remaining.Add(new StoichiometricAmount(id, new AmountOfSubstance(remainder)));
                }
                else
                    produced.Add(new StoichiometricAmount(id, new AmountOfSubstance(delta)));
            }

            context.CheckCancellation();
            return new LimitingReagentResult(StoichiometryStatus.Success, finalExtent,
                limiting.ToImmutable(), remaining.MoveToImmutable(), produced.MoveToImmutable());
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return new(StoichiometryStatus.Cancelled);
        }
        catch (ArithmeticException error) when (error.GetType() == typeof(ArithmeticException))
        {
            return new(StoichiometryStatus.ResourceLimit);
        }
    }

    private static BigInteger SignedCount(ChemicalEquation equation, int row, int column,
        StoichiometryArithmeticContext context)
    {
        var species = equation.Species[column];
        var count = row == equation.ComponentIds.Length
            ? species.Charge.GetValueOrDefault() : species.ComponentCounts[row];
        return species.Side == StoichiometricSide.Left ? context.NegateInteger(count) : count;
    }

    private static ImmutableArray<BigInteger> ComputeResiduals(ChemicalEquation equation,
        ImmutableArray<BigInteger> coefficients, StoichiometryArithmeticContext context)
    {
        var rowCount = equation.ComponentIds.Length + 1;
        var residuals = ImmutableArray.CreateBuilder<BigInteger>(rowCount);
        for (int row = 0; row < rowCount; row++)
        {
            context.CheckCancellation();
            var residual = BigInteger.Zero;
            for (int column = 0; column < equation.Species.Length; column++)
            {
                var count = SignedCount(equation, row, column, context);
                var term = context.MultiplyInteger(count, coefficients[column]);
                residual = context.AddInteger(residual, term);
            }
            residuals.Add(residual);
        }
        context.CheckCancellation();
        return residuals.MoveToImmutable();
    }

    private static StoichiometricConservationResult Refuse(StoichiometryStatus status) => new(status);
}
