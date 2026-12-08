using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Observes the reusable substrate and analytic controls, not a transient response API.</summary>
[TestClass]
public sealed class M16TransientResponseContractTests
{
    [TestMethod]
    public void RestrictedIntegerCastsAreExactAndQuotientMayRound()
    {
        var largest = (BigInteger.One << 53) - BigInteger.One;
        var outside = BigInteger.One << 53;
        Assert.AreEqual(53L, largest.GetBitLength());
        Assert.AreEqual(54L, outside.GetBitLength());
        var expectedInteger = new ExactRational(largest, BigInteger.One);
        var actualInteger = ExactBinaryNumber.FromDouble((double)largest);
        Assert.AreEqual(expectedInteger, actualInteger);
        var expectedDyadic = new ExactRational(3, 8);
        var actualDyadic = ExactBinaryNumber.FromDouble(3d / 8d);
        Assert.AreEqual(expectedDyadic, actualDyadic);
        var exactThird = new ExactRational(1, 3);
        var expectedRoundedThird = new ExactRational(6004799503160661L, 18014398509481984L);
        var actualRoundedThird = ExactBinaryNumber.FromDouble(1d / 3d);
        Assert.AreEqual(expectedRoundedThird, actualRoundedThird);
        Assert.AreNotEqual(exactThird, actualRoundedThird);
        Assert.IsTrue(double.IsFinite(1d / (double)largest));
        Assert.IsTrue(1d / (double)largest > 0d);
    }

    [TestMethod]
    public void ExactDampingClassificationDoesNotRequireFloatingPoint()
    {
        // L=C=1 gives omega0^2=1; alpha=R/2. Independent literal classifications.
        var one = ExactRational.One;
        var two = new ExactRational(2, 1);
        (ExactRational Resistance, ExactRational Expected)[] rows =
        [
            (ExactRational.Zero, one),
            (one, new ExactRational(3, 4)),
            (two, ExactRational.Zero),
            (new ExactRational(4, 1), new ExactRational(-3, 1))
        ];
        foreach (var (resistance, expected) in rows)
        {
            var alpha = resistance / two;
            var actual = one - alpha * alpha;
            Assert.AreEqual(expected, actual);
        }
        // Positive exact but below the selected near-critical floor.
        var almostCritical = new ExactRational(19999999999999L, 10000000000000L);
        var almostAlpha = almostCritical / two;
        var delta = one - almostAlpha * almostAlpha;
        Assert.IsTrue(delta > ExactRational.Zero);
        Assert.IsTrue(delta < new ExactRational(1, 1000000000000L));
    }

    [TestMethod]
    public void InitialConditionIdentitiesAreIndependentLiteralControls()
    {
        var tau = ExactElectricalStorage.RcTimeConstant(new Resistance(new ExactRational(3, 1)),
            new Capacitance(ExactRational.One));
        var finalCharge = ExactElectricalStorage.CapacitorCharge(new Capacitance(ExactRational.One),
            new Voltage(new ExactRational(6, 1)));
        Assert.AreEqual(new Duration(new ExactRational(3, 1)), tau);
        Assert.AreEqual(new ElectricCharge(new ExactRational(6, 1)), finalCharge);
        var initialCharge = new ExactRational(-6, 1);
        var initialCurrent = (ExactRational.Zero - initialCharge) / tau.BaseValue;
        Assert.AreEqual(new ExactRational(2, 1), initialCurrent);
        // Under the free initial-value model, q(0)=q0 and i(0)=i0 independently.
        // For q0=2, i0=-2, alpha=1 and omega=2 the sine coefficient is zero.
        var q0 = new ExactRational(2, 1);
        var i0 = new ExactRational(-2, 1);
        var coefficient = (i0 + q0) / new ExactRational(2, 1);
        Assert.AreEqual(ExactRational.Zero, coefficient);
        var actualInitialCurrent = ExactRational.Zero - q0 + new ExactRational(2, 1) * coefficient;
        Assert.AreEqual(i0, actualInitialCurrent);
    }

    [TestMethod]
    public void ManagedBackendExposesRangeAndNonpartialRefusals()
    {
        var exp = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, -20d);
        Assert.IsTrue(exp.Succeeded);
        Assert.IsTrue(exp.Value is > 0d);
        Assert.IsFalse(exp.ErrorBoundGuaranteed);
        Assert.AreEqual(ManagedBclSpecialFunctionsProvider64.ProviderIdentity, exp.ProviderId);
        var sin = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, 20d);
        Assert.IsTrue(sin.Succeeded);
        var cos = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Cosine, 0d);
        Assert.IsTrue(cos.Succeeded);
        Assert.AreEqual(1d, cos.Value!.Value);
        CheckRefusal(SpecialFunctionStatus64.OutsideQualifiedRange,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, -20.01d));
        CheckRefusal(SpecialFunctionStatus64.OutsideQualifiedRange,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Sine, 20.01d));
        CheckRefusal(SpecialFunctionStatus64.InvalidInput,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Cosine, double.PositiveInfinity));
        CheckRefusal(SpecialFunctionStatus64.InvalidInput,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, double.NaN));
        CheckRefusal(SpecialFunctionStatus64.UnsupportedDomain,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 0d));
        CheckRefusal(SpecialFunctionStatus64.InvalidPolicy,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, 0d,
                new SpecialFunctionPolicy64(21d, 12d)));
    }

    [TestMethod]
    public void PreCancelledManagedEvaluationHasNoNumericResult()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        foreach (var kind in new[] { SpecialFunctionKind64.Exponential, SpecialFunctionKind64.Sine, SpecialFunctionKind64.Cosine })
            CheckRefusal(SpecialFunctionStatus64.Cancelled,
                BoundedSpecialFunctions64.EvaluateReal(kind, 0d, cancellationToken: source.Token));
        CheckRefusal(SpecialFunctionStatus64.Cancelled,
            BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.Exponential, double.NaN, cancellationToken: source.Token));
    }

    private static void CheckRefusal(SpecialFunctionStatus64 expected, SpecialRealResult64 actual)
    {
        Assert.AreEqual(expected, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.Value);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }
}
