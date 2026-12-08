using System.Text.Json;
using dw.quantities;
using dw.quantities.standard;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Independent expected-only physical references; no unimplemented law is invoked.</summary>
[TestClass]
public sealed class M16ThermalOpticalAcousticReferenceRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-thermal-optical-acoustic-reference-oracles-rs721.json";

    [TestMethod]
    public void ObserveIndependentDimensionAndContrastKindReferences()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("kinds").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(23, rows.Count);
        DimensionVector D(string id)
        {
            var v = rows[id].GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            Assert.AreEqual(8, v.Length);
            return new(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7]);
        }
        Assert.AreEqual(DimensionVector.TemperatureDimension, D("absolute-temperature"));
        Assert.AreEqual(D("absolute-temperature"), D("temperature-interval"));
        Assert.AreEqual(new Mass(ExactRational.One).ToQuantity().Dimension, D("mass"));
        Assert.AreEqual(new Energy(ExactRational.One).ToQuantity().Dimension, D("heat-transfer"));
        Assert.AreEqual(D("heat-transfer"), D("work-by-system"));
        Assert.AreEqual(D("heat-transfer"), D("internal-energy-change"));
        Assert.AreEqual(D("heat-capacity"), D("entropy-change"));
        Assert.AreEqual(new Frequency(ExactRational.One).ToQuantity().Dimension, D("frequency"));
        Assert.AreEqual(D("frequency"), D("angular-frequency"));
        Assert.AreEqual(new Speed(ExactRational.One).ToQuantity().Dimension, D("speed"));
        Assert.AreEqual(DimensionVector.LengthDimension, D("wavelength"));
        Assert.AreEqual(D("wavelength"), D("focal-length"));
        Assert.AreEqual(D("object-distance"), D("image-distance"));
        Assert.AreEqual(new Area(ExactRational.One).ToQuantity().Dimension, D("area"));
        Assert.AreEqual(DimensionVector.Scalar, D("refractive-index"));
        Assert.AreEqual(D("plane-angle"), D("sound-intensity-level"));
        Assert.AreEqual(D("refractive-index"), D("transverse-magnification"));
        foreach (var relation in document.RootElement.GetProperty("relations").EnumerateArray())
        {
            var factors = relation.GetProperty("factorKinds").EnumerateArray().Select(x => x.GetString()!).ToArray();
            Assert.AreEqual(2, factors.Length);
            Assert.AreEqual(D(Text(relation, "productKind")), D(factors[0]) + D(factors[1]), Text(relation, "id"));
        }
        Console.WriteLine("MATH-RS721-DIMENSIONS|kindRows=23|relationDimensions=5|contrastKinds=true|PASS");
    }

    [TestMethod]
    public void ObserveIndependentTaggedTemperatureReferencesWithExistingCatalogue()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("temperature").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        var catalogue = ExactTemperatureUnitCatalog.V1;
        foreach (var row in rows)
        {
            var kind = Enum.Parse<TemperatureKind>(Text(row, "kind"));
            var input = new TemperatureMeasurement(R(row, "input"), kind);
            var expected = new TemperatureMeasurement(R(row, "expected"), kind);
            var source = Text(row, "source");
            var target = Text(row, "target");
            Assert.AreEqual(expected, catalogue.Convert(input, source, target), Text(row, "id"));
            Assert.AreEqual(input, catalogue.Convert(expected, target, source), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS721-TEMPERATURE|rows=6|inverse=6|existingCatalogueOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExactMultiplicativeReferenceConsistency()
    {
        using var document = ReadFixture();
        var relations = document.RootElement.GetProperty("relations").EnumerateArray().ToArray();
        Assert.AreEqual(5, relations.Length);
        int count = 0;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var relation in relations)
            foreach (var row in relation.GetProperty("rows").EnumerateArray())
            {
                var id = Text(row, "id");
                Assert.IsTrue(ids.Add(id), id);
                var left = R(row, "left"); var right = R(row, "right"); var product = R(row, "product");
                Assert.AreEqual(product, left * right, id);
                if (right != ExactRational.Zero) Assert.AreEqual(left, product / right, id);
                if (left != ExactRational.Zero) Assert.AreEqual(right, product / left, id);
                count++;
            }
        Assert.AreEqual(15, count);
        Console.WriteLine("MATH-RS721-RELATIONS|families=5|tuples=15|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveCalorimetryAndSignedFirstLawArithmetic()
    {
        using var document = ReadFixture();
        var thermal = document.RootElement.GetProperty("calorimetry").GetProperty("rows").EnumerateArray().ToArray();
        var balances = document.RootElement.GetProperty("firstLaw").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, thermal.Length);
        Assert.AreEqual(3, balances.Length);
        foreach (var row in thermal)
        {
            var id = Text(row, "id");
            var initial = R(row, "initialK"); var final = R(row, "finalK");
            var capacity = R(row, "mass") * R(row, "specificHeat");
            var delta = final - initial;
            Assert.IsTrue(initial >= ExactRational.Zero && final >= ExactRational.Zero, id);
            Assert.AreEqual(R(row, "deltaK"), delta, id);
            Assert.AreEqual(R(row, "capacity"), capacity, id);
            Assert.AreEqual(R(row, "heat"), capacity * delta, id);
        }
        foreach (var row in balances)
        {
            var q = R(row, "heat"); var w = R(row, "workBySystem"); var u = R(row, "internalEnergyChange");
            Assert.AreEqual(u, q - w, Text(row, "id"));
            Assert.AreEqual(q, u + w, Text(row, "id"));
            Assert.AreEqual(w, q - u, Text(row, "id"));
        }
        Console.WriteLine("MATH-RS721-THERMAL|calorimetry=3|firstLaw=3|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExactMediumSpeedAndSignedThinLensReferences()
    {
        using var document = ReadFixture();
        var medium = document.RootElement.GetProperty("mediumIndex");
        var vacuum = R(medium, "vacuumSpeed");
        Assert.AreEqual(new ExactRational(299792458, 1), vacuum);
        var media = medium.GetProperty("rows").EnumerateArray().ToArray();
        var lenses = document.RootElement.GetProperty("lens").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(3, media.Length);
        Assert.AreEqual(4, lenses.Length);
        foreach (var row in media)
        {
            var n = R(row, "index"); var speed = R(row, "speed");
            Assert.IsTrue(n >= ExactRational.One && speed > ExactRational.Zero);
            Assert.AreEqual(speed, vacuum / n, Text(row, "id"));
            Assert.AreEqual(n, vacuum / speed, Text(row, "id"));
        }
        foreach (var row in lenses)
        {
            var f = R(row, "focalLength"); var o = R(row, "objectDistance"); var i = R(row, "imageDistance");
            Assert.IsTrue(f != ExactRational.Zero && o > ExactRational.Zero && i != ExactRational.Zero);
            var one = ExactRational.One;
            Assert.AreEqual(one / f, one / o + one / i, Text(row, "id"));
            Assert.AreEqual(i, f * o / (o - f), Text(row, "id"));
            Assert.AreEqual(R(row, "magnification"), (ExactRational.Zero - i) / o, Text(row, "id"));
        }
        Console.WriteLine("MATH-RS721-OPTICS-EXACT|medium=3|lenses=4|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveFiniteSnellReferenceComparisons()
    {
        using var document = ReadFixture();
        var family = document.RootElement.GetProperty("refraction");
        var tolerance = family.GetProperty("absoluteTolerance").GetDouble();
        Assert.AreEqual(1e-12d, tolerance);
        var rows = family.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var theta = Binary(R(row, "incidentRadians"));
            var n1 = Binary(R(row, "n1")); var n2 = Binary(R(row, "n2"));
            var sine = n1 * global::System.Math.Sin(theta) / n2;
            Assert.IsTrue(sine >= 0d && sine < 1d);
            Compare(row, "transmittedSine", sine, tolerance);
            var transmitted = global::System.Math.Asin(sine);
            Compare(row, "transmittedRadians", transmitted, tolerance);
            Assert.AreEqual(n1 * global::System.Math.Sin(theta), n2 * global::System.Math.Sin(transmitted), tolerance, Text(row, "id"));
        }
        Console.WriteLine("MATH-RS721-SNELL|rows=4|finiteComparisonOnly=true|errorBoundGuaranteed=false|PASS");
    }

    [TestMethod]
    public void ObserveFiniteReferencedIntensityLevelComparisons()
    {
        using var document = ReadFixture();
        var family = document.RootElement.GetProperty("soundLevel");
        var toleranceDb = family.GetProperty("absoluteToleranceDb").GetDouble();
        var toleranceRatio = family.GetProperty("absoluteToleranceRatio").GetDouble();
        Assert.AreEqual(1e-12d, toleranceDb);
        Assert.AreEqual(1e-9d, toleranceRatio);
        var rows = family.GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        foreach (var row in rows)
        {
            var ratio = R(row, "intensity") / R(row, "referenceIntensity");
            Assert.AreEqual(R(row, "ratio"), ratio, Text(row, "id"));
            Assert.IsTrue(ratio > ExactRational.Zero);
            Compare(row, "levelDb", 10d * global::System.Math.Log10(Binary(ratio)), toleranceDb);
            Assert.AreEqual(Binary(ratio), global::System.Math.Pow(10d, row.GetProperty("levelDb").GetDouble() / 10d), toleranceRatio, Text(row, "id"));
        }
        Console.WriteLine("MATH-RS721-SOUND-LEVEL|rows=6|explicitReference=true|finiteComparisonOnly=true|errorBoundGuaranteed=false|PASS");
    }

    [TestMethod]
    public void ObserveExpectedOnlyDomainWitnessesAndFrozenReferenceInventory()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        Assert.AreEqual("expected-only-not-admitted", Text(root, "status"));
        var references = root.GetProperty("references").EnumerateArray().ToArray();
        var refs = references.Select(x => Text(x, "id")).ToHashSet(StringComparer.Ordinal);
        Assert.AreEqual(10, refs.Count);
        Assert.AreEqual(references.Length, refs.Count);
        foreach (var item in references)
        {
            Assert.IsTrue(Uri.TryCreate(Text(item, "url"), UriKind.Absolute, out var url));
            Assert.IsNotNull(url);
            Assert.AreEqual("https", url.Scheme);
        }
        var groups = root.GetProperty("relations").EnumerateArray().Concat(
            new[] { "temperature", "calorimetry", "firstLaw", "mediumIndex", "lens", "refraction", "soundLevel" }.Select(root.GetProperty)).ToArray();
        var models = new HashSet<string>(StringComparer.Ordinal);
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var group in groups)
        {
            Assert.IsTrue(models.Add(Text(group, "id")));
            if (group.TryGetProperty("ref", out var reference)) Assert.IsTrue(refs.Contains(reference.GetString()!));
            else foreach (var item in group.GetProperty("refs").EnumerateArray()) Assert.IsTrue(refs.Contains(item.GetString()!));
            foreach (var row in group.GetProperty("rows").EnumerateArray())
                Assert.IsTrue(ids.Add(Text(row, "id")), Text(row, "id"));
        }
        Assert.AreEqual(44, ids.Count);
        var refusals = root.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(27, refusals.Length);
        foreach (var row in refusals)
        {
            var id = Text(row, "id");
            Assert.IsTrue(ids.Add(id), id);
            Assert.IsTrue(models.Contains(Text(row, "model")), id);
            Assert.AreEqual("refuse", Text(row, "expected"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "target")));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "reason")));
            var values = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            var z = ExactRational.Zero;
            var valid = Text(row, "witness") switch
            {
                "negative" => values.Length == 1 && values[0] < z,
                "nonpositive" => values.Length == 1 && values[0] <= z,
                "zero" or "missing-declaration" => values.Length == 1 && values[0] == z,
                "zero-pair" => values.Length == 2 && values[0] == z && values[1] == z,
                "negative-ratio" => values.Length == 2 && values[1] != z && values[0] / values[1] < z,
                "below-one" => values.Length == 1 && values[0] > z && values[0] < ExactRational.One,
                "beyond-half-pi" => values.Length == 1 && Binary(values[0]) > global::System.Math.PI / 2d,
                "tir" => values.Length == 3 && values[0] > values[1] && values[1] > z &&
                    Binary(values[0]) / Binary(values[1]) * global::System.Math.Sin(Binary(values[2])) > 1.1d,
                "equal" => values.Length == 2 && values[0] > z && values[0] == values[1],
                "opposite" => values.Length == 2 && values[0] != z && values[1] != z && values[0] + values[1] == z,
                _ => false
            };
            Assert.IsTrue(valid, id);
        }
        Assert.AreEqual(71, ids.Count);
        var pins = root.GetProperty("sourceInventory").GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(30, pins.Length);
        Assert.AreEqual(pins.Length, pins.Select(x => Text(x, "path")).Distinct(StringComparer.Ordinal).Count());
        foreach (var pin in pins) Assert.IsTrue(Text(pin, "gitBlobSha").Length == 40 && Text(pin, "gitBlobSha").All(Uri.IsHexDigit));
        Console.WriteLine("MATH-RS721-INVENTORY|references=10|positiveRows=44|expectedOnlyRefusals=27|sourcePins=30|runtimeLawRefusals=false|PASS");
    }

    private static double Binary(ExactRational value) => (double)value.Numerator / (double)value.Denominator;

    private static void Compare(JsonElement row, string key, double actual, double tolerance)
    {
        Assert.IsTrue(double.IsFinite(actual), Text(row, "id"));
        Assert.AreEqual(row.GetProperty(key).GetDouble(), actual, tolerance, Text(row, "id") + "/" + key);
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
        throw new InvalidOperationException("The pinned thermal, optical and acoustic reference fixture is required.");
    }
}
