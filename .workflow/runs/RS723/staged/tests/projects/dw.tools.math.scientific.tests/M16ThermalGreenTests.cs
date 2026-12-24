using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ThermalGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void CapacityMatchesFrozenRowsAndBothPositiveInverses()
    {
        using var doc = ReadFixture();
        var rows = RelationRows(doc, "heat-capacity");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var expectedMass = new Mass(R(row, "left"));
            var expectedSpecific = new SpecificHeatCapacity(R(row, "right"));
            var expectedCapacity = new HeatCapacity(R(row, "product"));
            Assert.AreEqual(expectedCapacity, ExactThermalRelations.CapacityFromMass(expectedMass, expectedSpecific), Id(row));
            Assert.AreEqual(expectedMass, ExactThermalRelations.MassFromCapacity(expectedCapacity, expectedSpecific), Id(row));
            Assert.AreEqual(expectedSpecific, ExactThermalRelations.SpecificCapacityFromMass(expectedCapacity, expectedMass), Id(row));
        }
    }

    [TestMethod]
    public void SensibleHeatMatchesFrozenRowsAndOnlyUniqueInverses()
    {
        using var doc = ReadFixture();
        var rows = RelationRows(doc, "sensible-heat");
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var expectedCapacity = new HeatCapacity(R(row, "left"));
            var expectedInterval = new TemperatureInterval(R(row, "right"));
            var expectedHeat = new HeatTransfer(R(row, "product"));
            Assert.AreEqual(expectedHeat, ExactThermalRelations.SensibleHeat(expectedCapacity, expectedInterval), Id(row));
            Assert.AreEqual(expectedInterval, ExactThermalRelations.IntervalFromHeat(expectedHeat, expectedCapacity), Id(row));
            if (expectedInterval.BaseValue == ExactRational.Zero)
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactThermalRelations.CapacityFromHeat(expectedHeat, expectedInterval));
            else
                Assert.AreEqual(expectedCapacity, ExactThermalRelations.CapacityFromHeat(expectedHeat, expectedInterval), Id(row));
        }
    }

    [TestMethod]
    public void CalorimetryMatchesHeatingCoolingAndUnchangedTemperature()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("calorimetry").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var mass = new Mass(R(row, "mass"));
            var specific = new SpecificHeatCapacity(R(row, "specificHeat"));
            var initial = new AbsoluteTemperature(R(row, "initialK"));
            var final = new AbsoluteTemperature(R(row, "finalK"));
            var expectedCapacity = new HeatCapacity(R(row, "capacity"));
            var expectedHeat = new HeatTransfer(R(row, "heat"));
            Assert.AreEqual(expectedCapacity, ExactThermalRelations.CapacityFromMass(mass, specific), Id(row));
            Assert.AreEqual(expectedHeat, ExactThermalRelations.Calorimetry(mass, specific, initial, final), Id(row));
            Assert.AreEqual(new TemperatureInterval(R(row, "deltaK")), ExactThermalRelations.IntervalFromHeat(expectedHeat, expectedCapacity), Id(row));
        }
    }

    [TestMethod]
    public void FirstLawMatchesAllSignedFrozenBalancesAndInverses()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("firstLaw").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var expectedHeat = new HeatTransfer(R(row, "heat"));
            var expectedWork = new WorkBySystem(R(row, "workBySystem"));
            var expectedChange = new InternalEnergyChange(R(row, "internalEnergyChange"));
            Assert.AreEqual(expectedChange, ExactThermalBalance.EnergyChange(expectedHeat, expectedWork), Id(row));
            Assert.AreEqual(expectedHeat, ExactThermalBalance.HeatFromBalance(expectedChange, expectedWork), Id(row));
            Assert.AreEqual(expectedWork, ExactThermalBalance.WorkFromBalance(expectedHeat, expectedChange), Id(row));
        }
        Assert.AreEqual(default(InternalEnergyChange), ExactThermalBalance.EnergyChange(default, default));
    }

    [TestMethod]
    public void DomainAndNonuniqueInversesRefuseWithoutChangingSignedConventions()
    {
        var oneMass = new Mass(ExactRational.One);
        var oneSpecific = new SpecificHeatCapacity(ExactRational.One);
        var oneCapacity = new HeatCapacity(ExactRational.One);
        var oneInterval = new TemperatureInterval(ExactRational.One);
        var oneHeat = new HeatTransfer(ExactRational.One);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.CapacityFromMass(default, oneSpecific));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.CapacityFromMass(oneMass, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.MassFromCapacity(default, oneSpecific));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.MassFromCapacity(oneCapacity, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.SpecificCapacityFromMass(oneCapacity, default));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.SpecificCapacityFromMass(default, oneMass));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.SensibleHeat(default, oneInterval));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactThermalRelations.IntervalFromHeat(oneHeat, default));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactThermalRelations.CapacityFromHeat(default, default));
        Assert.ThrowsExactly<ArgumentException>(() => ExactThermalRelations.CapacityFromHeat(default, oneInterval));
        Assert.ThrowsExactly<ArgumentException>(() => ExactThermalRelations.CapacityFromHeat(new HeatTransfer(new ExactRational(-1, 1)), oneInterval));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AbsoluteTemperature(new ExactRational(-1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SpecificHeatCapacity(new ExactRational(-1, 1)));
        Assert.AreEqual(oneHeat, ExactThermalRelations.Calorimetry(oneMass, oneSpecific, default, new AbsoluteTemperature(ExactRational.One)));
        Assert.AreEqual(default(HeatTransfer), ExactThermalRelations.SensibleHeat(oneCapacity, default));
    }

    [TestMethod]
    public void ResourceBudgetRefusesOversizedOperandsEvenForZeroResults()
    {
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var mass = new Mass(oversized);
        var capacity = new HeatCapacity(oversized);
        var temperature = new AbsoluteTemperature(oversized);
        var heat = new HeatTransfer(oversized);
        var one = ExactRational.One;
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThermalRelations.CapacityFromMass(mass, new SpecificHeatCapacity(one)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThermalRelations.SensibleHeat(capacity, default));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThermalRelations.Calorimetry(new Mass(one), new SpecificHeatCapacity(one), temperature, temperature));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThermalBalance.EnergyChange(heat, new WorkBySystem(oversized)));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactThermalBalance.HeatFromBalance(default, new WorkBySystem(oversized)));
        var bounded = new ExactRational(BigInteger.One << 100, BigInteger.One);
        var expected = new HeatTransfer(bounded);
        Assert.AreEqual(expected, ExactThermalRelations.SensibleHeat(new HeatCapacity(bounded), new TemperatureInterval(one)));
    }

    private static JsonElement[] RelationRows(JsonDocument doc, string id) => doc.RootElement.GetProperty("relations").EnumerateArray()
        .Single(x => x.GetProperty("id").GetString() == id).GetProperty("rows").EnumerateArray().ToArray();

    private static string Id(JsonElement row) => row.GetProperty("id").GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(row.GetProperty(key).GetString()!);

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
        throw new InvalidOperationException("The pinned thermal reference fixture is required.");
    }
}
