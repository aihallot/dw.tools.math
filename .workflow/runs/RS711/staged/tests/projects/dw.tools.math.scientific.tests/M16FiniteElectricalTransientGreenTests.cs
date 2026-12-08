using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16FiniteElectricalTransientGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";
    private static readonly ExactRational One = ExactRational.One;
    private static readonly ExactRational Zero = ExactRational.Zero;

    [TestMethod]
    public void ActualRcResponseMatchesAllThreeFrozenRows()
    {
        using var document = ReadFixture();
        var responses = document.RootElement.GetProperty("responses");
        var tolerance = responses.GetProperty("absoluteTolerance").GetDouble();
        var rows = responses.GetProperty("rc").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var actual = Rc(Rational(row, "resistance"), Rational(row, "capacitance"),
                Rational(row, "sourceVoltage"), Rational(row, "initialCharge"), Rational(row, "time"));
            CheckSuccess(actual, FiniteElectricalTransient64.RcRuleId,
                row.GetProperty("charge").GetDouble(), row.GetProperty("current").GetDouble(), tolerance);
        }
    }

    [TestMethod]
    public void ActualFreeRlcResponseMatchesBothFrozenRows()
    {
        using var document = ReadFixture();
        var responses = document.RootElement.GetProperty("responses");
        var tolerance = responses.GetProperty("absoluteTolerance").GetDouble();
        var rows = responses.GetProperty("rlc").EnumerateArray().ToArray();
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var actual = Rlc(Rational(row, "resistance"), Rational(row, "inductance"),
                Rational(row, "capacitance"), Rational(row, "initialCharge"),
                Rational(row, "initialCurrent"), Rational(row, "time"));
            CheckSuccess(actual, FiniteElectricalTransient64.FreeUnderdampedRlcRuleId,
                row.GetProperty("charge").GetDouble(), row.GetProperty("current").GetDouble(), tolerance);
        }
    }

    [TestMethod]
    public void AllFourFrozenTransientRefusalsAreExecutedAtTheirActualBoundary()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") == "bounded-transients").ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var v = row.GetProperty("operands").EnumerateArray()
                .Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (Text(row, "id"))
            {
                case "zero-rc-time-constant":
                    Refused(FiniteElectricalResponseStatus64.InvalidInput, Rc(v[0], v[1], One, Zero, Zero),
                        FiniteElectricalTransient64.RcRuleId);
                    break;
                case "negative-transient-time":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Duration(v[0]));
                    break;
                case "critical-rlc-initial-slice":
                case "overdamped-rlc-initial-slice":
                    Refused(FiniteElectricalResponseStatus64.UnsupportedRegime,
                        Rlc(v[0], v[1], v[2], One, Zero, Zero), FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        Console.WriteLine("MATH-RS709-TRANSIENT-FROZEN-REFUSALS|responseStatus=3|typedDuration=1|PASS");
    }

    [TestMethod]
    public void InitialTimeAdmitsSignedIndependentStateButDoesNotBypassDomain()
    {
        var negative = new ExactRational(-6, 1);
        CheckSuccess(Rc(new ExactRational(3, 1), One, Zero, negative, Zero),
            FiniteElectricalTransient64.RcRuleId, -6d, 2d, 0d);
        CheckSuccess(Rlc(One, One, One, new ExactRational(-2, 1), new ExactRational(3, 1), Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId, -2d, 3d, 0d);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Rc(One, Zero, One, Zero, Zero),
            FiniteElectricalTransient64.RcRuleId);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Rlc(Zero, Zero, One, Zero, Zero, Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Rlc(Zero, One, Zero, Zero, Zero, Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
    }

    [TestMethod]
    public void RestrictedConversionDistinguishesFiftyThreeAndFiftyFourBitOperands()
    {
        var largest = (BigInteger.One << 53) - BigInteger.One;
        var accepted = new ExactRational(1, largest);
        var actual = Rc(One, One, Zero, accepted, Zero);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsTrue(actual.ChargeCoulombs is > 0d);
        Assert.IsTrue(actual.CurrentAmperes is < 0d);
        var tooWideDenominator = new ExactRational(1, BigInteger.One << 53);
        var tooWideNumerator = new ExactRational((BigInteger.One << 53) + BigInteger.One, largest);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused,
            Rc(One, One, Zero, tooWideDenominator, Zero), FiniteElectricalTransient64.RcRuleId);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused,
            Rc(One, One, Zero, tooWideNumerator, Zero), FiniteElectricalTransient64.RcRuleId);
        // Each primitive is admitted, but the normalized final charge needs more than 53 bits.
        Refused(FiniteElectricalResponseStatus64.ConversionRefused,
            Rc(One, new ExactRational(1, BigInteger.One << 27),
                new ExactRational(1, (BigInteger.One << 27) + BigInteger.One), Zero, Zero),
            FiniteElectricalTransient64.RcRuleId);
    }

    [TestMethod]
    public void ExactResourceBoundaryPrecedesNarrowConversionAndTimeZeroShortcut()
    {
        var atBudget = new ExactRational(1, BigInteger.One << 4095);
        var aboveBudget = new ExactRational(1, BigInteger.One << 4096);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused,
            Rc(One, One, Zero, atBudget, Zero), FiniteElectricalTransient64.RcRuleId);
        Refused(FiniteElectricalResponseStatus64.ResourceLimit,
            Rc(One, One, Zero, aboveBudget, Zero), FiniteElectricalTransient64.RcRuleId);
        // Individually admitted 4096-bit operands with an oversized exact product.
        Refused(FiniteElectricalResponseStatus64.ResourceLimit,
            Rc(atBudget, atBudget, Zero, Zero, Zero), FiniteElectricalTransient64.RcRuleId);
        Refused(FiniteElectricalResponseStatus64.ResourceLimit,
            Rlc(new ExactRational(2, 1), One, One, aboveBudget, Zero, Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
    }

    [TestMethod]
    public void RcPrimitiveDerivedAndArgumentCapsAreEnforced()
    {
        var maximumPrimitive = new ExactRational(1_000_000, 1);
        CheckSuccess(Rc(One, One, Zero, maximumPrimitive, Zero), FiniteElectricalTransient64.RcRuleId,
            1e6d, -1e6d, 0d);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rc(One, One, Zero, new ExactRational(1_000_001, 1), Zero), FiniteElectricalTransient64.RcRuleId);
        var small = new ExactRational(1, 1_000_000);
        CheckSuccess(Rc(small, small, Zero, One, Zero), FiniteElectricalTransient64.RcRuleId,
            1d, -1e12d, 0d);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rc(small, small, Zero, new ExactRational(2, 1), Zero), FiniteElectricalTransient64.RcRuleId);
        Assert.IsTrue(Rc(One, One, One, Zero, new ExactRational(20, 1)).Succeeded);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rc(One, One, One, Zero, new ExactRational(20_000_001, 1_000_000)), FiniteElectricalTransient64.RcRuleId);
    }

    [TestMethod]
    public void RlcExactRegimeAndDampedFrequencyLimitsPrecedeApproximation()
    {
        var almostCritical = new ExactRational(19_999_999_999_999L, 10_000_000_000_000L);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rlc(almostCritical, One, One, One, Zero, Zero), FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
        var large = new ExactRational(1_000_000, 1);
        CheckSuccess(Rlc(Zero, large, large, One, Zero, Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId, 1d, 0d, 0d);
        var small = new ExactRational(1, 1_000_000);
        CheckSuccess(Rlc(Zero, small, small, One, Zero, Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId, 1d, 0d, 0d);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rlc(Zero, small, new ExactRational(1, 1_000_001), One, Zero, Zero),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
    }

    [TestMethod]
    public void RlcLosslessNonrationalFrequencyUsesExplicitApproximation()
    {
        // Independent analytic solution q(t)=sin(sqrt(2)t)/sqrt(2), i(t)=cos(sqrt(2)t).
        // Literals evaluated at t=1 at 60 decimal digits, then rounded to binary64.
        var actual = Rlc(Zero, One, new ExactRational(1, 2), Zero, One, One);
        CheckSuccess(actual, FiniteElectricalTransient64.FreeUnderdampedRlcRuleId,
            0.69845599863660836d, 0.15594369476537447d, 1e-12d);
    }

    [TestMethod]
    public void RlcDampingAndPhaseArgumentsRespectIndependentLimits()
    {
        Assert.IsTrue(Rlc(Zero, One, One, Zero, One, new ExactRational(20, 1)).Succeeded);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rlc(Zero, One, One, Zero, One, new ExactRational(21, 1)),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
        var resistance = new ExactRational(8, 5);
        Assert.IsTrue(Rlc(resistance, One, One, Zero, One, new ExactRational(25, 1)).Succeeded);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Rlc(resistance, One, One, Zero, One, new ExactRational(26, 1)),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
    }

    [TestMethod]
    public void CancellationIsNonpartialAndPrecedesInvalidInputs()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        Refused(FiniteElectricalResponseStatus64.Cancelled, Rc(One, One, One, Zero, One, cancellation.Token),
            FiniteElectricalTransient64.RcRuleId);
        Refused(FiniteElectricalResponseStatus64.Cancelled, Rc(Zero, Zero, Zero, Zero, Zero, cancellation.Token),
            FiniteElectricalTransient64.RcRuleId);
        Refused(FiniteElectricalResponseStatus64.Cancelled, Rlc(Zero, One, One, One, Zero, Zero, cancellation.Token),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.Cancelled, Rlc(Zero, Zero, Zero, Zero, Zero, Zero, cancellation.Token),
            FiniteElectricalTransient64.FreeUnderdampedRlcRuleId);
    }

    [TestMethod]
    public void CompiledApiHasOnlyTheSelectedTypedInputsAndImmutableApproximateResult()
    {
        const BindingFlags facadeFlags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(FiniteElectricalTransient64);
        Assert.IsTrue(facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(4, facade.GetMethods(facadeFlags).Length);
        Assert.AreEqual(4, facade.GetFields(facadeFlags).Length);
        var rcRule = facade.GetField(nameof(FiniteElectricalTransient64.RcRuleId), facadeFlags);
        var rlcRule = facade.GetField(nameof(FiniteElectricalTransient64.FreeUnderdampedRlcRuleId), facadeFlags);
        Assert.IsNotNull(rcRule);
        Assert.IsNotNull(rlcRule);
        Assert.IsTrue(rcRule.IsLiteral);
        Assert.IsTrue(rlcRule.IsLiteral);
        Assert.AreEqual(typeof(string), rcRule.FieldType);
        Assert.AreEqual(typeof(string), rlcRule.FieldType);
        Assert.AreEqual("dw-math-finite-series-rc-1", (string?)rcRule.GetRawConstantValue());
        Assert.AreEqual("dw-math-finite-free-underdamped-series-rlc-1", (string?)rlcRule.GetRawConstantValue());
        var criticalRule = facade.GetField(nameof(FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId), facadeFlags);
        var overdampedRule = facade.GetField(nameof(FiniteElectricalTransient64.FreeOverdampedRlcRuleId), facadeFlags);
        Assert.IsNotNull(criticalRule);
        Assert.IsNotNull(overdampedRule);
        Assert.IsTrue(criticalRule.IsLiteral);
        Assert.IsTrue(overdampedRule.IsLiteral);
        Assert.AreEqual(typeof(string), criticalRule.FieldType);
        Assert.AreEqual(typeof(string), overdampedRule.FieldType);
        Assert.AreEqual("dw-math-finite-free-critical-series-rlc-1", (string?)criticalRule.GetRawConstantValue());
        Assert.AreEqual("dw-math-finite-free-overdamped-series-rlc-1", (string?)overdampedRule.GetRawConstantValue());
        (string Name, Type[] Parameters)[] shapes =
        [
            ("RcConstantSource", [typeof(Resistance), typeof(Capacitance), typeof(Voltage), typeof(ElectricCharge), typeof(Duration), typeof(CancellationToken)]),
            ("FreeUnderdampedRlc", [typeof(Resistance), typeof(Inductance), typeof(Capacitance), typeof(ElectricCharge), typeof(ElectricCurrent), typeof(Duration), typeof(CancellationToken)]),
            ("FreeCriticallyDampedRlc", [typeof(Resistance), typeof(Inductance), typeof(Capacitance), typeof(ElectricCharge), typeof(ElectricCurrent), typeof(Duration), typeof(CancellationToken)]),
            ("FreeOverdampedRlc", [typeof(Resistance), typeof(Inductance), typeof(Capacitance), typeof(ElectricCharge), typeof(ElectricCurrent), typeof(Duration), typeof(CancellationToken)])
        ];
        foreach (var (name, parameters) in shapes)
        {
            var method = facade.GetMethod(name, facadeFlags, null, parameters, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(typeof(FiniteElectricalResponse64), method.ReturnType, name);
            Assert.IsTrue(method.GetParameters()[^1].IsOptional);
            Assert.IsFalse(method.IsGenericMethod);
        }

        CollectionAssert.AreEqual(new[] { "Success", "InvalidInput", "UnsupportedRegime", "ResourceLimit",
            "ConversionRefused", "OutsideQualifiedRange", "NonFiniteResult", "BackendRefused", "Cancelled" },
            Enum.GetNames<FiniteElectricalResponseStatus64>());
        CollectionAssert.AreEqual(Enumerable.Range(1, 9).ToArray(),
            Enum.GetValues<FiniteElectricalResponseStatus64>().Select(x => (int)x).ToArray());

        const BindingFlags resultFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly;
        var resultType = typeof(FiniteElectricalResponse64);
        Assert.IsTrue(resultType.IsClass && resultType.IsSealed);
        Assert.AreEqual(0, resultType.GetConstructors(resultFlags).Length);
        Assert.AreEqual(7, resultType.GetProperties(resultFlags).Length);
        Assert.AreEqual(7, resultType.GetMethods(resultFlags).Length);
        (string Name, Type Type)[] properties =
        [
            ("Status", typeof(FiniteElectricalResponseStatus64)), ("ChargeCoulombs", typeof(double?)),
            ("CurrentAmperes", typeof(double?)), ("RuleId", typeof(string)), ("ProviderId", typeof(string)),
            ("ErrorBoundGuaranteed", typeof(bool)), ("Succeeded", typeof(bool))
        ];
        foreach (var (name, type) in properties)
        {
            var property = resultType.GetProperty(name, resultFlags);
            Assert.IsNotNull(property, name);
            Assert.AreEqual(type, property.PropertyType, name);
            Assert.IsNull(property.SetMethod, name);
        }
        Console.WriteLine("MATH-RS711-TRANSIENT-API|methods=4|resultProperties=7|statuses=9|PASS");
    }

    private static FiniteElectricalResponse64 Rc(ExactRational r, ExactRational c, ExactRational u,
        ExactRational q0, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.RcConstantSource(new Resistance(r), new Capacitance(c), new Voltage(u),
            new ElectricCharge(q0), new Duration(t), token);

    private static FiniteElectricalResponse64 Rlc(ExactRational r, ExactRational l, ExactRational c,
        ExactRational q0, ExactRational i0, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.FreeUnderdampedRlc(new Resistance(r), new Inductance(l), new Capacitance(c),
            new ElectricCharge(q0), new ElectricCurrent(i0), new Duration(t), token);

    private static void CheckSuccess(FiniteElectricalResponse64 actual, string rule,
        double expectedCharge, double expectedCurrent, double tolerance)
    {
        Assert.AreEqual(FiniteElectricalResponseStatus64.Success, actual.Status);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsNotNull(actual.ChargeCoulombs);
        Assert.IsNotNull(actual.CurrentAmperes);
        Assert.IsTrue(global::System.Math.Abs(actual.ChargeCoulombs.Value - expectedCharge) <= tolerance);
        Assert.IsTrue(global::System.Math.Abs(actual.CurrentAmperes.Value - expectedCurrent) <= tolerance);
        Assert.AreEqual(rule, actual.RuleId);
        Assert.AreEqual(ManagedBclSpecialFunctionsProvider64.ProviderIdentity, actual.ProviderId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    private static void Refused(FiniteElectricalResponseStatus64 expected, FiniteElectricalResponse64 actual, string rule)
    {
        Assert.AreEqual(expected, actual.Status);
        Assert.IsFalse(actual.Succeeded);
        Assert.IsNull(actual.ChargeCoulombs);
        Assert.IsNull(actual.CurrentAmperes);
        Assert.AreEqual(rule, actual.RuleId);
        Assert.AreEqual(ManagedBclSpecialFunctionsProvider64.ProviderIdentity, actual.ProviderId);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;
    private static ExactRational Rational(JsonElement row, string property) => ExactRational.ParseInvariant(Text(row, property));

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
        throw new InvalidOperationException("The pinned electrical reference fixture is required.");
    }
}
