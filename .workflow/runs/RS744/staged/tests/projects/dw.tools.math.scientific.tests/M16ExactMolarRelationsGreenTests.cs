using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ExactMolarRelationsGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-chemical-quantities-reference-oracles-rs742.json";

    [TestMethod]
    public void FourFrozenMassAmountRowsExerciseTheActualThreeDirections()
    {
        using var doc = ReadFixture();
        var sources = doc.RootElement.GetProperty("syntheticProvenance").EnumerateArray().ToDictionary(x => Text(x, "id"), StringComparer.Ordinal);
        var rows = doc.RootElement.GetProperty("relations").EnumerateArray().Single(x => Text(x, "id") == "mass-amount").GetProperty("rows").EnumerateArray().ToArray();
        Assert.AreEqual(4, rows.Length);
        int inverseRefusals = 0;
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var source = sources[Text(row, "provenance")];
            var provenance = new ChemicalDataProvenance(Text(source, "entityId"), Text(source, "sourceId"), Text(source, "sourceVersion"));
            var expectedAmount = new AmountOfSubstance(R(row, "left"));
            var expectedMolarMass = new MolarMass(R(row, "right"));
            var expectedMass = new Mass(R(row, "product"));
            var reference = new MolarMassReference(expectedMolarMass, provenance);
            Assert.AreEqual(expectedMass, ExactMolarRelations.MassFromAmount(expectedAmount, reference, provenance.EntityId), id);
            Assert.AreEqual(expectedAmount, ExactMolarRelations.AmountFromMass(expectedMass, reference, provenance.EntityId), id);
            if (expectedAmount.BaseValue == ExactRational.Zero)
            {
                inverseRefusals++;
                Assert.ThrowsExactly<DivideByZeroException>(() => ExactMolarRelations.MolarMassFromMass(expectedMass, expectedAmount, provenance), id);
            }
            else
            {
                var derived = ExactMolarRelations.MolarMassFromMass(expectedMass, expectedAmount, provenance);
                Assert.AreEqual(expectedMolarMass, derived.Value, id);
                Assert.AreEqual(provenance, derived.Provenance, id);
            }
            Assert.AreEqual(provenance, reference.Provenance, id);
        }
        Assert.AreEqual(1, inverseRefusals);
        Console.WriteLine("MATH-RS744-MASS-AMOUNT|rows=4|directions=3|nonuniqueInverse=1|sourceBound=true|PASS");
    }

    [TestMethod]
    public void ProvenanceIsImmutableOrdinalAndVersioned()
    {
        var original = new ChemicalDataProvenance("fixture.alpha", "source.synthetic", "v1");
        Assert.AreEqual("fixture.alpha", original.EntityId);
        Assert.AreEqual("source.synthetic", original.SourceId);
        Assert.AreEqual("v1", original.SourceVersion);
        Assert.AreEqual(new ChemicalDataProvenance("fixture.alpha", "source.synthetic", "v1"), original);
        Assert.AreNotEqual(new ChemicalDataProvenance("fixture.alpha", "source.synthetic", "v2"), original);
        Assert.AreNotEqual(new ChemicalDataProvenance("Fixture.alpha", "source.synthetic", "v1"), original);
        Assert.ThrowsExactly<ArgumentNullException>(() => new ChemicalDataProvenance(null!, "source", "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ChemicalDataProvenance("entity", null!, "1"));
        Assert.ThrowsExactly<ArgumentNullException>(() => new ChemicalDataProvenance("entity", "source", null!));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance(" ", "source", "1"));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("entity", "source data", "1"));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("entity", "source", ""));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("entity", "source", "v/1"));
        Assert.ThrowsExactly<ArgumentException>(() => new ChemicalDataProvenance("entity", new string('s', 129), "1"));
        var boundary = new string('x', 128);
        Assert.AreEqual(boundary, new ChemicalDataProvenance(boundary, boundary, boundary).SourceVersion);
        foreach (var property in typeof(ChemicalDataProvenance).GetProperties())
            Assert.IsFalse(property.CanWrite, property.Name);
        Console.WriteLine("MATH-RS744-CHEMICAL-PROVENANCE|ordinal=true|versioned=true|boundedTokens=true|PASS");
    }

    [TestMethod]
    public void MolarOperationsRequireMatchingCallerEntityAndSourceReference()
    {
        var p = Provenance();
        var reference = new MolarMassReference(new MolarMass(R(7, 250)), p);
        var amount = new AmountOfSubstance(R(5, 7));
        var mass = new Mass(R(1, 50));
        Assert.AreEqual(p, reference.Provenance);
        Assert.AreEqual(new MolarMass(R(7, 250)), reference.Value);
        Assert.ThrowsExactly<ArgumentNullException>(() => new MolarMassReference(new MolarMass(R(1)), null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactMolarRelations.MassFromAmount(amount, null!, p.EntityId));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactMolarRelations.AmountFromMass(mass, null!, p.EntityId));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactMolarRelations.MolarMassFromMass(mass, amount, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactMolarRelations.MassFromAmount(amount, reference, null!));
        Assert.ThrowsExactly<ArgumentException>(() => ExactMolarRelations.MassFromAmount(amount, reference, ""));
        Assert.ThrowsExactly<ArgumentException>(() => ExactMolarRelations.AmountFromMass(mass, reference, "fixture.beta"));
        Assert.ThrowsExactly<ArgumentException>(() => ExactMolarRelations.MassFromAmount(default, reference, "Fixture.alpha"));
        Assert.AreEqual(mass, ExactMolarRelations.MassFromAmount(amount, reference, p.EntityId));
        Assert.AreEqual(amount, ExactMolarRelations.AmountFromMass(mass, reference, p.EntityId));
        Console.WriteLine("MATH-RS744-MOLAR-ENTITY|explicitMatch=true|nullMissingMismatchRefused=true|PASS");
    }

    [TestMethod]
    public void PositiveMaterialParametersAndUniqueInversesHaveDistinctZeroRules()
    {
        var p = Provenance();
        var oneAmount = new AmountOfSubstance(ExactRational.One);
        var oneMass = new Mass(ExactRational.One);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MolarMass(R(-1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MolarMassReference(default, p));
        var reference = new MolarMassReference(new MolarMass(R(3, 50)), p);
        Assert.AreEqual(default(Mass), ExactMolarRelations.MassFromAmount(default, reference, p.EntityId));
        Assert.AreEqual(default(AmountOfSubstance), ExactMolarRelations.AmountFromMass(default, reference, p.EntityId));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactMolarRelations.MolarMassFromMass(default, default, p));
        Assert.ThrowsExactly<DivideByZeroException>(() => ExactMolarRelations.MolarMassFromMass(oneMass, default, p));
        Assert.ThrowsExactly<ArgumentException>(() => ExactMolarRelations.MolarMassFromMass(default, oneAmount, p));
        var derived = ExactMolarRelations.MolarMassFromMass(new Mass(R(3, 50)), oneAmount, p);
        Assert.AreEqual(reference.Value, derived.Value);
        Assert.AreEqual(p, derived.Provenance);
        Console.WriteLine("MATH-RS744-MOLAR-ZERO|typedZero=true|positiveReference=true|nonuniqueRefused=true|PASS");
    }

    [TestMethod]
    public void ExactBudgetChecksOperandsAndIntermediatesWithoutZeroShortcut()
    {
        var p = Provenance();
        var large = new ExactRational(BigInteger.One << 4095, BigInteger.One);
        var oversized = new ExactRational(BigInteger.One << 4096, BigInteger.One);
        var oversizedDenominator = new ExactRational(BigInteger.One, BigInteger.One << 4096);
        var unit = new MolarMassReference(new MolarMass(ExactRational.One), p);
        var largeReference = new MolarMassReference(new MolarMass(large), p);
        var one = new AmountOfSubstance(ExactRational.One);
        Assert.AreEqual(new Mass(large), ExactMolarRelations.MassFromAmount(one, largeReference, p.EntityId));
        Assert.AreEqual(new AmountOfSubstance(large), ExactMolarRelations.AmountFromMass(new Mass(large), unit, p.EntityId));
        Assert.AreEqual(new MolarMass(large), ExactMolarRelations.MolarMassFromMass(new Mass(large), one, p).Value);
        Assert.ThrowsExactly<ArithmeticException>(() => new MolarMassReference(new MolarMass(oversized), p));
        Assert.ThrowsExactly<ArithmeticException>(() => new MolarMassReference(new MolarMass(oversizedDenominator), p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactMolarRelations.MassFromAmount(new AmountOfSubstance(R(2)), largeReference, p.EntityId));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactMolarRelations.MassFromAmount(new AmountOfSubstance(oversized), unit, p.EntityId));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactMolarRelations.AmountFromMass(new Mass(oversized), unit, p.EntityId));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactMolarRelations.MolarMassFromMass(default, new AmountOfSubstance(oversized), p));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactMolarRelations.MolarMassFromMass(new Mass(large), new AmountOfSubstance(R(1, 2)), p));
        Console.WriteLine("MATH-RS744-MOLAR-BUDGET|bits=4096|operandAndIntermediateRefusals=true|PASS");
    }

    private static ChemicalDataProvenance Provenance() => new("fixture.alpha", "source.synthetic", "1");
    private static ExactRational R(int n, int d = 1) => new(n, d);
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
