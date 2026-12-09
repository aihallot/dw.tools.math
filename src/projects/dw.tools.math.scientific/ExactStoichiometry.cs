using System.Collections.Immutable;
using System.Numerics;

namespace Dw.Tools.Math.Scientific;

/// <summary>Named bounded exact stoichiometry observations on admitted caller declarations.
/// Does not select a reaction, infer properties, solve a balance or predict extent.</summary>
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
        var rowCount = equation.ComponentIds.Length + 1;
        var residuals = ImmutableArray.CreateBuilder<BigInteger>(rowCount);
        try
        {
            for (int row = 0; row < rowCount; row++)
            {
                context.CheckCancellation();
                var residual = BigInteger.Zero;
                for (int column = 0; column < equation.Species.Length; column++)
                {
                    var species = equation.Species[column];
                    var count = row == equation.ComponentIds.Length
                        ? species.Charge.GetValueOrDefault() : species.ComponentCounts[row];
                    if (species.Side == StoichiometricSide.Left) count = context.NegateInteger(count);
                    var term = context.MultiplyInteger(count, coefficients[column]);
                    residual = context.AddInteger(residual, term);
                }
                residuals.Add(residual);
            }
            context.CheckCancellation();
            return new StoichiometricConservationResult(StoichiometryStatus.Success, residuals.MoveToImmutable());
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

    private static StoichiometricConservationResult Refuse(StoichiometryStatus status) => new(status);
}
