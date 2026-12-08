using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ThermalNominalGreenTests
{
    private static ExactRational R(int n, int d = 1) => new(n, d);

    [TestMethod]
    public void SevenKindsUseLiteralDimensionsAndExplicitBridges()
    {
        var value = R(7, 3);
        var absoluteTemperature = new AbsoluteTemperature(value);
        var expectedAbsoluteTemperature = new Quantity(value, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0));
        Assert.AreEqual(expectedAbsoluteTemperature, absoluteTemperature.ToQuantity());
        Assert.AreEqual(absoluteTemperature, AbsoluteTemperature.FromQuantity(expectedAbsoluteTemperature, "absolute-temperature", "literal"));
        var temperatureInterval = new TemperatureInterval(value);
        var expectedTemperatureInterval = new Quantity(value, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0));
        Assert.AreEqual(expectedTemperatureInterval, temperatureInterval.ToQuantity());
        Assert.AreEqual(temperatureInterval, TemperatureInterval.FromQuantity(expectedTemperatureInterval, "temperature-interval", "literal"));
        var specificHeatCapacity = new SpecificHeatCapacity(value);
        var expectedSpecificHeatCapacity = new Quantity(value, new DimensionVector(2, 0, -2, 0, -1, 0, 0, 0));
        Assert.AreEqual(expectedSpecificHeatCapacity, specificHeatCapacity.ToQuantity());
        Assert.AreEqual(specificHeatCapacity, SpecificHeatCapacity.FromQuantity(expectedSpecificHeatCapacity, "specific-heat-capacity", "literal"));
        var heatCapacity = new HeatCapacity(value);
        var expectedHeatCapacity = new Quantity(value, new DimensionVector(2, 1, -2, 0, -1, 0, 0, 0));
        Assert.AreEqual(expectedHeatCapacity, heatCapacity.ToQuantity());
        Assert.AreEqual(heatCapacity, HeatCapacity.FromQuantity(expectedHeatCapacity, "heat-capacity", "literal"));
        var heatTransfer = new HeatTransfer(value);
        var expectedHeatTransfer = new Quantity(value, new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0));
        Assert.AreEqual(expectedHeatTransfer, heatTransfer.ToQuantity());
        Assert.AreEqual(heatTransfer, HeatTransfer.FromQuantity(expectedHeatTransfer, "heat-transfer", "literal"));
        var workBySystem = new WorkBySystem(value);
        var expectedWorkBySystem = new Quantity(value, new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0));
        Assert.AreEqual(expectedWorkBySystem, workBySystem.ToQuantity());
        Assert.AreEqual(workBySystem, WorkBySystem.FromQuantity(expectedWorkBySystem, "work-by-system", "literal"));
        var internalEnergyChange = new InternalEnergyChange(value);
        var expectedInternalEnergyChange = new Quantity(value, new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0));
        Assert.AreEqual(expectedInternalEnergyChange, internalEnergyChange.ToQuantity());
        Assert.AreEqual(internalEnergyChange, InternalEnergyChange.FromQuantity(expectedInternalEnergyChange, "internal-energy-change", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => TemperatureInterval.FromQuantity(expectedAbsoluteTemperature, "absolute-temperature", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => HeatTransfer.FromQuantity(expectedWorkBySystem, "work-by-system", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => InternalEnergyChange.FromQuantity(expectedHeatTransfer, "heat-transfer", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => HeatCapacity.FromQuantity(expectedHeatCapacity, "entropy-change", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => SpecificHeatCapacity.FromQuantity(expectedHeatCapacity, "specific-heat-capacity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => HeatTransfer.FromQuantity(expectedHeatTransfer, "heat-transfer", " "));
    }

    [TestMethod]
    public void OrdinaryPointAndCapacityDomainsPreserveTypedZeroAndSignedKinds()
    {
        Assert.AreEqual(new AbsoluteTemperature(ExactRational.Zero), default(AbsoluteTemperature));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AbsoluteTemperature(R(-1)));
        Assert.AreEqual(new TemperatureInterval(ExactRational.Zero), default(TemperatureInterval));
        Assert.AreEqual(R(-7, 3), new TemperatureInterval(R(-7, 3)).BaseValue);
        Assert.AreEqual(new SpecificHeatCapacity(ExactRational.Zero), default(SpecificHeatCapacity));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new SpecificHeatCapacity(R(-1)));
        Assert.AreEqual(new HeatCapacity(ExactRational.Zero), default(HeatCapacity));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new HeatCapacity(R(-1)));
        Assert.AreEqual(new HeatTransfer(ExactRational.Zero), default(HeatTransfer));
        Assert.AreEqual(R(-7, 3), new HeatTransfer(R(-7, 3)).BaseValue);
        Assert.AreEqual(new WorkBySystem(ExactRational.Zero), default(WorkBySystem));
        Assert.AreEqual(R(-7, 3), new WorkBySystem(R(-7, 3)).BaseValue);
        Assert.AreEqual(new InternalEnergyChange(ExactRational.Zero), default(InternalEnergyChange));
        Assert.AreEqual(R(-7, 3), new InternalEnergyChange(R(-7, 3)).BaseValue);
    }

    [TestMethod]
    public void TaggedKelvinBridgesPreservePointIntervalAndCatalogueSemantics()
    {
        var catalogue = ExactTemperatureUnitCatalog.V1;
        var point = catalogue.Convert(TemperatureMeasurement.Absolute(R(37, 2)), "si.celsius", "si.kelvin");
        var expectedPoint = new AbsoluteTemperature(R(5833, 20));
        Assert.AreEqual(expectedPoint, AbsoluteTemperature.FromBaseKelvin(point));
        Assert.AreEqual(point, expectedPoint.ToBaseKelvin());
        var interval = catalogue.Convert(TemperatureMeasurement.Interval(R(-27)), "us.fahrenheit", "si.kelvin");
        var expectedInterval = new TemperatureInterval(R(-15));
        Assert.AreEqual(expectedInterval, TemperatureInterval.FromBaseKelvin(interval));
        Assert.AreEqual(interval, expectedInterval.ToBaseKelvin());
        Assert.ThrowsExactly<ArgumentException>(() => AbsoluteTemperature.FromBaseKelvin(interval));
        Assert.ThrowsExactly<ArgumentException>(() => TemperatureInterval.FromBaseKelvin(point));
        Assert.ThrowsExactly<ArgumentException>(() => AbsoluteTemperature.FromBaseKelvin(new TemperatureMeasurement(R(1), (TemperatureKind)17)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AbsoluteTemperature.FromBaseKelvin(TemperatureMeasurement.Absolute(R(-1))));
        Assert.AreEqual(default(AbsoluteTemperature), AbsoluteTemperature.FromBaseKelvin(TemperatureMeasurement.Absolute(ExactRational.Zero)));
    }

    [TestMethod]
    public void NominalRecordsHaveReadOnlyBaseAndNoImplicitConversions()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(AbsoluteTemperature), typeof(TemperatureInterval), typeof(SpecificHeatCapacity), typeof(HeatCapacity), typeof(HeatTransfer), typeof(WorkBySystem), typeof(InternalEnergyChange)];
        foreach (var type in types)
        {
            Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed, type.Name);
            Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false), type.Name);
            Assert.AreEqual(1, type.GetConstructors(flags).Length, type.Name);
            Assert.IsNotNull(type.GetConstructor([typeof(ExactRational)]), type.Name);
            Assert.AreEqual(1, type.GetProperties(flags).Length, type.Name);
            var property = type.GetProperty("BaseValue", flags);
            Assert.IsNotNull(property, type.Name);
            Assert.AreEqual(typeof(ExactRational), property.PropertyType, type.Name);
            Assert.IsNull(property.SetMethod, type.Name);
            Assert.IsFalse(type.GetMethods(flags).Any(m => m.Name is "op_Implicit" or "op_Explicit" or "op_Addition" or "op_Subtraction"), type.Name);
            int expectedCount = type == typeof(AbsoluteTemperature) || type == typeof(TemperatureInterval) ? 11 : 9;
            Assert.AreEqual(expectedCount, type.GetMethods(flags).Length, type.Name);
        }
    }
}
