using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Observe retained exact chemical dimensions and units before admitting new chemical contracts.</summary>
[TestClass]
public sealed class M16ChemicalQuantitiesRedTests
{
    private static readonly DimensionVector AmountDimension = new(0, 0, 0, 0, 0, 1, 0, 0);
    private static readonly DimensionVector MolarMassDimension = new(0, 1, 0, 0, 0, -1, 0, 0);
    private static readonly DimensionVector ConcentrationDimension = new(-3, 0, 0, 0, 0, 1, 0, 0);
    private static readonly DimensionVector VolumeDimension = new(3, 0, 0, 0, 0, 0, 0, 0);

    [TestMethod]
    public void ObserveExistingOptInMolarProfileAndExactLitreScale()
    {
        Assert.AreEqual("math.si-electrochemical",
            typeof(ElectrochemicalUnitProfile)
                .GetField(nameof(ElectrochemicalUnitProfile.ProfileId))?.GetRawConstantValue());
        Assert.AreEqual("2026-11-electrochemical-exact-v1",
            typeof(ElectrochemicalUnitProfile)
                .GetField(nameof(ElectrochemicalUnitProfile.ProfileVersion))?.GetRawConstantValue());
        Assert.IsTrue(ElectrochemicalUnitProfile.TryGetById("si.mole", out var mole));
        Assert.IsNotNull(mole);
        Assert.IsTrue(ElectrochemicalUnitProfile.TryGetById("si.mole-per-cubic-metre", out var concentration));
        Assert.IsNotNull(concentration);
        Assert.AreEqual("mol", mole.Symbol);
        Assert.AreEqual(AmountDimension, mole.Dimension);
        Assert.AreEqual(ConcentrationDimension, concentration.Dimension);
        foreach (var unit in new[] { mole, concentration })
        {
            Assert.AreEqual(ExactRational.One, unit.ScaleToBase);
            Assert.AreEqual(ExactRational.Zero, unit.OffsetToBase);
            Assert.AreEqual(UnitTransformKind.Linear, unit.TransformKind);
            Assert.AreEqual(R(7, 5), unit.FromBase(unit.ToBase(R(7, 5))));
            Assert.IsFalse(InheritedStandardUnitCatalog.TryGetById(unit.Id, out _));
            Assert.IsFalse(StandardUnitCatalog.TryGetById(unit.Id, out _));
        }
        Assert.IsTrue(InheritedStandardUnitCatalog.TryGetById("metric.litre", out var litre));
        Assert.IsNotNull(litre);
        Assert.AreEqual(VolumeDimension, litre.Dimension);
        Assert.AreEqual(R(1, 1000), litre.ToBase(ExactRational.One));
        Assert.AreEqual(R(3, 2000), litre.ToBase(R(3, 2)));
        Assert.AreEqual(R(3, 2), litre.FromBase(R(3, 2000)));
        Console.WriteLine("MATH-RS741-MOLAR-PROFILE|mole=true|concentration=true|litreScale=1/1000|optIn=true|PASS");
    }

