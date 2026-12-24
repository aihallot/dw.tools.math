using System.Reflection;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16SolutionNominalGreenTests
{
    [TestMethod]
    public void ConcentrationHasLiteralDimensionAndExplicitNominalBridge()
    {
        var value = new AmountConcentration(R(2, 3));
        var quantity = new Quantity(R(2, 3), new DimensionVector(-3, 0, 0, 0, 0, 1, 0, 0));
        Assert.AreEqual(quantity, value.ToQuantity());
        Assert.AreEqual(value, AmountConcentration.FromQuantity(quantity, "amount-concentration", "rs745.synthetic"));
        Assert.AreNotEqual(new AmountOfSubstance(R(2, 3)).ToQuantity().Dimension, quantity.Dimension);
        Console.WriteLine("MATH-RS745-CONCENTRATION-KIND|dimension=mol-per-m3|explicitBridge=true|PASS");
    }

    [TestMethod]
    public void NonnegativeDomainAndBridgeRefusalsAreExplicit()
    {
        Assert.AreEqual(new AmountConcentration(ExactRational.Zero), default(AmountConcentration));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AmountConcentration(R(-1)));
        var quantity = new AmountConcentration(R(1)).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => AmountConcentration.FromQuantity(new AmountOfSubstance(R(1)).ToQuantity(), "amount-concentration", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AmountConcentration.FromQuantity(quantity, "Amount-Concentration", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AmountConcentration.FromQuantity(quantity, "mass-concentration", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AmountConcentration.FromQuantity(quantity, "amount-concentration", ""));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AmountConcentration.FromQuantity(new Quantity(R(-1), quantity.Dimension), "amount-concentration", "fixture"));
    }

    [TestMethod]
    public void CompiledConcentrationPreservesTheNominalRecordShape()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var type = typeof(AmountConcentration);
        Assert.IsTrue(type.IsPublic && type.IsValueType && !type.IsGenericType);
        Assert.AreEqual(1, type.GetConstructors(flags).Length);
        Assert.IsNotNull(type.GetConstructor([typeof(ExactRational)]));
        var property = type.GetProperty("BaseValue", flags);
        Assert.IsNotNull(property);
        Assert.AreEqual(typeof(ExactRational), property.PropertyType);
        Assert.IsFalse(property.CanWrite);
        Assert.AreEqual(1, type.GetProperties(flags).Length);
        Assert.AreEqual(9, type.GetMethods(flags).Length);
        Assert.AreEqual(0, type.GetFields(flags).Length);
        Assert.IsFalse(type.GetMethods(flags).Any(m => m.Name is "op_Implicit" or "op_Explicit"));
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
}
