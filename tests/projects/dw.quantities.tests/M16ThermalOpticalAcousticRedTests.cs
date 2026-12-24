using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Observe retained temperature and dimensional contracts before admitting new scientific laws.</summary>
[TestClass]
public sealed class M16ThermalOpticalAcousticRedTests
{
    [TestMethod]
    public void ObserveExistingExactTaggedTemperaturePointAndIntervalConversions()
    {
        var catalog = ExactTemperatureUnitCatalog.V1;
        var celsius = TemperatureMeasurement.Absolute(R(20));
        var kelvin = TemperatureMeasurement.Absolute(R(5863, 20));
        var fahrenheit = TemperatureMeasurement.Absolute(R(68));
        Assert.AreEqual(kelvin, catalog.Convert(celsius, "si.celsius", "si.kelvin"));
        Assert.AreEqual(fahrenheit, catalog.Convert(celsius, "si.celsius", "us.fahrenheit"));
        Assert.AreEqual(celsius, catalog.Convert(fahrenheit, "us.fahrenheit", "si.celsius"));
        Assert.AreEqual(celsius, catalog.Convert(kelvin, "si.kelvin", "si.celsius"));
        var interval = TemperatureMeasurement.Interval(R(-18));
        var kelvinInterval = TemperatureMeasurement.Interval(R(-10));
        Assert.AreEqual(kelvinInterval, catalog.Convert(interval, "us.fahrenheit", "si.kelvin"));
        Assert.AreEqual(interval, catalog.Convert(kelvinInterval, "si.kelvin", "us.fahrenheit"));
        Console.WriteLine("MATH-RS720-TEMPERATURE-CONVERSION|pointK=5863/20|pointF=68|intervalK=-10|explicitSnapshot=true|PASS");
    }

    [TestMethod]
    public void ObserveTaggedAffineArithmeticAndInvalidCombinations()
    {
        // Both point values and the interval are expressed in the same declared Kelvin scale.
        var first = TemperatureMeasurement.Absolute(R(300));
        var second = TemperatureMeasurement.Absolute(R(290));
        var interval = TemperatureMeasurement.Interval(R(-10));
        Assert.AreEqual(second, first.Add(interval));
        Assert.AreEqual(second, interval.Add(first));
        Assert.AreEqual(interval, second.Subtract(first));
        Assert.AreEqual(first, second.Subtract(interval));
        Assert.ThrowsExactly<InvalidOperationException>(() => _ = first.Add(second));
        Assert.ThrowsExactly<InvalidOperationException>(() => _ = interval.Subtract(first));
        Console.WriteLine("MATH-RS720-TEMPERATURE-AFFINE|pointAndInterval=true|pointDifference=true|invalidCombinations=2|PASS");
    }

