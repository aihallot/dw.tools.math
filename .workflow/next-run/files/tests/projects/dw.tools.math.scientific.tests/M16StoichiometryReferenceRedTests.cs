using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

/// <summary>Independent frozen small exact certificates; no production balancing solver is exercised.</summary>
[TestClass]
public sealed class M16StoichiometryReferenceRedTests
{
    private const string FixturePath = "docs/planning/evidence/m16-stoichiometry-reference-oracles-rs757.json";

    [TestMethod]
    public void ObserveFrozenSyntheticDeclarationsPolicyAndSourceInventory()
    {
        using var doc = ReadFixture();
        var root = doc.RootElement;
        Assert.AreEqual("expected-only-not-admitted", Text(root, "status"));
        Assert.AreEqual("33f743e04e1e473fa752f957786c3bac52c03f92", Text(root, "sourceResultCommit"));
        var policy = root.GetProperty("policy");
        Assert.AreEqual(16, policy.GetProperty("maximumSpecies").GetInt32());
        Assert.AreEqual(16, policy.GetProperty("maximumComponentRows").GetInt32());
        Assert.AreEqual(1, policy.GetProperty("chargeRows").GetInt32());
        Assert.AreEqual(4096, policy.GetProperty("maximumExactBits").GetInt32());
        Assert.AreEqual(65536, policy.GetProperty("maximumArithmeticOperations").GetInt32());
        Assert.AreEqual("ordinal-caller-declared", Text(policy, "identity"));
        Assert.AreEqual("nullity-greater-than-one-refuse-without-feasibility-search", Text(policy, "ambiguityPolicy"));
        Assert.AreEqual("strictly-positive-primitive-integer-gcd-one", Text(policy, "normalizationPolicy"));
        Assert.AreEqual("all-exact-minimizers-in-input-order", Text(policy, "tiePolicy"));
        var equations = Equations(root);
        Assert.AreEqual(6, equations.Count);
        foreach (var equation in equations.Values)
        {
            var species = equation.GetProperty("species").EnumerateArray().ToArray();
            var components = equation.GetProperty("componentRows").EnumerateArray().ToArray();
            Assert.AreEqual(species.Length, species.Select(s => Text(s, "id")).Distinct(StringComparer.Ordinal).Count());
            Assert.AreEqual(components.Length, components.Select(c => Text(c, "id")).Distinct(StringComparer.Ordinal).Count());
            Assert.IsTrue(species.Any(s => Text(s, "side") == "left"));
            Assert.IsTrue(species.Any(s => Text(s, "side") == "right"));
            foreach (var s in species)
            {
                Assert.IsTrue(Text(s, "side") is "left" or "right");
                var provenance = new ChemicalDataProvenance(Text(s, "id"), Text(s, "sourceId"), Text(s, "sourceVersion"));
                Assert.AreEqual(Text(s, "id"), provenance.EntityId);
                Assert.AreEqual("rs757.synthetic-components", provenance.SourceId);
                Assert.AreEqual("1", provenance.SourceVersion);
            }
            var counts = components.Select(c => Ints(c.GetProperty("counts"))).ToArray();
            Assert.IsTrue(counts.All(row => row.Length == species.Length && row.All(v => v >= 0)));
            for (var i = 0; i < species.Length; i++)
                Assert.IsTrue(counts.Any(row => row[i] > 0));
            Assert.AreEqual(species.Length, Ints(equation.GetProperty("charge")).Length);
        }
        var inventory = root.GetProperty("sourceInventory");
        Assert.AreEqual(inventory.GetProperty("coreExported").GetInt32(), typeof(AmountOfSubstance).Assembly.GetExportedTypes().Length);
        // The frozen RS756 inventory is historical, not a mutable live count.
        Assert.AreEqual(105, inventory.GetProperty("scientificExported").GetInt32());
        Assert.AreEqual(inventory.GetProperty("scientificExported").GetInt32() + 9 + 2 + 4, typeof(ExactMolarRelations).Assembly.GetExportedTypes().Length);
        var pins = inventory.GetProperty("entries").EnumerateArray().ToArray();
        Assert.AreEqual(10, pins.Length);
        Assert.AreEqual(pins.Length, pins.Select(p => Text(p, "path")).Distinct(StringComparer.Ordinal).Count());
        foreach (var pin in pins)
            Assert.IsTrue(Text(pin, "gitBlobSha").Length == 40 && Text(pin, "gitBlobSha").All(Uri.IsHexDigit));
        Console.WriteLine("MATH-RS757-INVENTORY|equations=6|pins=10|explicitCharge=true|sourceBound=true|PASS");
    }

