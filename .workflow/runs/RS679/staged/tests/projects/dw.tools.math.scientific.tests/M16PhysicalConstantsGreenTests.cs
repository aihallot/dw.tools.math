using System.Numerics;
using System.Reflection;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16PhysicalConstantsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-metrology-reference-oracles-rs676.json";

    [TestMethod]
    public void DefiningRowsMatchEveryPinnedValueDimensionKindAndCondition()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("constantRows").EnumerateArray()
            .Where(x => x.GetProperty("exactDefinition").GetBoolean()).ToArray();
        Assert.AreEqual(7, rows.Length);
        foreach (var row in rows)
        {
            var constant = PhysicalConstantCatalog.GetById(ReadString(row, "id"));
            Assert.AreEqual(PhysicalConstantClassification.ExactDefining, constant.Classification);
            MatchRow(row, constant);
            Assert.AreEqual(ExactRational.Zero, constant.Measurement.StandardUncertainty.Value);
            Assert.IsTrue(constant.FactorIds.IsEmpty);
        }
        Console.WriteLine("MATH-RS679-SI|defining=7|exact=true|conditionsRetained=true|PASS");
    }

    [TestMethod]
    public void CodataRowsRetainReportedValuesAndNonzeroUncertainties()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("constantRows").EnumerateArray()
            .Where(x => !x.GetProperty("exactDefinition").GetBoolean()).ToArray();
        Assert.AreEqual(3, rows.Length);
        foreach (var row in rows)
        {
            var constant = PhysicalConstantCatalog.GetById(ReadString(row, "id"));
            Assert.AreEqual(PhysicalConstantClassification.MeasuredEstimate, constant.Classification);
            MatchRow(row, constant);
            Assert.IsTrue(constant.Measurement.StandardUncertainty.Value > ExactRational.Zero);
            Assert.IsTrue(constant.FactorIds.IsEmpty);
        }
        var permeability = PhysicalConstantCatalog.GetById("codata.vacuum-permeability");
        Assert.AreEqual(new ExactRational(20, BigInteger.Pow(10, 17)), permeability.Measurement.StandardUncertainty.Value);
        Console.WriteLine("MATH-RS679-CODATA|edition=2022|estimates=3|nonzeroUncertainty=true|PASS");
    }

    [TestMethod]
    public void DerivedRowsMatchIndependentExpectedDecimalAndFactorIdentities()
    {
        using var document = ReadFixture();
        var rows = document.RootElement.GetProperty("derivedExact").EnumerateArray().ToArray();
        Assert.AreEqual(2, rows.Length);
        foreach (var row in rows)
        {
            var constant = PhysicalConstantCatalog.GetById(ReadString(row, "id"));
            Assert.AreEqual(PhysicalConstantClassification.ExactDerived, constant.Classification);
            Assert.AreEqual(ExactRational.ParseInvariantDecimal(ReadString(row, "expectedDecimal")), constant.Measurement.Value.Value);
            Assert.AreEqual(ReadDimension(row), constant.Measurement.Value.Dimension);
            Assert.AreEqual(ReadDimension(row), constant.Measurement.StandardUncertainty.Dimension);
            Assert.AreEqual(ExactRational.Zero, constant.Measurement.StandardUncertainty.Value);
            Assert.AreEqual(ReadString(row, "unit"), constant.UnitText);
            Assert.IsNull(constant.Condition);
            CollectionAssert.AreEqual(row.GetProperty("factors").EnumerateArray().Select(x => x.GetString()!).ToArray(),
                constant.FactorIds.ToArray());
            Assert.AreEqual("si-2018-resolution-1", constant.SourceId);
        }
        var gas = PhysicalConstantCatalog.GetById("si.molar-gas-constant");
        var faraday = PhysicalConstantCatalog.GetById("si.faraday-constant");
        Assert.AreEqual(new ExactRational(831446261815324L, BigInteger.Pow(10, 14)), gas.Measurement.Value.Value);
        Assert.AreEqual(new ExactRational(BigInteger.Parse("964853321233100184"), BigInteger.Pow(10, 13)), faraday.Measurement.Value.Value);
        Assert.AreEqual("molar-gas-constant", gas.Measurement.QuantityKind);
        Assert.AreEqual("faraday-constant", faraday.Measurement.QuantityKind);
        Console.WriteLine("MATH-RS679-DERIVED|exactProducts=2|factorIdentities=true|PASS");
    }

    [TestMethod]
    public void EveryRowRetainsItsVersionPinnedSourceAndMeasurementProvenance()
    {
        using var document = ReadFixture();
        var references = document.RootElement.GetProperty("references").EnumerateArray()
            .ToDictionary(x => ReadString(x, "id"), StringComparer.Ordinal);
        foreach (var row in PhysicalConstantCatalog.All)
        {
            var reference = references[row.SourceId];
            Assert.AreEqual(ReadString(reference, "edition"), row.SourceEdition);
            Assert.AreEqual(ReadString(reference, "url"), row.SourceReference);
            Assert.AreEqual(row.SourceId + " | " + row.SourceEdition + " | " + row.SourceReference,
                row.Measurement.Provenance);
        }
    }

    [TestMethod]
    public void CatalogContainsExactlyTheTwelvePinnedIdentitiesInOrder()
    {
        using var document = ReadFixture();
        var root = document.RootElement;
        var ids = root.GetProperty("constantRows").EnumerateArray().Select(x => ReadString(x, "id"))
            .Concat(root.GetProperty("derivedExact").EnumerateArray().Select(x => ReadString(x, "id"))).ToArray();
        var catalog = PhysicalConstantCatalog.All;
        Assert.AreEqual(12, catalog.Length);
        CollectionAssert.AreEqual(ids, catalog.Select(x => x.Id).ToArray());
        Assert.AreEqual(12, catalog.Select(x => x.Id).Distinct(StringComparer.Ordinal).Count());
        Assert.AreEqual(7, catalog.Count(x => x.Classification == PhysicalConstantClassification.ExactDefining));
        Assert.AreEqual(3, catalog.Count(x => x.Classification == PhysicalConstantClassification.MeasuredEstimate));
        Assert.AreEqual(2, catalog.Count(x => x.Classification == PhysicalConstantClassification.ExactDerived));
        foreach (var row in catalog)
            Assert.AreSame(row, PhysicalConstantCatalog.GetById(row.Id));
    }

    [TestMethod]
    public void LookupRefusesUnknownCaseChangedWhitespaceAndUnboundedIdentities()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => PhysicalConstantCatalog.GetById(null!));
        Assert.ThrowsExactly<ArgumentException>(() => PhysicalConstantCatalog.GetById(""));
        Assert.ThrowsExactly<ArgumentException>(() => PhysicalConstantCatalog.GetById(" "));
        foreach (var id in new[] { "si.unknown", "SI.PLANCK", " si.planck", "si.planck " })
            Assert.ThrowsExactly<KeyNotFoundException>(() => PhysicalConstantCatalog.GetById(id));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PhysicalConstantCatalog.GetById(new string('x', 129)));
        Console.WriteLine("MATH-RS679-LOOKUP|ordinal=true|unknownRefused=true|PASS");
    }

    [TestMethod]
    public void DescriptorAndRosterCannotBeMutatedThroughPublicContracts()
    {
        var type = typeof(PhysicalConstantDescriptor);
        Assert.IsTrue(type.IsSealed);
        Assert.AreEqual(0, type.GetConstructors().Length);
        var properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);
        CollectionAssert.AreEqual(new[] { "Classification", "Condition", "FactorIds", "Id", "Measurement",
                "SourceEdition", "SourceId", "SourceReference", "UnitText" },
            properties.Select(x => x.Name).Order(StringComparer.Ordinal).ToArray());
        Assert.IsFalse(properties.Any(x => x.SetMethod is not null));
        var catalog = PhysicalConstantCatalog.All;
        var shorter = catalog.RemoveAt(0);
        Assert.AreEqual(11, shorter.Length);
        Assert.AreEqual(12, PhysicalConstantCatalog.All.Length);
        var derived = PhysicalConstantCatalog.GetById("si.molar-gas-constant");
        Assert.AreEqual(1, derived.FactorIds.RemoveAt(0).Length);
        Assert.AreEqual(2, derived.FactorIds.Length);
        Console.WriteLine("MATH-RS679-SHAPE|immutableRoster=true|immutableDescriptor=true|PASS");
    }

    private static void MatchRow(JsonElement row, PhysicalConstantDescriptor constant)
    {
        Assert.AreEqual(ReadString(row, "id"), constant.Id);
        Assert.AreEqual(ReadString(row, "sourceId"), constant.SourceId);
        Assert.AreEqual(ReadString(row, "kind"), constant.Measurement.QuantityKind);
        Assert.AreEqual(ReadString(row, "unit"), constant.UnitText);
        Assert.AreEqual(row.TryGetProperty("condition", out var condition) ? condition.GetString() : null,
            constant.Condition);
        Assert.AreEqual(Scale(row, "mantissa"), constant.Measurement.Value.Value);
        Assert.AreEqual(Scale(row, "standardUncertaintyMantissa"), constant.Measurement.StandardUncertainty.Value);
        Assert.AreEqual(ReadDimension(row), constant.Measurement.Value.Dimension);
        Assert.AreEqual(ReadDimension(row), constant.Measurement.StandardUncertainty.Dimension);
    }

    private static string ReadString(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    private static ExactRational Scale(JsonElement row, string property)
    {
        var mantissa = ExactRational.ParseInvariantDecimal(ReadString(row, property));
        int exponent = row.GetProperty("power10").GetInt32();
        return exponent >= 0
            ? mantissa * new ExactRational(BigInteger.Pow(10, exponent), BigInteger.One)
            : mantissa / new ExactRational(BigInteger.Pow(10, -exponent), BigInteger.One);
    }

    private static DimensionVector ReadDimension(JsonElement row)
    {
        var d = row.GetProperty("dimension").EnumerateArray().Select(x => x.GetInt32()).ToArray();
        return new(d[0], d[1], d[2], d[3], d[4], d[5], d[6], d[7]);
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
