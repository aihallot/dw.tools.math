using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16IndependentElectricalNumericalTests
{
    [TestMethod]
    public void LiteralDcControlsCoverTenNamedLawsAndFourRetainedOhmForms()
    {
        var voltage = new Voltage(R(-7, 3));
        var current = new ElectricCurrent(R(9, 2));
        var power = new ElectricalPower(R(-21, 2));
        var time = new Duration(R(4, 7));
        var energy = new Energy(R(-6));
        var r1 = new Resistance(R(5, 2));
        var r2 = new Resistance(R(15, 2));
        Assert.AreEqual(power, ExactDcElectrical.SignedPower(voltage, current));
        Assert.AreEqual(voltage, ExactDcElectrical.VoltageFromPower(power, current));
        Assert.AreEqual(current, ExactDcElectrical.CurrentFromPower(power, voltage));
        Assert.AreEqual(new Resistance(R(10)), ExactDcElectrical.SeriesResistance(r1, r2));
        Assert.AreEqual(new Resistance(R(15, 8)), ExactDcElectrical.ParallelResistance(r1, r2));
        Assert.AreEqual(new DissipatedPower(R(8, 5)), ExactDcElectrical.DissipationFromCurrent(r1, new ElectricCurrent(R(-4, 5))));
        Assert.AreEqual(new DissipatedPower(R(98, 45)), ExactDcElectrical.DissipationFromVoltage(r1, voltage));
        Assert.AreEqual(energy, ExactDcElectrical.EnergyFromConstantPower(power, time));
        Assert.AreEqual(power, ExactDcElectrical.PowerFromConstantEnergy(energy, time));
        Assert.AreEqual(time, ExactDcElectrical.DurationFromConstantEnergy(energy, power));
        var ohmCurrent = new ElectricCurrent(R(-7, 5));
        var ohmVoltage = new Voltage(R(-7, 2));
        Assert.AreEqual(ohmVoltage, r1 * ohmCurrent);
        Assert.AreEqual(ohmVoltage, ohmCurrent * r1);
        Assert.AreEqual(ohmCurrent, ohmVoltage / r1);
        Assert.AreEqual(r1, ohmVoltage / ohmCurrent);
        Console.WriteLine("MATH-RS715-DC|named=10|retainedOhm=4|PASS");
    }

    [TestMethod]
    public void LiteralStorageControlsCoverAllSeventeenDirections()
    {
        var current = new ElectricCurrent(R(-3, 2));
        var time = new Duration(R(7, 5));
        var charge = new ElectricCharge(R(-21, 10));
        var capacitance = new Capacitance(R(9, 4));
        var capacitorVoltage = new Voltage(R(-2, 3));
        var capacitorCharge = new ElectricCharge(R(-3, 2));
        var inductance = new Inductance(R(7, 3));
        var linkage = new FluxLinkage(R(-7, 2));
        var rate = new ElectricCurrentRate(R(-5, 7));
        var rampVoltage = new Voltage(R(-5, 3));
        var resistance = new Resistance(R(8, 3));
        var tau = new Duration(R(6));
        Assert.AreEqual(charge, ExactElectricalStorage.TransportedCharge(current, time));
        Assert.AreEqual(current, ExactElectricalStorage.CurrentFromTransportedCharge(charge, time));
        Assert.AreEqual(time, ExactElectricalStorage.DurationFromTransportedCharge(charge, current));
        Assert.AreEqual(capacitorCharge, ExactElectricalStorage.CapacitorCharge(capacitance, capacitorVoltage));
        Assert.AreEqual(capacitorVoltage, ExactElectricalStorage.VoltageFromCapacitorCharge(capacitorCharge, capacitance));
        Assert.AreEqual(capacitance, ExactElectricalStorage.CapacitanceFromChargeAndVoltage(capacitorCharge, capacitorVoltage));
        Assert.AreEqual(linkage, ExactElectricalStorage.InductorFluxLinkage(inductance, current));
        Assert.AreEqual(current, ExactElectricalStorage.CurrentFromFluxLinkage(linkage, inductance));
        Assert.AreEqual(inductance, ExactElectricalStorage.InductanceFromFluxLinkage(linkage, current));
        Assert.AreEqual(rampVoltage, ExactElectricalStorage.InductorVoltage(inductance, rate));
        Assert.AreEqual(rate, ExactElectricalStorage.CurrentRateFromInductorVoltage(rampVoltage, inductance));
        Assert.AreEqual(inductance, ExactElectricalStorage.InductanceFromVoltageAndRate(rampVoltage, rate));
        Assert.AreEqual(tau, ExactElectricalStorage.RcTimeConstant(resistance, capacitance));
        Assert.AreEqual(resistance, ExactElectricalStorage.ResistanceFromRcTimeConstant(tau, capacitance));
        Assert.AreEqual(capacitance, ExactElectricalStorage.CapacitanceFromRcTimeConstant(tau, resistance));
        Assert.AreEqual(new Energy(R(1, 2)), ExactElectricalStorage.CapacitorStoredEnergy(capacitance, capacitorVoltage));
        Assert.AreEqual(new Energy(R(21, 8)), ExactElectricalStorage.InductorStoredEnergy(inductance, current));
        Console.WriteLine("MATH-RS715-STORAGE|named=17|PASS");
    }

    [TestMethod]
    public void LiteralElectromagneticControlsCoverAllFifteenDirections()
    {
        var field = new ElectricFieldStrength(R(-5, 3));
        var charge = new ElectricCharge(R(9, 4));
        var force = new Force(R(-15, 4));
        var displacement = new Displacement(R(-6, 5));
        var potential = new Voltage(R(2));
        var area = new Area(R(7, 2));
        var flux = new ElectricFlux(R(-35, 6));
        var magneticField = new MagneticFluxDensity(R(-4, 7));
        var magneticFlux = new MagneticFlux(R(-2));
        var linkage = new FluxLinkage(R(7, 3));
        var time = new Duration(R(5, 6));
        var emf = new Voltage(R(-14, 5));
        Assert.AreEqual(force, ExactElectromagneticRelations.ElectricForce(field, charge));
        Assert.AreEqual(field, ExactElectromagneticRelations.ElectricFieldFromForce(force, charge));
        Assert.AreEqual(charge, ExactElectromagneticRelations.ChargeFromElectricForce(force, field));
        Assert.AreEqual(potential, ExactElectromagneticRelations.UniformPotentialDrop(field, displacement));
        Assert.AreEqual(field, ExactElectromagneticRelations.ElectricFieldFromPotentialDrop(potential, displacement));
        Assert.AreEqual(displacement, ExactElectromagneticRelations.DisplacementFromPotentialDrop(potential, field));
        Assert.AreEqual(flux, ExactElectromagneticRelations.UniformElectricFlux(field, area));
        Assert.AreEqual(field, ExactElectromagneticRelations.ElectricFieldFromFlux(flux, area));
        Assert.AreEqual(area, ExactElectromagneticRelations.AreaFromElectricFlux(flux, field));
        Assert.AreEqual(magneticFlux, ExactElectromagneticRelations.UniformMagneticFlux(magneticField, area));
        Assert.AreEqual(magneticField, ExactElectromagneticRelations.MagneticFluxDensityFromFlux(magneticFlux, area));
        Assert.AreEqual(area, ExactElectromagneticRelations.AreaFromMagneticFlux(magneticFlux, magneticField));
        Assert.AreEqual(emf, ExactElectromagneticRelations.AverageInducedEmf(linkage, time));
        Assert.AreEqual(linkage, ExactElectromagneticRelations.FluxLinkageChangeFromEmf(emf, time));
        Assert.AreEqual(time, ExactElectromagneticRelations.DurationFromInducedEmf(linkage, emf));
        Console.WriteLine("MATH-RS715-ELECTROMAGNETIC|named=15|PASS");
    }

    [TestMethod]
    public void LiteralAcControlsCoverSixDirectionsAndNonrationalMagnitude()
    {
        var omega = new AngularFrequency(R(2));
        var inductance = new Inductance(R(1, 4));
        var capacitance = new Capacitance(R(1, 9));
        var xl = new Reactance(R(1, 2));
        var xc = new Reactance(R(9, 2));
        var signedX = new Reactance(R(-4));
        var resistance = new Resistance(R(3));
        var impedance = new Impedance(resistance, signedX);
        Assert.AreEqual(xl, ExactAcElectrical.InductiveReactance(omega, inductance));
        Assert.AreEqual(xc, ExactAcElectrical.CapacitiveReactanceMagnitude(omega, capacitance));
        Assert.AreEqual(signedX, ExactAcElectrical.SeriesReactance(xl, xc));
        Assert.AreEqual(impedance, ExactAcElectrical.SeriesRlcImpedance(resistance, inductance, capacitance, omega));
        Assert.AreEqual(R(25), ExactAcElectrical.MagnitudeSquared(impedance));
        Assert.IsTrue(ExactAcElectrical.TryGetRationalMagnitude(impedance, out var magnitude));
        Assert.AreEqual(R(5), magnitude);
        var irrational = new Impedance(new Resistance(R(2)), signedX);
        Assert.AreEqual(R(20), ExactAcElectrical.MagnitudeSquared(irrational));
        Assert.IsFalse(ExactAcElectrical.TryGetRationalMagnitude(irrational, out var absent));
        Assert.AreEqual(ExactRational.Zero, absent);
        Console.WriteLine("MATH-RS715-AC|named=6|rationalAndNonrational=true|PASS");
    }

    [TestMethod]
    public void ExactDomainsSemanticKindsAndBudgetRemainDistinct()
    {
        Assert.AreEqual(default(Resistance), ExactDcElectrical.ParallelResistance(default, new Resistance(R(11, 3))));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.DissipationFromVoltage(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.VoltageFromPower(new ElectricalPower(R(5)), default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactDcElectrical.DurationFromConstantEnergy(new Energy(R(5)), new ElectricalPower(R(-2))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CapacitorCharge(default, new Voltage(R(-3))));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.CapacitanceFromChargeAndVoltage(new ElectricCharge(R(4)), new Voltage(R(-3))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectromagneticRelations.UniformMagneticFlux(new MagneticFluxDensity(R(-3)), default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectromagneticRelations.DurationFromInducedEmf(new FluxLinkage(R(-5)), new Voltage(R(-2))));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesReactance(new Reactance(R(-1)), new Reactance(R(2))));
        var electricalPower = new ElectricalPower(R(7, 3));
        var flux = new MagneticFlux(R(5, 4));
        var frequency = new Frequency(R(13, 7));
        var resistance = new Resistance(R(9, 5));
        Assert.ThrowsExactly<ArgumentException>(() => DissipatedPower.FromQuantity(electricalPower.ToQuantity(), "electrical-power", "independent fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => FluxLinkage.FromQuantity(flux.ToQuantity(), "magnetic-flux", "independent fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AngularFrequency.FromQuantity(frequency.ToQuantity(), "frequency", "independent fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => Reactance.FromQuantity(resistance.ToQuantity(), "resistance", "independent fixture"));
        var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.AreEqual(new ElectricalPower(large), ExactDcElectrical.SignedPower(new Voltage(large), new ElectricCurrent(R(1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.SignedPower(new Voltage(large), new ElectricCurrent(R(2))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.ParallelResistance(default, new Resistance(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.TryGetRationalMagnitude(new Impedance(new Resistance(large), default), out _));
        Console.WriteLine("MATH-RS715-EXACT-BOUNDARIES|domain=true|contrastKinds=4|budget=true|PASS");
    }

    [TestMethod]
    public void FourFreshAnalyticFiniteResponsesMatchIndependentLiterals()
    {
        // Original synthetic controls; analytic solutions evaluated independently at 70 decimal digits.
        // RC: q=-6+9 exp(-t/3), i=-3 exp(-t/3), t=3/2.
        Success(Rc(R(2), R(3, 2), R(-4), R(3), R(3, 2)), "dw-math-finite-series-rc-1",
            -0.541224062586299187565804d, -1.8195919791379002708114d);
        // Underdamped: alpha=1/2, omega_d=sqrt(3)/2,
        // q=e^(-t/2)(-2 cos(omega_d t)+(2/omega_d)sin(omega_d t)); i=dq/dt.
        Success(Under(R(2), R(2), R(1, 2), R(-2), R(3), R(3, 4)), "dw-math-finite-free-underdamped-series-rlc-1",
            -0.134719539293017540635923d, 1.88200955775621749642667d);
        // Critical: q=(3+t)e^(-t), i=(-2-t)e^(-t), t=3/2.
        Success(Critical(R(4), R(2), R(1, 2), R(3), R(-2), R(3, 2)), "dw-math-finite-free-critical-series-rlc-1",
            1.00408572066793423019976d, -0.780955560519504401266482d);
        // Overdamped: roots -1/2 and -2, q=2e^(-t/2)+2e^(-2t); i=dq/dt.
        Success(Over(R(5), R(2), R(1, 2), R(4), R(-5), R(5, 4)), "dw-math-finite-free-overdamped-series-rlc-1",
            1.2346928542857780742523d, -0.863601423014585422634737d);
        Console.WriteLine("MATH-RS715-FINITE|models=4|independentLiterals=true|absoluteTolerance=1e-12|PASS");
    }

    [TestMethod]
    public void FiniteRegimeConditioningCancellationAndResourceRefusalsAreNonpartial()
    {
        var one = R(1);
        var two = R(2);
        var half = R(1, 2);
        var zero = R(0);
        Refusal(FiniteElectricalResponseStatus64.InvalidInput, Rc(zero, half, one, one, one));
        Refusal(FiniteElectricalResponseStatus64.UnsupportedRegime, Critical(two, two, half, one, zero, one));
        Refusal(FiniteElectricalResponseStatus64.UnsupportedRegime, Under(R(4), two, half, one, zero, one));
        Refusal(FiniteElectricalResponseStatus64.UnsupportedRegime, Over(R(4), two, half, one, zero, one));
        // Exact damped-frequency squared < 1e-12; no round-to-critical fallback.
        Refusal(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Under(new ExactRational(3_999_999_999_999L, 1_000_000_000_000L), two, half, one, zero, zero));
        // Positive beta squared but below the relative separation threshold alpha^2/1e6.
        Refusal(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Over(R(4_000_001, 1_000_000), two, half, one, zero, zero));
        var tooWide = new ExactRational(3, BigInteger.One << 53);
        var oversized = new ExactRational(3, BigInteger.One << 4096);
        Refusal(FiniteElectricalResponseStatus64.ConversionRefused, Rc(two, half, one, tooWide, zero));
        Refusal(FiniteElectricalResponseStatus64.ResourceLimit, Rc(two, half, one, oversized, zero));
        using var cts = new CancellationTokenSource();
        cts.Cancel();
        Refusal(FiniteElectricalResponseStatus64.Cancelled, Rc(two, half, one, one, one, cts.Token));
        Refusal(FiniteElectricalResponseStatus64.Cancelled, Under(two, two, half, one, zero, one, cts.Token));
        Refusal(FiniteElectricalResponseStatus64.Cancelled, Critical(R(4), two, half, one, zero, one, cts.Token));
        Refusal(FiniteElectricalResponseStatus64.Cancelled, Over(R(5), two, half, one, zero, one, cts.Token));
        Console.WriteLine("MATH-RS715-FINITE-BOUNDARIES|regimes=true|conditioning=true|conversionAndBudget=true|cancelledModels=4|PASS");
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
    private static FiniteElectricalResponse64 Rc(ExactRational r, ExactRational c, ExactRational u,
        ExactRational q, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.RcConstantSource(new Resistance(r), new Capacitance(c), new Voltage(u),
            new ElectricCharge(q), new Duration(t), token);
    private static FiniteElectricalResponse64 Under(ExactRational r, ExactRational l, ExactRational c,
        ExactRational q, ExactRational i, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.FreeUnderdampedRlc(new Resistance(r), new Inductance(l), new Capacitance(c),
            new ElectricCharge(q), new ElectricCurrent(i), new Duration(t), token);
    private static FiniteElectricalResponse64 Critical(ExactRational r, ExactRational l, ExactRational c,
        ExactRational q, ExactRational i, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.FreeCriticallyDampedRlc(new Resistance(r), new Inductance(l), new Capacitance(c),
            new ElectricCharge(q), new ElectricCurrent(i), new Duration(t), token);
    private static FiniteElectricalResponse64 Over(ExactRational r, ExactRational l, ExactRational c,
        ExactRational q, ExactRational i, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.FreeOverdampedRlc(new Resistance(r), new Inductance(l), new Capacitance(c),
            new ElectricCharge(q), new ElectricCurrent(i), new Duration(t), token);

    private static void Success(FiniteElectricalResponse64 actual, string rule, double q, double i)
    {
        Assert.AreEqual(FiniteElectricalResponseStatus64.Success, actual.Status);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsNotNull(actual.ChargeCoulombs);
        Assert.IsNotNull(actual.CurrentAmperes);
        Assert.IsTrue(global::System.Math.Abs(actual.ChargeCoulombs.Value - q) <= 1e-12d);
        Assert.IsTrue(global::System.Math.Abs(actual.CurrentAmperes.Value - i) <= 1e-12d);
        Assert.AreEqual(rule, actual.RuleId);
        Assert.AreEqual(ManagedBclSpecialFunctionsProvider64.ProviderIdentity, actual.ProviderId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    private static void Refusal(FiniteElectricalResponseStatus64 expected, FiniteElectricalResponse64 actual)
    {
        Assert.AreEqual(expected, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.ChargeCoulombs);
        Assert.IsNull(actual.CurrentAmperes);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }
}