    [TestMethod]
    public void ObserveRawTaggedRepresentationAndOrdinaryAbsoluteZeroAdmission()
    {
        var catalog = ExactTemperatureUnitCatalog.V1;
        var zero = TemperatureMeasurement.Absolute(ExactRational.Zero);
        var negative = TemperatureMeasurement.Absolute(R(-1));
        var interval = TemperatureMeasurement.Interval(R(-1));
        Assert.AreEqual(R(-1), negative.Value);
        Assert.AreEqual(TemperatureKind.Absolute, negative.Kind);
        Assert.AreEqual(negative, zero.Add(interval));
        Assert.AreEqual(zero, catalog.Convert(TemperatureMeasurement.Absolute(R(-5463, 20)), "si.celsius", "si.kelvin"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = catalog.Convert(negative, "si.kelvin", "si.celsius"));
        Assert.AreEqual(interval, catalog.Convert(interval, "si.kelvin", "si.celsius"));
        Console.WriteLine("MATH-RS720-TEMPERATURE-DOMAIN|rawNegativeRepresentable=true|ordinaryBelowZeroRefused=true|signedIntervalAdmitted=true|PASS");
    }

    [TestMethod]
    public void ObserveLegacySignedHeatAndEnergyPerTemperatureDimensions()
    {
        // Dynamic quantities establish dimensional arithmetic only, not a heat law or entropy model.
        var mass = new Mass(R(3)).ToQuantity();
        var specificCapacity = Q(4, new DimensionVector(2, 0, -2, 0, -1, 0, 0, 0));
        var deltaTemperature = Q(-5, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0));
        Assert.AreEqual(Q(-60, new DimensionVector(2, 1, -2, 0, 0, 0, 0, 0)),
            mass.Multiply(specificCapacity).Multiply(deltaTemperature));
        var energy = new Energy(R(600)).ToQuantity();
        var referenceTemperature = Q(300, new DimensionVector(0, 0, 0, 0, 1, 0, 0, 0));
        Assert.AreEqual(Q(2, new DimensionVector(2, 1, -2, 0, -1, 0, 0, 0)),
            energy.Divide(referenceTemperature));
        Console.WriteLine("MATH-RS720-THERMAL-DYNAMIC|heat=-60|energyPerTemperature=2|dynamicArithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveLegacyWaveSpeedAndPowerPerAreaDimensions()
    {
        var length = Q(3, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0));
        var frequency = new Frequency(R(4)).ToQuantity();
        Assert.AreEqual(new Speed(R(12)).ToQuantity(), length.Multiply(frequency));
        var power = new ElectricalPower(R(8)).ToQuantity();
        var area = new Area(R(2)).ToQuantity();
        Assert.AreEqual(Q(4, new DimensionVector(0, 1, -3, 0, 0, 0, 0, 0)), power.Divide(area));
        Console.WriteLine("MATH-RS720-WAVE-DYNAMIC|speed=12|powerPerArea=4|dynamicArithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveCurrentCoreRosterAndSelectedCandidateNames()
    {
        var assembly = typeof(Quantity).Assembly;
        Assert.AreEqual("dw.quantities", assembly.GetName().Name);
        var exported = assembly.GetExportedTypes();
        Assert.AreEqual(81, exported.Length);
        foreach (var type in new[] { typeof(TemperatureMeasurement), typeof(TemperatureKind), typeof(UnitDefinition),
                     typeof(Mass), typeof(Energy), typeof(Speed), typeof(Frequency), typeof(AngularFrequency),
                     typeof(Area), typeof(Duration), typeof(ElectricalPower) })
            Assert.IsTrue(exported.Contains(type), type.Name);
        // RS720 observed nine missing names. RS723 admits three of those and four additional thermal kinds.
        foreach (var type in new[] { typeof(AbsoluteTemperature), typeof(TemperatureInterval), typeof(SpecificHeatCapacity), typeof(HeatCapacity), typeof(HeatTransfer), typeof(WorkBySystem), typeof(InternalEnergyChange), typeof(EntropyChange), typeof(Wavelength), typeof(RefractiveIndex), typeof(FocalLength), typeof(ObjectDistance), typeof(ImageDistance), typeof(TransverseMagnification), typeof(AcousticPower), typeof(AcousticIntensity) })
            Assert.IsTrue(exported.Contains(type), type.Name);
        // RS724 adds EntropyChange; the generic candidate Entropy is still not admitted.
        // RS725 admits Wavelength and RefractiveIndex, leaving other candidate names outside Core.
        // RS726 admits FocalLength and the three other lens kinds; other candidates remain outside Core.
        // RS727 admits AcousticIntensity and AcousticPower; other candidates remain outside Core.
        // Remaining candidate names only, scoped to this assembly.
        string[] candidates = ["Entropy", "SoundIntensityLevel"];
        var names = exported.Select(x => x.FullName).ToHashSet(StringComparer.Ordinal);
        foreach (var candidate in candidates)
            Assert.IsFalse(names.Contains("dw.quantities." + candidate), candidate);
        Console.WriteLine("MATH-RS727-THERMAL-CORE-ROSTER|historicalCore=61|addedThermal=7|addedEntropy=1|addedWave=2|addedLens=4|addedAcoustic=2|addedMolar=2|addedSolution=1|addedActivity=1|core=81|selectedMissingNominalNames=" + candidates.Length + "|scope=dw.quantities|PASS");
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
    private static Quantity Q(int value, DimensionVector dimension) => new(R(value), dimension);
}
