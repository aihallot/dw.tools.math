using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded approximate sound intensity level with an explicitly supplied positive exact
/// reference and caller identity. No sound pressure, amplitude, weighting or exact logarithmic quantity.</summary>
public static class FiniteSoundIntensityLevel64
{
    public const string ForwardRuleId = "dw-math-finite-sound-intensity-level-forward-1";
    public const string InverseRuleId = "dw-math-finite-sound-intensity-level-inverse-1";

    private const int ExactBits = 4096;
    private const int ConversionBits = 53;
    private const int MaximumDecade = 12;
    private static readonly ExactRational MinimumRatio = new(1, 1000000000000L);
    private static readonly ExactRational MaximumRatio = new(1000000000000L, 1);
    private static readonly ExactRational Ten = new(10, 1);

    /// <summary>Calculate 10*log10(I/Iref) for positive exact intensity and reference.</summary>
    public static FiniteSoundIntensityLevelResult64 FromIntensity(AcousticIntensity intensity,
        AcousticIntensity referenceIntensity, string referenceId, CancellationToken cancellationToken = default) =>
        Run(ForwardRuleId, referenceIntensity, referenceId, cancellationToken, () =>
        {
            var input = intensity.BaseValue;
            var reference = referenceIntensity.BaseValue;
            Require(input.Numerator.Sign > 0 && reference.Numerator.Sign > 0,
                FiniteSoundIntensityLevelStatus64.InvalidInput);
            Require(WithinBits(input, ExactBits) && WithinBits(reference, ExactBits),
                FiniteSoundIntensityLevelStatus64.ResourceLimit);
            var input64 = ConvertPositive(input);
            _ = ConvertPositive(reference);
            cancellationToken.ThrowIfCancellationRequested();

            var ratio = ExactPhysicalLawArithmetic.Divide(input, reference);
            Require(ratio >= MinimumRatio && ratio <= MaximumRatio,
                FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);

            // The raw ratio is exact. Only the normalized mantissa must satisfy the narrow
            // conversion profile, independently of the already admitted primitives.
            var mantissa = ratio;
            int decade = 0;
            while (mantissa < ExactRational.One)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Require(decade > -MaximumDecade, FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);
                mantissa = ExactPhysicalLawArithmetic.Multiply(mantissa, Ten);
                decade--;
            }
            while (mantissa >= Ten)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Require(decade < MaximumDecade, FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);
                mantissa = ExactPhysicalLawArithmetic.Divide(mantissa, Ten);
                decade++;
            }

