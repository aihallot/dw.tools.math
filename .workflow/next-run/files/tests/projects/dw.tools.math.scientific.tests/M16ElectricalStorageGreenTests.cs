using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ElectricalStorageGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";

    [TestMethod]
    public void TransportedChargeMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "transported-charge");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new ElectricCurrent(Rational(row, "left"));
            var expectedRight = new Duration(Rational(row, "right"));
            var expectedProduct = new ElectricCharge(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectricalStorage.TransportedCharge(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedLeft, ExactElectricalStorage.CurrentFromTransportedCharge(expectedProduct, expectedRight), Text(row, "id"));
            if (expectedLeft.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.DurationFromTransportedCharge(expectedProduct, expectedLeft));
            else
                Assert.AreEqual(expectedRight, ExactElectricalStorage.DurationFromTransportedCharge(expectedProduct, expectedLeft), Text(row, "id"));
        }
    }

    [TestMethod]
    public void CapacitorChargeMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "capacitor-charge");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new Capacitance(Rational(row, "left"));
            var expectedRight = new Voltage(Rational(row, "right"));
            var expectedProduct = new ElectricCharge(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectricalStorage.CapacitorCharge(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedRight, ExactElectricalStorage.VoltageFromCapacitorCharge(expectedProduct, expectedLeft), Text(row, "id"));
            if (expectedRight.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.CapacitanceFromChargeAndVoltage(expectedProduct, expectedRight));
            else
                Assert.AreEqual(expectedLeft, ExactElectricalStorage.CapacitanceFromChargeAndVoltage(expectedProduct, expectedRight), Text(row, "id"));
        }
    }

    [TestMethod]
    public void InductorFluxLinkageMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "inductor-linkage");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new Inductance(Rational(row, "left"));
            var expectedRight = new ElectricCurrent(Rational(row, "right"));
            var expectedProduct = new FluxLinkage(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectricalStorage.InductorFluxLinkage(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedRight, ExactElectricalStorage.CurrentFromFluxLinkage(expectedProduct, expectedLeft), Text(row, "id"));
            if (expectedRight.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.InductanceFromFluxLinkage(expectedProduct, expectedRight));
            else
                Assert.AreEqual(expectedLeft, ExactElectricalStorage.InductanceFromFluxLinkage(expectedProduct, expectedRight), Text(row, "id"));
        }
    }

    [TestMethod]
    public void InductorVoltageMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "passive-inductor-voltage");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new Inductance(Rational(row, "left"));
            var expectedRight = new ElectricCurrentRate(Rational(row, "right"));
            var expectedProduct = new Voltage(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectricalStorage.InductorVoltage(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedRight, ExactElectricalStorage.CurrentRateFromInductorVoltage(expectedProduct, expectedLeft), Text(row, "id"));
            if (expectedRight.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.InductanceFromVoltageAndRate(expectedProduct, expectedRight));
            else
                Assert.AreEqual(expectedLeft, ExactElectricalStorage.InductanceFromVoltageAndRate(expectedProduct, expectedRight), Text(row, "id"));
        }
    }

    [TestMethod]
    public void RcTimeConstantMatchesBothFrozenRowsInAllAdmissibleDirections()
    {
        using var document = ReadFixture();
        var rows = Rows(document, "rc-time-constant");
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var expectedLeft = new Resistance(Rational(row, "left"));
            var expectedRight = new Capacitance(Rational(row, "right"));
            var expectedProduct = new Duration(Rational(row, "product"));
            Assert.AreEqual(expectedProduct, ExactElectricalStorage.RcTimeConstant(expectedLeft, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedLeft, ExactElectricalStorage.ResistanceFromRcTimeConstant(expectedProduct, expectedRight), Text(row, "id"));
            Assert.AreEqual(expectedRight, ExactElectricalStorage.CapacitanceFromRcTimeConstant(expectedProduct, expectedLeft), Text(row, "id"));
        }
    }

    [TestMethod]
    public void FourFrozenStoredEnergyRowsPreserveNonnegativeResultAndSignedInputs()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("storedEnergy").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var element = Rational(row, "value");
            var component = Rational(row, "component");
            var expected = new Energy(Rational(row, "energy"));
            switch (Text(row, "element"))
            {
                case "capacitance":
                    Assert.AreEqual(expected, ExactElectricalStorage.CapacitorStoredEnergy(new Capacitance(element), new Voltage(component)), Text(row, "id"));
                    break;
                case "inductance":
                    Assert.AreEqual(expected, ExactElectricalStorage.InductorStoredEnergy(new Inductance(element), new ElectricCurrent(component)), Text(row, "id"));
                    break;
                default:
                    throw new InvalidDataException("Unexpected element " + Text(row, "element"));
            }
            Assert.IsTrue(expected.BaseValue.Numerator.Sign >= 0);
        }
    }

    [TestMethod]
    public void SevenFrozenRefusalsAndAdjacentPositiveModelDomainsAreExecuted()
    {
        using var document = ReadFixture();
        var selected = document.RootElement.GetProperty("expectedRefusals").EnumerateArray()
            .Where(x => Text(x, "model") is "transported-charge" or "capacitor-charge" or "inductor-linkage" or "stored-energy").ToArray();
        Assert.AreEqual(7, selected.Length);
        foreach (var row in selected)
        {
            var v = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            switch (Text(row, "id"))
            {
                case "zero-charge-interval":
                case "negative-charge-interval":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CurrentFromTransportedCharge(new ElectricCharge(v[0]), new Duration(v[1])));
                    break;
                case "zero-capacitance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CapacitorCharge(new Capacitance(v[0]), new Voltage(v[1])));
                    break;
                case "zero-voltage-capacitance-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.CapacitanceFromChargeAndVoltage(new ElectricCharge(v[0]), new Voltage(v[1])));
                    break;
                case "zero-inductance":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.InductorFluxLinkage(new Inductance(v[0]), new ElectricCurrent(v[1])));
                    break;
                case "zero-current-inductance-inverse":
                    Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.InductanceFromFluxLinkage(new FluxLinkage(v[0]), new ElectricCurrent(v[1])));
                    break;
                case "negative-element-energy":
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CapacitorStoredEnergy(new Capacitance(v[0]), new Voltage(v[1])));
                    Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.InductorStoredEnergy(new Inductance(v[0]), new ElectricCurrent(v[1])));
                    break;
                default:
                    throw new InvalidDataException("Unexpected refusal " + Text(row, "id"));
            }
        }
        var one = ExactRational.One;
        var negative = new ExactRational(-1, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.TransportedCharge(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.DurationFromTransportedCharge(default, new ElectricCurrent(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.DurationFromTransportedCharge(new ElectricCharge(negative), new ElectricCurrent(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.VoltageFromCapacitorCharge(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.CapacitanceFromChargeAndVoltage(new ElectricCharge(negative), new Voltage(one)));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.CapacitanceFromChargeAndVoltage(default, new Voltage(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CurrentFromFluxLinkage(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.InductanceFromFluxLinkage(new FluxLinkage(negative), new ElectricCurrent(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.InductorVoltage(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CurrentRateFromInductorVoltage(default, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.InductanceFromVoltageAndRate(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactElectricalStorage.InductanceFromVoltageAndRate(new Voltage(negative), new ElectricCurrentRate(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CapacitorStoredEnergy(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.InductorStoredEnergy(default, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.RcTimeConstant(default, new Capacitance(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.RcTimeConstant(new Resistance(one), default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.ResistanceFromRcTimeConstant(default, new Capacitance(one)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactElectricalStorage.CapacitanceFromRcTimeConstant(default, new Resistance(one)));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.ResistanceFromRcTimeConstant(new Duration(one), default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactElectricalStorage.CapacitanceFromRcTimeConstant(new Duration(one), default));
        Console.WriteLine("MATH-RS705-STORAGE-FROZEN-REFUSALS|actual=7|PASS");
    }

    [TestMethod]
    public void ExactBudgetAppliesToStorageTransportAndRcFamilies()
    {
        var one = ExactRational.One;
        var edge = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var tinyOversized = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        Assert.AreEqual(new ElectricCharge(edge), ExactElectricalStorage.TransportedCharge(new ElectricCurrent(edge), new Duration(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.TransportedCharge(default, new Duration(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CurrentFromTransportedCharge(default, new Duration(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.DurationFromTransportedCharge(new ElectricCharge(oversized), new ElectricCurrent(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CapacitorCharge(new Capacitance(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.VoltageFromCapacitorCharge(default, new Capacitance(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CapacitanceFromChargeAndVoltage(new ElectricCharge(oversized), new Voltage(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.InductorFluxLinkage(new Inductance(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CurrentFromFluxLinkage(default, new Inductance(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.InductanceFromFluxLinkage(new FluxLinkage(oversized), new ElectricCurrent(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.InductorVoltage(new Inductance(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CurrentRateFromInductorVoltage(default, new Inductance(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.InductanceFromVoltageAndRate(new Voltage(oversized), new ElectricCurrentRate(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CapacitorStoredEnergy(new Capacitance(one), new Voltage(edge)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.InductorStoredEnergy(new Inductance(oversized), default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.RcTimeConstant(new Resistance(edge), new Capacitance(new ExactRational(2, 1))));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.ResistanceFromRcTimeConstant(new Duration(one), new Capacitance(tinyOversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactElectricalStorage.CapacitanceFromRcTimeConstant(new Duration(oversized), new Resistance(one)));
    }

    [TestMethod]
    public void CompiledFacadeHasExactlySeventeenTypedSignatures()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var facade = typeof(ExactElectricalStorage);
        Assert.IsTrue(facade.IsPublic && facade.IsAbstract && facade.IsSealed);
        Assert.AreEqual(17, facade.GetMethods(flags).Length);
        (string Name, Type Result, Type Left, Type Right)[] shapes =
        [
            ("TransportedCharge", typeof(ElectricCharge), typeof(ElectricCurrent), typeof(Duration)),
            ("CurrentFromTransportedCharge", typeof(ElectricCurrent), typeof(ElectricCharge), typeof(Duration)),
            ("DurationFromTransportedCharge", typeof(Duration), typeof(ElectricCharge), typeof(ElectricCurrent)),
            ("CapacitorCharge", typeof(ElectricCharge), typeof(Capacitance), typeof(Voltage)),
            ("VoltageFromCapacitorCharge", typeof(Voltage), typeof(ElectricCharge), typeof(Capacitance)),
            ("CapacitanceFromChargeAndVoltage", typeof(Capacitance), typeof(ElectricCharge), typeof(Voltage)),
            ("InductorFluxLinkage", typeof(FluxLinkage), typeof(Inductance), typeof(ElectricCurrent)),
            ("CurrentFromFluxLinkage", typeof(ElectricCurrent), typeof(FluxLinkage), typeof(Inductance)),
            ("InductanceFromFluxLinkage", typeof(Inductance), typeof(FluxLinkage), typeof(ElectricCurrent)),
            ("InductorVoltage", typeof(Voltage), typeof(Inductance), typeof(ElectricCurrentRate)),
            ("CurrentRateFromInductorVoltage", typeof(ElectricCurrentRate), typeof(Voltage), typeof(Inductance)),
            ("InductanceFromVoltageAndRate", typeof(Inductance), typeof(Voltage), typeof(ElectricCurrentRate)),
            ("RcTimeConstant", typeof(Duration), typeof(Resistance), typeof(Capacitance)),
            ("ResistanceFromRcTimeConstant", typeof(Resistance), typeof(Duration), typeof(Capacitance)),
            ("CapacitanceFromRcTimeConstant", typeof(Capacitance), typeof(Duration), typeof(Resistance)),
            ("CapacitorStoredEnergy", typeof(Energy), typeof(Capacitance), typeof(Voltage)),
            ("InductorStoredEnergy", typeof(Energy), typeof(Inductance), typeof(ElectricCurrent))
        ];
        foreach (var (name, result, left, right) in shapes)
        {
            var method = facade.GetMethod(name, flags, null, new[] { left, right }, null);
            Assert.IsNotNull(method, name);
            Assert.AreEqual(result, method.ReturnType, name);
            Assert.IsFalse(method.IsGenericMethod, name);
        }
        Console.WriteLine("MATH-RS705-STORAGE-API|methods=17|PASS");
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
