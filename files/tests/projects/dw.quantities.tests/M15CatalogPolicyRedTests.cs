using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15CatalogPolicyRedTests
{
    [TestMethod]
    public void ObserveExactLinearGoldenConversionsAndInverse()
    {
        var inch = Inherited("imperial.inch");
        var metre = Inherited("si.metre");
        var gram = Inherited("si.gram");
        var kilogram = Inherited("si.kilogram");
        var kibibyte = Strict("kibibyte");
        var byteUnit = Strict("byte");

        var length = PureUnitConverter.Convert(new ExactRational(5, 1), inch, metre);
        Assert.AreEqual(new ExactRational(127, 1000), length);
        Assert.AreEqual(new ExactRational(5, 1), PureUnitConverter.Convert(length, metre, inch));

        var mass = PureUnitConverter.Convert(new ExactRational(250, 1), gram, kilogram);
        Assert.AreEqual(new ExactRational(1, 4), mass);
        Assert.AreEqual(new ExactRational(250, 1), PureUnitConverter.Convert(mass, kilogram, gram));

        var information = PureUnitConverter.Convert(new ExactRational(3, 1), kibibyte, byteUnit);
        Assert.AreEqual(new ExactRational(3072, 1), information);
        Assert.AreEqual(new ExactRational(3, 1), PureUnitConverter.Convert(information, byteUnit, kibibyte));
        Console.WriteLine("MATH-RS656-LINEAR|golden=3|inverse=3|PASS");
    }

    [TestMethod]
    public void ObserveTaggedAffinePointsAndIntervalsWithoutOffsetLeakage()
    {
        var fahrenheit = Inherited("us.fahrenheit");
        var celsius = Inherited("si.celsius");
        var kelvin = Inherited("si.kelvin");

        var freezingF = TemperatureMeasurement.Absolute(new ExactRational(32, 1));
        var freezingC = PureUnitConverter.Convert(freezingF, fahrenheit, celsius);
        Assert.AreEqual(TemperatureMeasurement.Absolute(ExactRational.Zero), freezingC);
        Assert.AreEqual(freezingF, PureUnitConverter.Convert(freezingC, celsius, fahrenheit));

        var freezingK = PureUnitConverter.Convert(freezingC, celsius, kelvin);
        Assert.AreEqual(TemperatureMeasurement.Absolute(new ExactRational(5463, 20)), freezingK);
        Assert.AreEqual(freezingC, PureUnitConverter.Convert(freezingK, kelvin, celsius));

        var deltaF = TemperatureMeasurement.Interval(new ExactRational(18, 1));
        var deltaC = PureUnitConverter.Convert(deltaF, fahrenheit, celsius);
        Assert.AreEqual(TemperatureMeasurement.Interval(new ExactRational(10, 1)), deltaC);
        Assert.AreEqual(deltaF, PureUnitConverter.Convert(deltaC, celsius, fahrenheit));
        Assert.AreEqual(deltaC, PureUnitConverter.Convert(deltaC, celsius, kelvin));

        Console.WriteLine("MATH-RS656-AFFINE|pointGolden=2|pointInverse=2|intervalGolden=2|intervalInverse=1|PASS");
    }

    [TestMethod]
    public void ObserveIncompatibleDimensionsAndScalarTransformRefusals()
    {
        var metre = Inherited("si.metre");
        var kilogram = Inherited("si.kilogram");
        var celsius = Inherited("si.celsius");
        var syntheticLinearTemperature = new UnitDefinition(
            "test.linear-temperature", "test-linear-temperature", "test linear temperature",
            UnitSystem.Si, DimensionVector.TemperatureDimension, ExactRational.One,
            ExactRational.Zero, UnitTransformKind.Linear);

        Assert.ThrowsExactly<ArgumentException>(() =>
            PureUnitConverter.Convert(ExactRational.One, metre, kilogram));
        Assert.ThrowsExactly<ArgumentException>(() =>
            PureUnitConverter.Convert(TemperatureMeasurement.Interval(ExactRational.One), metre, celsius));
        Assert.ThrowsExactly<ArgumentException>(() =>
            PureUnitConverter.Convert(ExactRational.One, celsius, syntheticLinearTemperature));

        Console.WriteLine("MATH-RS656-REFUSAL|dimension=2|scalarTransform=1|PASS");
    }

    [TestMethod]
    public void ObserveLegacyNegativeScaleAcceptanceAndZeroScaleRefusal()
    {
        var negative = new UnitDefinition("test.negative-scale", "test-negative-scale", "test negative scale",
            UnitSystem.Si, DimensionVector.LengthDimension, new ExactRational(-2, 1),
            ExactRational.Zero, UnitTransformKind.Linear);
        var metre = Inherited("si.metre");
        var converted = PureUnitConverter.Convert(new ExactRational(3, 1), negative, metre);
        Assert.AreEqual(new ExactRational(-6, 1), converted);
        Assert.AreEqual(new ExactRational(3, 1), PureUnitConverter.Convert(converted, metre, negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            new UnitDefinition("test.zero-scale", "test-zero-scale", "test zero scale",
                UnitSystem.Si, DimensionVector.LengthDimension, ExactRational.Zero,
                ExactRational.Zero, UnitTransformKind.Linear));

        Console.WriteLine("MATH-RS656-LEGACY|negativeScaleAccepted=true|zeroScaleRefused=true|newPolicyAdmitted=false|PASS");
    }

    [TestMethod]
    public void ObserveLegacyLinearOffsetAndTaggedTemperatureGuard()
    {
        var offsetLength = new UnitDefinition("test.offset-length", "test-offset-length", "test offset length",
            UnitSystem.Si, DimensionVector.LengthDimension, new ExactRational(2, 1),
            ExactRational.One, UnitTransformKind.Linear);
        var metre = Inherited("si.metre");
        var converted = PureUnitConverter.Convert(new ExactRational(3, 1), offsetLength, metre);
        Assert.AreEqual(new ExactRational(7, 1), converted);
        Assert.AreEqual(new ExactRational(3, 1), PureUnitConverter.Convert(converted, metre, offsetLength));

        var offsetTemperature = new UnitDefinition("test.offset-temperature", "test-offset-temperature", "test offset temperature",
            UnitSystem.Si, DimensionVector.TemperatureDimension, ExactRational.One,
            ExactRational.One, UnitTransformKind.Linear);
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            offsetTemperature.ToBase(TemperatureMeasurement.Interval(ExactRational.One)));
        Assert.ThrowsExactly<InvalidOperationException>(() =>
            offsetTemperature.FromBase(TemperatureMeasurement.Absolute(ExactRational.One)));

        Console.WriteLine("MATH-RS656-LEGACY|linearOffsetAccepted=true|taggedOffsetRefusals=2|newPolicyAdmitted=false|PASS");
    }

    [TestMethod]
    public void ObserveFiniteTransformAndLiteralSymbolGaps()
    {
        var transformNames = Enum.GetNames<UnitTransformKind>();
        Assert.AreEqual(2, transformNames.Length);
        Assert.IsTrue(transformNames.SequenceEqual(new[] { "Linear", "AbsoluteTemperature" }, StringComparer.Ordinal));
        var units = StandardUnitCatalog.All.Concat(InheritedStandardUnitCatalog.All)
            .Concat(ElectrochemicalUnitProfile.All).ToArray();
        Assert.AreEqual(78, units.Length);
        Assert.AreEqual(78, units.Select(u => u.Id).Distinct(StringComparer.Ordinal).Count());
        var symbols = units.Select(u => u.Symbol).ToHashSet(StringComparer.Ordinal);
        string[] absentSymbols = ["cd", "N", "J", "Hz", "Bq", "rad", "dB"];
        foreach (var symbol in absentSymbols)
            Assert.IsFalse(symbols.Contains(symbol), symbol);

        Console.WriteLine("MATH-RS656-GAPS|transformKinds=2|existingIds=78|absentLiteralSymbols=7|fullExternalCoverageClaimed=false|PASS");
    }

    private static UnitDefinition Inherited(string id) =>
        InheritedStandardUnitCatalog.All.Single(unit => unit.Id == id);

    private static UnitDefinition Strict(string id) =>
        StandardUnitCatalog.All.Single(unit => unit.Id == id);
}
