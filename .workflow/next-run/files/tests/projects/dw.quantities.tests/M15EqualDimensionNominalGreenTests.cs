using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15EqualDimensionNominalGreenTests
{
    private static readonly DimensionVector EnergyTorqueDimension = new(2, 1, -2, 0, 0, 0, 0, 0);
    private static readonly DimensionVector RateDimension = new(0, 0, -1, 0, 0, 0, 0, 0);

    [TestMethod]
    public void EnergyAndTorqueHaveSeparateTypedSignedArithmetic()
    {
        var energy = new Energy(new ExactRational(-5, 6));
        var torque = new Torque(new ExactRational(-5, 6));
        Energy energySum = energy + new Energy(new ExactRational(1, 3));
        Energy energyDifference = energy - new Energy(new ExactRational(1, 3));
        Torque torqueSum = torque + new Torque(new ExactRational(1, 3));
        Torque torqueDifference = torque - new Torque(new ExactRational(1, 3));
        Assert.AreEqual(new Energy(new ExactRational(-1, 2)), energySum);
        Assert.AreEqual(new Energy(new ExactRational(-7, 6)), energyDifference);
        Assert.AreEqual(new Torque(new ExactRational(-1, 2)), torqueSum);
        Assert.AreEqual(new Torque(new ExactRational(-7, 6)), torqueDifference);
        Assert.AreEqual(new Quantity(new ExactRational(-5, 6), EnergyTorqueDimension), energy.ToQuantity());
        Assert.AreEqual(energy.ToQuantity(), torque.ToQuantity());
        Assert.AreNotEqual(typeof(Energy), typeof(Torque));
        Console.WriteLine("MATH-RS668-ENERGY-TORQUE|sameKindOperations=4|sameDimension=true|distinctTypes=true|PASS");
    }

    [TestMethod]
    public void FrequencyAndRadioactiveActivityHaveSeparateTypedNonnegativeArithmetic()
    {
        var frequency = new Frequency(new ExactRational(5, 6));
        var activity = new RadioactiveActivity(new ExactRational(5, 6));
        Frequency frequencySum = frequency + new Frequency(new ExactRational(1, 3));
        Frequency frequencyDifference = frequency - new Frequency(new ExactRational(1, 3));
        RadioactiveActivity activitySum = activity + new RadioactiveActivity(new ExactRational(1, 3));
        RadioactiveActivity activityDifference = activity - new RadioactiveActivity(new ExactRational(1, 3));
        Assert.AreEqual(new Frequency(new ExactRational(7, 6)), frequencySum);
        Assert.AreEqual(new Frequency(new ExactRational(1, 2)), frequencyDifference);
        Assert.AreEqual(new RadioactiveActivity(new ExactRational(7, 6)), activitySum);
        Assert.AreEqual(new RadioactiveActivity(new ExactRational(1, 2)), activityDifference);
        Assert.AreEqual(new Quantity(new ExactRational(5, 6), RateDimension), frequency.ToQuantity());
        Assert.AreEqual(frequency.ToQuantity(), activity.ToQuantity());
        Assert.AreNotEqual(typeof(Frequency), typeof(RadioactiveActivity));
        Console.WriteLine("MATH-RS668-RATES|sameKindOperations=4|sameDimension=true|distinctTypes=true|PASS");
    }

    [TestMethod]
    public void EqualDimensionsDoNotAuthorizeCrossKindBridges()
    {
        var energyTorque = new Quantity(new ExactRational(7, 3), EnergyTorqueDimension);
        var rate = new Quantity(new ExactRational(7, 3), RateDimension);
        Assert.AreEqual(new Energy(new ExactRational(7, 3)), Energy.FromQuantity(energyTorque, "energy", "test"));
        Assert.AreEqual(new Torque(new ExactRational(7, 3)), Torque.FromQuantity(energyTorque, "torque", "test"));
        Assert.AreEqual(new Frequency(new ExactRational(7, 3)), Frequency.FromQuantity(rate, "frequency", "test"));
        Assert.AreEqual(new RadioactiveActivity(new ExactRational(7, 3)), RadioactiveActivity.FromQuantity(rate, "activity", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Energy.FromQuantity(energyTorque, "torque", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Torque.FromQuantity(energyTorque, "energy", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(rate, "activity", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => RadioactiveActivity.FromQuantity(rate, "frequency", "test"));
        Assert.IsTrue(energyTorque.TryAdd(energyTorque, out var sum));
        Assert.AreEqual(new Quantity(new ExactRational(14, 3), EnergyTorqueDimension), sum);
        Console.WriteLine("MATH-RS668-KIND|acceptedDeclaredKinds=4|crossKindRefusals=4|legacyAdditionPreserved=true|PASS");
    }

    [TestMethod]
    public void EachDefaultIsValidTypedZeroAndNegativeRatesRefuse()
    {
        Assert.AreEqual(new Energy(ExactRational.Zero), default(Energy));
        Assert.AreEqual(new Torque(ExactRational.Zero), default(Torque));
        Assert.AreEqual(new Frequency(ExactRational.Zero), default(Frequency));
        Assert.AreEqual(new RadioactiveActivity(ExactRational.Zero), default(RadioactiveActivity));
        Assert.AreEqual(new Quantity(ExactRational.Zero, EnergyTorqueDimension), default(Energy).ToQuantity());
        Assert.AreEqual(new Quantity(ExactRational.Zero, EnergyTorqueDimension), default(Torque).ToQuantity());
        Assert.AreEqual(new Quantity(ExactRational.Zero, RateDimension), default(Frequency).ToQuantity());
        Assert.AreEqual(new Quantity(ExactRational.Zero, RateDimension), default(RadioactiveActivity).ToQuantity());
        var negative = new ExactRational(-1, 3);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Frequency(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RadioactiveActivity(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = default(Frequency) - new Frequency(ExactRational.One));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = default(RadioactiveActivity) - new RadioactiveActivity(ExactRational.One));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Frequency.FromQuantity(new Quantity(negative, RateDimension), "frequency", "test"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RadioactiveActivity.FromQuantity(new Quantity(negative, RateDimension), "activity", "test"));
        Console.WriteLine("MATH-RS668-DOMAIN|typedZeros=4|negativeRateRefusals=6|PASS");
    }

    [TestMethod]
    public void BridgesRejectIndependentWrongDimensionsUnknownKindsAndMissingProvenance()
    {
        var energy = new Quantity(ExactRational.One, EnergyTorqueDimension);
        var rate = new Quantity(ExactRational.One, RateDimension);
        Assert.ThrowsExactly<ArgumentException>(() => Energy.FromQuantity(rate, "energy", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Torque.FromQuantity(rate, "torque", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(energy, "frequency", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => RadioactiveActivity.FromQuantity(energy, "activity", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Energy.FromQuantity(energy, "unknown", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Torque.FromQuantity(energy, "Torque", "test"));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(rate, "frequency", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => RadioactiveActivity.FromQuantity(rate, "activity", null!));
        Console.WriteLine("MATH-RS668-BRIDGE-REFUSAL|dimensions=4|kind=2|provenance=2|PASS");
    }

    [TestMethod]
    public void ExistingCatalogueDeclarationsDistinguishJouleHertzAndBecquerel()
    {
        var catalog = ExactLinearUnitCatalog.SiV1;
        Assert.IsTrue(catalog.TryGetById("si.joule", out var joule));
        Assert.IsNotNull(joule);
        Assert.IsTrue(catalog.TryGetById("si.hertz", out var hertz));
        Assert.IsNotNull(hertz);
        Assert.IsTrue(catalog.TryGetById("si.becquerel", out var becquerel));
        Assert.IsNotNull(becquerel);
        Assert.AreEqual("energy", joule.QuantityKind);
        Assert.AreEqual("frequency", hertz.QuantityKind);
        Assert.AreEqual("activity", becquerel.QuantityKind);
        Assert.AreEqual(EnergyTorqueDimension, joule.Definition.Dimension);
        Assert.AreEqual(RateDimension, hertz.Definition.Dimension);
        Assert.AreEqual(RateDimension, becquerel.Definition.Dimension);
        var magnitude = new ExactRational(13, 7);
        var energy = new Quantity(joule.Definition.ToBase(magnitude), joule.Definition.Dimension);
        var frequency = new Quantity(hertz.Definition.ToBase(magnitude), hertz.Definition.Dimension);
        var activity = new Quantity(becquerel.Definition.ToBase(magnitude), becquerel.Definition.Dimension);
        Assert.AreEqual(new Energy(magnitude), Energy.FromQuantity(energy, joule.QuantityKind, joule.Provenance));
        Assert.AreEqual(new Frequency(magnitude), Frequency.FromQuantity(frequency, hertz.QuantityKind, hertz.Provenance));
        Assert.AreEqual(new RadioactiveActivity(magnitude), RadioactiveActivity.FromQuantity(activity, becquerel.QuantityKind, becquerel.Provenance));
        Assert.ThrowsExactly<ArgumentException>(() => Torque.FromQuantity(energy, joule.QuantityKind, joule.Provenance));
        Assert.ThrowsExactly<ArgumentException>(() => RadioactiveActivity.FromQuantity(frequency, hertz.QuantityKind, hertz.Provenance));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(activity, becquerel.QuantityKind, becquerel.Provenance));
        Assert.ThrowsExactly<ArgumentException>(() => catalog.Convert(magnitude, "si.hertz", "si.becquerel"));
        Console.WriteLine("MATH-RS668-CATALOGUE|qualifiedEntries=3|typedKindRefusals=3|catalogueKindRefusal=true|PASS");
    }
}