    [TestMethod]
    public void ObserveLiteralSignedConservationAndIndependentChargeResiduals()
    {
        using var doc = ReadFixture();
        var equations = Equations(doc.RootElement);
        var rows = doc.RootElement.GetProperty("conservation").EnumerateArray().ToArray();
        Assert.AreEqual(8, rows.Length);
        Assert.AreEqual(rows.Length, rows.Select(row => Text(row, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in rows)
        {
            var matrix = Matrix(equations[Text(row, "equation")]);
            var coefficients = Ints(row.GetProperty("coefficients"));
            Assert.IsTrue(coefficients.All(v => v > 0));
            var expected = Ints(row.GetProperty("residuals")).Select(v => new BigInteger(v)).ToArray();
            CollectionAssert.AreEqual(expected, Residuals(matrix, coefficients), Text(row, "id"));
        }
        Console.WriteLine("MATH-RS757-CONSERVATION|rows=8|componentAndCharge=true|literalResiduals=true|PASS");
    }

    [TestMethod]
    public void VerifySmallIndependentRankAndKernelCertificatesWithoutSolver()
    {
        using var doc = ReadFixture();
        var equations = Equations(doc.RootElement);
        var statuses = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var equation in equations.Values)
        {
            var id = Text(equation, "id");
            var matrix = Matrix(equation);
            var rank = equation.GetProperty("rank").GetInt32();
            var nullity = equation.GetProperty("nullity").GetInt32();
            Assert.AreEqual(matrix[0].Length, rank + nullity, id);
            var minor = equation.GetProperty("rankMinor");
            var minorRows = Ints(minor.GetProperty("rows"));
            var minorColumns = Ints(minor.GetProperty("columns"));
            Assert.AreEqual(rank, minorRows.Length, id);
            Assert.AreEqual(rank, minorColumns.Length, id);
            Assert.AreEqual(rank, minorRows.Distinct().Count(), id);
            Assert.AreEqual(rank, minorColumns.Distinct().Count(), id);
            var determinant = Determinant(minorRows.Select(i => minorColumns.Select(j => matrix[i][j]).ToArray()).ToArray());
            Assert.AreEqual(new BigInteger(minor.GetProperty("determinant").GetInt32()), determinant, id);
            Assert.AreNotEqual(BigInteger.Zero, determinant, id);
            var basis = equation.GetProperty("kernelBasis").EnumerateArray().Select(Ints).ToArray();
            Assert.AreEqual(nullity, basis.Length, id);
            foreach (var vector in basis)
            {
                Assert.AreEqual(matrix[0].Length, vector.Length, id);
                Assert.IsTrue(vector.Any(v => v != 0), id);
                Assert.IsTrue(Residuals(matrix, vector).All(v => v.IsZero), id);
            }
            // In this corpus, at most two supplied basis witnesses are needed.
            // A nonzero minor of their first two coordinates proves independence.
            if (basis.Length == 2)
            {
                var witnessMinor = (BigInteger)basis[0][0] * basis[1][1] - (BigInteger)basis[0][1] * basis[1][0];
                Assert.AreNotEqual(BigInteger.Zero, witnessMinor, id);
            }
            else Assert.IsTrue(basis.Length <= 1, id);
            // Nonzero rank minor gives a lower bound; independent null vectors give the matching upper bound.
            var outcome = nullity switch
            {
                0 => "no-nonzero-balance",
                > 1 => "underdetermined",
                _ when basis[0].All(v => v > 0) => "unique-primitive-balance",
                _ => "no-strictly-positive-balance"
            };
            if (outcome == "unique-primitive-balance")
            {
                var gcd = basis[0].Select(v => new BigInteger(v)).Aggregate(BigInteger.Zero, BigInteger.GreatestCommonDivisor);
                Assert.AreEqual(BigInteger.One, gcd, id);
            }
            if (outcome == "no-strictly-positive-balance")
                Assert.IsTrue(basis[0].Any(v => v == 0) || (basis[0].Any(v => v < 0) && basis[0].Any(v => v > 0)), id);
            Assert.AreEqual(Text(equation, "expected"), outcome, id);
            statuses[outcome] = statuses.TryGetValue(outcome, out var count) ? count + 1 : 1;
        }
        Assert.AreEqual(3, statuses["unique-primitive-balance"]);
        Assert.AreEqual(1, statuses["underdetermined"]);
        Assert.AreEqual(1, statuses["no-strictly-positive-balance"]);
        Assert.AreEqual(1, statuses["no-nonzero-balance"]);
        Console.WriteLine("MATH-RS757-RANK|certificates=6|unique=3|ambiguous=1|noPositive=1|fullRank=1|solver=false|PASS");
    }

    [TestMethod]
    public void ObserveIndependentExactExtentTieZeroAndMultipleOutputReferences()
    {
        using var doc = ReadFixture();
        var equations = Equations(doc.RootElement);
        var rows = doc.RootElement.GetProperty("extent").EnumerateArray().ToArray();
        Assert.AreEqual(5, rows.Length);
        Assert.AreEqual(rows.Length, rows.Select(row => Text(row, "id")).Distinct(StringComparer.Ordinal).Count());
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var equation = equations[Text(row, "equation")];
            Assert.AreEqual("unique-primitive-balance", Text(equation, "expected"), id);
            var coefficients = Ints(equation.GetProperty("kernelBasis").EnumerateArray().Single());
            var species = equation.GetProperty("species").EnumerateArray().ToArray();
            var left = coefficients.Where((_, i) => Text(species[i], "side") == "left").ToArray();
            var right = coefficients.Where((_, i) => Text(species[i], "side") == "right").ToArray();
            var amounts = Rationals(row.GetProperty("amounts")).Select(v => new AmountOfSubstance(v)).ToArray();
            Assert.AreEqual(left.Length, amounts.Length, id);
            var ratios = amounts.Select((a, i) => a.BaseValue / new ExactRational(left[i], 1)).ToArray();
            CollectionAssert.AreEqual(Rationals(row.GetProperty("ratios")), ratios, id);
            // Only small literals are checked here using existing exact arithmetic, not a bounded extent implementation.
            var actual = ratios.Aggregate((a, b) => a.CompareTo(b) <= 0 ? a : b);
            Assert.AreEqual(Rational(Text(row, "extent")), actual, id);
            CollectionAssert.AreEqual(Ints(row.GetProperty("limitingInputIndices")),
                Enumerable.Range(0, ratios.Length).Where(i => ratios[i] == actual).ToArray(), id);
            var remaining = amounts.Select((a, i) => new AmountOfSubstance(a.BaseValue - new ExactRational(left[i], 1) * actual).BaseValue).ToArray();
            var produced = right.Select(c => new AmountOfSubstance(new ExactRational(c, 1) * actual).BaseValue).ToArray();
            CollectionAssert.AreEqual(Rationals(row.GetProperty("remaining")), remaining, id);
            CollectionAssert.AreEqual(Rationals(row.GetProperty("produced")), produced, id);
        }
        Console.WriteLine("MATH-RS757-EXTENT|rows=5|ties=true|zero=true|multipleOutputs=true|expectedOnly=true|PASS");
    }

