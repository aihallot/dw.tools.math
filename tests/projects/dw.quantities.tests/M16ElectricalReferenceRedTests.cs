using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Expected-only electrical reference integrity using existing exact and finite arithmetic.</summary>
[TestClass]
public sealed class M16ElectricalReferenceRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrical-reference-oracles-rs702.json";

    [TestMethod]
    public void ObserveIndependentDimensionAndKindBoundaries()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("kinds").EnumerateArray()
            .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(23, rows.Count);
        DimensionVector D(string id)
        {
            var v = rows[id].GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            Assert.AreEqual(8, v.Length);
            return new(v[0], v[1], v[2], v[3], v[4], v[5], v[6], v[7]);
        }
        Assert.AreEqual(new Resistance(ExactRational.One).ToQuantity().Dimension, D("resistance"));
        Assert.AreEqual(new ElectricCurrent(ExactRational.One).ToQuantity().Dimension, D("electric-current"));
        Assert.AreEqual(new Voltage(ExactRational.One).ToQuantity().Dimension, D("voltage"));
        Assert.AreEqual(new Energy(ExactRational.One).ToQuantity().Dimension, D("energy"));
        Assert.AreEqual(new Duration(ExactRational.One).ToQuantity().Dimension, D("duration"));
        Assert.AreEqual(new Frequency(ExactRational.One).ToQuantity().Dimension, D("frequency"));
        Assert.AreEqual(new DimensionVector(-2, -1, 4, 2, 0, 0, 0, 0), D("capacitance"));
        Assert.AreEqual(new DimensionVector(2, 1, -2, -2, 0, 0, 0, 0), D("inductance"));
        Assert.AreEqual(new DimensionVector(0, 1, -2, -1, 0, 0, 0, 0), D("magnetic-flux-density"));
        Assert.AreEqual(D("electrical-power"), D("dissipated-power"));
        Assert.AreEqual(D("magnetic-flux"), D("flux-linkage"));
        Assert.AreEqual(D("frequency"), D("angular-frequency"));
        Assert.AreEqual(D("resistance"), D("reactance"));
        Assert.AreEqual(D("reactance"), D("impedance"));
        Assert.AreEqual(D("electric-current") - D("duration"), D("electric-current-rate"));
        Assert.AreEqual(D("voltage") + D("duration"), D("magnetic-flux"));
        Assert.AreNotEqual(D("electric-flux"), D("magnetic-flux"));
        foreach (var relation in document.RootElement.GetProperty("relations").EnumerateArray())
        {
            var factors = relation.GetProperty("factorKinds").EnumerateArray().Select(x => x.GetString()!).ToArray();
            Assert.AreEqual(2, factors.Length);
            Assert.AreEqual(D(Text(relation, "productKind")), D(factors[0]) + D(factors[1]), Text(relation, "id"));
        }
        Console.WriteLine("MATH-RS702-DIMENSIONS|kindRows=23|relationDimensions=12|contrastKinds=true|PASS");
    }

    [TestMethod]
    public void ObserveExactMultiplicativeReferenceTupleConsistency()
    {
        using var document = ReadFixture();
        var relations = document.RootElement.GetProperty("relations").EnumerateArray().ToArray();
        Assert.AreEqual(12, relations.Length);
        int count = 0;
        var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var relation in relations)
            foreach (var row in relation.GetProperty("rows").EnumerateArray())
            {
                var id = Text(row, "id");
                Assert.IsTrue(ids.Add(id), id);
                var left = R(row, "left");
                var right = R(row, "right");
                var product = R(row, "product");
                Assert.AreEqual(product, left * right, id);
                if (right != ExactRational.Zero)
                    Assert.AreEqual(left, product / right, id);
                if (left != ExactRational.Zero)
                    Assert.AreEqual(right, product / left, id);
                count++;
            }
        Assert.AreEqual(26, count);
        Console.WriteLine("MATH-RS702-RELATIONS|tuples=26|families=12|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveResistorEnergyAndInductionAnalyticControls()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        int pairCount = 0, powerCount = 0, energyCount = 0, emfCount = 0;
        foreach (var row in root.GetProperty("seriesParallel").GetProperty("rows").EnumerateArray())
        {
            var a = R(row, "r1");
            var b = R(row, "r2");
            Assert.AreEqual(R(row, "series"), a + b, Text(row, "id"));
            var expectedParallel = R(row, "parallel");
            var actualParallel = a == ExactRational.Zero || b == ExactRational.Zero
                ? ExactRational.Zero : a * b / (a + b);
            Assert.AreEqual(expectedParallel, actualParallel, Text(row, "id"));
            pairCount++;
        }
        foreach (var row in root.GetProperty("dissipation").GetProperty("rows").EnumerateArray())
        {
            var resistance = R(row, "resistance");
            var current = R(row, "current");
            var voltage = R(row, "voltage");
            var power = R(row, "power");
            Assert.AreEqual(voltage, resistance * current);
            Assert.AreEqual(power, resistance * current * current);
            Assert.AreEqual(power, voltage * current);
            if (resistance != ExactRational.Zero)
                Assert.AreEqual(power, voltage * voltage / resistance);
            powerCount++;
        }
        foreach (var row in root.GetProperty("storedEnergy").GetProperty("rows").EnumerateArray())
        {
            var component = R(row, "component");
            Assert.AreEqual(R(row, "energy"), R(row, "value") * component * component / new ExactRational(2, 1));
            energyCount++;
        }
        foreach (var row in root.GetProperty("induction").GetProperty("rows").EnumerateArray())
        {
            Assert.AreEqual(R(row, "emf"), (ExactRational.Zero - R(row, "linkageChange")) / R(row, "duration"));
            emfCount++;
        }
        Assert.AreEqual(4, pairCount);
        Assert.AreEqual(3, powerCount);
        Assert.AreEqual(4, energyCount);
        Assert.AreEqual(2, emfCount);
        Console.WriteLine("MATH-RS702-DC-ANALYTIC|resistorPairs=4|dissipation=3|storedEnergy=4|induction=2|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExactAcComponentsAndRationalMagnitudeBoundary()
    {
        using var document = ReadFixture();
        int count = 0, rational = 0, nonrational = 0;
        foreach (var row in document.RootElement.GetProperty("impedance").GetProperty("rows").EnumerateArray())
        {
            var omega = R(row, "omega");
            var real = R(row, "resistance");
            var xl = omega * R(row, "inductance");
            var xc = ExactRational.One / (omega * R(row, "capacitance"));
            var imaginary = xl - xc;
            var square = real * real + imaginary * imaginary;
            Assert.AreEqual(R(row, "xl"), xl);
            Assert.AreEqual(R(row, "xc"), xc);
            Assert.AreEqual(R(row, "real"), real);
            Assert.AreEqual(R(row, "imaginary"), imaginary);
            Assert.AreEqual(R(row, "magnitudeSquared"), square);
            var expected = row.GetProperty("rationalMagnitude");
            if (expected.ValueKind == JsonValueKind.Null)
            {
                Assert.IsFalse(ExactSquareRoot.TryGetRational(square, out var nonSquare));
                Assert.AreEqual(ExactRational.Zero, nonSquare);
                nonrational++;
            }
            else
            {
                Assert.IsTrue(ExactSquareRoot.TryGetRational(square, out var magnitude));
                Assert.AreEqual(ExactRational.ParseInvariant(expected.GetString()!), magnitude);
                rational++;
            }
            count++;
        }
        Assert.AreEqual(4, count);
        Assert.AreEqual(3, rational);
        Assert.AreEqual(1, nonrational);
        Console.WriteLine("MATH-RS702-AC|rows=4|rationalMagnitudes=3|nonrationalMagnitudes=1|arithmeticOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveBoundedRcAndFreeUnderdampedRlcResponseReferenceControls()
    {
        using var document = ReadFixture();
        var response = document.RootElement.GetProperty("responses");
        var tolerance = response.GetProperty("absoluteTolerance").GetDouble();
        Assert.AreEqual(1e-12, tolerance);
        int rcCount = 0, rlcCount = 0;
        foreach (var row in response.GetProperty("rc").EnumerateArray())
        {
            var tau = R(row, "resistance") * R(row, "capacitance");
            var final = R(row, "sourceVoltage") * R(row, "capacitance");
            Assert.AreEqual(R(row, "tau"), tau);
            Assert.AreEqual(R(row, "finalCharge"), final);
            var t = Binary(R(row, "time"));
            var q0 = Binary(R(row, "initialCharge"));
            var qInfinity = Binary(final);
            var decay = global::System.Math.Exp(-t / Binary(tau));
            Compare(row, "charge", qInfinity + (q0 - qInfinity) * decay, tolerance);
            Compare(row, "current", (qInfinity - q0) / Binary(tau) * decay, tolerance);
            rcCount++;
        }
        foreach (var row in response.GetProperty("rlc").EnumerateArray())
        {
            var inductance = R(row, "inductance");
            var alpha = R(row, "resistance") / (new ExactRational(2, 1) * inductance);
            var omegaSquared = ExactRational.One / (inductance * R(row, "capacitance")) - alpha * alpha;
            Assert.AreEqual(R(row, "alpha"), alpha);
            Assert.AreEqual(R(row, "omegaDSquared"), omegaSquared);
            Assert.IsTrue(omegaSquared > ExactRational.Zero);
            var damping = Binary(alpha);
            var omega = global::System.Math.Sqrt(Binary(omegaSquared));
            var time = Binary(R(row, "time"));
            var q0 = Binary(R(row, "initialCharge"));
            var i0 = Binary(R(row, "initialCurrent"));
            var coefficient = (i0 + damping * q0) / omega;
            var cos = global::System.Math.Cos(omega * time);
            var sin = global::System.Math.Sin(omega * time);
            var decay = global::System.Math.Exp(-damping * time);
            var oscillation = q0 * cos + coefficient * sin;
            Compare(row, "charge", decay * oscillation, tolerance);
            Compare(row, "current", decay * (-damping * oscillation - omega * q0 * sin + omega * coefficient * cos), tolerance);
            rlcCount++;
        }
        Assert.AreEqual(3, rcCount);
        Assert.AreEqual(2, rlcCount);
        Console.WriteLine("MATH-RS702-TRANSIENTS|rc=3|freeUnderdampedRlc=2|finiteComparisonOnly=true|errorBoundGuaranteed=false|PASS");
    }

    [TestMethod]
    public void ObserveExpectedOnlyRefusalAndReferenceInventoryIntegrity()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        Assert.AreEqual("expected-only-not-admitted", Text(root, "status"));
        var references = root.GetProperty("references").EnumerateArray().ToArray();
        Assert.AreEqual(10, references.Length);
        var referenceIds = references.Select(x => Text(x, "id")).ToHashSet(StringComparer.Ordinal);
        Assert.AreEqual(references.Length, referenceIds.Count);
        foreach (var item in references)
        {
            Assert.IsTrue(Uri.TryCreate(Text(item, "url"), UriKind.Absolute, out var url));
            Assert.IsNotNull(url);
            Assert.AreEqual("https", url.Scheme);
        }
        var modelIds = new HashSet<string>(StringComparer.Ordinal);
        foreach (var relation in root.GetProperty("relations").EnumerateArray())
        {
            Assert.IsTrue(modelIds.Add(Text(relation, "id")));
            Assert.IsTrue(referenceIds.Contains(Text(relation, "ref")));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(relation, "assumptions")));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(relation, "inverse")));
        }
        foreach (var key in new[] { "seriesParallel", "dissipation", "storedEnergy", "induction", "impedance", "responses" })
        {
            var model = root.GetProperty(key);
            Assert.IsTrue(modelIds.Add(Text(model, "id")));
            if (model.TryGetProperty("ref", out var reference))
                Assert.IsTrue(referenceIds.Contains(reference.GetString()!));
            else
                foreach (var item in model.GetProperty("refs").EnumerateArray())
                    Assert.IsTrue(referenceIds.Contains(item.GetString()!));
        }
        var refusals = root.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(25, refusals.Length);
        Assert.AreEqual(refusals.Length, refusals.Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in refusals)
        {
            Assert.IsTrue(modelIds.Contains(Text(row, "model")), Text(row, "id"));
            Assert.AreEqual("refuse", Text(row, "expected"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "target")));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "reason")));
            var values = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            Assert.IsTrue(values.Length > 0);
        }
        var pins = root.GetProperty("sourceInventory").GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(26, pins.Length);
        Assert.AreEqual(pins.Length, pins.Select(x => Text(x, "path")).Distinct(StringComparer.Ordinal).Count());
        foreach (var item in pins)
            Assert.IsTrue(Text(item, "gitBlobSha").Length == 40 && Text(item, "gitBlobSha").All(Uri.IsHexDigit));
        Console.WriteLine("MATH-RS702-REFUSALS|expectedOnly=25|references=10|sourcePins=26|runtimeLawRefusals=false|PASS");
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
        throw new InvalidOperationException("The pinned electrical reference fixture is required.");
    }
}
