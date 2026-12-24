using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15ExactConventionalCatalogGreenTests
{
    [TestMethod]
    public void ConventionalRosterMatchesIndependentExactScales()
    {
        var catalog = ExactImperialUnitCatalog.V1;
        Assert.AreEqual("math.exact-conventional-linear", catalog.CatalogId);
        Assert.AreEqual("2026-12-conventional-v1", catalog.Version);
        var length = new DimensionVector(1,0,0,0,0,0,0,0);
        var area = new DimensionVector(2,0,0,0,0,0,0,0);
        var mass = new DimensionVector(0,1,0,0,0,0,0,0);
        var volume = new DimensionVector(3,0,0,0,0,0,0,0);
        var speed = new DimensionVector(1,0,-1,0,0,0,0,0);
        var rows = new (string Id, string Symbol, string Kind, DimensionVector Dimension, string Scale, UnitSystem System)[]
        {
            ("si.metre","m","length",length,"1",UnitSystem.Si),
            ("si.square-metre","m2","area",area,"1",UnitSystem.Si),
            ("si.kilogram","kg","mass",mass,"1",UnitSystem.Si),
            ("si.cubic-metre","m3","volume",volume,"1",UnitSystem.Si),
            ("metric.litre","L","volume",volume,"0.001",UnitSystem.MetricInternational),
            ("si.metre-per-second","m/s","speed",speed,"1",UnitSystem.Si),
            ("imperial.inch","in","length",length,"0.0254",UnitSystem.BritishImperial),
            ("imperial.foot","ft","length",length,"0.3048",UnitSystem.BritishImperial),
            ("imperial.yard","yd","length",length,"0.9144",UnitSystem.BritishImperial),
            ("imperial.mile","mi","length",length,"1609.344",UnitSystem.BritishImperial),
            ("imperial.square-foot","ft2","area",area,"0.09290304",UnitSystem.BritishImperial),
            ("imperial.acre","ac","area",area,"4046.8564224",UnitSystem.BritishImperial),
            ("imperial.pound","lb","mass",mass,"0.45359237",UnitSystem.BritishImperial),
            ("imperial.ounce","oz","mass",mass,"0.028349523125",UnitSystem.BritishImperial),
            ("imperial.gallon","imp-gal","volume",volume,"0.00454609",UnitSystem.BritishImperial),
            ("imperial.pint","imp-pt","volume",volume,"0.00056826125",UnitSystem.BritishImperial),
            ("us.gallon","US-gal","volume",volume,"0.003785411784",UnitSystem.UsCustomary),
            ("us.pint","US-pt","volume",volume,"0.000473176473",UnitSystem.UsCustomary),
            ("us.cup","US-cup","volume",volume,"0.0002365882365",UnitSystem.UsCustomary),
            ("us.tablespoon","US-tbsp","volume",volume,"0.00001478676478125",UnitSystem.UsCustomary),
            ("us.teaspoon","US-tsp","volume",volume,"0.00000492892159375",UnitSystem.UsCustomary),
            ("us.mile-per-hour","mph","speed",speed,"0.44704",UnitSystem.UsCustomary),
            ("imperial.stone","st","mass",mass,"6.35029318",UnitSystem.BritishImperial),
            ("imperial.long-ton","imp-ton","mass",mass,"1016.0469088",UnitSystem.BritishImperial),
            ("us.short-ton","US-tn","mass",mass,"907.18474",UnitSystem.UsCustomary),
            ("imperial.quart","imp-qt","volume",volume,"0.0011365225",UnitSystem.BritishImperial),
            ("imperial.fluid-ounce","imp-fl-oz","volume",volume,"0.0000284130625",UnitSystem.BritishImperial),
            ("us.quart","US-qt","volume",volume,"0.000946352946",UnitSystem.UsCustomary),
            ("us.fluid-ounce","US-fl-oz","volume",volume,"0.0000295735295625",UnitSystem.UsCustomary)
        };
        Assert.AreEqual(rows.Length, catalog.Entries.Length);
        Assert.AreEqual(rows.Length, catalog.Entries.Select(e => e.Definition.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        foreach (var row in rows)
        {
            Assert.IsTrue(catalog.TryGetById(row.Id, out var entry), row.Id);
            Assert.IsNotNull(entry);
            Assert.AreEqual(row.Id, entry.Definition.Id);
            Assert.AreEqual(row.Symbol, entry.Definition.Symbol);
            Assert.AreEqual(row.Kind, entry.QuantityKind);
            Assert.AreEqual(row.Dimension, entry.Definition.Dimension);
            Assert.AreEqual(ExactRational.ParseInvariantDecimal(row.Scale), entry.Definition.ScaleToBase);
            Assert.AreEqual(row.System, entry.Definition.System);
            Assert.AreEqual(UnitTransformKind.Linear, entry.Definition.TransformKind);
            Assert.AreEqual(ExactRational.Zero, entry.Definition.OffsetToBase);
            Assert.IsFalse(string.IsNullOrWhiteSpace(entry.Provenance));
        }
        Console.WriteLine("MATH-RS660-CONVENTIONAL|entries=29|inherited=22|new=7|goldenRows=29|PASS");
    }

    [TestMethod]
    public void ConventionalConversionsKeepExactRatiosAndProfiles()
    {
        var catalog = ExactImperialUnitCatalog.V1;
        var rows = new (string Source, string Target, ExactRational Input, ExactRational Expected)[]
        {
            ("imperial.foot","imperial.inch",new(1,1),new(12,1)),
            ("imperial.mile","imperial.yard",new(1,1),new(1760,1)),
            ("imperial.acre","imperial.square-foot",new(1,1),new(43560,1)),
            ("imperial.stone","imperial.pound",new(1,1),new(14,1)),
            ("imperial.long-ton","imperial.pound",new(1,1),new(2240,1)),
            ("us.short-ton","imperial.pound",new(1,1),new(2000,1)),
            ("imperial.long-ton","us.short-ton",new(1,1),new(28,25)),
            ("imperial.quart","imperial.pint",new(1,1),new(2,1)),
            ("imperial.pint","imperial.fluid-ounce",new(1,1),new(20,1)),
            ("us.quart","us.pint",new(1,1),new(2,1)),
            ("us.pint","us.fluid-ounce",new(1,1),new(16,1)),
            ("imperial.gallon","metric.litre",new(1,1),new(454609,100000)),
            ("us.gallon","metric.litre",new(1,1),new(473176473,125000000)),
            ("us.mile-per-hour","si.metre-per-second",new(1,1),new(1397,3125))
        };
        foreach (var row in rows)
        {
            var result = catalog.Convert(row.Input, row.Source, row.Target);
            Assert.AreEqual(row.Expected, result, row.Source);
            Assert.AreEqual(row.Input, catalog.Convert(result, row.Target, row.Source), row.Target);
        }
        Assert.IsTrue(catalog.TryGetById("imperial.fluid-ounce", out var imperial));
        Assert.IsTrue(catalog.TryGetById("us.fluid-ounce", out var us));
        Assert.IsNotNull(imperial);
        Assert.IsNotNull(us);
        Assert.AreNotEqual(imperial.Definition.ScaleToBase, us.Definition.ScaleToBase);
        foreach (var id in new[] { "ton", "fl-oz", "pint", "gallon", "IMPERIAL.PINT", "us.dry-pint" })
            Assert.IsFalse(catalog.TryGetById(id, out _), id);
        Assert.ThrowsExactly<ArgumentException>(() => catalog.Convert(ExactRational.One, "imperial.ounce", "imperial.fluid-ounce"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => catalog.Convert(ExactRational.One, "ton", "si.kilogram"));
        Console.WriteLine("MATH-RS660-CONVERT|golden=14|inverse=14|profileRefusals=6|wrongKindRefusals=1|missingRefusals=1|PASS");
    }

    [TestMethod]
    public void TemperatureRosterHasFourExactTaggedDefinitions()
    {
        var catalog = ExactTemperatureUnitCatalog.V1;
        Assert.AreEqual("math.exact-temperature", catalog.CatalogId);
        Assert.AreEqual("2026-12-temperature-v1", catalog.Version);
        Assert.AreEqual("math.rs660.temperature", catalog.Provenance);
        var expected = new (string Id, string Symbol, ExactRational Scale, ExactRational Offset, UnitSystem System)[]
        {
            ("si.kelvin","K",new(1,1),new(0,1),UnitSystem.Si),
            ("si.celsius","degC",new(1,1),new(5463,20),UnitSystem.Si),
            ("us.fahrenheit","degF",new(5,9),new(45967,180),UnitSystem.UsCustomary),
            ("us.rankine","degR",new(5,9),new(0,1),UnitSystem.UsCustomary)
        };
        Assert.AreEqual(expected.Length, catalog.Units.Length);
        Assert.AreEqual(expected.Length, catalog.Units.Select(unit => unit.Id).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in expected)
        {
            Assert.IsTrue(catalog.TryGetById(row.Id, out var unit), row.Id);
            Assert.IsNotNull(unit);
            Assert.AreEqual(row.Id, unit.Id);
            Assert.AreEqual(row.Symbol, unit.Symbol);
            Assert.AreEqual(row.Scale, unit.ScaleToBase);
            Assert.AreEqual(row.Offset, unit.OffsetToBase);
            Assert.AreEqual(row.System, unit.System);
            Assert.AreEqual(new DimensionVector(0,0,0,0,1,0,0,0), unit.Dimension);
            Assert.AreEqual(UnitTransformKind.AbsoluteTemperature, unit.TransformKind);
        }
        Console.WriteLine("MATH-RS660-TEMPERATURE|entries=4|inherited=3|new=1|goldenRows=4|PASS");
    }

    [TestMethod]
    public void TaggedTemperaturePointsAndIntervalsHaveExactInverseConversions()
    {
        var catalog = ExactTemperatureUnitCatalog.V1;
        var points = new (string Source, string Target, ExactRational Input, ExactRational Expected)[]
        {
            ("us.fahrenheit","si.celsius",new(32,1),new(0,1)),
            ("si.celsius","si.kelvin",new(0,1),new(5463,20)),
            ("us.rankine","si.kelvin",new(180,1),new(100,1)),
            ("us.fahrenheit","us.rankine",new(32,1),new(49167,100)),
            ("us.rankine","us.fahrenheit",new(0,1),new(-45967,100)),
            ("si.celsius","us.rankine",new(-5463,20),new(0,1))
        };
        foreach (var row in points)
            CheckTemperature(catalog, TemperatureKind.Absolute, row.Source, row.Target, row.Input, row.Expected);
        var intervals = new (string Source, string Target, ExactRational Input, ExactRational Expected)[]
        {
            ("us.fahrenheit","si.celsius",new(18,1),new(10,1)),
            ("us.rankine","si.kelvin",new(-18,1),new(-10,1)),
            ("si.celsius","us.rankine",new(10,1),new(18,1)),
            ("us.rankine","us.fahrenheit",new(-5,1),new(-5,1)),
            ("si.kelvin","si.celsius",new(0,1),new(0,1))
        };
        foreach (var row in intervals)
            CheckTemperature(catalog, TemperatureKind.Interval, row.Source, row.Target, row.Input, row.Expected);
        Console.WriteLine("MATH-RS660-AFFINE|pointGolden=6|pointInverse=6|intervalGolden=5|intervalInverse=5|PASS");
    }

    [TestMethod]
    public void TemperatureDomainAndSelectionRefuseInvalidInputs()
    {
        var catalog = ExactTemperatureUnitCatalog.V1;
        foreach (var row in new (string Id, ExactRational BelowZero)[]
        {
            ("si.kelvin",new(-1,100)), ("si.celsius",new(-683,  2)),
            ("us.fahrenheit",new(-460,1)), ("us.rankine",new(-1,100))
        })
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
                catalog.Convert(TemperatureMeasurement.Absolute(row.BelowZero), row.Id, "si.kelvin"), row.Id);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            catalog.Convert(new TemperatureMeasurement(ExactRational.One, (TemperatureKind)99), "si.kelvin", "si.celsius"));
        foreach (var id in new[] { "K", "degR", "US.RANKINE", "si.metre", "si.millikelvin" })
            Assert.IsFalse(catalog.TryGetById(id, out _), id);
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            catalog.Convert(TemperatureMeasurement.Interval(ExactRational.One), "si.metre", "si.kelvin"));
        Assert.ThrowsExactly<KeyNotFoundException>(() =>
            catalog.Convert(TemperatureMeasurement.Interval(ExactRational.One), "si.kelvin", "degR"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => catalog.TryGetById(new string('a',129), out _));
        // Existing legacy pure conversion is intentionally not narrowed.
        var kelvin = InheritedStandardUnitCatalog.All.Single(unit => unit.Id == "si.kelvin");
        var negative = TemperatureMeasurement.Absolute(new ExactRational(-1,1));
        Assert.AreEqual(negative, PureUnitConverter.Convert(negative, kelvin, kelvin));
        Console.WriteLine("MATH-RS660-DOMAIN|belowZeroRefusals=4|unknownTagRefusals=1|lookupRefusals=8|legacyPreserved=true|PASS");
    }

    [TestMethod]
    public void NewSnapshotsDoNotMutateOrEnrolHistoricalCatalogues()
    {
        Assert.AreEqual(14, StandardUnitCatalog.All.Length);
        Assert.AreEqual(58, InheritedStandardUnitCatalog.All.Length);
        Assert.AreEqual(6, ElectrochemicalUnitProfile.All.Length);
        Assert.AreEqual(11, ExactLinearUnitCatalog.SiV1.Entries.Length);
        Assert.AreEqual(371, ExactPrefixUnitCatalog.V1.Entries.Length);
        Assert.IsFalse(InheritedStandardUnitCatalog.TryGetById("imperial.stone", out _));
        Assert.IsFalse(InheritedStandardUnitCatalog.TryGetById("us.rankine", out _));
        var linear = ExactImperialUnitCatalog.V1;
        var temperature = ExactTemperatureUnitCatalog.V1;
        var mass = new ExactQuantityWireValue(
            new Quantity(ExactRational.One, DimensionVector.MassDimension),
            linear.CatalogId, linear.Version, "si", "si.kilogram", "mass");
        var absolute = new ExactQuantityWireValue(
            new Quantity(ExactRational.One, DimensionVector.TemperatureDimension),
            temperature.CatalogId, temperature.Version, "si", "si.kelvin", "unknown");
        Assert.ThrowsExactly<ArgumentException>(() => ExactQuantityWireCodec.Encode(mass));
        Assert.ThrowsExactly<ArgumentException>(() => ExactQuantityWireCodec.Encode(absolute));
        Console.WriteLine("MATH-RS660-SEPARATION|historicalIds=78|prefixEntries=371|siV1=11|newWireRefusals=2|PASS");
    }

    private static void CheckTemperature(ExactTemperatureUnitCatalog catalog, TemperatureKind kind,
        string source, string target, ExactRational input, ExactRational expected)
    {
        var initial = new TemperatureMeasurement(input, kind);
        var result = catalog.Convert(initial, source, target);
        Assert.AreEqual(new TemperatureMeasurement(expected, kind), result, source);
        Assert.AreEqual(initial, catalog.Convert(result, target, source), target);
    }
}
