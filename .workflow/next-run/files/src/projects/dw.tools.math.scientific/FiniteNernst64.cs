using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded approximate Nernst potential under a caller-declared equilibrium model,
/// supplied oriented reference potential and dimensionless reaction quotient.
/// No inferred reaction, activity, standard potential, physical feasibility or guaranteed error bound.</summary>
public static class FiniteNernst64
{
    public const string RuleId = "dw-math-finite-nernst-1";
    public const string ModelId = "supplied-dimensionless-equilibrium-quotient";

    private const int ExactBits = 4096;
    private const int ConversionBits = 53;
    private static readonly ExactRational MinimumQuotient = new(1, 100000000000000L);
    private static readonly ExactRational MaximumQuotient = new(10, 1);

    /// <summary>Evaluate E = E0 - (R*T/(z*F))*ln(Q) with explicitly supplied declarations.</summary>
    public static FiniteNernstResult64 Evaluate(AbsoluteTemperature temperature,
        ElectronStoichiometry electronStoichiometry, ReactionQuotient quotient, Voltage referencePotential,
        ChemicalDataProvenance? referenceProvenance, ChemicalDataProvenance? quotientProvenance,
        string? conventionId, bool equilibriumModel, CancellationToken cancellationToken = default)
    {
        // Retain only admitted bounded metadata, even on cancellation; cancellation has status precedence.
        string? admittedConvention = null;
        if (conventionId is not null)
        {
            try
            {
                QuantityWithStandardUncertainty.RequireStableToken(conventionId, nameof(conventionId));
                admittedConvention = conventionId;
            }
            catch (ArgumentException)
            {
                // Invalid caller tokens are not echoed.
            }
        }

        FiniteNernstResult64 Finish(FiniteNernstStatus64 status, double? potential = null) =>
            new(cancellationToken.IsCancellationRequested ? FiniteNernstStatus64.Cancelled : status,
                referenceProvenance, quotientProvenance, admittedConvention, equilibriumModel, potential);

        if (cancellationToken.IsCancellationRequested)
            return Finish(FiniteNernstStatus64.Cancelled);
        if (referenceProvenance is null || quotientProvenance is null || admittedConvention is null ||
            !string.Equals(referenceProvenance.EntityId, quotientProvenance.EntityId, StringComparison.Ordinal))
            return Finish(FiniteNernstStatus64.InvalidDeclaration);

        var t = temperature.BaseValue;
        var count = electronStoichiometry.Count;
        var q = quotient.BaseValue;
        var e0 = referencePotential.BaseValue;
        if (!WithinBits(t, ExactBits) || BigInteger.Abs(count).GetBitLength() > ExactBits ||
            !WithinBits(q, ExactBits) || !WithinBits(e0, ExactBits))
            return Finish(FiniteNernstStatus64.ResourceLimit);
        if (t.Numerator.Sign <= 0 || count.Sign <= 0 || q.Numerator.Sign <= 0)
            return Finish(FiniteNernstStatus64.InvalidInput);
        if (!equilibriumModel)
            return Finish(FiniteNernstStatus64.UnsupportedModel);
        if (!WithinBits(t, ConversionBits) || count.GetBitLength() > ConversionBits ||
            !WithinBits(q, ConversionBits) || !WithinBits(e0, ConversionBits))
            return Finish(FiniteNernstStatus64.ConversionRefused);

        // These comparisons are on already bounded exact rational operands.
        if (q < MinimumQuotient || q > MaximumQuotient)
            return Finish(FiniteNernstStatus64.OutsideQualifiedRange);

        if (cancellationToken.IsCancellationRequested)
            return Finish(FiniteNernstStatus64.Cancelled);

        ExactRational prefactor;
        try
        {
            var r = PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement.Value.Value;
            var f = PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value.Value;
            var rt = ExactPhysicalLawArithmetic.Multiply(r, t);
            var zf = ExactPhysicalLawArithmetic.Multiply(new ExactRational(count, BigInteger.One), f);
            prefactor = ExactPhysicalLawArithmetic.Divide(rt, zf);
        }
        catch (ArithmeticException)
        {
            return Finish(FiniteNernstStatus64.ResourceLimit);
        }

        // Primitive and independently reduced derived components must meet the 53-bit policy.
        // Do not skip conversion or derived admission when Q = 1.
        if (!TryConvert(prefactor, out var coefficient) || coefficient <= 0d ||
            !TryConvert(q, out var ratio) || ratio <= 0d ||
            !TryConvert(e0, out var reference))
            return Finish(FiniteNernstStatus64.ConversionRefused);

        if (cancellationToken.IsCancellationRequested)
            return Finish(FiniteNernstStatus64.Cancelled);

        var logarithm = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm,
            ratio, cancellationToken: cancellationToken);
        if (cancellationToken.IsCancellationRequested)
            return Finish(FiniteNernstStatus64.Cancelled);
        if (!logarithm.Succeeded)
        {
            var status = logarithm.Status switch
            {
                SpecialFunctionStatus64.Cancelled => FiniteNernstStatus64.Cancelled,
                SpecialFunctionStatus64.OutsideQualifiedRange => FiniteNernstStatus64.OutsideQualifiedRange,
                SpecialFunctionStatus64.NonFiniteResult => FiniteNernstStatus64.NonFiniteResult,
                _ => FiniteNernstStatus64.BackendRefused
            };
            return Finish(status);
        }

        var correction = coefficient * logarithm.Value!.Value;
        var potential = reference - correction;
        if (!double.IsFinite(correction) || !double.IsFinite(potential))
            return Finish(FiniteNernstStatus64.NonFiniteResult);

        return Finish(FiniteNernstStatus64.Success, potential);
    }

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;

    private static bool TryConvert(ExactRational value, out double converted)
    {
        converted = 0d;
        if (!WithinBits(value, ConversionBits))
            return false;
        // The integer casts are exact; their division is approximate.
        converted = (double)value.Numerator / (double)value.Denominator;
        return double.IsFinite(converted) && (value.Numerator.IsZero || converted != 0d);
    }
}
