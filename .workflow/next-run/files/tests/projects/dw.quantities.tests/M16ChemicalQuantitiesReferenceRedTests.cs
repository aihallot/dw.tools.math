using System.Text.Json;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Frozen independent chemical reference controls; no unimplemented chemical law is invoked.</summary>
[TestClass]
public sealed class M16ChemicalQuantitiesReferenceRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";

    [TestMethod]
    public void ObserveFrozenKindDimensionsAndSemanticContrast()
    {
        using var doc = ReadFixture();
        var kinds = doc.RootElement.GetProperty("kinds").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(8, kinds.Count);
        DimensionVector D(string id) => Dimension(kinds[id]);
        Assert.AreEqual(new Mass(ExactRational.One).ToQuantity().Dimension, D("mass"));
        Assert.AreEqual(new Volume(ExactRational.One).ToQuantity().Dimension, D("volume"));
        Assert.AreEqual(ElectrochemicalUnitProfile.Mole.Dimension, D("amount-of-substance"));
        Assert.AreEqual(ElectrochemicalUnitProfile.MolePerCubicMetre.Dimension, D("amount-concentration"));
        Assert.AreEqual(DimensionVector.Scalar, D("hydrogen-ion-activity"));
        Assert.AreEqual(D("dimensionless-scalar"), D("ph"));
        Assert.AreEqual(D("hydrogen-ion-activity"), D("ph"));
        Assert.AreNotEqual(D("amount-concentration"), D("hydrogen-ion-activity"));
        foreach (var relation in doc.RootElement.GetProperty("relations").EnumerateArray())
        {
            var factors = relation.GetProperty("factorKinds").EnumerateArray().Select(x => x.GetString()!).ToArray();
            Assert.AreEqual(2, factors.Length);
            Assert.AreEqual(D(Text(relation, "productKind")), D(factors[0]) + D(factors[1]), Text(relation, "id"));
        }
        Console.WriteLine("MATH-RS742-KINDS|kinds=8|relations=2|activityNotConcentration=true|PASS");
    }

    [TestMethod]
    public void ObserveFourFrozenUnitRowsAgainstExistingCatalogues()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("units").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var source = Text(row, "source");
            UnitDefinition? unit;
            if (source is "si.mole" or "si.mole-per-cubic-metre")
                Assert.IsTrue(ElectrochemicalUnitProfile.TryGetById(source, out unit));
            else Assert.IsTrue(InheritedStandardUnitCatalog.TryGetById(source, out unit));
            Assert.IsNotNull(unit);
            Assert.AreEqual(R(row, "base"), unit.ToBase(R(row, "input")), Text(row, "id"));
            Assert.AreEqual(R(row, "input"), unit.FromBase(R(row, "base")), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS742-UNITS|rows=4|inverses=4|existingOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExactMolarMassAndConcentrationReferenceTuples()
    {
        using var doc = ReadFixture();
        var relations = doc.RootElement.GetProperty("relations").EnumerateArray().ToArray();
        Assert.AreEqual(2, relations.Length);
        var kinds = doc.RootElement.GetProperty("kinds").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        DimensionVector D(string id) => Dimension(kinds[id]);
        int count = 0, nonunique = 0;
        foreach (var family in relations)
        {
            var factors = family.GetProperty("factorKinds").EnumerateArray().Select(x => x.GetString()!).ToArray();
            foreach (var row in family.GetProperty("rows").EnumerateArray())
            {
                var id = Text(row, "id");
                var left = new Quantity(R(row, "left"), D(factors[0]));
                var right = new Quantity(R(row, "right"), D(factors[1]));
                var expected = new Quantity(R(row, "product"), D(Text(family, "productKind")));
                Assert.IsTrue(left.Value >= ExactRational.Zero && right.Value > ExactRational.Zero, id);
                Assert.AreEqual(expected, left.Multiply(right), id);
                Assert.AreEqual(left, expected.Divide(right), id);
                if (left.Value != ExactRational.Zero) Assert.AreEqual(right, expected.Divide(left), id);
                else
                {
                    nonunique++;
                    Assert.ThrowsExactly<DivideByZeroException>(() => _ = expected.Divide(left), id);
                }
                count++;
            }
        }
        Assert.AreEqual(8, count);
        Assert.AreEqual(2, nonunique);
        Console.WriteLine("MATH-RS742-MOLAR-RELATIONS|tuples=8|zeroInverseWitnesses=2|dynamicOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveConservedDilutionRowsWithoutInferringVolumeAdditivity()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("dilution").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var c1 = R(row, "initialConcentration"); var v1 = R(row, "initialVolume");
            var c2 = R(row, "finalConcentration"); var v2 = R(row, "finalVolume");
            var n = R(row, "amount");
            Assert.IsTrue(c1 >= ExactRational.Zero && c2 >= ExactRational.Zero && v1 > ExactRational.Zero && v2 >= v1, id);
            Assert.AreEqual(n, c1 * v1, id);
            Assert.AreEqual(n, c2 * v2, id);
            Assert.AreEqual(c2, n / v2, id);
            Assert.AreEqual(c1, n / v1, id);
        }
        Console.WriteLine("MATH-RS742-DILUTION|rows=4|conservedAmount=true|suppliedVolume=true|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveIndependentFiniteActivityAndIdealConcentrationReferences()
    {
        using var doc = ReadFixture();
        var ph = doc.RootElement.GetProperty("ph");
        var tolerance = ph.GetProperty("absoluteTolerance").GetDouble();
        Assert.AreEqual(1e-12d, tolerance);
        var direct = ph.GetProperty("activityRows").EnumerateArray().ToArray();
        var proxies = ph.GetProperty("idealConcentrationRows").EnumerateArray().ToArray();
        Assert.AreEqual(6, direct.Length);
        Assert.AreEqual(3, proxies.Length);
        foreach (var row in direct) Compare(row, R(row, "activity"));
        var standard = R(ph, "concentrationReferenceMolPerCubicMetre");
        Assert.AreEqual(new ExactRational(1000, 1), standard);
        foreach (var row in proxies)
        {
            Assert.IsTrue(row.GetProperty("idealDiluteAqueous").GetBoolean(), Text(row, "id"));
            Assert.AreEqual(standard, R(row, "reference"), Text(row, "id"));
            var ratio = R(row, "concentration") / R(row, "reference");
            Assert.AreEqual(R(row, "activityProxy"), ratio, Text(row, "id"));
            Compare(row, ratio);
        }
        Console.WriteLine("MATH-RS742-PH-REFERENCES|activity=6|idealProxy=3|finiteComparisonOnly=true|PASS");

        void Compare(JsonElement row, ExactRational ratio)
        {
            var id = Text(row, "id");
            Assert.IsTrue(ratio > ExactRational.Zero, id);
            var expected = row.GetProperty("ph").GetDouble();
            var value = -global::System.Math.Log10((double)ratio.Numerator / (double)ratio.Denominator);
            Assert.IsTrue(double.IsFinite(value), id);
            Assert.AreEqual(expected, value, tolerance, id);
        }
    }

    [TestMethod]
    public void ObserveExpectedOnlyDomainAndModelRefusalWitnesses()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(18, rows.Length);
        var models = new HashSet<string>(StringComparer.Ordinal) { "mass-amount", "amount-volume", "conserved-dilution", "hydrogen-activity-ph" };
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            Assert.IsTrue(seen.Add(id), id);
            Assert.IsTrue(models.Contains(Text(row, "model")), id);
            Assert.AreEqual("refuse", Text(row, "expected"), id);
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "reason")), id);
            var a = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            var z = ExactRational.Zero;
            var valid = Text(row, "witness") switch
            {
                "negative" => a.Length == 1 && a[0] < z,
                "nonpositive" => a.Length == 1 && a[0] <= z,
                "zero" or "missing-declaration" => a.Length == 1 && a[0] == z,
                "shrinking" => a.Length == 2 && a[1] > z && a[1] < a[0],
                _ => false
            };
            Assert.IsTrue(valid, id);
        }
        Console.WriteLine("MATH-RS742-REFUSAL-WITNESSES|rows=18|expectedOnly=true|runtimeLawRefusals=false|PASS");
    }

    [TestMethod]
    public void ObserveFrozenReferenceAndSyntheticProvenanceInventory()
    {
        using var doc = ReadFixture();
        var root = doc.RootElement;
        Assert.AreEqual("expected-only-not-admitted", Text(root, "status"));
        var refs = root.GetProperty("references").EnumerateArray().ToArray();
        var referenceIds = refs.Select(x => Text(x, "id")).ToHashSet(StringComparer.Ordinal);
        Assert.AreEqual(5, refs.Length);
        Assert.AreEqual(refs.Length, referenceIds.Count);
        foreach (var item in refs)
        {
            Assert.IsTrue(Uri.TryCreate(Text(item, "url"), UriKind.Absolute, out var url));
            Assert.IsNotNull(url);
            Assert.AreEqual("https", url.Scheme);
        }
        var provenance = root.GetProperty("syntheticProvenance").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(2, provenance.Count);
        foreach (var item in provenance.Values)
        {
            Assert.AreEqual("synthetic-only", Text(item, "classification"));
            foreach (var key in new[] { "entityId", "sourceId", "sourceVersion" })
                Assert.IsFalse(string.IsNullOrWhiteSpace(Text(item, key)), key);
        }
        var ids = new HashSet<string>(StringComparer.Ordinal);
        void Register(JsonElement rows, bool sourceBound)
        {
            foreach (var row in rows.EnumerateArray())
            {
                Assert.IsTrue(ids.Add(Text(row, "id")));
                if (sourceBound) Assert.IsTrue(provenance.ContainsKey(Text(row, "provenance")));
            }
        }
        Register(root.GetProperty("units"), false);
        foreach (var group in root.GetProperty("relations").EnumerateArray().Append(root.GetProperty("dilution")))
        {
            Assert.IsTrue(referenceIds.Contains(Text(group, "ref")));
            Register(group.GetProperty("rows"), true);
        }
        var ph = root.GetProperty("ph");
        foreach (var reference in ph.GetProperty("refs").EnumerateArray())
            Assert.IsTrue(referenceIds.Contains(reference.GetString()!));
        Register(ph.GetProperty("activityRows"), false);
        Register(ph.GetProperty("idealConcentrationRows"), false);
        Assert.AreEqual(25, ids.Count);
        Register(root.GetProperty("expectedRefusals"), false);
        Assert.AreEqual(43, ids.Count);
        var pins = root.GetProperty("sourceInventory").GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(17, pins.Length);
        Assert.AreEqual(pins.Length, pins.Select(x => Text(x, "path")).Distinct(StringComparer.Ordinal).Count());
        foreach (var pin in pins) Assert.IsTrue(Text(pin, "gitBlobSha").Length == 40 && Text(pin, "gitBlobSha").All(Uri.IsHexDigit));
        Console.WriteLine("MATH-RS742-INVENTORY|references=5|positiveRows=25|expectedOnlyRefusals=18|syntheticSources=2|sourcePins=17|PASS");
    }

    private static DimensionVector Dimension(JsonElement kind)
    {
        var a = kind.GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        Assert.AreEqual(8, a.Length);
        return new(a[0], a[1], a[2], a[3], a[4], a[5], a[6], a[7]);
    }

    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, OraclePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The pinned chemical reference fixture is required.");
    }
}
