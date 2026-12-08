using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded approximate ideal series RC and free underdamped series RLC responses.
/// Exact typed model admission precedes restricted binary64 conversion and managed
/// transcendental evaluation. No general circuit solver, trajectory or error guarantee.
/// </summary>
public static class FiniteElectricalTransient64
{
    public const string RcRuleId = "dw-math-finite-series-rc-1";
    public const string FreeUnderdampedRlcRuleId = "dw-math-finite-free-underdamped-series-rlc-1";

    private const int ExactBits = 4096;
    private const int ConversionBits = 53;
    private const long PrimitiveLimit = 1_000_000L;
    private const long ConversionLimit = 1_000_000_000_000L;
    private const double ArgumentLimit = 20d;
    private const double IntermediateLimit = 1e18d;
    internal const double ResultLimit = 1e12d;

    private static readonly ExactRational MinimumDampedFrequencySquared = new(1, ConversionLimit);

    /// <summary>Approximate signed capacitor charge and current at one nonnegative elapsed time.</summary>
    public static FiniteElectricalResponse64 RcConstantSource(Resistance resistance,
        Capacitance capacitance, Voltage sourceVoltage, ElectricCharge initialCharge,
        Duration elapsedTime, CancellationToken cancellationToken = default) =>
        Run(RcRuleId, cancellationToken, () =>
        {
            Require(resistance.BaseValue.Numerator.Sign > 0 && capacitance.BaseValue.Numerator.Sign > 0,
                FiniteElectricalResponseStatus64.InvalidInput);
            ExactRational[] inputs = [resistance.BaseValue, capacitance.BaseValue,
                sourceVoltage.BaseValue, initialCharge.BaseValue, elapsedTime.BaseValue];
            AdmitExactOperands(inputs, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            var tau = ExactElectricalStorage.RcTimeConstant(resistance, capacitance).BaseValue;
            var finalCharge = ExactElectricalStorage.CapacitorCharge(capacitance, sourceVoltage).BaseValue;
            var delta = Subtract(finalCharge, initialCharge.BaseValue);
            var initialCurrent = ExactPhysicalLawArithmetic.Divide(delta, tau);
            var ratio = ExactPhysicalLawArithmetic.Divide(elapsedTime.BaseValue, tau);

            cancellationToken.ThrowIfCancellationRequested();
            AdmitPrimitives(inputs, cancellationToken);
            RequireRange(ratio, 20L);
            var q0 = ConvertRestricted(initialCharge.BaseValue);
            var qInf = ConvertRestricted(finalCharge);
            var difference = ConvertRestricted(delta);
            var i0 = ConvertRestricted(initialCurrent);
            var x = ConvertRestricted(ratio);
            CheckArgument(x);
            cancellationToken.ThrowIfCancellationRequested();

            if (elapsedTime.BaseValue.Numerator.IsZero)
                return (q0, i0);

            var decay = Evaluate(SpecialFunctionKind64.Exponential, -x, cancellationToken);
            var residual = Finite(difference * decay);
            var charge = Finite(qInf - residual);
            var current = Finite(i0 * decay);
            return (charge, current);
        });

    /// <summary>Approximate free underdamped series RLC state with independent signed initial values.</summary>
    public static FiniteElectricalResponse64 FreeUnderdampedRlc(Resistance resistance,
        Inductance inductance, Capacitance capacitance, ElectricCharge initialCharge,
        ElectricCurrent initialCurrent, Duration elapsedTime, CancellationToken cancellationToken = default) =>
        Run(FreeUnderdampedRlcRuleId, cancellationToken, () =>
        {
            Require(inductance.BaseValue.Numerator.Sign > 0 && capacitance.BaseValue.Numerator.Sign > 0,
                FiniteElectricalResponseStatus64.InvalidInput);
            ExactRational[] inputs = [resistance.BaseValue, inductance.BaseValue, capacitance.BaseValue,
                initialCharge.BaseValue, initialCurrent.BaseValue, elapsedTime.BaseValue];
            AdmitExactOperands(inputs, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();
            var twiceInductance = Multiply(new ExactRational(2, 1), inductance.BaseValue);
            var alpha = ExactPhysicalLawArithmetic.Divide(resistance.BaseValue, twiceInductance);
            var lc = Multiply(inductance.BaseValue, capacitance.BaseValue);
            var naturalSquared = ExactPhysicalLawArithmetic.Divide(ExactRational.One, lc);
            var delta = Subtract(naturalSquared, Multiply(alpha, alpha));
            var a = Multiply(alpha, elapsedTime.BaseValue);
            var phaseSquared = Multiply(delta, Multiply(elapsedTime.BaseValue, elapsedTime.BaseValue));
            var b = Add(initialCurrent.BaseValue, Multiply(alpha, initialCharge.BaseValue));

            cancellationToken.ThrowIfCancellationRequested();
            Require(delta.Numerator.Sign > 0, FiniteElectricalResponseStatus64.UnsupportedRegime);
            AdmitPrimitives(inputs, cancellationToken);
            Require(delta >= MinimumDampedFrequencySquared, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            RequireRange(delta, ConversionLimit);
            RequireRange(a, 20L);
            RequireRange(phaseSquared, 400L);

            var q0 = ConvertRestricted(initialCharge.BaseValue);
            var i0 = ConvertRestricted(initialCurrent.BaseValue);
            var damping = ConvertRestricted(alpha);
            var dampedSquared = ConvertRestricted(delta);
            var decayArgument = ConvertRestricted(a);
            var numerator = ConvertRestricted(b);
            var time = ConvertRestricted(elapsedTime.BaseValue);
            cancellationToken.ThrowIfCancellationRequested();
            var omega = Finite(global::System.Math.Sqrt(dampedSquared));
            Require(omega > 0d, FiniteElectricalResponseStatus64.NonFiniteResult);
            var phase = Finite(omega * time);
            CheckArgument(decayArgument);
            CheckArgument(phase);
            cancellationToken.ThrowIfCancellationRequested();

            if (elapsedTime.BaseValue.Numerator.IsZero)
                return (q0, i0);

            var coefficient = Finite(numerator / omega);
            var decay = Evaluate(SpecialFunctionKind64.Exponential, -decayArgument, cancellationToken);
            var cosine = Evaluate(SpecialFunctionKind64.Cosine, phase, cancellationToken);
            var sine = Evaluate(SpecialFunctionKind64.Sine, phase, cancellationToken);

            var h = Finite(Finite(q0 * cosine) + Finite(coefficient * sine));
            var charge = Finite(decay * h);
            var dampingTerm = Finite(-damping * h);
            var sineTerm = Finite(Finite(omega * q0) * sine);
            var cosineTerm = Finite(Finite(omega * coefficient) * cosine);
            var derivative = Finite(Finite(dampingTerm - sineTerm) + cosineTerm);
            var current = Finite(decay * derivative);
            return (charge, current);
        });

    private static FiniteElectricalResponse64 Run(string ruleId, CancellationToken token,
        Func<(double Charge, double Current)> compute)
    {
        try
        {
            token.ThrowIfCancellationRequested();
            var (charge, current) = compute();
            token.ThrowIfCancellationRequested();
            Finite(charge, ResultLimit);
            Finite(current, ResultLimit);
            token.ThrowIfCancellationRequested();
            return new(FiniteElectricalResponseStatus64.Success, ruleId, charge, current);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return new(FiniteElectricalResponseStatus64.Cancelled, ruleId);
        }
        catch (RefusalException refusal)
        {
            return new(token.IsCancellationRequested ? FiniteElectricalResponseStatus64.Cancelled : refusal.Status, ruleId);
        }
        catch (ArithmeticException)
        {
            // The exact helper refuses operands/intermediates outside its bit budget.
            return new(token.IsCancellationRequested ? FiniteElectricalResponseStatus64.Cancelled :
                FiniteElectricalResponseStatus64.ResourceLimit, ruleId);
        }
    }

    private static ExactRational Multiply(ExactRational left, ExactRational right) =>
        ExactPhysicalLawArithmetic.Multiply(left, right);

    private static ExactRational Add(ExactRational left, ExactRational right) =>
        ExactRationalBudget.Add(left, right, ExactBits);

    private static ExactRational Subtract(ExactRational left, ExactRational right) =>
        Add(left, Multiply(right, new ExactRational(-1, 1)));

    private static bool WithinBits(ExactRational value, int bits) =>
        BigInteger.Abs(value.Numerator).GetBitLength() <= bits && value.Denominator.GetBitLength() <= bits;

    private static void AdmitExactOperands(ExactRational[] inputs, CancellationToken token)
    {
        foreach (var value in inputs)
        {
            token.ThrowIfCancellationRequested();
            Require(WithinBits(value, ExactBits), FiniteElectricalResponseStatus64.ResourceLimit);
        }
    }

    private static void AdmitPrimitives(ExactRational[] inputs, CancellationToken token)
    {
        foreach (var value in inputs)
        {
            token.ThrowIfCancellationRequested();
            Require(WithinBits(value, ConversionBits), FiniteElectricalResponseStatus64.ConversionRefused);
            RequireRange(value, PrimitiveLimit);
        }
    }

    private static void RequireRange(ExactRational value, long limit)
    {
        // The exact operand/intermediate bit admission precedes this comparison.
        Require(value.Abs() <= new ExactRational(limit, 1), FiniteElectricalResponseStatus64.OutsideQualifiedRange);
    }

    private static double ConvertRestricted(ExactRational value)
    {
        Require(WithinBits(value, ConversionBits), FiniteElectricalResponseStatus64.ConversionRefused);
        RequireRange(value, ConversionLimit);
        // Both integer casts are exact in this narrow profile. Only the division may round.
        var converted = (double)value.Numerator / (double)value.Denominator;
        Require(double.IsFinite(converted) && (value.Numerator.IsZero || converted != 0d),
            FiniteElectricalResponseStatus64.ConversionRefused);
        return converted;
    }

    private static double Finite(double value, double limit = IntermediateLimit)
    {
        Require(double.IsFinite(value), FiniteElectricalResponseStatus64.NonFiniteResult);
        Require(global::System.Math.Abs(value) <= limit, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
        return value;
    }

    private static void CheckArgument(double argument) => Finite(argument, ArgumentLimit);

    private static double Evaluate(SpecialFunctionKind64 kind, double argument, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        CheckArgument(argument);
        var result = BoundedSpecialFunctions64.EvaluateReal(kind, argument, cancellationToken: token);
        token.ThrowIfCancellationRequested();
        if (!result.Succeeded)
        {
            var status = result.Status switch
            {
                SpecialFunctionStatus64.Cancelled => FiniteElectricalResponseStatus64.Cancelled,
                SpecialFunctionStatus64.OutsideQualifiedRange => FiniteElectricalResponseStatus64.OutsideQualifiedRange,
                SpecialFunctionStatus64.NonFiniteResult => FiniteElectricalResponseStatus64.NonFiniteResult,
                _ => FiniteElectricalResponseStatus64.BackendRefused
            };
            throw new RefusalException(status);
        }
        return Finite(result.Value!.Value);
    }

    private static void Require(bool condition, FiniteElectricalResponseStatus64 status)
    {
        if (!condition) throw new RefusalException(status);
    }

    // Private short-circuit for a bounded, atomic evaluation; no refusal exception escapes.
    private sealed class RefusalException(FiniteElectricalResponseStatus64 status) : Exception
    {
        internal FiniteElectricalResponseStatus64 Status { get; } = status;
    }
}