    [TestMethod]
    public void ObserveExpectedOnlyRefusalAndNonpartialPolicyInventory()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("expectedOnlyRefusals").EnumerateArray().ToArray();
        Assert.AreEqual(18, rows.Length);
        var byId = rows.ToDictionary(row => Text(row, "id"), StringComparer.Ordinal);
        foreach (var row in rows)
        {
            Assert.IsFalse(string.IsNullOrWhiteSpace(Text(row, "witness")), Text(row, "id"));
            Assert.IsTrue(Text(row, "expected") is "invalid-declaration" or "unsupported-model" or "resource-limit" or "cancelled" or "invalid-balance" or "invalid-amount");
        }
        Assert.AreEqual("resource-limit", Text(byId["oversized-operand"], "expected"));
        Assert.AreEqual("resource-limit", Text(byId["oversized-intermediate"], "expected"));
        Assert.AreEqual("invalid-balance", Text(byId["nonprimitive-supplied"], "expected"));
        Assert.AreEqual("cancelled", Text(byId["cancelled"], "expected"));
        var policy = doc.RootElement.GetProperty("policy");
        Assert.AreEqual("expected-only-nonpartial-refusals", Text(policy, "statusPolicy"));
        Assert.AreEqual("pre-cancel-before-computation-bounded-checks-nonpartial", Text(policy, "cancellationPolicy"));
        Console.WriteLine("MATH-RS757-REFUSALS|expectedOnly=18|runtimeSolverRefusals=false|nonpartialPolicy=true|PASS");
    }

    private static Dictionary<string, JsonElement> Equations(JsonElement root) =>
        root.GetProperty("equations").EnumerateArray().ToDictionary(e => Text(e, "id"), StringComparer.Ordinal);

    private static int[][] Matrix(JsonElement equation)
    {
        var signs = equation.GetProperty("species").EnumerateArray().Select(s => Text(s, "side") == "left" ? -1 : 1).ToArray();
        return equation.GetProperty("componentRows").EnumerateArray().Select(c => Ints(c.GetProperty("counts")))
            .Append(Ints(equation.GetProperty("charge")))
            .Select(row => row.Select((count, i) => count * signs[i]).ToArray()).ToArray();
    }

    private static BigInteger[] Residuals(int[][] matrix, int[] vector) =>
        matrix.Select(row => row.Select((v, i) => (BigInteger)v * vector[i]).Aggregate(BigInteger.Zero, (a, b) => a + b)).ToArray();

    // Independent literal certificate check, intentionally limited to the small frozen minors.
    private static BigInteger Determinant(int[][] matrix) => matrix.Length switch
    {
        2 => (BigInteger)matrix[0][0] * matrix[1][1] - (BigInteger)matrix[0][1] * matrix[1][0],
        3 => (BigInteger)matrix[0][0] * ((BigInteger)matrix[1][1] * matrix[2][2] - (BigInteger)matrix[1][2] * matrix[2][1])
            - (BigInteger)matrix[0][1] * ((BigInteger)matrix[1][0] * matrix[2][2] - (BigInteger)matrix[1][2] * matrix[2][0])
            + (BigInteger)matrix[0][2] * ((BigInteger)matrix[1][0] * matrix[2][1] - (BigInteger)matrix[1][1] * matrix[2][0]),
        _ => throw new InvalidOperationException("The frozen minor is outside the 2x2/3x3 certificate scope.")
    };

    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static int[] Ints(JsonElement array) => array.EnumerateArray().Select(v => v.GetInt32()).ToArray();
    private static ExactRational Rational(string text)
    {
        var value = ExactRational.ParseInvariant(text);
        Assert.AreEqual(text, value.ToFractionString());
        return value;
    }
    private static ExactRational[] Rationals(JsonElement array) => array.EnumerateArray().Select(v => Rational(v.GetString()!)).ToArray();

    private static JsonDocument ReadFixture()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null)
        {
            var path = Path.Combine(directory.FullName, FixturePath);
            if (File.Exists(Path.Combine(directory.FullName, "global.json")) && File.Exists(path))
                return JsonDocument.Parse(File.ReadAllText(path));
            directory = directory.Parent;
        }
        throw new InvalidOperationException("The frozen stoichiometry fixture is required.");
    }
}
