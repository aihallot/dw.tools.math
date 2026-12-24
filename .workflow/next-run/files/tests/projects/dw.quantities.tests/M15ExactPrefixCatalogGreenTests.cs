using System.Numerics;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M15ExactPrefixCatalogGreenTests
{
    [TestMethod]
    public void CompleteSelectedDecimalRosterMatchesIndependentRootAndPrefixOracles()
    {
        var catalog = ExactPrefixUnitCatalog.V1;
        Assert.AreEqual("math.exact-prefix", catalog.CatalogId);
        Assert.AreEqual("2026-12-prefix-v1", catalog.Version);
        var roots = new (string Id, string Name, string Symbol, string Kind, DimensionVector Dimension, ExactRational Scale)[]
        {
            ("si.metre", "metre", "m", "length", new(1,0,0,0,0,0,0,0), new(1,1)),
            ("si.gram", "gram", "g", "mass", new(0,1,0,0,0,0,0,0), new(1,1000)),
            ("si.second", "second", "s", "time", new(0,0,1,0,0,0,0,0), new(1,1)),
            ("si.ampere", "ampere", "A", "electric-current", new(0,0,0,1,0,0,0,0), new(1,1)),
            ("si.mole", "mole", "mol", "amount-of-substance", new(0,0,0,0,0,1,0,0), new(1,1)),
            ("si.volt", "volt", "V", "voltage", new(2,1,-3,-1,0,0,0,0), new(1,1)),
            ("si.ohm", "ohm", "\u03a9", "resistance", new(2,1,-3,-2,0,0,0,0), new(1,1)),
            ("si.watt", "watt", "W", "power", new(2,1,-3,0,0,0,0,0), new(1,1)),
            ("si.candela", "candela", "cd", "luminous-intensity", new(0,0,0,0,0,0,1,0), new(1,1)),
            ("si.newton", "newton", "N", "force", new(1,1,-2,0,0,0,0,0), new(1,1)),
            ("si.joule", "joule", "J", "energy", new(2,1,-2,0,0,0,0,0), new(1,1)),
            ("si.hertz", "hertz", "Hz", "frequency", new(0,0,-1,0,0,0,0,0), new(1,1)),
            ("si.becquerel", "becquerel", "Bq", "activity", new(0,0,-1,0,0,0,0,0), new(1,1)),
            ("si.radian", "radian", "rad", "plane-angle", new(0,0,0,0,0,0,0,0), new(1,1))
        };
        var prefixes = new (string Name, string Symbol, string Factor)[]
        {
            ("quetta","Q","1000000000000000000000000000000"),
            ("ronna","R","1000000000000000000000000000"),
            ("yotta","Y","1000000000000000000000000"),
            ("zetta","Z","1000000000000000000000"),
            ("exa","E","1000000000000000000"), ("peta","P","1000000000000000"),
            ("tera","T","1000000000000"), ("giga","G","1000000000"),
            ("mega","M","1000000"), ("kilo","k","1000"), ("hecto","h","100"), ("deca","da","10"),
            ("deci","d","1/10"), ("centi","c","1/100"), ("milli","m","1/1000"),
            ("micro","\u00b5","1/1000000"), ("nano","n","1/1000000000"),
            ("pico","p","1/1000000000000"), ("femto","f","1/1000000000000000"),
            ("atto","a","1/1000000000000000000"), ("zepto","z","1/1000000000000000000000"),
            ("yocto","y","1/1000000000000000000000000"),
            ("ronto","r","1/1000000000000000000000000000"),
            ("quecto","q","1/1000000000000000000000000000000")
        };
        var expectedIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var root in roots)
        {
            Assert.IsTrue(expectedIds.Add(root.Id));
            var rootEntry = Find(root.Id);
            Check(rootEntry, root.Id, root.Name, root.Symbol, root.Kind, root.Dimension, root.Scale, UnitSystem.Si);
            foreach (var prefix in prefixes)
            {
                var factor = ExactRational.ParseInvariant(prefix.Factor);
                var id = "si." + prefix.Name + root.Name;
                Assert.IsTrue(expectedIds.Add(id), id);
                Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed(root.Id, prefix.Symbol, out var actual), id);
                Assert.IsNotNull(actual);
                Check(actual, id, prefix.Name + root.Name, prefix.Symbol + root.Symbol,
                    root.Kind, root.Dimension, root.Scale * factor, UnitSystem.Si);
                Assert.AreEqual("math.rs659.si-prefix", actual.Provenance, id);
                Assert.AreEqual(actual, Find(id));
                Assert.AreEqual(factor, catalog.Convert(ExactRational.One, id, root.Id), id);
                Assert.AreEqual(ExactRational.One, catalog.Convert(factor, root.Id, id), id);
            }
        }
        Assert.AreEqual(350, expectedIds.Count);
        Console.WriteLine("MATH-RS659-DECIMAL|roots=14|prefixes=24|derived=336|goldenAndInversePairs=336|PASS");
    }

    [TestMethod]
    public void InformationMultiplesUseByteBaseAndDistinctDecimalAndBinaryFactors()
    {
        var catalog = ExactPrefixUnitCatalog.V1;
        var dimension = new DimensionVector(0,0,0,0,0,0,0,1);
        Check(Find("information.byte"), "information.byte", "byte", "B", "information", dimension, ExactRational.One, UnitSystem.Si);
        var rows = new (string Name, string Symbol, string DecimalFactor, string BinaryName, string BinarySymbol, int BinaryExponent)[]
        {
            ("kilo","k","1000","kibi","Ki",10), ("mega","M","1000000","mebi","Mi",20),
            ("giga","G","1000000000","gibi","Gi",30), ("tera","T","1000000000000","tebi","Ti",40),
            ("peta","P","1000000000000000","pebi","Pi",50), ("exa","E","1000000000000000000","exbi","Ei",60),
            ("zetta","Z","1000000000000000000000","zebi","Zi",70),
            ("yotta","Y","1000000000000000000000000","yobi","Yi",80),
            ("ronna","R","1000000000000000000000000000","robi","Ri",90),
            ("quetta","Q","1000000000000000000000000000000","quebi","Qi",100)
        };
        foreach (var row in rows)
        {
            var decimalFactor = ExactRational.ParseInvariant(row.DecimalFactor);
            var binaryFactor = new ExactRational(BigInteger.One << row.BinaryExponent, BigInteger.One);
            var decimalId = "si." + row.Name + "byte";
            var binaryId = "iec." + row.BinaryName + "byte";
            Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("information.byte", row.Symbol, out var decimalEntry));
            Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("information.byte", row.BinarySymbol, out var binaryEntry));
            Assert.IsNotNull(decimalEntry);
            Assert.IsNotNull(binaryEntry);
            Check(decimalEntry, decimalId, row.Name + "byte", row.Symbol + "B", "information", dimension, decimalFactor, UnitSystem.Si);
            Check(binaryEntry, binaryId, row.BinaryName + "byte", row.BinarySymbol + "B", "information", dimension, binaryFactor, UnitSystem.IecBinary);
            Assert.AreEqual("math.rs659.si-prefix", decimalEntry.Provenance);
            Assert.AreEqual("math.rs659.iec-binary-prefix", binaryEntry.Provenance);
            Assert.AreEqual(decimalEntry, Find(decimalId));
            Assert.AreEqual(binaryEntry, Find(binaryId));
            Assert.AreNotEqual(decimalFactor, binaryFactor);
            Assert.AreEqual(decimalFactor, catalog.Convert(ExactRational.One, decimalId, "information.byte"));
            Assert.AreEqual(binaryFactor, catalog.Convert(ExactRational.One, binaryId, "information.byte"));
            Assert.AreEqual(ExactRational.One, catalog.Convert(decimalFactor, "information.byte", decimalId));
            Assert.AreEqual(ExactRational.One, catalog.Convert(binaryFactor, "information.byte", binaryId));
        }
        Assert.AreEqual(new ExactRational(128,125), catalog.Convert(ExactRational.One, "iec.kibibyte", "si.kilobyte"));
        Console.WriteLine("MATH-RS659-INFORMATION|decimal=10|binary=10|goldenAndInversePairs=20|crossSystemRatio=128/125|PASS");
    }

    [TestMethod]
    public void MassPrefixesAreAppliedToGramNotKilogram()
    {
        var catalog = ExactPrefixUnitCatalog.V1;
        Assert.AreEqual(new ExactRational(1,1000), Find("si.gram").Definition.ScaleToBase);
        Assert.AreEqual(ExactRational.One, Find("si.kilogram").Definition.ScaleToBase);
        Assert.AreEqual(new ExactRational(1,1000000), Find("si.milligram").Definition.ScaleToBase);
        Assert.AreEqual(new ExactRational(1,1000000000), Find("si.microgram").Definition.ScaleToBase);
        Assert.AreEqual(new ExactRational(1,4), catalog.Convert(new ExactRational(250000,1), "si.milligram", "si.kilogram"));
        Assert.AreEqual(new ExactRational(250000,1), catalog.Convert(new ExactRational(1,4), "si.kilogram", "si.milligram"));
        Assert.IsFalse(ExactPrefixUnitCatalog.TryGetPrefixed("si.kilogram", "m", out _));
        Assert.IsFalse(catalog.TryGetById("si.millikilogram", out _));
        Console.WriteLine("MATH-RS659-MASS|gramScale=1/1000|kilogramScale=1|milligramScale=1/1000000|compoundRefused=true|PASS");
    }

    [TestMethod]
    public void ExplicitPrefixLookupRefusesUnsupportedRootsAliasesAndCompositions()
    {
        foreach (var row in new (string Root, string Prefix)[]
        {
            ("si.metre","Ki"), ("si.kilometre","m"), ("si.square-metre","k"),
            ("si.kelvin","m"), ("si.celsius","k"), ("si.mole-per-cubic-metre","m"),
            ("imperial.inch","k"), ("information.byte","m"), ("information.byte","h"),
            ("si.metre","K"), ("si.metre","kk"), ("si.metre","u"), ("si.metre","\u03bc"),
            ("SI.METRE","k"), ("m","k"), ("si.metre",""), ("si.metre"," k")
        })
            Assert.IsFalse(ExactPrefixUnitCatalog.TryGetPrefixed(row.Root, row.Prefix, out _),
                row.Root + ":" + row.Prefix);
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactPrefixUnitCatalog.TryGetPrefixed(null!, "k", out _));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactPrefixUnitCatalog.TryGetPrefixed("si.metre", null!, out _));
        Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("si.metre", "\u00b5", out var micro));
        Assert.IsNotNull(micro);
        Assert.AreEqual("si.micrometre", micro.Definition.Id);
        Assert.AreEqual("\u00b5m", micro.Definition.Symbol);
        Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("si.metre", "m", out var milli));
        Assert.IsTrue(ExactPrefixUnitCatalog.TryGetPrefixed("si.metre", "M", out var mega));
        Assert.IsNotNull(milli);
        Assert.IsNotNull(mega);
        Assert.AreNotEqual(milli.Definition.Id, mega.Definition.Id);
        Assert.ThrowsExactly<ArgumentException>(() => ExactPrefixUnitCatalog.V1.Convert(ExactRational.One, "si.kilohertz", "si.kilobecquerel"));
        Assert.ThrowsExactly<ArgumentException>(() => ExactPrefixUnitCatalog.V1.Convert(ExactRational.One, "si.kilobecquerel", "si.kilohertz"));
        Console.WriteLine("MATH-RS659-REFUSALS|lookup=17|null=2|kind=2|exactMicroSign=true|caseSensitive=true|PASS");
    }

    [TestMethod]
    public void CompleteSnapshotHasUniqueIdsAndRetainsHistoricalIdentities()
    {
        var catalog = ExactPrefixUnitCatalog.V1;
        Assert.AreEqual(371, catalog.Entries.Length);
        Assert.AreEqual(371, catalog.Entries.Select(e => e.Definition.Id).Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.AreEqual(371, catalog.Entries.Select(e => e.Definition.Symbol).Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(11, ExactLinearUnitCatalog.SiV1.Entries.Length);
        foreach (var legacy in ExactLinearUnitCatalog.SiV1.Entries)
        {
            var current = Find(legacy.Definition.Id);
            Check(current, legacy.Definition.Id, legacy.Definition.Name, legacy.Definition.Symbol,
                legacy.QuantityKind, legacy.Definition.Dimension, legacy.Definition.ScaleToBase, legacy.Definition.System);
        }
        Assert.AreEqual(14, StandardUnitCatalog.All.Length);
        Assert.AreEqual(58, InheritedStandardUnitCatalog.All.Length);
        Assert.AreEqual(6, ElectrochemicalUnitProfile.All.Length);
        Assert.IsFalse(InheritedStandardUnitCatalog.TryGetById("iec.robibyte", out _));
        Assert.IsFalse(InheritedStandardUnitCatalog.TryGetById("iec.quebibyte", out _));
        Assert.IsFalse(catalog.TryGetById("kN", out _));
        Assert.IsFalse(catalog.TryGetById("si.kelvin", out _));
        var newWire = new ExactQuantityWireValue(
            new Quantity(ExactRational.One, DimensionVector.MassDimension),
            catalog.CatalogId, catalog.Version, "si", "si.kilogram", "mass");
        Assert.ThrowsExactly<ArgumentException>(() => ExactQuantityWireCodec.Encode(newWire));
        Console.WriteLine("MATH-RS659-SNAPSHOT|entries=371|distinctIds=371|distinctSymbols=371|retainedSiV1=11|historicalIds=78|wireAdmitted=false|PASS");
    }

    private static ExactLinearCatalogEntry Find(string id)
    {
        Assert.IsTrue(ExactPrefixUnitCatalog.V1.TryGetById(id, out var entry), id);
        Assert.IsNotNull(entry);
        return entry;
    }

    private static void Check(ExactLinearCatalogEntry entry, string id, string name, string symbol,
        string kind, DimensionVector dimension, ExactRational scale, UnitSystem system)
    {
        var unit = entry.Definition;
        Assert.AreEqual(id, unit.Id);
        Assert.AreEqual(name, unit.Name);
        Assert.AreEqual(symbol, unit.Symbol);
        Assert.AreEqual(kind, entry.QuantityKind);
        Assert.AreEqual(dimension, unit.Dimension);
        Assert.AreEqual(scale, unit.ScaleToBase);
        Assert.AreEqual(system, unit.System);
        Assert.AreEqual(UnitTransformKind.Linear, unit.TransformKind);
        Assert.AreEqual(ExactRational.Zero, unit.OffsetToBase);
        Assert.IsFalse(string.IsNullOrWhiteSpace(entry.Provenance));
    }
}
