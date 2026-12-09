using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded approximate pH from explicitly supplied hydrogen-ion activity or an explicitly
/// declared ideal dilute aqueous concentration proxy. No inferred activity coefficients, neutrality,
/// temperature, chemical identity lookup, inverse pH or universal physical pH bounds.</summary>
public static class FinitePh64
{
    public const string ActivityRuleId = "dw-math-finite-ph-activity-1";
    public const string ActivityModelId = "supplied-hydrogen-ion-activity";
    public const string IdealConcentrationRuleId = "dw-math-finite-ph-ideal-concentration-1";
    public const string IdealConcentrationModelId = "ideal-dilute-aqueous-concentration-proxy";

    private const int ExactBits = 4096;
    private const int ConversionBits = 53;
    private static readonly ExactRational MinimumRatio = new(1, 100000000000000L);
    private static readonly ExactRational MaximumActivity = new(10, 1);
    private static readonly ExactRational MaximumIdealRatio = new(1, 100);
    private static readonly ExactRational RequiredReference = new(1000, 1);

    /// <summary>Evaluate -log10(a) for a positive supplied dimensionless hydrogen-ion activity.</summary>
    public static FinitePhResult64 FromActivity(HydrogenIonActivity activity,
        ChemicalDataProvenance provenance, string activityConventionId,
        CancellationToken cancellationToken = default) =>
        Run(ActivityRuleId, ActivityModelId, activity.BaseValue, null, provenance,
            activityConventionId, true, cancellationToken);

    /// <summary>Evaluate -log10(c/c_ref) only under a caller-declared ideal dilute aqueous
    /// concentration approximation with the explicitly supplied exact conventional reference.
    /// The proxy is not asserted equivalent to thermodynamic molality-based activity.</summary>
    public static FinitePhResult64 FromIdealDiluteConcentration(AmountConcentration hydrogenIonConcentration,
        AmountConcentration referenceConcentration, ChemicalDataProvenance provenance,
        string activityConventionId, bool idealDiluteAqueous,
        CancellationToken cancellationToken = default) =>
        Run(IdealConcentrationRuleId, IdealConcentrationModelId, hydrogenIonConcentration.BaseValue,
            referenceConcentration, provenance, activityConventionId, idealDiluteAqueous, cancellationToken);

    private static FinitePhResult64 Run(string ruleId, string modelId, ExactRational input,
        AmountConcentration? reference, ChemicalDataProvenance? provenance, string activityConventionId,
        bool idealDiluteAqueous, CancellationToken token)
    {
        // Bounded metadata admission retains valid caller declarations even for a cancelled call.
        string? admittedConvention = null;
        try
        {
            QuantityWithStandardUncertainty.RequireStableToken(activityConventionId, nameof(activityConventionId));
            admittedConvention = activityConventionId;
        }
        catch (ArgumentException)
        {
            // Invalid convention is not echoed; cancellation still has precedence.
        }

        FinitePhResult64 Refuse(FinitePhStatus64 status) =>
            new(token.IsCancellationRequested ? FinitePhStatus64.Cancelled : status,
                ruleId, modelId, provenance, admittedConvention, reference);

        try
        {
            token.ThrowIfCancellationRequested();
            Require(provenance is not null && admittedConvention is not null && input.Numerator.Sign > 0,
                FinitePhStatus64.InvalidInput);
            if (reference is { } supplied)
                Require(idealDiluteAqueous && supplied.BaseValue == RequiredReference,
                    FinitePhStatus64.InvalidInput);

            Require(WithinBits(input, ExactBits) &&
                (reference is not { } exactReference || WithinBits(exactReference.BaseValue, ExactBits)),
                FinitePhStatus64.ResourceLimit);
            Require(WithinBits(input, ConversionBits) &&
                (reference is not { } finiteReference || WithinBits(finiteReference.BaseValue, ConversionBits)),
                FinitePhStatus64.ConversionRefused);

            token.ThrowIfCancellationRequested();
            var ratio = reference is { } declaredReference
                ? ExactPhysicalLawArithmetic.Divide(input, declaredReference.BaseValue)
                : input;
            var maximum = reference.HasValue ? MaximumIdealRatio : MaximumActivity;
            Require(ratio >= MinimumRatio && ratio <= maximum, FinitePhStatus64.OutsideQualifiedRange);
            Require(WithinBits(ratio, ConversionBits), FinitePhStatus64.ConversionRefused);

            // The admitted integer casts are exact; their division and the logarithm are approximate.
            var converted = (double)ratio.Numerator / (double)ratio.Denominator;
            Require(double.IsFinite(converted) && converted > 0d, FinitePhStatus64.ConversionRefused);
            var ph = -Log(converted, token) / Log(10d, token);
            Require(double.IsFinite(ph), FinitePhStatus64.NonFiniteResult);
            token.ThrowIfCancellationRequested();
            return new(FinitePhStatus64.Success, ruleId, modelId, provenance, admittedConvention, reference, ph);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return Refuse(FinitePhStatus64.Cancelled);
        }
        catch (RefusalException refusal)
        {
            return Refuse(refusal.Status);
        }
        catch (ArithmeticException)
        {
            return Refuse(FinitePhStatus64.ResourceLimit);
        }
    }

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;

    private static double Log(double argument, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm,
            argument, cancellationToken: token);
        token.ThrowIfCancellationRequested();
        if (!result.Succeeded)
        {
            var status = result.Status switch
            {
                SpecialFunctionStatus64.Cancelled => FinitePhStatus64.Cancelled,
                SpecialFunctionStatus64.OutsideQualifiedRange => FinitePhStatus64.OutsideQualifiedRange,
                SpecialFunctionStatus64.NonFiniteResult => FinitePhStatus64.NonFiniteResult,
                _ => FinitePhStatus64.BackendRefused
            };
            throw new RefusalException(status);
        }
        return result.Value!.Value;
    }

    private static void Require(bool condition, FinitePhStatus64 status)
    {
        if (!condition)
            throw new RefusalException(status);
    }

    private sealed class RefusalException(FinitePhStatus64 status) : Exception
    {
        internal FinitePhStatus64 Status { get; } = status;
    }
}
