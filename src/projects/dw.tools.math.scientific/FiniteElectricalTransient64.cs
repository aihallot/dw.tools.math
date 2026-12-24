using System.Numerics;
using dw.quantities;

namespace Dw.Tools.Math.Scientific;

/// <summary>
/// Bounded approximate ideal series RC and explicitly selected free series RLC responses.
/// Exact typed model admission precedes restricted binary64 conversion and managed
/// transcendental evaluation. No general circuit solver, trajectory or error guarantee.
/// </summary>
public static class FiniteElectricalTransient64
{
    public const string RcRuleId = "dw-math-finite-series-rc-1";
    public const string FreeUnderdampedRlcRuleId = "dw-math-finite-free-underdamped-series-rlc-1";
    public const string FreeCriticallyDampedRlcRuleId = "dw-math-finite-free-critical-series-rlc-1";
    public const string FreeOverdampedRlcRuleId = "dw-math-finite-free-overdamped-series-rlc-1";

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

    /// <summary>Approximate free critically damped series RLC state using the repeated-root solution.</summary>
    public static FiniteElectricalResponse64 FreeCriticallyDampedRlc(Resistance resistance,
        Inductance inductance, Capacitance capacitance, ElectricCharge initialCharge,
        ElectricCurrent initialCurrent, Duration elapsedTime, CancellationToken cancellationToken = default) =>
        Run(FreeCriticallyDampedRlcRuleId, cancellationToken, () =>
        {
            var parameters = PrepareNonOscillatoryRlc(resistance, inductance, capacitance,
                initialCharge, initialCurrent, elapsedTime, cancellationToken);
            Require(parameters.BetaSquared.Numerator.IsZero, FiniteElectricalResponseStatus64.UnsupportedRegime);

            AdmitPrimitives(parameters.Inputs, cancellationToken);
            RequireRange(parameters.DecayArgument, 20L);
            var q0 = ConvertRestricted(initialCharge.BaseValue);
            var i0 = ConvertRestricted(initialCurrent.BaseValue);
            var alpha = ConvertRestricted(parameters.Alpha);
            var a = ConvertRestricted(parameters.DecayArgument);
            var b = ConvertRestricted(parameters.Numerator);
            var t = ConvertRestricted(elapsedTime.BaseValue);
            CheckArgument(a);
            cancellationToken.ThrowIfCancellationRequested();

            if (elapsedTime.BaseValue.Numerator.IsZero)
                return (q0, i0);

            var h = Finite(q0 + Finite(b * t));
            var decay = Evaluate(SpecialFunctionKind64.Exponential, -a, cancellationToken);
            var charge = Finite(decay * h);
            var derivative = Finite(b - Finite(alpha * h));
            var current = Finite(decay * derivative);
            return (charge, current);
        });

    /// <summary>
    /// Approximate free overdamped series RLC state using two distinct positive decay rates.
    /// The slow rate is rationalized to avoid subtracting nearly equal rates.
    /// </summary>
    public static FiniteElectricalResponse64 FreeOverdampedRlc(Resistance resistance,
        Inductance inductance, Capacitance capacitance, ElectricCharge initialCharge,
        ElectricCurrent initialCurrent, Duration elapsedTime, CancellationToken cancellationToken = default) =>
        Run(FreeOverdampedRlcRuleId, cancellationToken, () =>
        {
            var parameters = PrepareNonOscillatoryRlc(resistance, inductance, capacitance,
                initialCharge, initialCurrent, elapsedTime, cancellationToken);

            // Compute the exact precheck witnesses within the existing resource policy.
            var separationWitness = Multiply(parameters.BetaSquared, new ExactRational(1_000_000, 1));
            var remainingArgument = Subtract(new ExactRational(20, 1), parameters.DecayArgument);
            var remainingSquared = Multiply(remainingArgument, remainingArgument);
            var phaseSquared = Multiply(parameters.BetaSquared, Multiply(elapsedTime.BaseValue, elapsedTime.BaseValue));
            cancellationToken.ThrowIfCancellationRequested();

            Require(parameters.BetaSquared.Numerator.Sign > 0, FiniteElectricalResponseStatus64.UnsupportedRegime);
            AdmitPrimitives(parameters.Inputs, cancellationToken);
            Require(parameters.BetaSquared >= MinimumDampedFrequencySquared,
                FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            RequireRange(parameters.BetaSquared, ConversionLimit);
            Require(separationWitness >= parameters.AlphaSquared, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            RequireRange(parameters.DecayArgument, 20L);
            Require(phaseSquared <= remainingSquared, FiniteElectricalResponseStatus64.OutsideQualifiedRange);

            var q0 = ConvertRestricted(initialCharge.BaseValue);
            var i0 = ConvertRestricted(initialCurrent.BaseValue);
            var alpha = ConvertRestricted(parameters.Alpha);
            var naturalSquared = ConvertRestricted(parameters.NaturalSquared);
            var betaSquared = ConvertRestricted(parameters.BetaSquared);
            var b = ConvertRestricted(parameters.Numerator);
            var t = ConvertRestricted(elapsedTime.BaseValue);
            cancellationToken.ThrowIfCancellationRequested();

            var beta = Finite(global::System.Math.Sqrt(betaSquared));
            Require(beta > 0d, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            var fast = Finite(alpha + beta);
            Require(fast > 0d, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            var slow = Finite(naturalSquared / fast);
            Require(slow > 0d && slow < fast, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            var slowArgument = Finite(slow * t);
            var fastArgument = Finite(fast * t);
            Require(slowArgument >= 0d && fastArgument >= 0d, FiniteElectricalResponseStatus64.OutsideQualifiedRange);
            CheckArgument(slowArgument);
            CheckArgument(fastArgument);
            cancellationToken.ThrowIfCancellationRequested();

            if (elapsedTime.BaseValue.Numerator.IsZero)
                return (q0, i0);

            var coefficient = Finite(b / beta);
            var slowAmplitude = Finite(Finite(q0 + coefficient) / 2d);
            var fastAmplitude = Finite(Finite(q0 - coefficient) / 2d);
            var slowDecay = Evaluate(SpecialFunctionKind64.Exponential, -slowArgument, cancellationToken);
            var fastDecay = Evaluate(SpecialFunctionKind64.Exponential, -fastArgument, cancellationToken);
            var qs = Finite(slowAmplitude * slowDecay);
            var qf = Finite(fastAmplitude * fastDecay);
            var charge = Finite(qs + qf);
            var current = Finite(-Finite(Finite(slow * qs) + Finite(fast * qf)));
            return (charge, current);
        });

    // Shared exact parameter preparation for the two newly selected nonoscillatory regimes.
    // The already qualified underdamped and RC paths retain their original operation order.
    private static (ExactRational[] Inputs, ExactRational Alpha, ExactRational NaturalSquared,
        ExactRational AlphaSquared, ExactRational BetaSquared, ExactRational DecayArgument,
        ExactRational Numerator) PrepareNonOscillatoryRlc(Resistance resistance, Inductance inductance,
        Capacitance capacitance, ElectricCharge initialCharge, ElectricCurrent initialCurrent,
        Duration elapsedTime, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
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
        var alphaSquared = Multiply(alpha, alpha);
        var betaSquared = Subtract(alphaSquared, naturalSquared);
        var a = Multiply(alpha, elapsedTime.BaseValue);
        var b = Add(initialCurrent.BaseValue, Multiply(alpha, initialCharge.BaseValue));
        cancellationToken.ThrowIfCancellationRequested();
        return (inputs, alpha, naturalSquared, alphaSquared, betaSquared, a, b);
    }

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
