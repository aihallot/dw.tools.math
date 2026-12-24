using System.Reflection;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16MolarNominalGreenTests
{
    [TestMethod]
    public void MolarKindsHaveLiteralDimensionsAndExplicitBridges()
    {
        var amount = new AmountOfSubstance(R(5, 7));
        var molarMass = new MolarMass(R(7, 250));
        var expectedAmount = new Quantity(R(5, 7), new DimensionVector(0, 0, 0, 0, 0, 1, 0, 0));
        var expectedMolarMass = new Quantity(R(7, 250), new DimensionVector(0, 1, 0, 0, 0, -1, 0, 0));
        Assert.AreEqual(expectedAmount, amount.ToQuantity());
        Assert.AreEqual(expectedMolarMass, molarMass.ToQuantity());
        Assert.AreEqual(amount, AmountOfSubstance.FromQuantity(expectedAmount, "amount-of-substance", "rs744.synthetic"));
        Assert.AreEqual(molarMass, MolarMass.FromQuantity(expectedMolarMass, "molar-mass", "rs744.synthetic"));
        Assert.AreNotEqual(expectedAmount.Dimension, expectedMolarMass.Dimension);
        Console.WriteLine("MATH-RS744-MOLAR-KINDS|kinds=2|explicitBridges=true|PASS");
    }

    [TestMethod]
    public void NonnegativeRepresentationsPreserveTypedDefaultAndRejectNegatives()
    {
        Assert.AreEqual(new AmountOfSubstance(ExactRational.Zero), default(AmountOfSubstance));
        Assert.AreEqual(new MolarMass(ExactRational.Zero), default(MolarMass));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AmountOfSubstance(R(-1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MolarMass(R(-1)));
        Assert.AreEqual(R(2, 3), new AmountOfSubstance(R(2, 3)).BaseValue);
        Assert.AreEqual(R(3, 50), new MolarMass(R(3, 50)).BaseValue);
    }

    [TestMethod]
    public void DynamicBridgeRequiresDimensionOrdinalKindAndCallerProvenance()
    {
        var amount = new AmountOfSubstance(R(1)).ToQuantity();
        var molarMass = new MolarMass(R(1, 20)).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => AmountOfSubstance.FromQuantity(molarMass, "amount-of-substance", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => MolarMass.FromQuantity(amount, "molar-mass", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AmountOfSubstance.FromQuantity(amount, "unknown", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => MolarMass.FromQuantity(molarMass, "Molar-Mass", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => AmountOfSubstance.FromQuantity(amount, "amount-of-substance", " "));
        Assert.ThrowsExactly<ArgumentException>(() => MolarMass.FromQuantity(molarMass, "molar-mass", ""));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AmountOfSubstance.FromQuantity(new Quantity(R(-1), amount.Dimension), "amount-of-substance", "fixture"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => MolarMass.FromQuantity(new Quantity(R(-1), molarMass.Dimension), "molar-mass", "fixture"));
        Console.WriteLine("MATH-RS744-MOLAR-BRIDGE-REFUSALS|dimensionKindProvenanceDomain=true|PASS");
    }

    [TestMethod]
    public void CompiledMolarNominalsPreserveTheSelectedRecordShape()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var type in new[] { typeof(AmountOfSubstance), typeof(MolarMass) })
        {
            Assert.IsTrue(type.IsPublic && type.IsValueType && !type.IsGenericType, type.Name);
            Assert.AreEqual(1, type.GetConstructors(flags).Length, type.Name);
            Assert.IsNotNull(type.GetConstructor([typeof(ExactRational)]), type.Name);
            var property = type.GetProperty("BaseValue", flags);
            Assert.IsNotNull(property, type.Name);
            Assert.AreEqual(typeof(ExactRational), property.PropertyType, type.Name);
            Assert.IsFalse(property.CanWrite, type.Name);
            Assert.AreEqual(1, type.GetProperties(flags).Length, type.Name);
            Assert.AreEqual(9, type.GetMethods(flags).Length, type.Name);
            Assert.AreEqual(0, type.GetFields(flags).Length, type.Name);
            Assert.IsFalse(type.GetMethods(flags).Any(m => m.Name is "op_Implicit" or "op_Explicit"), type.Name);
        }
        Console.WriteLine("MATH-RS744-MOLAR-NOMINAL-SHAPES|records=2|implicitConversions=false|PASS");
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
}
