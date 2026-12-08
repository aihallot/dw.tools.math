using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16DcElectricalGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";

    [TestMethod]
    public void RetainedOhmOperatorsMatchAllThreeFrozenRows()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "ohm");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var expectedResistance = new Resistance(Rational(row, "left"));
            var expectedCurrent = new ElectricCurrent(Rational(row, "right"));
            var expectedVoltage = new Voltage(Rational(row, "product"));
            Assert.AreEqual(expectedVoltage, expectedResistance * expectedCurrent, Text(row, "id"));
            Assert.AreEqual(expectedVoltage, expectedCurrent * expectedResistance, Text(row, "id"));
            Assert.AreEqual(expectedResistance, expectedVoltage / expectedCurrent, Text(row, "id"));
            if (expectedResistance.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => _ = expectedVoltage / expectedResistance);
            else
                Assert.AreEqual(expectedCurrent, expectedVoltage / expectedResistance, Text(row, "id"));
        }
    }

    [TestMethod]
    public void SignedPowerMatchesAllThreeFrozenRowsAndUniqueInverses()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "signed-power");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var expectedVoltage = new Voltage(Rational(row, "left"));
            var expectedCurrent = new ElectricCurrent(Rational(row, "right"));
            var expectedPower = new ElectricalPower(Rational(row, "product"));
            Assert.AreEqual(expectedPower, ExactDcElectrical.SignedPower(expectedVoltage, expectedCurrent), Text(row, "id"));
            Assert.AreEqual(expectedVoltage, ExactDcElectrical.VoltageFromPower(expectedPower, expectedCurrent), Text(row, "id"));
            if (expectedVoltage.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.CurrentFromPower(expectedPower, expectedVoltage));
            else
                Assert.AreEqual(expectedCurrent, ExactDcElectrical.CurrentFromPower(expectedPower, expectedVoltage), Text(row, "id"));
        }
    }

    [TestMethod]
    public void FourFrozenResistorPairsIncludeBothShortBoundaries()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("seriesParallel").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var first = new Resistance(Rational(row, "r1"));
            var second = new Resistance(Rational(row, "r2"));
            var expectedSeries = new Resistance(Rational(row, "series"));
            var expectedParallel = new Resistance(Rational(row, "parallel"));
            Assert.AreEqual(expectedSeries, ExactDcElectrical.SeriesResistance(first, second), Text(row, "id"));
            Assert.AreEqual(expectedSeries, ExactDcElectrical.SeriesResistance(second, first), Text(row, "id"));
            Assert.AreEqual(expectedParallel, ExactDcElectrical.ParallelResistance(first, second), Text(row, "id"));
            Assert.AreEqual(expectedParallel, ExactDcElectrical.ParallelResistance(second, first), Text(row, "id"));
        }
    }

    [TestMethod]
    public void ThreeFrozenDissipationRowsPreserveNonnegativePowerAndShortRefusal()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("dissipation").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var resistance = new Resistance(Rational(row, "resistance"));
            var current = new ElectricCurrent(Rational(row, "current"));
            var voltage = new Voltage(Rational(row, "voltage"));
            var expected = new DissipatedPower(Rational(row, "power"));
            Assert.AreEqual(expected, ExactDcElectrical.DissipationFromCurrent(resistance, current), Text(row, "id"));
            if (resistance.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.DissipationFromVoltage(resistance, voltage));
            else
                Assert.AreEqual(expected, ExactDcElectrical.DissipationFromVoltage(resistance, voltage), Text(row, "id"));
        }
    }

    [TestMethod]
    public void BothFrozenEnergyTransferRowsMatchAllThreeTypedDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "constant-energy-transfer");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedPower = new ElectricalPower(Rational(row, "left"));
            var expectedDuration = new Duration(Rational(row, "right"));
            var expectedEnergy = new Energy(Rational(row, "product"));
            Assert.AreEqual(expectedEnergy, ExactDcElectrical.EnergyFromConstantPower(expectedPower, expectedDuration), Text(row, "id"));
            Assert.AreEqual(expectedPower, ExactDcElectrical.PowerFromConstantEnergy(expectedEnergy, expectedDuration), Text(row, "id"));
            Assert.AreEqual(expectedDuration, ExactDcElectrical.DurationFromConstantEnergy(expectedEnergy, expectedPower), Text(row, "id"));
        }
    }

    [TestMethod]
    public void SevenFrozenRefusalsAndAdjacentConstantEnergyDomainsAreExecuted()
    {
        using var document = ReadFixture();
        var selected = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") is "ohm" or "signed-power" or "resistor-pair" or "resistive-dissipation").ToArray();
        Assert.AreEqual(7, selected.Length);
        foreach (var row in selected)
        {
            var v = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (Text(row, "id"))
            {
                case "negative-passive-resistance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Resistance(v[0]));
                    break;
                case "zero-ohm-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => _ = new Voltage(v[0]) / new Resistance(v[1]));
                    break;
                case "zero-current-resistance-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => _ = new Voltage(v[0]) / new ElectricCurrent(v[1]));
                    break;
                case "opposed-ohm-inverse":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new Voltage(v[0]) / new ElectricCurrent(v[1]));
                    break;
                case "zero-current-power-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.VoltageFromPower(new ElectricalPower(v[0]), new ElectricCurrent(v[1])));
                    break;
                case "negative-resistor-pair":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactDcElectrical.ParallelResistance(new Resistance(v[0]), new Resistance(v[1])));
                    break;
                case "zero-resistance-voltage-dissipation":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.DissipationFromVoltage(new Resistance(v[0]), new Voltage(v[1])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        var one = ExactRational.One;
        Assert.AreEqual(default(Energy), ExactDcElectrical.EnergyFromConstantPower(default, new Duration(one)));
        Assert.AreEqual(default(ElectricalPower), ExactDcElectrical.PowerFromConstantEnergy(default, new Duration(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactDcElectrical.EnergyFromConstantPower(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactDcElectrical.PowerFromConstantEnergy(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactDcElectrical.DurationFromConstantEnergy(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactDcElectrical.DurationFromConstantEnergy(default, new ElectricalPower(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactDcElectrical.DurationFromConstantEnergy(new Energy(new ExactRational(-1, 1)), new ElectricalPower(one)));
        Console.WriteLine("MATH-RS704-DC-FROZEN-REFUSALS|actual=7|PASS");
    }

    [TestMethod]
    public void ExactBudgetAppliesToAllFamiliesIncludingZeroBranches()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new ElectricalPower(edge), ExactDcElectrical.SignedPower(new Voltage(edge), new ElectricCurrent(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.SignedPower(default, new ElectricCurrent(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.VoltageFromPower(default, new ElectricCurrent(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.CurrentFromPower(new ElectricalPower(oversized), new Voltage(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.SeriesResistance(new Resistance(edge), new Resistance(one)));
        Assert.AreEqual(default(Resistance), ExactDcElectrical.ParallelResistance(default, new Resistance(edge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.ParallelResistance(default, new Resistance(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.ParallelResistance(new Resistance(tinyOversized), default));
        var productEdge = new ExactRational(BigInteger.One << 2048, BigInteger.One);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.ParallelResistance(new Resistance(productEdge), new Resistance(productEdge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.DissipationFromCurrent(default, new ElectricCurrent(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.DissipationFromVoltage(new Resistance(one), new Voltage(edge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.EnergyFromConstantPower(default, new Duration(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.PowerFromConstantEnergy(default, new Duration(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactDcElectrical.DurationFromConstantEnergy(new Energy(oversized), new ElectricalPower(one)));
    }

    [TestMethod]
    public void CompiledFacadeHasExactlyTenTypedSignatures()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactDcElectrical);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(10, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type Left, Type Right)[] shapes =
        [
            ("SignedPower", typeof(ElectricalPower), typeof(Voltage), typeof(ElectricCurrent)),
            ("VoltageFromPower", typeof(Voltage), typeof(ElectricalPower), typeof(ElectricCurrent)),
            ("CurrentFromPower", typeof(ElectricCurrent), typeof(ElectricalPower), typeof(Voltage)),
            ("SeriesResistance", typeof(Resistance), typeof(Resistance), typeof(Resistance)),
            ("ParallelResistance", typeof(Resistance), typeof(Resistance), typeof(Resistance)),
            ("DissipationFromCurrent", typeof(DissipatedPower), typeof(Resistance), typeof(ElectricCurrent)),
            ("DissipationFromVoltage", typeof(DissipatedPower), typeof(Resistance), typeof(Voltage)),
            ("EnergyFromConstantPower", typeof(Energy), typeof(ElectricalPower), typeof(Duration)),
            ("PowerFromConstantEnergy", typeof(ElectricalPower), typeof(Energy), typeof(Duration)),
            ("DurationFromConstantEnergy", typeof(Duration), typeof(Energy), typeof(ElectricalPower))
        ];
        foreach (var (name, result, left, right) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, new[] { left, right }, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        Console.WriteLine("MATH-RS704-DC-API|methods=10|PASS");
    }

    private static JsonElement[] Rows(JsonDocument document, string relation) =>
        document.RootElement.GetProperty("relations").EnumerateArray()
            .Single(x => Text(x, "id") == relation).GetProperty("rows").EnumerateArray().ToArray();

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