    [TestMethod]
    public void ObserveDynamicMassMoleAndMolarMassDimensions()
    {
        // Synthetic values, not a material-property or typed chemical-law assertion.
        var mass = new Mass(R(3, 100)).ToQuantity();
        var amount = new Quantity(R(5, 4), AmountDimension);
        var expectedMolarMass = new Quantity(R(3, 125), MolarMassDimension);
        Assert.AreEqual(expectedMolarMass, mass.Divide(amount));
        Assert.AreEqual(mass, amount.Multiply(expectedMolarMass));
        Assert.AreEqual(amount, mass.Divide(expectedMolarMass));
        Assert.AreEqual(-1, expectedMolarMass.Dimension.AmountOfSubstance);
        Console.WriteLine("MATH-RS741-MOLAR-DYNAMIC|mass=3/100|amount=5/4|molarMass=3/125|dynamicArithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveDynamicAmountConcentrationAndVolumeInverses()
    {
        var amount = new Quantity(R(3, 10), AmountDimension);
        var volume = new Volume(R(3, 2000)).ToQuantity();
        var expectedConcentration = new Quantity(R(200), ConcentrationDimension);
        Assert.AreEqual(expectedConcentration, amount.Divide(volume));
        Assert.AreEqual(amount, expectedConcentration.Multiply(volume));
        Assert.AreEqual(volume, amount.Divide(expectedConcentration));
        Console.WriteLine("MATH-RS741-CONCENTRATION-DYNAMIC|amount=3/10|volume=3/2000|concentration=200|dynamicArithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveConservedSyntheticAmountWithExplicitFinalVolume()
    {
        // No additive-volume, reaction, or nonideal-solution model is inferred.
        var initialConcentration = new Quantity(R(600), ConcentrationDimension);
        var initialVolume = new Volume(R(1, 2000)).ToQuantity();
        var conservedAmount = new Quantity(R(3, 10), AmountDimension);
        var finalVolume = new Volume(R(3, 2000)).ToQuantity();
        var finalConcentration = new Quantity(R(200), ConcentrationDimension);
        Assert.AreEqual(conservedAmount, initialConcentration.Multiply(initialVolume));
        Assert.AreEqual(finalConcentration, conservedAmount.Divide(finalVolume));
        Assert.AreEqual(conservedAmount, finalConcentration.Multiply(finalVolume));
        Console.WriteLine("MATH-RS741-DILUTION-DYNAMIC|conservedAmount=3/10|initial=600|final=200|suppliedVolume=true|PASS");
    }

    [TestMethod]
    public void ObserveDimensionalRefusalsAndRawSignedQuantityBoundary()
    {
        Assert.IsTrue(InheritedStandardUnitCatalog.TryGetById("si.kilogram", out var kilogram));
        Assert.IsNotNull(kilogram);
        Assert.ThrowsExactly<ArgumentException>(() => _ = PureUnitConverter.Convert(ExactRational.One, kilogram, ElectrochemicalUnitProfile.Mole));
        var mass = new Mass(R(3, 100)).ToQuantity();
        var amount = new Quantity(R(3, 10), AmountDimension);
        Assert.IsFalse(mass.TryAdd(amount, out _));
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = mass.Divide(new Quantity(ExactRational.Zero, AmountDimension)));
        Assert.ThrowsExactly<DivideByZeroException>(() => _ = amount.Divide(new Volume(ExactRational.Zero).ToQuantity()));
        var signedAmount = new Quantity(R(-3, 10), AmountDimension);
        Assert.AreEqual(R(-3, 10), signedAmount.Value);
        Assert.AreEqual(new Quantity(R(-200), ConcentrationDimension), signedAmount.Divide(new Volume(R(3, 2000)).ToQuantity()));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new Mass(R(-1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new Volume(R(-1)));
        Console.WriteLine("MATH-RS741-DYNAMIC-BOUNDARIES|incompatibleKinds=true|zeroDivisors=2|signedRawRepresentable=true|chemicalAdmission=false|PASS");
    }

    [TestMethod]
    public void ObserveCurrentCompiledRostersAndSelectedChemicalCandidateNames()
    {
        var core = typeof(Quantity).Assembly;
        var standard = typeof(ElectrochemicalUnitProfile).Assembly;
        Assert.AreEqual("dw.quantities", core.GetName().Name);
        Assert.AreEqual("dw.quantities.standard", standard.GetName().Name);
        var exported = core.GetExportedTypes();
        Assert.AreEqual(80, exported.Length);
        Assert.AreEqual(18, standard.GetExportedTypes().Length);
        foreach (var type in new[] { typeof(Quantity), typeof(DimensionVector), typeof(ExactRational), typeof(Mass), typeof(Volume), typeof(AmountOfSubstance), typeof(MolarMass), typeof(AmountConcentration) })
            Assert.IsTrue(exported.Contains(type), type.Name);
        var names = exported.Select(x => x.FullName).ToHashSet(StringComparer.Ordinal);
        // RS745 admits amount concentration; hydrogen-ion activity remains outside this assembly.
        foreach (var candidate in new[] { "HydrogenIonActivity" })
            Assert.IsFalse(names.Contains("dw.quantities." + candidate), candidate);
        Console.WriteLine("MATH-RS741-CORE-ROSTER|core=80|standard=18|addedMolar=2|addedSolution=1|selectedMissingNominalNames=1|scope=dw.quantities|PASS");
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
}
