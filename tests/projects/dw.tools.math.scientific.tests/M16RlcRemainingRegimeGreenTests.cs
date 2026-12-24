using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16RlcRemainingRegimeGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-critical-overdamped-rlc-oracles-rs710.json";
    private static readonly ExactRational One = ExactRational.One;
    private static readonly ExactRational Zero = ExactRational.Zero;
    private static readonly ExactRational Two = new(2, 1);
    private static readonly ExactRational Three = new(3, 1);
    private static readonly ExactRational Half = new(1, 2);

    [TestMethod]
    public void ActualCriticalResponseMatchesFiveFrozenRows()
    {
        using var document = ReadFixture();
        var tolerance = document.RootElement.GetProperty("absoluteTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("critical").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
            CheckRow(row, Critical(row), FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId, tolerance);
    }

    [TestMethod]
    public void ActualOverdampedResponseMatchesEightFrozenRows()
    {
        using var document = ReadFixture();
        var tolerance = document.RootElement.GetProperty("absoluteTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("overdamped").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        foreach (var row in rows)
            CheckRow(row, Overdamped(row), FiniteElectricalTransient64.FreeOverdampedRlcRuleId, tolerance);
    }

    [TestMethod]
    public void AllEightFrozenRegimeSeparationAndRangeRefusalsAreActual()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        foreach (var row in rows)
        {
            var expected = Enum.Parse<FiniteElectricalResponseStatus64>(Text(row, "status"));
            switch (Text(row, "model"))
            {
                case "critical":
                    Refused(expected, Critical(row), FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
                    break;
                case "overdamped":
                    Refused(expected, Overdamped(row), FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
                    break;
                default:
                    throw new InvalidDataException("Unexpected model " + Text(row, "model"));
            }
        }
        Console.WriteLine("MATH-RS711-RLC-FROZEN-REFUSALS|actual=8|PASS");
    }

    [TestMethod]
    public void InitialBranchesPreserveIndependentSignedStateAndModelAdmission()
    {
        var q = new ExactRational(-7, 2);
        var i = new ExactRational(5, 3);
        CheckSuccess(Critical(Two, One, One, q, i, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId, -3.5d, 5d / 3d, 0d);
        CheckSuccess(Overdamped(Three, One, Half, q, i, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId, -3.5d, 5d / 3d, 0d);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Critical(Two, Zero, One, q, i, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Critical(Two, One, Zero, q, i, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Overdamped(Three, Zero, Half, q, i, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.InvalidInput, Overdamped(Three, One, Zero, q, i, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.UnsupportedRegime, Critical(Zero, One, One, q, i, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.UnsupportedRegime, Overdamped(Zero, One, One, q, i, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
    }

    [TestMethod]
    public void RestrictedPrimitiveAndDerivedConversionIsNotBypassedAtInitialTime()
    {
        var largest = (BigInteger.One << 53) - BigInteger.One;
        var accepted = new ExactRational(1, largest);
        var tooWide = new ExactRational(1, BigInteger.One << 53);
        var tooWideNumerator = new ExactRational((BigInteger.One << 53) + BigInteger.One, largest);
        Assert.IsTrue(Critical(Two, One, One, accepted, Zero, Zero).Succeeded);
        // Alpha=1, betaSquared=1/2; the derived numerator preserves the admitted 53-bit denominator.
        Assert.IsTrue(Overdamped(Two, One, Two, accepted, Zero, Zero).Succeeded);
        foreach (var value in new[] { tooWide, tooWideNumerator })
        {
            Refused(FiniteElectricalResponseStatus64.ConversionRefused, Critical(Two, One, One, value, Zero, Zero),
                FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
            Refused(FiniteElectricalResponseStatus64.ConversionRefused, Overdamped(Two, One, Two, value, Zero, Zero),
                FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        }
        var q = new ExactRational(1, BigInteger.One << 27);
        var i = new ExactRational(1, (BigInteger.One << 27) + BigInteger.One);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused, Critical(Two, One, One, q, i, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused, Overdamped(Two, One, Two, q, i, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
    }

    [TestMethod]
    public void ExactResourceBoundaryPrecedesConversionAndRegimeChecks()
    {
        var atBudget = new ExactRational(1, BigInteger.One << 4095);
        var aboveBudget = new ExactRational(1, BigInteger.One << 4096);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused, Critical(Two, One, One, atBudget, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.ConversionRefused, Overdamped(Two, One, Two, atBudget, Zero, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.ResourceLimit, Critical(Two, One, One, aboveBudget, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.ResourceLimit, Overdamped(Two, One, Two, aboveBudget, Zero, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.ResourceLimit, Critical(Zero, atBudget, atBudget, One, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.ResourceLimit, Overdamped(Zero, atBudget, atBudget, One, Zero, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
    }

    [TestMethod]
    public void PrimitiveAndDerivedMagnitudeCapsPreserveNonpartialResults()
    {
        var primitive = new ExactRational(1_000_000, 1);
        var outside = new ExactRational(1_000_001, 1);
        CheckSuccess(Critical(Two, One, One, primitive, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId, 1e6d, 0d, 0d);
        CheckSuccess(Overdamped(Three, One, Half, primitive, Zero, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId, 1e6d, 0d, 0d);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange, Critical(Two, One, One, outside, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange, Overdamped(Three, One, Half, outside, Zero, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        var tiny = new ExactRational(1, 1_000_000_000_000L);
        CheckSuccess(Critical(Two, tiny, tiny, One, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId, 1d, 0d, 0d);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange, Critical(Two, tiny, tiny, Two, Zero, Zero),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        // Natural frequency squared exceeds the overdamped conversion profile;
        // betaSquared is also above the admitted upper limit.
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange, Overdamped(Three, tiny, tiny, One, Zero, Zero),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
    }

    [TestMethod]
    public void ExactAndRoundedDecayArgumentEdgesAreRespected()
    {
        Assert.IsTrue(Critical(Two, One, One, One, Zero, new ExactRational(20, 1)).Succeeded);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Critical(Two, One, One, One, Zero, new ExactRational(20_000_001, 1_000_000)),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Assert.IsTrue(Overdamped(Three, One, Half, One, Zero, new ExactRational(10, 1)).Succeeded);
        Refused(FiniteElectricalResponseStatus64.OutsideQualifiedRange,
            Overdamped(Three, One, Half, One, Zero, new ExactRational(10_000_001, 1_000_000)),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
    }

    [TestMethod]
    public void NonzeroTimeLargeCriticalStateRemainsFiniteAndWithinResultCap()
    {
        var tiny = new ExactRational(1, 1_000_000_000_000L);
        var actual = Critical(Two, tiny, tiny, One, Zero, tiny);
        Assert.AreEqual(FiniteElectricalResponseStatus64.Success, actual.Status);
        Assert.IsTrue(actual.Succeeded);
        Assert.IsNotNull(actual.ChargeCoulombs);
        Assert.IsNotNull(actual.CurrentAmperes);
        Assert.AreEqual(0.7357588823428847d, actual.ChargeCoulombs.Value, 1e-12d);
        // q=(1+alpha*t)e^(-alpha*t), i=-alpha^2*t*e^(-alpha*t).
        Assert.AreEqual(-367879441171.4423d, actual.CurrentAmperes.Value, 1e-3d);
        Assert.IsTrue(global::System.Math.Abs(actual.CurrentAmperes.Value) <= 1e12d);
        Assert.IsFalse(actual.ErrorBoundGuaranteed);
    }

    [TestMethod]
    public void BothNewRegimesPreservePreCancellationAndAtomicRefusal()
    {
        using var source = new CancellationTokenSource();
        source.Cancel();
        Refused(FiniteElectricalResponseStatus64.Cancelled, Critical(Two, One, One, One, Zero, One, source.Token),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.Cancelled, Overdamped(Three, One, Half, One, Zero, One, source.Token),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.Cancelled, Critical(Zero, Zero, Zero, Zero, Zero, Zero, source.Token),
            FiniteElectricalTransient64.FreeCriticallyDampedRlcRuleId);
        Refused(FiniteElectricalResponseStatus64.Cancelled, Overdamped(Zero, Zero, Zero, Zero, Zero, Zero, source.Token),
            FiniteElectricalTransient64.FreeOverdampedRlcRuleId);
    }

    private static FiniteElectricalResponse64 Critical(JsonElement row) =>
        Critical(Rational(row, "resistance"), Rational(row, "inductance"), Rational(row, "capacitance"),
            Rational(row, "initialCharge"), Rational(row, "initialCurrent"), Rational(row, "time"));

    private static FiniteElectricalResponse64 Overdamped(JsonElement row) =>
        Overdamped(Rational(row, "resistance"), Rational(row, "inductance"), Rational(row, "capacitance"),
            Rational(row, "initialCharge"), Rational(row, "initialCurrent"), Rational(row, "time"));

    private static FiniteElectricalResponse64 Critical(ExactRational r, ExactRational l, ExactRational c,
        ExactRational q, ExactRational i, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.FreeCriticallyDampedRlc(new Resistance(r), new Inductance(l), new Capacitance(c),
            new ElectricCharge(q), new ElectricCurrent(i), new Duration(t), token);

    private static FiniteElectricalResponse64 Overdamped(ExactRational r, ExactRational l, ExactRational c,
        ExactRational q, ExactRational i, ExactRational t, CancellationToken token = default) =>
        FiniteElectricalTransient64.FreeOverdampedRlc(new Resistance(r), new Inductance(l), new Capacitance(c),
            new ElectricCharge(q), new ElectricCurrent(i), new Duration(t), token);

    private static void CheckRow(JsonElement row, FiniteElectricalResponse64 actual, string rule, double tolerance)
    {
        Assert.IsTrue(actual.Succeeded, Text(row, "id"));
        CheckSuccess(actual, rule, row.GetProperty("charge").GetDouble(), row.GetProperty("current").GetDouble(), tolerance);
    }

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
        throw new InvalidOperationException("The pinned remaining-regime reference fixture is required.");
    }
}
