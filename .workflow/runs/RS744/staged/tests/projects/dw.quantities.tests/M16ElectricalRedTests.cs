using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Observe retained electrical contracts and dimensional arithmetic before admitting new physical laws.</summary>
[TestClass]
public sealed class M16ElectricalRedTests
{
    [TestMethod]
    public void ObserveExistingSignedTypedOhmLawAndBothInverses()
    {
        var resistance = new Resistance(new ExactRational(5, 2));
        var current = new ElectricCurrent(new ExactRational(-6, 5));
        Voltage voltage = resistance * current;
        Assert.AreEqual(new Voltage(new ExactRational(-3, 1)), voltage);
        Assert.AreEqual(voltage, current * resistance);
        Assert.AreEqual(current, voltage / resistance);
        Assert.AreEqual(resistance, voltage / current);
        Assert.AreEqual(Q(-3, 1, new DimensionVector(2, 1, -3, -1, 0, 0, 0, 0)), voltage.ToQuantity());
        Console.WriteLine("MATH-RS701-OHM|signedVoltage=-3|typedProducts=2|typedInverses=2|PASS");
    }

    [TestMethod]
    public void ObserveExistingZeroAndPassiveResistanceBoundaries()
    {
        var voltage = new Voltage(new ExactRational(3, 1));
        var resistance = new Resistance(new ExactRational(2, 1));
        var current = new ElectricCurrent(new ExactRational(-1, 1));
        Assert.AreEqual(default(Voltage), resistance * default(ElectricCurrent));
        Assert.AreEqual(default(Voltage), default(Resistance) * current);
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = voltage / default(Resistance));
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = voltage / default(ElectricCurrent));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new Resistance(new ExactRational(-1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = voltage / current);
        Console.WriteLine("MATH-RS701-OHM-BOUNDARY|zeroProducts=2|zeroDivisors=2|negativeResistanceRefusals=2|PASS");
    }

    [TestMethod]
    public void ObserveTypedResistanceSumAndLegacyParallelArithmetic()
    {
        var first = new Resistance(new ExactRational(3, 1));
        var second = new Resistance(new ExactRational(6, 1));
        Assert.AreEqual(new Resistance(new ExactRational(9, 1)), first + second);
        // This scalar expression remains a legacy arithmetic observation, not a call to the bounded circuit API.
        var parallel = first.BaseValue * second.BaseValue / (first.BaseValue + second.BaseValue);
        Assert.AreEqual(new ExactRational(2, 1), parallel);
        Console.WriteLine("MATH-RS701-RESISTANCE|typedSum=9|legacyParallel=2|legacyArithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExistingDynamicPowerChargeCapacitanceAndInductanceDimensions()
    {
        var voltage = new Voltage(new ExactRational(6, 1)).ToQuantity();
        var current = new ElectricCurrent(new ExactRational(2, 1)).ToQuantity();
        var duration = new Duration(new ExactRational(3, 1)).ToQuantity();
        Assert.AreEqual(Q(12, 1, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0)), voltage.Multiply(current));
        var charge = current.Multiply(duration);
        Assert.AreEqual(Q(6, 1, new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0)), charge);
        Assert.AreEqual(Q(2, 1, new DimensionVector(-2, -1, 4, 2, 0, 0, 0, 0)),
            charge.Divide(new Voltage(new ExactRational(3, 1)).ToQuantity()));
        Assert.AreEqual(Q(9, 1, new DimensionVector(2, 1, -2, -2, 0, 0, 0, 0)),
            voltage.Multiply(duration).Divide(current));
        Console.WriteLine("MATH-RS701-DYNAMIC|power=12|charge=6|capacitanceDimension=2|inductanceDimension=9|dynamicArithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExistingElectricalPrefixConversionsInOneExplicitSnapshot()
    {
        var catalog = ExactPrefixUnitCatalog.V1;
        Assert.AreEqual(new ExactRational(2000, 1), catalog.Convert(new ExactRational(2, 1), "si.kiloohm", "si.ohm"));
        Assert.AreEqual(new ExactRational(3, 1000), catalog.Convert(new ExactRational(3, 1), "si.milliampere", "si.ampere"));
        Assert.AreEqual(new ExactRational(1, 250), catalog.Convert(new ExactRational(4, 1), "si.millivolt", "si.volt"));
        Assert.AreEqual(new ExactRational(2000, 1), catalog.Convert(new ExactRational(2, 1), "si.kilowatt", "si.watt"));
        Console.WriteLine("MATH-RS701-UNITS|kOhm=2000|mA=3/1000|mV=1/250|kW=2000|explicitSnapshot=true|PASS");
    }

    [TestMethod]
    public void ObserveCurrentCoreRosterAndRemainingSelectedElectricalNominalGaps()
    {
        var assembly = typeof(Quantity).Assembly;
        Assert.AreEqual("dw.quantities", assembly.GetName().Name);
        var exported = assembly.GetExportedTypes();
        Assert.AreEqual(79, exported.Length);
        foreach (var type in new[] { typeof(Resistance), typeof(ElectricCurrent), typeof(Voltage),
                     typeof(Energy), typeof(Duration), typeof(Frequency), typeof(ElectricalPower), typeof(DissipatedPower), typeof(ElectricCharge), typeof(Capacitance), typeof(Inductance), typeof(FluxLinkage), typeof(ElectricCurrentRate), typeof(ElectricFieldStrength), typeof(ElectricFlux), typeof(MagneticFluxDensity), typeof(MagneticFlux), typeof(AngularFrequency), typeof(Reactance), typeof(Impedance) })
            Assert.IsTrue(exported.Contains(type), type.Name);
        // Candidate names only: no assertion about other assemblies or alternative contracts.
        string[] candidates = ["Power", "Charge"];
        var names = exported.Select(x => x.FullName).ToHashSet(StringComparer.Ordinal);
        foreach (var candidate in candidates)
            Assert.IsFalse(names.Contains("dw.quantities." + candidate), candidate);
        Console.WriteLine("MATH-RS707-CORE-ROSTER|core=79|retainedElectricalAndReuseTypes=6|addedDcPower=2|addedStorage=5|addedFields=4|addedAc=3|selectedMissingNominalNames=" + candidates.Length + "|scope=dw.quantities|PASS");
    }

    private static Quantity Q(long numerator, long denominator, DimensionVector dimension) =>
        new(new ExactRational(numerator, denominator), dimension);
}
