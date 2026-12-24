using System.Numerics;
using System.Text.Json;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M16ExactFaradayGreenTests
{
    private const string OraclePath = "docs/planning/evidence/m16-electrochemistry-reference-oracles-rs771.json";
    private static readonly ChemicalDataProvenance Provenance = new("synthetic.faraday", "rs773.synthetic", "1");
    private static readonly ElectronStoichiometry OneElectron = new(BigInteger.One);

    [TestMethod]
    public void ReplaySixIndependentExactMagnitudeAndInverseRows()
    {
        using var oracle = ReadFixture();
        var rows = oracle.RootElement.GetProperty("faradayRows").EnumerateArray().ToArray();
        Assert.AreEqual(6, rows.Length);
        foreach (var row in rows)
        {
            var id = Text(row, "id");
            var amount = new AmountOfSubstance(ExactRational.ParseInvariant(Text(row, "amountMoles")));
            var expected = new ElectricCharge(ExactRational.ParseInvariant(Text(row, "chargeCoulombs")));
            var count = new ElectronStoichiometry(row.GetProperty("electronCount").GetInt32());
            var provenance = new ChemicalDataProvenance(Text(row, "entityId"), Text(row, "sourceId"), Text(row, "sourceVersion"));
            var actual = ExactFaradayRelations.ChargeMagnitudeFromAmount(amount, count, provenance);
            var inverse = ExactFaradayRelations.AmountFromChargeMagnitude(expected, count, provenance);
            Assert.AreEqual(expected, actual, id);
            Assert.AreEqual(amount, inverse, id);
            Assert.AreEqual(new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0), actual.ToQuantity().Dimension, id);
            Assert.AreEqual(new DimensionVector(0, 0, 0, 0, 0, 1, 0, 0), inverse.ToQuantity().Dimension, id);
        }
        Console.WriteLine("MATH-RS773-FARADAY|literalRows=6|forward=6|inverse=6|exactDimensions=true|PASS");
    }

    [TestMethod]
    public void IntegerDeclarationAndTypedZeroAreExplicit()
    {
        var count = new ElectronStoichiometry(new BigInteger(3));
        Assert.AreEqual(new BigInteger(3), count.Count);
        Assert.AreEqual(count, new ElectronStoichiometry(new BigInteger(3)));
        Assert.AreEqual(BigInteger.Zero, default(ElectronStoichiometry).Count);
        Assert.AreEqual(default(ElectricCharge), ExactFaradayRelations.ChargeMagnitudeFromAmount(default, count, Provenance));
        Assert.AreEqual(default(AmountOfSubstance), ExactFaradayRelations.AmountFromChargeMagnitude(default, count, Provenance));
    }

    [TestMethod]
    public void RejectNegativeChargeAndNonpositiveCountWithoutDirectionInference()
    {
        var negative = new ExactRational(-1, 1);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = new AmountOfSubstance(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(new ElectricCharge(negative), OneElectron, Provenance));
        foreach (var count in new[] { default(ElectronStoichiometry), new ElectronStoichiometry(BigInteger.MinusOne) })
        {
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(default, count, Provenance));
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, count, Provenance));
        }
    }

    [TestMethod]
    public void RequireCallerProvenanceBeforeNumericAdmission()
    {
        var oversized = new ElectronStoichiometry(BigInteger.One << 4096);
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(default, oversized, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, oversized, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(default, OneElectron, null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, OneElectron, null!));
    }

    [TestMethod]
    public void RejectOversizedOperandsBeforeZeroOrDomainShortcuts()
    {
        var oversized = BigInteger.One << 4096;
        var oversizedCount = new ElectronStoichiometry(oversized);
        var oversizedNegativeCount = new ElectronStoichiometry(-oversized);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(default, oversizedCount, Provenance));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, oversizedCount, Provenance));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(default, oversizedNegativeCount, Provenance));
        var oversizedAmount = new AmountOfSubstance(new ExactRational(BigInteger.One, oversized));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(oversizedAmount, default, Provenance));
        var oversizedSignedCharge = new ElectricCharge(new ExactRational(-oversized, BigInteger.One));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(oversizedSignedCharge, default, Provenance));
    }

    [TestMethod]
    public void RejectCheckedFactorAndIntermediateProductsEvenWhenResultCouldBeZeroOrReduced()
    {
        var edge = BigInteger.One << 4095;
        var factorRefusal = new ElectronStoichiometry(edge);
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(default, factorRefusal, Provenance));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(default, factorRefusal, Provenance));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.ChargeMagnitudeFromAmount(
            new AmountOfSubstance(new ExactRational(edge, BigInteger.One)), OneElectron, Provenance));
        Assert.ThrowsExactly<ArithmeticException>(() => ExactFaradayRelations.AmountFromChargeMagnitude(
            new ElectricCharge(new ExactRational(edge, BigInteger.One)), OneElectron, Provenance));
        Console.WriteLine("MATH-RS773-BUDGET|normalizedBits=4096|factorRefusal=true|intermediateRefusal=true|PASS");
    }

    private static string Text(JsonElement node, string key) => node.GetProperty(key).GetString()!;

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
        throw new InvalidOperationException("The retained RS771 oracle is required.");
    }
}
