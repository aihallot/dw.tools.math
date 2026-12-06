using System.Text;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15ExactLinearCatalogGreenTests
{
    [TestMethod]
    public void SiV1MatchesIndependentElevenRowRoster()
    {
        var catalog = ExactLinearUnitCatalog.SiV1;
        Assert.AreEqual("math.si-exact-linear", catalog.CatalogId);
        Assert.AreEqual("2026-12-exact-v1", catalog.Version);
        var expected = new (string Id, string Symbol, string Name, string Kind,
            DimensionVector Dimension, ExactRational Scale, string Provenance)[]
        {
            ("si.candela", "cd", "candela", "luminous-intensity", new(0,0,0,0,0,0,1,0), new(1,1), "math.rs636.si-base"),
            ("si.newton", "N", "newton", "force", new(1,1,-2,0,0,0,0,0), new(1,1), "math.rs636.si-derived"),
            ("si.joule", "J", "joule", "energy", new(2,1,-2,0,0,0,0,0), new(1,1), "math.rs636.si-derived"),
            ("si.hertz", "Hz", "hertz", "frequency", new(0,0,-1,0,0,0,0,0), new(1,1), "math.rs636.si-derived"),
            ("si.becquerel", "Bq", "becquerel", "activity", new(0,0,-1,0,0,0,0,0), new(1,1), "math.rs636.si-derived"),
            ("si.radian", "rad", "radian", "plane-angle", new(0,0,0,0,0,0,0,0), new(1,1), "math.rs636.si-derived"),
            ("si.kilonewton", "kN", "kilonewton", "force", new(1,1,-2,0,0,0,0,0), new(1000,1), "math.rs636.si-prefix"),
            ("si.kilojoule", "kJ", "kilojoule", "energy", new(2,1,-2,0,0,0,0,0), new(1000,1), "math.rs636.si-prefix"),
            ("si.kilohertz", "kHz", "kilohertz", "frequency", new(0,0,-1,0,0,0,0,0), new(1000,1), "math.rs636.si-prefix"),
            ("si.kilobecquerel", "kBq", "kilobecquerel", "activity", new(0,0,-1,0,0,0,0,0), new(1000,1), "math.rs636.si-prefix"),
            ("si.milliradian", "mrad", "milliradian", "plane-angle", new(0,0,0,0,0,0,0,0), new(1,1000), "math.rs636.si-prefix")
        };
        Assert.AreEqual(expected.Length, catalog.Entries.Length);
        Assert.AreEqual(expected.Length, catalog.Entries.Select(e => e.Definition.Id).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in expected)
        {
            Assert.IsTrue(catalog.TryGetById(row.Id, out var entry), row.Id);
            Assert.IsNotNull(entry);
            Assert.AreEqual(row.Id, entry.Definition.Id);
            Assert.AreEqual(row.Symbol, entry.Definition.Symbol);
            Assert.AreEqual(row.Name, entry.Definition.Name);
            Assert.AreEqual(row.Kind, entry.QuantityKind);
            Assert.AreEqual(row.Dimension, entry.Definition.Dimension);
            Assert.AreEqual(row.Scale, entry.Definition.ScaleToBase);
            Assert.AreEqual(row.Provenance, entry.Provenance);
            Assert.AreEqual(UnitSystem.Si, entry.Definition.System);
            Assert.AreEqual(ExactRational.Zero, entry.Definition.OffsetToBase);
            Assert.AreEqual(UnitTransformKind.Linear, entry.Definition.TransformKind);
        }
        Console.WriteLine("MATH-RS658-ROSTER|entries=11|distinctIds=11|goldenRows=11|PASS");
    }

    [TestMethod]
    public void ExactScaledGoldenConversionsAndInverses()
    {
        var catalog = ExactLinearUnitCatalog.SiV1;
        var rows = new (string Source, string Target, ExactRational Input, ExactRational Expected)[]
        {
            ("si.kilonewton", "si.newton", new(2,1), new(2000,1)),
            ("si.kilojoule", "si.joule", new(3,2), new(1500,1)),
            ("si.kilohertz", "si.hertz", new(1,4), new(250,1)),
            ("si.kilobecquerel", "si.becquerel", new(2,1), new(2000,1)),
            ("si.milliradian", "si.radian", new(250,1), new(1,4))
        };
        foreach (var row in rows)
        {
            var result = catalog.Convert(row.Input, row.Source, row.Target);
            Assert.AreEqual(row.Expected, result, row.Source);
            Assert.AreEqual(row.Input, catalog.Convert(result, row.Target, row.Source), row.Target);
        }
        Console.WriteLine("MATH-RS658-CONVERT|golden=5|inverse=5|PASS");
    }

    [TestMethod]
    public void KindAndDimensionAreIndependentConversionRequirements()
    {
        var catalog = ExactLinearUnitCatalog.SiV1;
        RefuseBoth(catalog, "si.hertz", "si.becquerel");
        var energy = new DimensionVector(2,1,-2,0,0,0,0,0);
        var scalar = new DimensionVector(0,0,0,0,0,0,0,0);
        var custom = Snapshot(
            Entry("test.energy", "energy", energy),
            Entry("test.torque", "torque", energy),
            Entry("test.angle", "plane-angle", scalar),
            Entry("test.scalar", "scalar", scalar),
            Entry("test.wrong-energy", "energy", scalar),
            Entry("test.case-kind", "Energy", energy));
        RefuseBoth(custom, "test.energy", "test.torque");
        RefuseBoth(custom, "test.angle", "test.scalar");
        RefuseBoth(custom, "test.energy", "test.wrong-energy");
        RefuseBoth(custom, "test.energy", "test.case-kind");
        Assert.AreEqual(6, custom.Entries.Length);
        Console.WriteLine("MATH-RS658-KIND|equalDimensionWrongKindRefusals=8|sameKindWrongDimensionRefusals=2|PASS");
    }

    [TestMethod]
    public void AdmissionRefusesInvalidDefinitionsWithoutChangingLegacyModel()
    {
        var dimension = DimensionVector.LengthDimension;
        var negative = Entry("test.negative", "length", dimension, scale: new(-1,1));
        Assert.AreEqual(new ExactRational(-1,1), negative.Definition.ScaleToBase);
        Assert.ThrowsExactly<ArgumentException>(() => Snapshot(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Entry("test.zero", "length", dimension, scale: ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Snapshot(Entry("test.offset", "length", dimension, offset: ExactRational.One)));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Snapshot(Entry("test.affine", "temperature", DimensionVector.TemperatureDimension,
                transform: UnitTransformKind.AbsoluteTemperature)));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Snapshot(Entry("test.transform", "length", dimension, transform: (UnitTransformKind)99)));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Snapshot(Entry("test.system", "length", dimension, system: (UnitSystem)99)));
        Assert.ThrowsExactly<ArgumentException>(() => Snapshot(new ExactLinearCatalogEntry(null!, "length", "test.reference")));
        Assert.ThrowsExactly<ArgumentException>(() => Snapshot((ExactLinearCatalogEntry)null!));
        Console.WriteLine("MATH-RS658-ADMISSION|invalidDefinitions=8|zeroScaleRefusedByLegacyConstructor=true|PASS");
    }

    [TestMethod]
    public void CanonicalTokensAndExplicitProvenanceAreRequired()
    {
        var valid = Entry("test.length", "length", DimensionVector.LengthDimension);
        foreach (var bad in new[] { "", "bad token", "bad/slash", "caf\u00e9", new string('a', 129) })
        {
            Assert.ThrowsExactly<ArgumentException>(() => new ExactLinearUnitCatalog(bad, "v1", [valid]));
            Assert.ThrowsExactly<ArgumentException>(() => new ExactLinearUnitCatalog("test.catalog", bad, [valid]));
            Assert.ThrowsExactly<ArgumentException>(() => Snapshot(valid with { QuantityKind = bad }));
        }
        foreach (var bad in new[] { "bad token", "bad/slash", "caf\u00e9", new string('a', 129) })
            Assert.ThrowsExactly<ArgumentException>(() => Snapshot(Entry(bad, "length", DimensionVector.LengthDimension)));
        foreach (var bad in new[] { "", " ", "\t" })
            Assert.ThrowsExactly<ArgumentException>(() => Snapshot(valid with { Provenance = bad }));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ExactLinearUnitCatalog("test.catalog", "v1", null!));

        var maximum = new string('a', 128);
        var bounded = new ExactLinearUnitCatalog(maximum, maximum,
            [Entry(maximum, maximum, DimensionVector.LengthDimension)]);
        Assert.IsTrue(bounded.TryGetById(maximum, out var admitted));
        Assert.IsNotNull(admitted);
        Assert.AreEqual(maximum, admitted.QuantityKind);
        Assert.AreEqual(maximum, bounded.CatalogId);
        Assert.AreEqual(maximum, bounded.Version);
        Console.WriteLine("MATH-RS658-TOKENS|refusals=23|max128Accepted=true|PASS");
    }

    [TestMethod]
    public void SnapshotPreservesDistinctIdentitiesAndRefusesDuplicateIds()
    {
        var first = Entry("test.length", "length", DimensionVector.LengthDimension);
        var second = Entry("test.other", "length", DimensionVector.LengthDimension);
        Assert.ThrowsExactly<ArgumentException>(() => Snapshot(first, first));
        Assert.ThrowsExactly<ArgumentException>(() =>
            Snapshot(first, Entry("TEST.LENGTH", "length", DimensionVector.LengthDimension)));
        var input = new List<ExactLinearCatalogEntry> { first, second };
        var snapshot = new ExactLinearUnitCatalog("test.catalog", "v1", input);
        input.Clear();
        input.Add(Entry("test.replacement", "length", DimensionVector.LengthDimension));
        Assert.AreEqual(2, snapshot.Entries.Length);
        Assert.IsTrue(snapshot.TryGetById("test.length", out var preserved));
        Assert.AreEqual(first, preserved);
        Assert.IsTrue(snapshot.TryGetById("test.other", out _));
        Assert.IsFalse(snapshot.TryGetById("test.replacement", out _));
        Assert.AreEqual(new ExactRational(7,3), snapshot.Convert(new ExactRational(7,3), "test.length", "test.other"));
        Console.WriteLine("MATH-RS658-SNAPSHOT|duplicateRefusals=2|sameTupleDistinctIds=true|sourceMutationIsolated=true|PASS");
    }

    [TestMethod]
    public void CanonicalLookupDoesNotResolveSymbolsAliasesOrOtherCatalogues()
    {
        var catalog = ExactLinearUnitCatalog.SiV1;
        Assert.IsTrue(catalog.TryGetById("si.newton", out _));
        foreach (var unselected in new[] { "N", "newton", "SI.NEWTON", "si.metre", "si.volt" })
            Assert.IsFalse(catalog.TryGetById(unselected, out _), unselected);
        Assert.ThrowsExactly<ArgumentException>(() => catalog.TryGetById("si.newton ", out _));
        Assert.ThrowsExactly<KeyNotFoundException>(() => catalog.Convert(ExactRational.One, "N", "si.newton"));
        Assert.ThrowsExactly<KeyNotFoundException>(() => catalog.Convert(ExactRational.One, "si.newton", "N"));
        var custom = Snapshot(new ExactLinearCatalogEntry(
            new UnitDefinition("test.alias", "symbol", "unit name", UnitSystem.Si,
                DimensionVector.LengthDimension, ExactRational.One, ExactRational.Zero,
                UnitTransformKind.Linear, "alternate"), "length", "test.reference"));
        Assert.IsTrue(custom.TryGetById("test.alias", out _));
        Assert.IsFalse(custom.TryGetById("alternate", out _));
        Assert.IsFalse(custom.TryGetById("symbol", out _));
        Assert.IsFalse(custom.TryGetById("unit", out _));
        Console.WriteLine("MATH-RS658-LOOKUP|ordinalOnly=true|noImplicitFallback=true|missingConversionRefusals=2|PASS");
    }

    [TestMethod]
    public void HistoricalWireRemainsSeparateFromNewCatalogue()
    {
        var catalog = ExactLinearUnitCatalog.SiV1;
        var legacy = new ExactQuantityWireValue(
            new Quantity(new ExactRational(1,4), DimensionVector.MassDimension),
            "math.inherited-standard", "0.2.0", "si", "si.gram", "mass");
        var legacyBytes = ExactQuantityWireCodec.Encode(legacy);
        Assert.AreEqual(legacy, ExactQuantityWireCodec.Decode(legacyBytes));
        var newValue = new ExactQuantityWireValue(
            new Quantity(ExactRational.One, new DimensionVector(1,1,-2,0,0,0,0,0)),
            catalog.CatalogId, catalog.Version, "si", "si.newton", "unknown");
        Assert.ThrowsExactly<ArgumentException>(() => ExactQuantityWireCodec.Encode(newValue));
        Assert.ThrowsExactly<ArgumentException>(() => ExactQuantityWireCodec.Encode(legacy with
        {
            CatalogueId = catalog.CatalogId, CatalogueVersion = catalog.Version
        }));
        const string newWire = """
            {"version":"math-quantity/1","base":{"version":"math-rational/1","numerator":"1","denominator":"1"},"dimensions":[1,1,-2,0,0,0,0,0],"catalogue":"math.si-exact-linear","catalogueVersion":"2026-12-exact-v1","profile":"si","unit":"si.newton","kind":"unknown"}
            """;
        Assert.ThrowsExactly<FormatException>(() => ExactQuantityWireCodec.Decode(Encoding.UTF8.GetBytes(newWire)));
        Console.WriteLine("MATH-RS658-WIRE|historicalRoundTrip=true|newSelectorEncodeRefusals=2|newSelectorDecodeRefusals=1|PASS");
    }

    private static ExactLinearUnitCatalog Snapshot(params ExactLinearCatalogEntry[] entries) =>
        new("test.catalog", "v1", entries);

    private static ExactLinearCatalogEntry Entry(string id, string kind, DimensionVector dimension,
        ExactRational? scale = null, ExactRational? offset = null,
        UnitTransformKind transform = UnitTransformKind.Linear, UnitSystem system = UnitSystem.Si) =>
        new(new UnitDefinition(id, id, id, system, dimension,
            scale ?? ExactRational.One, offset ?? ExactRational.Zero, transform), kind, "test.reference");

    private static void RefuseBoth(ExactLinearUnitCatalog catalog, string left, string right)
    {
        Assert.ThrowsExactly<ArgumentException>(() => catalog.Convert(ExactRational.One, left, right));
        Assert.ThrowsExactly<ArgumentException>(() => catalog.Convert(ExactRational.One, right, left));
    }
}
