using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Independent analytic reference integrity and retained underdamped boundary, not new response qualification.</summary>
[TestClass]
public sealed class M16RlcRemainingRegimeContractTests
{
    private const string OraclePath = "docs/planning/evidence/m16-critical-overdamped-rlc-oracles-rs710.json";
    private static readonly ExactRational One = ExactRational.One;
    private static readonly ExactRational Zero = ExactRational.Zero;

    [TestMethod]
    public void FrozenExactParameterIdentitiesDistinguishRepeatedAndDistinctRoots()
    {
        using var document = ReadFixture();
        var critical = document.RootElement.GetProperty("critical").EnumerateArray().ToArray();
        var overdamped = document.RootElement.GetProperty("overdamped").EnumerateArray().ToArray();
        Assert.AreEqual(5, critical.Length);
        Assert.AreEqual(8, overdamped.Length);
        foreach (var row in critical.Concat(overdamped))
        {
            var (alpha, naturalSquared, betaSquared) = Parameters(row);
            Assert.AreEqual(Rational(row, "alpha"), alpha, Text(row, "id"));
            Assert.AreEqual(Rational(row, "naturalSquared"), naturalSquared, Text(row, "id"));
            Assert.AreEqual(Rational(row, "betaSquared"), betaSquared, Text(row, "id"));
        }
        foreach (var row in critical)
            Assert.AreEqual(Zero, Rational(row, "betaSquared"));
        foreach (var row in overdamped)
            Assert.IsTrue(Rational(row, "betaSquared") > Zero);
        Assert.AreEqual(13, critical.Concat(overdamped).Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
    }

    [TestMethod]
    public void CriticalRepeatedRootAnalyticReferenceMatchesFiveFrozenRows()
    {
        using var document = ReadFixture();
        var tolerance = document.RootElement.GetProperty("absoluteTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("critical").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        foreach (var row in rows)
        {
            var alpha = Binary(Rational(row, "alpha"));
            var q0 = Binary(Rational(row, "initialCharge"));
            var i0 = Binary(Rational(row, "initialCurrent"));
            var t = Binary(Rational(row, "time"));
            var b = i0 + alpha * q0;
            var h = q0 + b * t;
            var decay = global::System.Math.Exp(-alpha * t);
            Compare(row, "charge", decay * h, tolerance);
            Compare(row, "current", decay * (b - alpha * h), tolerance);
        }
    }

    [TestMethod]
    public void IndependentHyperbolicReferenceMatchesEightFrozenOverdampedRows()
    {
        using var document = ReadFixture();
        var tolerance = document.RootElement.GetProperty("absoluteTolerance").GetDouble();
        var rows = document.RootElement.GetProperty("overdamped").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        foreach (var row in rows)
        {
            var alpha = Binary(Rational(row, "alpha"));
            var beta = global::System.Math.Sqrt(Binary(Rational(row, "betaSquared")));
            var q0 = Binary(Rational(row, "initialCharge"));
            var i0 = Binary(Rational(row, "initialCurrent"));
            var t = Binary(Rational(row, "time"));
            var b = i0 + alpha * q0;
            var cosh = global::System.Math.Cosh(beta * t);
            var sinh = global::System.Math.Sinh(beta * t);
            var h = q0 * cosh + (b / beta) * sinh;
            var decay = global::System.Math.Exp(-alpha * t);
            Compare(row, "charge", decay * h, tolerance);
            Compare(row, "current", decay * (-alpha * h + beta * q0 * sinh + b * cosh), tolerance);
        }
    }

    [TestMethod]
    public void EightProspectiveRefusalsHaveExactIndependentBoundaryWitnesses()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        foreach (var row in rows)
        {
            var (alpha, _, betaSquared) = Parameters(row);
            Assert.AreEqual(Rational(row, "betaSquared"), betaSquared, Text(row, "id"));
            var t = Rational(row, "time");
            var a = alpha * t;
            var twenty = new ExactRational(20, 1);
            var absoluteFloor = new ExactRational(1, 1_000_000_000_000L);
            var relativeFloor = new ExactRational(1, 1_000_000L);
            switch (Text(row, "reason"))
            {
                case "critical-regime":
                    Assert.AreNotEqual(Zero, betaSquared);
                    Assert.AreEqual("UnsupportedRegime", Text(row, "status"));
                    break;
                case "overdamped-regime":
                    Assert.IsTrue(betaSquared <= Zero);
                    Assert.AreEqual("UnsupportedRegime", Text(row, "status"));
                    break;
                case "critical-argument":
                    Assert.AreEqual(Zero, betaSquared);
                    Assert.IsTrue(a > twenty);
                    Assert.AreEqual("OutsideQualifiedRange", Text(row, "status"));
                    break;
                case "relative-separation":
                    Assert.IsTrue(betaSquared >= absoluteFloor);
                    Assert.IsTrue(betaSquared < alpha * alpha * relativeFloor);
                    Assert.AreEqual("OutsideQualifiedRange", Text(row, "status"));
                    break;
                case "absolute-separation":
                    Assert.IsTrue(betaSquared > Zero && betaSquared < absoluteFloor);
                    Assert.IsTrue(betaSquared >= alpha * alpha * relativeFloor);
                    Assert.AreEqual("OutsideQualifiedRange", Text(row, "status"));
                    break;
                case "fast-argument":
                    Assert.IsTrue(a <= twenty);
                    Assert.IsTrue(betaSquared * t * t > (twenty - a) * (twenty - a));
                    Assert.AreEqual("OutsideQualifiedRange", Text(row, "status"));
                    break;
                default:
                    throw new InvalidDataException("Unexpected reference refusal " + Text(row, "id"));
            }
        }
        Assert.AreEqual(8, rows.Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual("expected-only-not-admitted", Text(document.RootElement, "status"));
    }

    [TestMethod]
    public void ExistingUnderdampedEntryPointStillRefusesAllThirteenOtherRegimeRows()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("critical").EnumerateArray()
            .Concat(document.RootElement.GetProperty("overdamped").EnumerateArray()).ToArray();
        Assert.AreEqual(13, rows.Length);
        foreach (var row in rows)
        {
            var actual = FiniteElectricalTransient64.FreeUnderdampedRlc(
                new Resistance(Rational(row, "resistance")), new Inductance(Rational(row, "inductance")),
                new Capacitance(Rational(row, "capacitance")), new ElectricCharge(Rational(row, "initialCharge")),
                new ElectricCurrent(Rational(row, "initialCurrent")), new Duration(Rational(row, "time")));
            Assert.AreEqual(FiniteElectricalResponseStatus64.UnsupportedRegime, actual.Status, Text(row, "id"));
            Assert.IsFalse(actual.Succeeded);
            Assert.IsNull(actual.ChargeCoulombs);
            Assert.IsNull(actual.CurrentAmperes);
            Assert.IsFalse(actual.ErrorBoundGuaranteed);
        }
        Console.WriteLine("MATH-RS710-RLC-RETAINED-REGIME|actualUnderdampedRefusals=13|newRegimeApi=false|PASS");
    }

    private static (ExactRational Alpha, ExactRational NaturalSquared, ExactRational BetaSquared) Parameters(JsonElement row)
    {
        var alpha = Rational(row, "resistance") / (new ExactRational(2, 1) * Rational(row, "inductance"));
        var naturalSquared = One / (Rational(row, "inductance") * Rational(row, "capacitance"));
        return (alpha, naturalSquared, alpha * alpha - naturalSquared);
    }

    private static double Binary(ExactRational value) => (double)value.Numerator / (double)value.Denominator;

    private static void Compare(JsonElement row, string property, double actual, double tolerance)
    {
        var expected = row.GetProperty(property).GetDouble();
        Assert.IsTrue(double.IsFinite(actual));
        Assert.IsTrue(global::System.Math.Abs(expected - actual) <= tolerance,
            Text(row, "id") + "/" + property);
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
