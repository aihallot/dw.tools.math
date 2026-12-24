using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15ElectricalNominalGreenTests
{
    private static readonly DimensionVector ResistanceDimension = new(2, 1, -3, -2, 0, 0, 0, 0);
    private static readonly DimensionVector CurrentDimension = new(0, 0, 0, 1, 0, 0, 0, 0);
    private static readonly DimensionVector VoltageDimension = new(2, 1, -3, -1, 0, 0, 0, 0);

    [TestMethod]
    public void OhmLawHasExplicitTypedResultsAndExactInverses()
    {
        var resistance = new Resistance(new ExactRational(3, 2));
        var current = new ElectricCurrent(new ExactRational(4, 3));
        Voltage forward = resistance * current;
        Voltage reversed = current * resistance;
        ElectricCurrent inverseCurrent = forward / resistance;
        Resistance inverseResistance = forward / current;
        Assert.AreEqual(new Voltage(new ExactRational(2, 1)), forward);
        Assert.AreEqual(forward, reversed);
        Assert.AreEqual(current, inverseCurrent);
        Assert.AreEqual(resistance, inverseResistance);
        Assert.AreEqual(new Quantity(new ExactRational(2, 1), VoltageDimension), forward.ToQuantity());
        Console.WriteLine("MATH-RS667-OHM|voltage=2|typedProducts=2|typedInverses=2|PASS");
    }

    [TestMethod]
    public void SameKindOperationsUseExactSignedOrNonnegativeDomains()
    {
        var r1 = new Resistance(new ExactRational(5, 6));
        var r2 = new Resistance(new ExactRational(1, 3));
        Assert.AreEqual(new Resistance(new ExactRational(7, 6)), r1 + r2);
        Assert.AreEqual(new Resistance(new ExactRational(1, 2)), r1 - r2);
        var i1 = new ElectricCurrent(new ExactRational(-5, 6));
        var i2 = new ElectricCurrent(new ExactRational(1, 3));
        Assert.AreEqual(new ElectricCurrent(new ExactRational(-1, 2)), i1 + i2);
        Assert.AreEqual(new ElectricCurrent(new ExactRational(-7, 6)), i1 - i2);
        var v1 = new Voltage(new ExactRational(-5, 6));
        var v2 = new Voltage(new ExactRational(1, 3));
        Assert.AreEqual(new Voltage(new ExactRational(-1, 2)), v1 + v2);
        Assert.AreEqual(new Voltage(new ExactRational(-7, 6)), v1 - v2);
        Assert.AreEqual(new Voltage(new ExactRational(-25, 36)), r1 * i1);
        Assert.AreEqual(new Resistance(new ExactRational(5, 2)), v1 / new ElectricCurrent(new ExactRational(-1, 3)));
        Console.WriteLine("MATH-RS667-DOMAIN|sameKindOperations=6|signedControls=2|PASS");
    }

    [TestMethod]
    public void DefaultsAreTypedZerosAndZeroProductsRemainExact()
    {
        Assert.AreEqual(new Resistance(ExactRational.Zero), default(Resistance));
        Assert.AreEqual(new ElectricCurrent(ExactRational.Zero), default(ElectricCurrent));
        Assert.AreEqual(new Voltage(ExactRational.Zero), default(Voltage));
        Assert.AreEqual(new Quantity(ExactRational.Zero, ResistanceDimension), default(Resistance).ToQuantity());
        Assert.AreEqual(new Quantity(ExactRational.Zero, CurrentDimension), default(ElectricCurrent).ToQuantity());
        Assert.AreEqual(new Quantity(ExactRational.Zero, VoltageDimension), default(Voltage).ToQuantity());
        Assert.AreNotEqual(default(Quantity), default(Resistance).ToQuantity());
        Assert.AreNotEqual(default(Quantity), default(ElectricCurrent).ToQuantity());
        Assert.AreNotEqual(default(Quantity), default(Voltage).ToQuantity());
        Assert.AreEqual(default(Voltage), default(Resistance) * new ElectricCurrent(new ExactRational(-3, 1)));
        Assert.AreEqual(default(Voltage), new Resistance(ExactRational.One) * default(ElectricCurrent));
        Assert.AreEqual(default(ElectricCurrent), default(Voltage) / new Resistance(ExactRational.One));
        Assert.AreEqual(default(Resistance), default(Voltage) / new ElectricCurrent(new ExactRational(-1, 1)));
        Console.WriteLine("MATH-RS667-DEFAULT|typedZeros=3|zeroLawControls=4|PASS");
    }

    [TestMethod]
    public void RejectNegativePassiveResistanceAndZeroDivision()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Resistance(new ExactRational(-1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = default(Resistance) - new Resistance(ExactRational.One));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new Voltage(ExactRational.One) / new ElectricCurrent(new ExactRational(-1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Resistance.FromQuantity(new Quantity(new ExactRational(-1, 1), ResistanceDimension), "resistance", "test"));
        var voltage = new Voltage(ExactRational.One);
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = voltage / default(Resistance));
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = voltage / default(ElectricCurrent));
        Console.WriteLine("MATH-RS667-REFUSAL|negativePassive=4|zeroDivisors=2|PASS");
    }

    [TestMethod]
    public void ExplicitDynamicBridgesPreserveValueDimensionAndKindAdmission()
    {
        var r = new Resistance(new ExactRational(13, 7));
        var i = new ElectricCurrent(new ExactRational(-13, 7));
        var v = new Voltage(new ExactRational(-11, 3));
        Assert.AreEqual(new Quantity(new ExactRational(13, 7), ResistanceDimension), r.ToQuantity());
        Assert.AreEqual(new Quantity(new ExactRational(-13, 7), CurrentDimension), i.ToQuantity());
        Assert.AreEqual(new Quantity(new ExactRational(-11, 3), VoltageDimension), v.ToQuantity());
        Assert.AreEqual(r, Resistance.FromQuantity(r.ToQuantity(), "resistance", "test"));
        Assert.AreEqual(i, ElectricCurrent.FromQuantity(i.ToQuantity(), "electric-current", "test"));
        Assert.AreEqual(v, Voltage.FromQuantity(v.ToQuantity(), "voltage", "test"));
        Assert.AreEqual(r.BaseValue, r.ToQuantity().Value);
        Assert.AreEqual(i.BaseValue, i.ToQuantity().Value);
        Assert.AreEqual(v.BaseValue, v.ToQuantity().Value);
        Console.WriteLine("MATH-RS667-BRIDGE|roundTrips=3|PASS");
    }

    [TestMethod]
    public void BridgesRejectIndependentWrongDimensionsAndOrdinalKinds()
    {
        var r = new Quantity(ExactRational.One, ResistanceDimension);
        var i = new Quantity(ExactRational.One, CurrentDimension);
        var v = new Quantity(ExactRational.One, VoltageDimension);
        Assert.ThrowsExactly<ArgumentException>(() => Resistance.FromQuantity(i, "resistance", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricCurrent.FromQuantity(v, "electric-current", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Voltage.FromQuantity(r, "voltage", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Resistance.FromQuantity(r, "voltage", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricCurrent.FromQuantity(i, "Electric-current", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Voltage.FromQuantity(v, "unknown", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Voltage.FromQuantity(v, " voltage", "test"));
        Console.WriteLine("MATH-RS667-BRIDGE-REFUSAL|dimensions=3|kinds=4|PASS");
    }

    [TestMethod]
    public void BridgesRejectMissingKindAndProvenanceIndependently()
    {
        var r = new Quantity(ExactRational.One, ResistanceDimension);
        var i = new Quantity(ExactRational.One, CurrentDimension);
        var v = new Quantity(ExactRational.One, VoltageDimension);
        Assert.ThrowsExactly<ArgumentNullException>(() => Resistance.FromQuantity(r, null!, "test"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricCurrent.FromQuantity(i, " ", "test"));
        Assert.ThrowsExactly<ArgumentNullException>(() => Voltage.FromQuantity(v, "voltage", null!));
        Assert.ThrowsExactly<ArgumentException>(() => Resistance.FromQuantity(r, "resistance", ""));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricCurrent.FromQuantity(i, "electric-current", " "));
        Console.WriteLine("MATH-RS667-PROVENANCE|missingKind=2|missingProvenance=3|PASS");
    }
}
