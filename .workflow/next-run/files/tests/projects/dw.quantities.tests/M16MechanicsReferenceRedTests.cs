using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

/// <summary>Expected-only RED corpus integrity using the existing exact kernel; not a mechanics law engine.</summary>
[TestClass]
public sealed class M16MechanicsReferenceRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-mechanics-reference-oracles-rs689.json";

    [TestMethod]
    public void ObserveIndependentDimensionAndEqualDimensionKindBoundaries()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("kinds").EnumerateArray()
            .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        Assert.AreEqual(22, rows.Count);
        DimensionVector D(string id)
        {
            var values = rows[id].GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
            Assert.AreEqual(8, values.Length);
            return new(values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
        }
        Assert.AreEqual(DimensionVector.LengthDimension, D("distance"));
        Assert.AreEqual(DimensionVector.TimeDimension, D("duration"));
        Assert.AreEqual(DimensionVector.MassDimension, D("mass"));
        Assert.AreEqual(new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0), D("speed"));
        Assert.AreEqual(D("distance"), D("displacement"));
        Assert.AreEqual(D("speed"), D("velocity"));
        Assert.AreEqual(D("speed") - D("duration"), D("acceleration"));
        Assert.AreEqual(D("mass") + D("acceleration"), D("force"));
        Assert.AreEqual(D("mass") + D("velocity"), D("momentum"));
        Assert.AreEqual(D("force") + D("distance"), D("energy"));
        Assert.AreEqual(D("energy"), D("torque"));
        Assert.AreEqual(D("distance") + D("distance"), D("area"));
        Assert.AreEqual(D("area") + D("distance"), D("volume"));
        Assert.AreEqual(D("force") - D("area"), D("pressure"));
        Assert.AreEqual(D("pressure"), D("shear-stress"));
        Assert.AreEqual(D("mass") - D("volume"), D("mass-density"));
        Assert.AreEqual(D("volume") - D("duration"), D("volumetric-flow-rate"));
        Assert.AreEqual(D("mass") - D("duration"), D("mass-flow-rate"));
        Assert.AreNotEqual(D("mass-flow-rate"), D("volumetric-flow-rate"));
        Assert.AreEqual(D("pressure") + D("duration"), D("dynamic-viscosity"));
        Assert.AreEqual(D("dynamic-viscosity") - D("mass-density"), D("kinematic-viscosity"));
        Assert.AreEqual(D("speed") - D("distance"), D("shear-rate"));
        Assert.AreEqual(D("frequency"), D("shear-rate"));
        Assert.AreEqual("Pa s", Text(rows["dynamic-viscosity"], "unit"));
        Assert.AreEqual("m^3/s", Text(rows["volumetric-flow-rate"], "unit"));
        Console.WriteLine("MATH-RS689-DIMENSIONS|kindRows=22|equalDimensionDistinctions=true|PASS");
    }

    [TestMethod]
    public void ObserveKinematicsAndDynamicsReferenceTupleConsistency()
    {
        using var document = ReadFixture();
        var relations = Relations(document);
        string[] ids = ["average-speed", "average-velocity", "average-acceleration", "newton-force", "momentum"];
        int rows = 0;
        foreach (var id in ids)
            foreach (var row in relations[id].GetProperty("rows").EnumerateArray())
            {
                var left = Rational(row, "left");
                var right = Rational(row, "right");
                var product = Rational(row, "product");
                // Validate literal equation tuples, including nonzero inverse denominators.
                Assert.AreEqual(product, left * right, Text(row, "id"));
                if (right != ExactRational.Zero)
                    Assert.AreEqual(left, product / right, Text(row, "id"));
                if (left != ExactRational.Zero)
                    Assert.AreEqual(right, product / left, Text(row, "id"));
                rows++;
            }
        Assert.AreEqual(13, rows);
        var signed = relations["average-velocity"].GetProperty("rows")[0];
        Assert.AreEqual(new ExactRational(-7, 3), Rational(signed, "left"));
        Assert.AreEqual(new ExactRational(-14, 1), Rational(signed, "product"));
        Console.WriteLine("MATH-RS689-DYNAMICS|equationTuples=13|signedAndZero=true|productionLaws=false|PASS");
    }

    [TestMethod]
    public void ObserveKineticEnergyReferenceAndExistingExactRootBoundary()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("kineticEnergy").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        int squares = 0, nonsquares = 0;
        foreach (var row in rows)
        {
            var mass = Rational(row, "mass");
            var energy = Rational(row, "energy");
            var radicand = Rational(row, "radicand");
            Assert.AreEqual(radicand, new ExactRational(2, 1) * energy / mass, Text(row, "id"));
            var expected = row.GetProperty("rationalSpeed");
            if (expected.ValueKind == JsonValueKind.Null)
            {
                Assert.IsFalse(ExactSquareRoot.TryGetRational(radicand, out var nonSquare));
                Assert.AreEqual(ExactRational.Zero, nonSquare);
                Assert.IsTrue(row.GetProperty("speed").ValueKind == JsonValueKind.Null);
                nonsquares++;
            }
            else
            {
                var speed = ExactRational.ParseInvariant(expected.GetString()!);
                Assert.IsTrue(ExactSquareRoot.TryGetRational(radicand, out var root));
                Assert.AreEqual(speed, root);
                Assert.AreEqual(speed, Rational(row, "speed"));
                Assert.AreEqual(energy, mass * speed * speed / new ExactRational(2, 1));
                squares++;
            }
        }
        Assert.AreEqual(3, squares);
        Assert.AreEqual(1, nonsquares);
        var signedEnergy = new Energy(new ExactRational(-1, 1));
        Assert.AreEqual(new ExactRational(-1, 1), signedEnergy.BaseValue);
        Console.WriteLine("MATH-RS689-KINETIC|rationalRoots=3|nonRationalRoot=1|signedEnergyPreserved=true|PASS");
    }

    [TestMethod]
    public void ObserveFluidReferenceTupleAndParallelPlateIdentityConsistency()
    {
        using var document = ReadFixture();
        var relations = Relations(document);
        string[] ids = ["normal-pressure", "mean-density", "average-volume-flow", "cross-section-flow", "newtonian-shear"];
        int rows = 0;
        foreach (var id in ids)
            foreach (var row in relations[id].GetProperty("rows").EnumerateArray())
            {
                var left = Rational(row, "left");
                var right = Rational(row, "right");
                var product = Rational(row, "product");
                Assert.AreEqual(product, left * right, Text(row, "id"));
                if (right != ExactRational.Zero)
                    Assert.AreEqual(left, product / right, Text(row, "id"));
                if (left != ExactRational.Zero)
                    Assert.AreEqual(right, product / left, Text(row, "id"));
                rows++;
            }
        Assert.AreEqual(11, rows);
        var plate = document.RootElement.GetProperty("plateShear").GetProperty("row");
        var gap = Rational(plate, "gap");
        var area = Rational(plate, "area");
        var speed = Rational(plate, "speed");
        var viscosity = Rational(plate, "viscosity");
        var rate = Rational(plate, "shearRate");
        var stress = Rational(plate, "shearStress");
        var force = Rational(plate, "force");
        Assert.AreEqual(rate, speed / gap);
        Assert.AreEqual(stress, viscosity * rate);
        Assert.AreEqual(force, stress * area);
        Assert.AreEqual(viscosity, force * gap / (speed * area));
        Assert.AreEqual(new ExactRational(18, 1), force);
        Console.WriteLine("MATH-RS689-FLUIDS|equationTuples=11|parallelPlateForce=18|viscosity=3/2|productionLaws=false|PASS");
    }

    [TestMethod]
    public void ObserveFiniteExpectedOnlyRefusalAndReferenceRoster()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        Assert.AreEqual("expected-only-not-admitted", Text(root, "status"));
        var references = root.GetProperty("references").EnumerateArray().ToArray();
        Assert.AreEqual(9, references.Length);
        var referenceIds = references.Select(x => Text(x, "id")).ToHashSet(StringComparer.Ordinal);
        Assert.AreEqual(references.Length, referenceIds.Count);
        var relations = Relations(document);
        Assert.AreEqual(10, relations.Count);
        Assert.IsTrue(relations.Values.All(x => referenceIds.Contains(Text(x, "ref")) &&
            !string.IsNullOrWhiteSpace(Text(x, "assumptions")) && !string.IsNullOrWhiteSpace(Text(x, "inverse"))));
        Assert.IsTrue(referenceIds.Contains(Text(root.GetProperty("kineticEnergy"), "ref")));
        Assert.IsTrue(referenceIds.Contains(Text(root.GetProperty("plateShear"), "ref")));
        var rows = root.GetProperty("expectedRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(19, rows.Length);
        Assert.AreEqual(rows.Length, rows.Select(x => Text(x, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in rows)
        {
            string relation = Text(row, "relation");
            Assert.IsTrue(relations.ContainsKey(relation) || relation == "kinetic-energy", Text(row, "id"));
            Assert.AreEqual("refuse", Text(row, "expected"));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "reason")));
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "target")));
            var values = row.GetProperty("operands").EnumerateArray().Select(x => ExactRational.ParseInvariant(x.GetString()!)).ToArray();
            Assert.AreEqual(2, values.Length);
        }
        // These are prospective refusal expectations; only future admitted APIs can execute them.
        Console.WriteLine("MATH-RS689-REFUSALS|expectedOnly=19|references=9|relations=10|runtimeLawRefusals=false|PASS");
    }

    private static Dictionary<string, JsonElement> Relations(JsonDocument document) =>
        document.RootElement.GetProperty("relations").EnumerateArray()
            .ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;
    private static ExactRational Rational(JsonElement row, string property) => ExactRational.ParseInvariant(Text(row, property));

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
        throw new InvalidOperationException("The pinned mechanics reference fixture is required.");
    }
}
