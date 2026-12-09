using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>RED observations of the existing substrate, not qualification of new electrochemical law APIs.</summary>
[TestClass]
public sealed class M16ElectrochemistryRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-metrology-reference-oracles-rs676.json";
    private static readonly Type Arithmetic = typeof(PhysicalConstantCatalog).Assembly.GetType(
        "Dw.Tools.Math.Scientific.ExactPhysicalLawArithmetic", throwOnError: true)!;
    private static readonly Func<ExactRational, ExactRational, ExactRational> Multiply = Operation("Multiply");
    private static readonly Func<ExactRational, ExactRational, ExactRational> Divide = Operation("Divide");

    [TestMethod]
    public void ObserveExistingExactFaradayAndGasConstantsAgainstFrozenIdentities()
    {
        using var oracle = ReadFixture();
        var rows = oracle.RootElement.GetProperty("derivedExact").EnumerateArray().ToArray();
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var id = row.GetProperty("id").GetString()!;
            var constant = PhysicalConstantCatalog.GetById(id);
            Assert.AreEqual(PhysicalConstantClassification.ExactDerived, constant.Classification, id);
            Assert.AreEqual(ExactRational.ParseInvariantDecimal(row.GetProperty("expectedDecimal").GetString()!), constant.Measurement.Value.Value, id);
            Assert.AreEqual(ExactRational.Zero, constant.Measurement.StandardUncertainty.Value, id);
            var d = row.GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            Assert.AreEqual(new DimensionVector(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]), constant.Measurement.Value.Dimension, id);
            CollectionAssert.AreEqual(row.GetProperty("factors").EnumerateArray().Select(x => x.GetString()!).ToArray(), constant.FactorIds.ToArray(), id);
            Assert.AreEqual("si-2018-resolution-1", constant.SourceId, id);
        }
        Assert.AreEqual(ExactRational.ParseInvariantDecimal("96485.3321233100184"), Faraday().Value);
        Assert.AreEqual(ExactRational.ParseInvariantDecimal("8.31446261815324"), Gas().Value);
        Assert.AreEqual("faraday-constant", PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.QuantityKind);
        Assert.AreEqual("molar-gas-constant", PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement.QuantityKind);
        Console.WriteLine("MATH-RS770-CONSTANTS|derivedExact=2|frozenRS676=true|PASS");
    }

    [TestMethod]
    public void ObserveExactChargeMagnitudeAndInverseOnExistingTypedSubstrate()
    {
        var amount = new AmountOfSubstance(Q(2));
        var magnitude = Multiply(Faraday().Value, amount.BaseValue);
        Assert.AreEqual(ExactRational.ParseInvariantDecimal("192970.6642466200368"), magnitude);
        var dimensioned = Faraday().Multiply(amount.ToQuantity());
        Assert.AreEqual(magnitude, dimensioned.Value);
        Assert.AreEqual(new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0), dimensioned.Dimension);
        var charge = ElectricCharge.FromQuantity(dimensioned, "electric-charge", "rs770-observation");
        Assert.AreEqual(magnitude, charge.BaseValue);
        Assert.AreEqual(amount.BaseValue, Divide(charge.BaseValue, Faraday().Value));
        Assert.AreEqual(amount.ToQuantity(), charge.ToQuantity().Divide(Faraday()));
        Assert.AreEqual(ExactRational.Zero, Multiply(Faraday().Value, ExactRational.Zero));
        Assert.AreEqual(Q(-1), new ElectricCharge(Q(-1)).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new AmountOfSubstance(Q(-1)));
        Console.WriteLine("MATH-RS770-CHARGE|exactMagnitude=true|inverse=true|signedCharge=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExactNernstPrefactorDimensionWithoutClaimingAnEquilibriumLaw()
    {
        var temperature = new AbsoluteTemperature(Q(300));
        var electronCount = new DimensionlessScalar(Q(2));
        var numerator = Multiply(Gas().Value, temperature.BaseValue);
        var denominator = Multiply(electronCount.BaseValue, Faraday().Value);
        var prefactor = Divide(numerator, denominator);
        Assert.AreEqual(new ExactRational(207097350, 16021766340L), prefactor);
        var dimensioned = Gas().Multiply(temperature.ToQuantity()).Divide(Faraday().Multiply(electronCount.ToQuantity()));
        Assert.AreEqual(prefactor, dimensioned.Value);
        Assert.AreEqual(new DimensionVector(2, 1, -3, -1, 0, 0, 0, 0), dimensioned.Dimension);
        Assert.AreEqual(prefactor, Voltage.FromQuantity(dimensioned, "voltage", "rs770-observation").BaseValue);
        Assert.AreEqual(ExactRational.Zero, default(AbsoluteTemperature).BaseValue);
        Console.WriteLine("MATH-RS770-PREFACTOR|temperatureK=300|electronCount=2|exactVoltageDimension=true|substrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveNominalTemperatureAndCheckedArithmeticRefusalBoundaries()
    {
        var interval = new TemperatureInterval(Q(300));
        var absolute = new AbsoluteTemperature(Q(300));
        Assert.AreEqual(absolute.ToQuantity(), interval.ToQuantity());
        Assert.ThrowsExactly<ArgumentException>(() => _ = AbsoluteTemperature.FromQuantity(interval.ToQuantity(), "temperature-interval", "rs770"));
        Assert.ThrowsExactly<ArgumentException>(() => _ = TemperatureInterval.FromQuantity(absolute.ToQuantity(), "absolute-temperature", "rs770"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new AbsoluteTemperature(Q(-1)));
        Assert.ThrowsExactly<ArgumentException>(() => _ = Voltage.FromQuantity(new ElectricCharge(Q(1)).ToQuantity(), "voltage", "rs770"));
        var positive = Arithmetic.GetMethod("RequirePositive", BindingFlags.Static | BindingFlags.NonPublic, null,
            [typeof(ExactRational), typeof(string)], null)!.CreateDelegate<Action<ExactRational, string>>();
        positive(Q(1), "electronCount");
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => positive(Q(0), "electronCount"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => positive(Q(-1), "electronCount"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => positive(default(AbsoluteTemperature).BaseValue, "temperature"));
        Assert.ThrowsExactly<DivideByZeroException>(() => Divide(Gas().Value, ExactRational.Zero));
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => Multiply(ExactRational.Zero, oversized));
        Console.WriteLine("MATH-RS770-REFUSALS|temperatureKind=true|positiveDomain=true|zeroDivisor=true|zeroOversizedRefused=true|PASS");
    }

    [TestMethod]
    public void ObserveExistingFiniteLogarithmAtUnityAndBothSidesWithNonpartialRefusals()
    {
        var unity = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 1d);
        Assert.IsTrue(unity.Succeeded);
        Assert.AreEqual(0d, unity.Value!.Value);
        foreach (var (argument, expected) in new (double, double)[] { (2d, 0.6931471805599453d), (0.5d, -0.6931471805599453d) })
        {
            var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, argument);
            Assert.IsTrue(result.Succeeded);
            Assert.AreEqual(expected, result.Value!.Value, 1e-14);
            Assert.IsFalse(result.ErrorBoundGuaranteed);
        }
        foreach (var (argument, status) in new (double, SpecialFunctionStatus64)[]
        {
            (0d, SpecialFunctionStatus64.UnsupportedDomain), (-1d, SpecialFunctionStatus64.UnsupportedDomain),
            (double.NaN, SpecialFunctionStatus64.InvalidInput), (double.PositiveInfinity, SpecialFunctionStatus64.InvalidInput),
            (21d, SpecialFunctionStatus64.OutsideQualifiedRange)
        })
        {
            var result = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, argument);
            Assert.AreEqual(status, result.Status);
            Assert.IsFalse(result.Succeeded);
            Assert.IsNull(result.Value);
        }
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var cancelled = BoundedSpecialFunctions64.EvaluateReal(SpecialFunctionKind64.NaturalLogarithm, 1d, cancellationToken: cancellation.Token);
        Assert.AreEqual(SpecialFunctionStatus64.Cancelled, cancelled.Status);
        Assert.IsNull(cancelled.Value);
        Console.WriteLine("MATH-RS770-LOG|unity=true|positiveBothSides=true|refusals=6|approximateSubstrateOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveCompiledRosterAndScopedCandidateNameAbsence()
    {
        var core = typeof(AmountOfSubstance).Assembly.GetExportedTypes();
        var scientific = typeof(PhysicalConstantCatalog).Assembly.GetExportedTypes();
        Assert.AreEqual(81, core.Length);
        Assert.AreEqual(120, scientific.Length);
        foreach (var type in new[] { typeof(AmountOfSubstance), typeof(ElectricCharge), typeof(Voltage), typeof(AbsoluteTemperature), typeof(TemperatureInterval), typeof(DimensionlessScalar) })
            Assert.IsTrue(core.Contains(type), type.FullName);
        foreach (var type in new[] { typeof(PhysicalConstantCatalog), typeof(BoundedSpecialFunctions64), typeof(FinitePh64), typeof(ExactStoichiometry) })
            Assert.IsTrue(scientific.Contains(type), type.FullName);
        // The original four-name RED observation remains pinned at RS770; this is the live roster.
        foreach (var type in new[] { typeof(ExactFaradayRelations), typeof(ElectronStoichiometry), typeof(ReactionQuotient), typeof(FiniteNernst64), typeof(FiniteNernstStatus64), typeof(FiniteNernstResult64) })
        {
            Assert.IsTrue(scientific.Contains(type), type.FullName);
            Assert.IsFalse(core.Any(t => string.Equals(t.Name, type.Name, StringComparison.Ordinal)), type.FullName);
        }
        Assert.IsFalse(Arithmetic.IsVisible);
        Console.WriteLine("MATH-RS770-ROSTER|core=81|scientific=120|historicalMissing=4|coreScopedMissing=6|admittedSelected=6|internalArithmetic=true|PASS");
    }

    private static Quantity Faraday() => PhysicalConstantCatalog.GetById("si.faraday-constant").Measurement.Value;
    private static Quantity Gas() => PhysicalConstantCatalog.GetById("si.molar-gas-constant").Measurement.Value;
    private static ExactRational Q(int n, int d = 1) => new(n, d);
    private static Func<ExactRational, ExactRational, ExactRational> Operation(string name) =>
        Arithmetic.GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic, null,
            [typeof(ExactRational), typeof(ExactRational)], null)!
            .CreateDelegate<Func<ExactRational, ExactRational, ExactRational>>();

    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, OraclePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The retained RS676 oracle is required.");
    }
}
