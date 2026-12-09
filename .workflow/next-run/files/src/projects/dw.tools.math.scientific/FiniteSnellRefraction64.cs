using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>Bounded approximate forward Snell refraction for one planar interface,
/// positive real indices and incidence measured in radians from the normal.
/// No complex ray, clamp, dispersion model or certified error bound.</summary>
public static class FiniteSnellRefraction64
{
    public const string RuleId = "dw-math-finite-snell-forward-1";
    public const string InverseProviderIdentity = "dw-math-managed-bcl-asin-real-1";
    internal const double CriticalGuard = 1e-10d;

    private const int ExactBits = 4096;
    private const int ConversionBits = 53;
    private static readonly ExactRational MinimumIndex = new(1, 16);
    private static readonly ExactRational MaximumIndex = new(16, 1);
    private static readonly ExactRational MaximumIncident = new(3, 2);
    // Rational upper witness strictly above pi/2; not an admitted critical angle.
    private static readonly ExactRational DefinitelyBeyondForward = new(1570796326794897L, 1000000000000000L);

    /// <summary>Evaluate the principal transmitted angle under the fixed bounded forward rule.</summary>
    public static FiniteSnellResult64 Transmit(RefractiveIndex incidentIndex, RefractiveIndex transmittedIndex,
        PlaneAngle incidentAngle, CancellationToken cancellationToken = default)
    {
        FiniteSnellResult64 Refuse(FiniteSnellStatus64 status) =>
            new(cancellationToken.IsCancellationRequested ? FiniteSnellStatus64.Cancelled : status);

        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteSnellStatus64.Cancelled);
        var n1 = incidentIndex.BaseValue;
        var n2 = transmittedIndex.BaseValue;
        var theta = incidentAngle.BaseValue;
        if (n1.Numerator.Sign <= 0 || n2.Numerator.Sign <= 0 || theta.Numerator.Sign < 0)
            return Refuse(FiniteSnellStatus64.InvalidInput);
        if (!WithinBits(n1, ExactBits) || !WithinBits(n2, ExactBits) || !WithinBits(theta, ExactBits))
            return Refuse(FiniteSnellStatus64.ResourceLimit);

        // Domain comparisons follow exact resource admission, before binary64 conversion.
        if (theta >= DefinitelyBeyondForward)
            return Refuse(FiniteSnellStatus64.InvalidInput);
        if (n1 < MinimumIndex || n1 > MaximumIndex || n2 < MinimumIndex || n2 > MaximumIndex ||
            theta > MaximumIncident)
            return Refuse(FiniteSnellStatus64.OutsideQualifiedRange);
        if (!WithinBits(n1, ConversionBits) || !WithinBits(n2, ConversionBits) ||
            !WithinBits(theta, ConversionBits))
            return Refuse(FiniteSnellStatus64.ConversionRefused);

        ExactRational ratio;
        try
        {
            // Derive the exact index ratio first, rather than dividing rounded indices.
            ratio = ExactPhysicalLawArithmetic.Divide(n1, n2);
        }
        catch (ArithmeticException)
        {
            return Refuse(FiniteSnellStatus64.ResourceLimit);
        }

        if (!TryConvertRestricted(ratio, out var ratio64) || !TryConvertRestricted(theta, out var theta64))
            return Refuse(FiniteSnellStatus64.ConversionRefused);
        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteSnellStatus64.Cancelled);

        var sineResult = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, theta64,
            cancellationToken: cancellationToken);
        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteSnellStatus64.Cancelled);
        if (!sineResult.Succeeded)
        {
            var status = sineResult.Status switch
            {
                SpecialFunctionStatus64.Cancelled => FiniteSnellStatus64.Cancelled,
                SpecialFunctionStatus64.OutsideQualifiedRange => FiniteSnellStatus64.OutsideQualifiedRange,
                SpecialFunctionStatus64.NonFiniteResult => FiniteSnellStatus64.NonFiniteResult,
                _ => FiniteSnellStatus64.BackendRefused
            };
            return Refuse(status);
        }

        var incidentSine = sineResult.Value!.Value;
        var transmittedSine = ratio64 * incidentSine;
        if (!double.IsFinite(transmittedSine) || transmittedSine < 0d || incidentSine < 0d)
            return Refuse(FiniteSnellStatus64.NonFiniteResult);
        if (!theta.Numerator.IsZero && (incidentSine == 0d || transmittedSine == 0d))
            return Refuse(FiniteSnellStatus64.ConversionRefused);

        // Classifications of computed binary64 values, not certified interval bounds.
        if (transmittedSine > 1d + CriticalGuard)
            return Refuse(FiniteSnellStatus64.TotalInternalReflection);
        if (transmittedSine >= 1d - CriticalGuard)
            return Refuse(FiniteSnellStatus64.NearCritical);
        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteSnellStatus64.Cancelled);

        // Separately named, narrowly admitted real principal inverse. The existing sine provider
        // does not expose an arcsine operation; its contract remains unchanged.
        var transmittedRadians = global::System.Math.Asin(transmittedSine);
        if (!double.IsFinite(transmittedRadians) || transmittedRadians < 0d ||
            transmittedRadians > global::System.Math.PI / 2d)
            return Refuse(FiniteSnellStatus64.NonFiniteResult);
        if (transmittedSine != 0d && transmittedRadians == 0d)
            return Refuse(FiniteSnellStatus64.ConversionRefused);
        if (cancellationToken.IsCancellationRequested)
            return Refuse(FiniteSnellStatus64.Cancelled);

        return new(FiniteSnellStatus64.Success, transmittedSine, transmittedRadians);
    }

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;

    private static bool TryConvertRestricted(ExactRational value, out double converted)
    {
        converted = 0d;
        if (!WithinBits(value, ConversionBits))
            return false;
        // Exact integer casts in the admitted 53-bit subset; the division may round.
        converted = (double)value.Numerator / (double)value.Denominator;
        return double.IsFinite(converted) && (value.Numerator.IsZero || converted != 0d);
    }
}
