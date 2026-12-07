using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

/// <summary>RED: reference fixtures and observed paired-sample contracts, not a metrology engine.</summary>
[TestClass]
public sealed class M16MetrologyReferenceRedTests
{
    private const string OraclePath = "docs/planning/evidence/m16-metrology-reference-oracles-rs676.json";

    [TestMethod]
    public void ObserveSevenSiDefiningValuesInTheExistingExactRepresentation()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("constantRows").EnumerateArray()
            .Where(x => x.GetProperty("exactDefinition").GetBoolean()).ToArray();
        string[] ids = ["si.caesium-frequency", "si.speed-of-light", "si.planck",
            "si.elementary-charge", "si.boltzmann", "si.avogadro", "si.luminous-efficacy"];
        CollectionAssert.AreEqual(ids, rows.Select(x => x.GetProperty("id").GetString()!).ToArray());
        ExactRational[] values =
        [
            new(9192631770L, 1), new(299792458, 1),
            new(662607015, BigInteger.Pow(10, 42)),
            new(1602176634, BigInteger.Pow(10, 28)),
            new(1380649, BigInteger.Pow(10, 29)),
            new(602214076 * BigInteger.Pow(10, 15), BigInteger.One),
            new(683, 1)
        ];
        int[][] dimensions =
        [
            [0,0,-1,0,0,0,0,0], [1,0,-1,0,0,0,0,0], [2,1,-1,0,0,0,0,0],
            [0,0,1,1,0,0,0,0], [2,1,-2,0,-1,0,0,0], [0,0,0,0,0,-1,0,0],
            [-2,-1,3,0,0,0,1,0]
        ];
        for (int i = 0; i < rows.Length; i++)
        {
            Assert.AreEqual(values[i], Scale(rows[i], "mantissa"), ids[i]);
            Assert.AreEqual(ExactRational.Zero, Scale(rows[i], "standardUncertaintyMantissa"), ids[i]);
            Assert.AreEqual("si-2018-resolution-1", rows[i].GetProperty("sourceId").GetString());
            CollectionAssert.AreEqual(dimensions[i], rows[i].GetProperty("dimension").EnumerateArray()
                .Select(x => x.GetInt32()).ToArray(), ids[i]);
        }
        Console.WriteLine("MATH-RS676-SI|definingConstants=7|exactDecimalRepresentation=true|declaredUncertainty=0|productionCatalog=false|PASS");
    }

    [TestMethod]
    public void ObserveCodataRoundedEstimatesAndNonzeroStandardUncertainties()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("constantRows").EnumerateArray()
            .Where(x => !x.GetProperty("exactDefinition").GetBoolean()).ToArray();
        CollectionAssert.AreEqual(new[] { "codata.gravitation", "codata.fine-structure", "codata.vacuum-permeability" },
            rows.Select(x => x.GetProperty("id").GetString()!).ToArray());
        ExactRational[] values =
        [
            new(667430, BigInteger.Pow(10, 16)),
            new(72973525643L, BigInteger.Pow(10, 13)),
            new(125663706127L, BigInteger.Pow(10, 17))
        ];
        ExactRational[] uncertainties =
        [
            new(15, BigInteger.Pow(10, 16)),
            new(11, BigInteger.Pow(10, 13)),
            new(20, BigInteger.Pow(10, 17))
        ];
        for (int i = 0; i < rows.Length; i++)
        {
            Assert.AreEqual(values[i], Scale(rows[i], "mantissa"));
            Assert.AreEqual(uncertainties[i], Scale(rows[i], "standardUncertaintyMantissa"));
            Assert.IsTrue(uncertainties[i] > ExactRational.Zero);
            Assert.AreEqual("codata-2022-sp961", rows[i].GetProperty("sourceId").GetString());
        }
        Console.WriteLine("MATH-RS676-CODATA|edition=2022|estimates=3|nonzeroStandardUncertainties=3|exactPhysicalClaim=false|PASS");
    }

    [TestMethod]
    public void ObserveExactProductsOfDefiningConstantsWithoutNewScientificArithmetic()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        var rows = root.GetProperty("constantRows").EnumerateArray()
            .ToDictionary(x => x.GetProperty("id").GetString()!, StringComparer.Ordinal);
        var avogadro = Scale(rows["si.avogadro"], "mantissa");
        var boltzmann = Scale(rows["si.boltzmann"], "mantissa");
        var charge = Scale(rows["si.elementary-charge"], "mantissa");
        var derived = root.GetProperty("derivedExact").EnumerateArray()
            .ToDictionary(x => x.GetProperty("id").GetString()!, StringComparer.Ordinal);
        var r = ExactRational.ParseInvariantDecimal("8.31446261815324");
        var f = ExactRational.ParseInvariantDecimal("96485.3321233100184");
        Assert.AreEqual(r, avogadro * boltzmann);
        Assert.AreEqual(f, avogadro * charge);
        Assert.AreEqual(r, ExactRational.ParseInvariantDecimal(derived["si.molar-gas-constant"].GetProperty("expectedDecimal").GetString()!));
        Assert.AreEqual(f, ExactRational.ParseInvariantDecimal(derived["si.faraday-constant"].GetProperty("expectedDecimal").GetString()!));
        var amountInverse = new DimensionVector(0,0,0,0,0,-1,0,0);
        Assert.AreEqual(new DimensionVector(2,1,-2,0,-1,-1,0,0),
            amountInverse + new DimensionVector(2,1,-2,0,-1,0,0,0));
        Assert.AreEqual(new DimensionVector(0,0,1,1,0,-1,0,0),
            amountInverse + new DimensionVector(0,0,1,1,0,0,0,0));
        Console.WriteLine("MATH-RS676-DERIVED|gasConstant=8.31446261815324|faraday=96485.3321233100184|exactCore=true|PASS");
    }

    [TestMethod]
    public void ObservePairedSampleCovarianceAsDifferentFromDeclaredMeasurementCovariance()
    {
        var result = CorrelationStatistics64.Analyze([1d, 3d, 5d], [2d, 6d, 10d]);
        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(3d, result.MeanX);
        Assert.AreEqual(6d, result.MeanY);
        Assert.AreEqual(16d / 3d, result.PopulationCovariance, 1e-12);
        Assert.AreEqual(8d, result.SampleCovariance, 1e-12);
        Assert.AreEqual(1d, result.PearsonCorrelation, 1e-12);
        Assert.AreEqual(DescriptivePrecisionKind.FiniteBinary64, result.Precision);
        var negative = CorrelationStatistics64.Analyze([1d, 3d, 5d], [-2d, -6d, -10d]);
        Assert.AreEqual(-8d, negative.SampleCovariance, 1e-12);
        var singleton = CorrelationStatistics64.AnalyzeWithStatus([1d], [2d]);
        Assert.AreEqual(CorrelationDefinitionStatus64.UndefinedInsufficientPairs, singleton.Status);
        Assert.AreEqual(0d, singleton.PopulationCovariance!.Value);
        Assert.IsNull(singleton.SampleCovariance);
        Assert.IsNull(singleton.PearsonCorrelation);
        string[] names = ["Count","MeanX","MeanY","PearsonCorrelation","PopulationCovariance","Precision","SampleCovariance"];
        CollectionAssert.AreEqual(names, typeof(FiniteBivariateStatistics64)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
            .Select(p => p.Name).Order(StringComparer.Ordinal).ToArray());
        Console.WriteLine("MATH-RS676-SAMPLE|population=16/3-approximate|sample=8|negativeSample=-8|singletonSampleUndefined=true|measurementPropagation=false|PASS");
    }

    [TestMethod]
    public void ObserveIndependentFiniteCovarianceAndErrorFixturesWithoutImplementingPropagation()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        var cases = root.GetProperty("covariance").GetProperty("cases").EnumerateArray()
            .ToDictionary(x => x.GetProperty("id").GetString()!, StringComparer.Ordinal);
        // Fixed hand-derived scalar checks only. No generic matrix evaluation or PSD implementation.
        (string Id, string Expected)[] goldens =
        [
            ("two-independent","13"), ("two-positive","19"), ("two-negative","7"),
            ("singular-perfect-cancellation","0"), ("three-positive-definite","52"),
            ("mixed-electrical","37/100"), ("mixed-electrical-independent","1/4")
        ];
        foreach (var (id, expected) in goldens)
        {
            Assert.AreEqual("accept", cases[id].GetProperty("expected").GetString());
            Assert.AreEqual(ExactRational.ParseInvariant(expected),
                ExactRational.ParseInvariant(cases[id].GetProperty("expectedVariance").GetString()!));
        }
        Assert.AreEqual(13, cases.Count);
        string[] invalid = ["pair-bound-exceeded", "three-pairwise-valid-not-psd", "asymmetric",
            "negative-variance", "diagonal-inconsistent", "zero-variance-nonzero-covariance"];
        foreach (var id in invalid)
            Assert.AreEqual("refuse", cases[id].GetProperty("expected").GetString());
        // Independent determinant and all-ones witnesses show why pairwise checks are insufficient.
        Assert.AreEqual(new ExactRational(-13, 1), new ExactRational(4,1) * new ExactRational(9,1) - new ExactRational(7,1) * new ExactRational(7,1));
        Assert.AreEqual(new ExactRational(-3,2), new ExactRational(3,1) + new ExactRational(6,1) * new ExactRational(-3,4));
        var errors = root.GetProperty("reportingAndError").GetProperty("cases").EnumerateArray()
            .ToDictionary(x => x.GetProperty("id").GetString()!, StringComparer.Ordinal);
        Assert.AreEqual("10.0", errors["half-even-carry"].GetProperty("expectedLexeme").GetString());
        Assert.AreEqual("3/100", errors["reference-relative-error"].GetProperty("expectedRelativeError").GetString());
        Assert.AreEqual(JsonValueKind.Null, errors["zero-reference"].GetProperty("expectedRelativeError").ValueKind);
        Console.WriteLine("MATH-RS676-ORACLES|varianceGoldens=7|invalidCovarianceFixtures=6|reportingErrorFixtures=6|productionPropagation=false|PASS");
    }

    private static ExactRational Scale(JsonElement row, string mantissaProperty)
    {
        // Fixture decoding only; reuse the existing exact decimal parser and rational operations.
        var mantissa = ExactRational.ParseInvariantDecimal(row.GetProperty(mantissaProperty).GetString()!);
        int exponent = row.GetProperty("power10").GetInt32();
        return exponent >= 0
            ? mantissa * new ExactRational(BigInteger.Pow(10, exponent), BigInteger.One)
            : mantissa / new ExactRational(BigInteger.Pow(10, -exponent), BigInteger.One);
    }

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
        throw new InvalidOperationException("The pinned metrology reference fixture is required.");
    }
}