            var mantissa64 = ConvertPositive(mantissa);
            cancellationToken.ThrowIfCancellationRequested();
            var db = mantissa == ExactRational.One ? 10d * decade :
                10d * (decade + Evaluate(SpecialFunctionKind64.NaturalLogarithm, mantissa64, cancellationToken) /
                    Evaluate(SpecialFunctionKind64.NaturalLogarithm, 10d, cancellationToken));
            var reconstructed = DecadeScale(decade) * mantissa64;
            return (db, reconstructed, input64);
        });

    /// <summary>Reconstruct approximate intensity for a finite received binary64 level in dB.</summary>
    public static FiniteSoundIntensityLevelResult64 FromDecibels(double decibels,
        AcousticIntensity referenceIntensity, string referenceId, CancellationToken cancellationToken = default) =>
        Run(InverseRuleId, referenceIntensity, referenceId, cancellationToken, () =>
        {
            var reference = referenceIntensity.BaseValue;
            Require(double.IsFinite(decibels) && reference.Numerator.Sign > 0,
                FiniteSoundIntensityLevelStatus64.InvalidInput);
            Require(WithinBits(reference, ExactBits), FiniteSoundIntensityLevelStatus64.ResourceLimit);
            var reference64 = ConvertPositive(reference);
            Require(decibels >= -120d && decibels <= 120d,
                FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);

            cancellationToken.ThrowIfCancellationRequested();
            // The integer cast truncates toward zero after the finite level range check.
            var decade = (int)(decibels / 10d);
            var remainder = decibels - 10d * decade;
            Require(double.IsFinite(remainder), FiniteSoundIntensityLevelStatus64.NonFiniteResult);
            Require(global::System.Math.Abs(remainder) <= 10d,
                FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);
            var factor = 1d;
            if (remainder != 0d)
            {
                var logTen = Evaluate(SpecialFunctionKind64.NaturalLogarithm, 10d, cancellationToken);
                var argument = remainder / 10d * logTen;
                Require(double.IsFinite(argument), FiniteSoundIntensityLevelStatus64.NonFiniteResult);
                Require(global::System.Math.Abs(argument) <= logTen,
                    FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);
                factor = Evaluate(SpecialFunctionKind64.Exponential, argument, cancellationToken);
            }

            var ratio = DecadeScale(decade) * factor;
            return (decibels, ratio, reference64 * ratio);
        });

    private static FiniteSoundIntensityLevelResult64 Run(string ruleId, AcousticIntensity reference,
        string referenceId, CancellationToken token, Func<(double Db, double Ratio, double Intensity)> compute)
    {
        // Retain valid bounded reference identity even for a cancelled call; invalid text is never echoed.
        string? admittedId = null;
        try
        {
            QuantityWithStandardUncertainty.RequireStableToken(referenceId, nameof(referenceId));
            admittedId = referenceId;
        }
        catch (ArgumentException)
        {
            // Metadata validation is bounded and does not change cancellation precedence.
        }

        FiniteSoundIntensityLevelResult64 Refuse(FiniteSoundIntensityLevelStatus64 status) =>
            new(token.IsCancellationRequested ? FiniteSoundIntensityLevelStatus64.Cancelled : status,
                ruleId, reference, admittedId);

        try
        {
            token.ThrowIfCancellationRequested();
            Require(admittedId is not null, FiniteSoundIntensityLevelStatus64.InvalidInput);
            var (db, ratio, intensity) = compute();
            Require(double.IsFinite(db) && double.IsFinite(ratio) && double.IsFinite(intensity),
                FiniteSoundIntensityLevelStatus64.NonFiniteResult);
            Require(ratio > 0d && intensity > 0d, FiniteSoundIntensityLevelStatus64.ConversionRefused);
            Require(db >= -120d && db <= 120d && ratio >= 1e-12d && ratio <= 1e12d,
                FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);
            token.ThrowIfCancellationRequested();
            return new(FiniteSoundIntensityLevelStatus64.Success, ruleId, reference, admittedId, db, ratio, intensity);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return Refuse(FiniteSoundIntensityLevelStatus64.Cancelled);
        }
        catch (RefusalException refusal)
        {
            return Refuse(refusal.Status);
        }
        catch (ArithmeticException)
        {
            return Refuse(FiniteSoundIntensityLevelStatus64.ResourceLimit);
        }
    }

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;

    private static double ConvertPositive(ExactRational value)
    {
        Require(WithinBits(value, ConversionBits), FiniteSoundIntensityLevelStatus64.ConversionRefused);
        // Both admitted integer casts are exact; their division is explicitly approximate.
        var converted = (double)value.Numerator / (double)value.Denominator;
        Require(double.IsFinite(converted) && converted > 0d, FiniteSoundIntensityLevelStatus64.ConversionRefused);
        return converted;
    }

    private static double DecadeScale(int decade)
    {
        Require(decade is >= -MaximumDecade and <= MaximumDecade,
            FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange);
        long power = 1L;
        for (int i = 0; i < global::System.Math.Abs(decade); i++)
            power = checked(power * 10L);
        return decade < 0 ? 1d / power : (double)power;
    }

    private static double Evaluate(SpecialFunctionKind64 kind, double argument, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var result = BoundedSpecialFunctions64.EvaluateReal(kind, argument, cancellationToken: token);
        token.ThrowIfCancellationRequested();
        if (!result.Succeeded)
        {
            var status = result.Status switch
            {
                SpecialFunctionStatus64.Cancelled => FiniteSoundIntensityLevelStatus64.Cancelled,
                SpecialFunctionStatus64.OutsideQualifiedRange => FiniteSoundIntensityLevelStatus64.OutsideQualifiedRange,
                SpecialFunctionStatus64.NonFiniteResult => FiniteSoundIntensityLevelStatus64.NonFiniteResult,
                _ => FiniteSoundIntensityLevelStatus64.BackendRefused
            };
            throw new RefusalException(status);
        }
        return result.Value!.Value;
    }

    private static void Require(bool condition, FiniteSoundIntensityLevelStatus64 status)
    {
        if (!condition)
            throw new RefusalException(status);
    }

    private sealed class RefusalException(FiniteSoundIntensityLevelStatus64 status) : Exception
    {
        internal FiniteSoundIntensityLevelStatus64 Status { get; } = status;
    }
}
