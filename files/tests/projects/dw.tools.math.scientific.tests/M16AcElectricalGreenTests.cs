using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16AcElectricalGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";

    [TestMethod]
    public void AllFourFrozenRowsMatchReactanceAndExactPairComponents()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("impedance").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var resistance = new Resistance(Rational(row, "resistance"));
            var inductance = new Inductance(Rational(row, "inductance"));
            var capacitance = new Capacitance(Rational(row, "capacitance"));
            var angularFrequency = new AngularFrequency(Rational(row, "omega"));
            var expectedInductive = new Reactance(Rational(row, "xl"));
            var expectedCapacitive = new Reactance(Rational(row, "xc"));
            var expectedReal = new Resistance(Rational(row, "real"));
            var expectedImaginary = new Reactance(Rational(row, "imaginary"));
            Assert.AreEqual(expectedInductive, ExactAcElectrical.InductiveReactance(angularFrequency, inductance), Text(row, "id"));
            Assert.AreEqual(expectedCapacitive, ExactAcElectrical.CapacitiveReactanceMagnitude(angularFrequency, capacitance), Text(row, "id"));
            Assert.AreEqual(expectedImaginary, ExactAcElectrical.SeriesReactance(expectedInductive, expectedCapacitive), Text(row, "id"));
            var actual = ExactAcElectrical.SeriesRlcImpedance(resistance, inductance, capacitance, angularFrequency);
            Assert.AreEqual(expectedReal, actual.Real, Text(row, "id"));
            Assert.AreEqual(expectedImaginary, actual.Imaginary, Text(row, "id"));
        }
    }

    [TestMethod]
    public void AllFourFrozenMagnitudeRowsDistinguishRationalAndNonrationalRoots()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("impedance").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        var rationalCount = 0;
        var nonrationalCount = 0;
        foreach (var row in rows)
        {
            var pair = new Impedance(new Resistance(Rational(row, "real")), new Reactance(Rational(row, "imaginary")));
            var expectedSquared = Rational(row, "magnitudeSquared");
            Assert.AreEqual(expectedSquared, ExactAcElectrical.MagnitudeSquared(pair), Text(row, "id"));
            var expectedMagnitude = row.GetProperty("rationalMagnitude");
            var recognized = ExactAcElectrical.TryGetRationalMagnitude(pair, out var actualMagnitude);
            if (expectedMagnitude.ValueKind == JsonValueKind.Null)
            {
                Assert.IsFalse(recognized, Text(row, "id"));
                Assert.AreEqual(ExactRational.Zero, actualMagnitude, Text(row, "id"));
                nonrationalCount++;
            }
            else
            {
                Assert.IsTrue(recognized, Text(row, "id"));
                Assert.AreEqual(ExactRational.ParseInvariant(expectedMagnitude.GetString()!), actualMagnitude, Text(row, "id"));
                rationalCount++;
            }
        }
        Assert.AreEqual(3, rationalCount);
        Assert.AreEqual(1, nonrationalCount);
    }

    [TestMethod]
    public void BothFrozenAcRefusalsAndAdjacentPositiveComponentDomainsAreExecuted()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") == "series-rlc-impedance").ToArray();
        Assert.AreEqual(2, rows.Length);
        var one = ExactRational.One;
        foreach (var row in rows)
        {
            var v = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (Text(row, "id"))
            {
                case "zero-ac-angular-frequency":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesRlcImpedance(
                        default, new Inductance(one), new Capacitance(one), new AngularFrequency(v[0])));
                    break;
                case "zero-ac-capacitance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.CapacitiveReactanceMagnitude(
                        new AngularFrequency(v[1]), new Capacitance(v[0])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        var omega = new AngularFrequency(one);
        var negative = new ExactRational(-1, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.InductiveReactance(default, new Inductance(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.CapacitiveReactanceMagnitude(default, new Capacitance(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.InductiveReactance(omega, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.CapacitiveReactanceMagnitude(omega, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesRlcImpedance(default, default, new Capacitance(one), omega));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesRlcImpedance(default, new Inductance(one), default, omega));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesReactance(default, new Reactance(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesReactance(new Reactance(one), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesReactance(new Reactance(negative), new Reactance(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactAcElectrical.SeriesReactance(new Reactance(one), new Reactance(negative)));
        Console.WriteLine("MATH-RS707-AC-FROZEN-REFUSALS|actual=2|PASS");
    }

    [TestMethod]
    public void ZeroPairFractionalMagnitudeAndLosslessResonanceRemainExact()
    {
        Assert.AreEqual(ExactRational.Zero, ExactAcElectrical.MagnitudeSquared(default));
        Assert.IsTrue(ExactAcElectrical.TryGetRationalMagnitude(default, out var zero));
        Assert.AreEqual(ExactRational.Zero, zero);
        var one = ExactRational.One;
        var resonant = ExactAcElectrical.SeriesRlcImpedance(default, new Inductance(one), new Capacitance(one), new AngularFrequency(one));
        Assert.AreEqual(default(Impedance), resonant);

        var pair = new Impedance(new Resistance(new ExactRational(3, 2)), new Reactance(new ExactRational(-2, 1)));
        Assert.AreEqual(new ExactRational(25, 4), ExactAcElectrical.MagnitudeSquared(pair));
        Assert.IsTrue(ExactAcElectrical.TryGetRationalMagnitude(pair, out var magnitude));
        Assert.AreEqual(new ExactRational(5, 2), magnitude);
        var positive = new Impedance(pair.Real, new Reactance(new ExactRational(2, 1)));
        Assert.IsTrue(ExactAcElectrical.TryGetRationalMagnitude(positive, out var positiveMagnitude));
        Assert.AreEqual(new ExactRational(5, 2), positiveMagnitude);
    }

    [TestMethod]
    public void ExactBudgetAppliesToAllComponentsEvenAtResonanceAndZeroPairBranches()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new Reactance(edge), ExactAcElectrical.InductiveReactance(new AngularFrequency(edge), new Inductance(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.InductiveReactance(new AngularFrequency(oversized), new Inductance(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.InductiveReactance(new AngularFrequency(edge), new Inductance(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.CapacitiveReactanceMagnitude(new AngularFrequency(one), new Capacitance(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.SeriesReactance(new Reactance(edge), new Reactance(edge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.SeriesReactance(new Reactance(one), new Reactance(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.SeriesRlcImpedance(new Resistance(oversized),
            new Inductance(one), new Capacitance(one), new AngularFrequency(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.MagnitudeSquared(new Impedance(new Resistance(edge), default)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.MagnitudeSquared(new Impedance(default, new Reactance(tinyOversized))));
        var tooLarge = new Impedance(default, new Reactance(oversized));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactAcElectrical.TryGetRationalMagnitude(tooLarge, out _));
    }

    [TestMethod]
    public void CompiledFacadeHasExactlySixTypedSignatures()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactAcElectrical);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(6, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type[] Parameters)[] shapes =
        [
            ("InductiveReactance", typeof(Reactance), [typeof(AngularFrequency), typeof(Inductance)]),
            ("CapacitiveReactanceMagnitude", typeof(Reactance), [typeof(AngularFrequency), typeof(Capacitance)]),
            ("SeriesReactance", typeof(Reactance), [typeof(Reactance), typeof(Reactance)]),
            ("SeriesRlcImpedance", typeof(Impedance), [typeof(Resistance), typeof(Inductance), typeof(Capacitance), typeof(AngularFrequency)]),
            ("MagnitudeSquared", typeof(ExactRational), [typeof(Impedance)]),
            ("TryGetRationalMagnitude", typeof(bool), [typeof(Impedance), typeof(ExactRational).MakeByRefType()])
        ];
        foreach (var (name, result, parameters) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, parameters, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        var recognition = facade.GetMethod("TryGetRationalMagnitude", flags);
        Assert.IsNotNull(recognition);
        Assert.IsTrue(recognition.GetParameters()[1].IsOut);
        Console.WriteLine("MATH-RS707-AC-API|methods=6|PASS");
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
