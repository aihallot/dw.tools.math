using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ExactSolutionRelationsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";

    [TestMethod]
    public void FourFrozenAmountVolumeRowsExerciseAllUniqueDirections()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("relations").EnumerateArray().Single(x => Text(x, "id") == "amount-volume").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        int inverseRefusals = 0;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var p = FixtureProvenance(doc.RootElement, row);
            var concentration = new AmountConcentration(R(row, "left"));
            var volume = new Volume(R(row, "right"));
            var amount = new AmountOfSubstance(R(row, "product"));
            Assert.AreEqual(amount, ExactSolutionRelations.AmountFromConcentration(concentration, volume, p), id);
            Assert.AreEqual(concentration, ExactSolutionRelations.ConcentrationFromAmount(amount, volume, p), id);
            if (concentration.BaseValue == ExactRational.Zero)
            {
                inverseRefusals++;
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactSolutionRelations.VolumeFromAmount(amount, concentration, p), id);
            }
            else
                Assert.AreEqual(volume, ExactSolutionRelations.VolumeFromAmount(amount, concentration, p), id);
        }
        Assert.AreEqual(1, inverseRefusals);
        Console.WriteLine("MATH-RS745-AMOUNT-VOLUME|rows=4|directions=3|nonuniqueInverse=1|PASS");
    }

    [TestMethod]
    public void FourFrozenDilutionRowsConserveAmountWithSuppliedVolumes()
    {
        using var doc = ReadFixture();
        var rows = doc.RootElement.GetProperty("dilution").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var initial = FixtureProvenance(doc.RootElement, row);
            var final = new ChemicalDataProvenance(initial.EntityId, "rs745.synthetic-final", "2");
            var c1 = new AmountConcentration(R(row, "initialConcentration"));
            var v1 = new Volume(R(row, "initialVolume"));
            var c2 = new AmountConcentration(R(row, "finalConcentration"));
            var v2 = new Volume(R(row, "finalVolume"));
            var amount = new AmountOfSubstance(R(row, "amount"));
            Assert.AreEqual(c2, ExactSolutionRelations.Dilute(c1, v1, v2, initial, final, true), id);
            Assert.AreEqual(amount, ExactSolutionRelations.AmountFromConcentration(c1, v1, initial), id);
            Assert.AreEqual(amount, ExactSolutionRelations.AmountFromConcentration(c2, v2, final), id);
        }
        Console.WriteLine("MATH-RS745-DILUTION|rows=4|conservedAmount=true|suppliedVolume=true|distinctSources=true|PASS");
    }

    [TestMethod]
    public void PositiveSolutionVolumesAndUniqueInversesHaveExplicitRefusals()
    {
        var p = Provenance();
        var c = new AmountConcentration(R(1));
        var v = new Volume(R(1));
        var n = new AmountOfSubstance(R(1));
        Assert.AreEqual(default(AmountOfSubstance), ExactSolutionRelations.AmountFromConcentration(default, v, p));
        Assert.AreEqual(default(AmountConcentration), ExactSolutionRelations.ConcentrationFromAmount(default, v, p));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.AmountFromConcentration(c, default, p));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.ConcentrationFromAmount(n, default, p));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactSolutionRelations.VolumeFromAmount(default, default, p));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactSolutionRelations.VolumeFromAmount(n, default, p));
        Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.VolumeFromAmount(default, c, p));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.Dilute(c, default, v, p, p, true));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactSolutionRelations.Dilute(c, v, default, p, p, true));
        Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c, v, new Volume(R(1, 2)), p, p, true));
        Console.WriteLine("MATH-RS745-SOLUTION-DOMAIN|positiveVolumes=true|uniqueInverse=true|shrinkingRefused=true|PASS");
    }

    [TestMethod]
    public void CallerDeclarationsAreRequiredAndDilutionRequiresOrdinalIdentityAndConservation()
    {
        var p = Provenance();
        var c = new AmountConcentration(R(2));
        var v = new Volume(R(1));
        var n = new AmountOfSubstance(R(2));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactSolutionRelations.AmountFromConcentration(c, v, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactSolutionRelations.ConcentrationFromAmount(n, v, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactSolutionRelations.VolumeFromAmount(n, c, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactSolutionRelations.Dilute(c, v, v, null!, p, true));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactSolutionRelations.Dilute(c, v, v, p, null!, true));
        Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c, v, v, p, p, false));
        Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c, v, v, p, new ChemicalDataProvenance("fixture.beta", "source", "1"), true));
        Assert.ThrowsExactly<ArgumentException>(() => ExactSolutionRelations.Dilute(c, v, v, p, new ChemicalDataProvenance("Fixture.alpha", "source", "1"), true));
        var final = new ChemicalDataProvenance(p.EntityId, "other-source", "2");
        Assert.AreEqual(c, ExactSolutionRelations.Dilute(c, v, v, p, final, true));
        Console.WriteLine("MATH-RS745-SOLUTION-PROVENANCE|ordinalEntity=true|differentSourcesAllowed=true|conservationRequired=true|PASS");
    }

    [TestMethod]
    public void ExactBudgetChecksOperandsAndIntermediatesIncludingZeroConcentration()
    {
        var p = Provenance();
        var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var oversizedDenominator = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        var oneVolume = new Volume(R(1));
        var oneConcentration = new AmountConcentration(R(1));
        var largeConcentration = new AmountConcentration(large);
        Assert.AreEqual(new AmountOfSubstance(large), ExactSolutionRelations.AmountFromConcentration(largeConcentration, oneVolume, p));
        Assert.AreEqual(largeConcentration, ExactSolutionRelations.ConcentrationFromAmount(new AmountOfSubstance(large), oneVolume, p));
        Assert.AreEqual(new Volume(large), ExactSolutionRelations.VolumeFromAmount(new AmountOfSubstance(large), oneConcentration, p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.AmountFromConcentration(largeConcentration, new Volume(R(2)), p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.AmountFromConcentration(default, new Volume(oversized), p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.ConcentrationFromAmount(default, new Volume(oversizedDenominator), p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.VolumeFromAmount(new AmountOfSubstance(large), new AmountConcentration(R(1, 2)), p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.Dilute(default, oneVolume, new Volume(oversized), p, p, true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.Dilute(new AmountConcentration(oversized), oneVolume, oneVolume, p, p, true));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactSolutionRelations.Dilute(largeConcentration, new Volume(R(2)), new Volume(R(2)), p, p, true));
        Console.WriteLine("MATH-RS745-SOLUTION-BUDGET|bits=4096|operandAndIntermediateRefusals=true|PASS");
    }

    private static ChemicalDataProvenance Provenance() => new("fixture.alpha", "source.synthetic", "1");
    private static ExactRational R(int n, int d = 1) => new(n, d);
    private static string Text(JsonElement row, string key) => row.GetProperty(key).GetString()!;
    private static ExactRational R(JsonElement row, string key) => ExactRational.ParseInvariant(Text(row, key));
    private static ChemicalDataProvenance FixtureProvenance(JsonElement root, JsonElement row)
    {
        var source = root.GetProperty("syntheticProvenance").EnumerateArray().Single(x => Text(x, "id") == Text(row, "provenance"));
        return new ChemicalDataProvenance(Text(source, "entityId"), Text(source, "sourceId"), Text(source, "sourceVersion"));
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
        throw new InvalidOperationException("The pinned chemical reference fixture is required.");
    }
}
