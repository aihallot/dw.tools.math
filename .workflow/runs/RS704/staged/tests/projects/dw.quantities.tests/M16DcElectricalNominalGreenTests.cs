using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16DcElectricalNominalGreenTests
{
    [TestMethod]
    public void BothPowerKindsHaveExactWattDimensionsAndExplicitBridges()
    {
        var value = new ExactRational(7, 3);
        var expected = new Quantity(value, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0));
        Assert.AreEqual(expected, new ElectricalPower(value).ToQuantity());
        Assert.AreEqual(expected, new DissipatedPower(value).ToQuantity());
        Assert.AreEqual(new ElectricalPower(value), ElectricalPower.FromQuantity(expected, "electrical-power", "literal"));
        Assert.AreEqual(new DissipatedPower(value), DissipatedPower.FromQuantity(expected, "dissipated-power", "literal"));
    }

    [TestMethod]
    public void SignedPowerAdmitsNegativeValuesAndDissipationRefusesThem()
    {
        var negative = new ExactRational(-7, 3);
        var expected = new Quantity(negative, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0));
        Assert.AreEqual(negative, new ElectricalPower(negative).BaseValue);
        Assert.AreEqual(new ElectricalPower(negative), ElectricalPower.FromQuantity(expected, "electrical-power", "literal"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new DissipatedPower(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DissipatedPower.FromQuantity(expected, "dissipated-power", "literal"));
        Assert.AreEqual(new ElectricalPower(ExactRational.Zero), default(ElectricalPower));
        Assert.AreEqual(new DissipatedPower(ExactRational.Zero), default(DissipatedPower));
        Assert.AreEqual(ExactRational.Zero, default(ElectricalPower).BaseValue);
        Assert.AreEqual(ExactRational.Zero, default(DissipatedPower).BaseValue);
    }

    [TestMethod]
    public void EqualDimensionsDoNotAuthorizeCrossKindOrInvalidProvenance()
    {
        var value = ExactRational.One;
        var signed = new ElectricalPower(value).ToQuantity();
        var dissipated = new DissipatedPower(value).ToQuantity();
        Assert.AreEqual(new Quantity(value, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0)), signed);
        Assert.AreEqual(new Quantity(value, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0)), dissipated);
        Assert.ThrowsExactly<ArgumentException>(() => ElectricalPower.FromQuantity(dissipated, "dissipated-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => DissipatedPower.FromQuantity(signed, "electrical-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricalPower.FromQuantity(signed, "power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => DissipatedPower.FromQuantity(dissipated, "Dissipated-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricalPower.FromQuantity(signed, "electrical-power", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => DissipatedPower.FromQuantity(dissipated, "dissipated-power", null!));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricalPower.FromQuantity(new Energy(value).ToQuantity(), "electrical-power", "literal"));
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(ElectricalPower), typeof(DissipatedPower)];
        foreach (var type in types)
        {
            Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed && !type.IsGenericType, type.Name);
            Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false), type.Name);
            Assert.AreEqual(1, type.GetConstructors(flags).Length, type.Name);
            Assert.IsNotNull(type.GetConstructor(new[] { typeof(ExactRational) }), type.Name);
            Assert.AreEqual(1, type.GetProperties(flags).Length, type.Name);
            var property = type.GetProperty("BaseValue", flags);
            Assert.IsNotNull(property, type.Name);
            Assert.AreEqual(typeof(ExactRational), property.PropertyType, type.Name);
            Assert.IsNull(property.SetMethod, type.Name);
            var methods = type.GetMethods(flags);
            Assert.AreEqual(9, methods.Length, type.Name);
            Assert.IsFalse(methods.Any(m => m.Name.StartsWith("op_", StringComparison.Ordinal) &&
                m.Name is not ("op_Equality" or "op_Inequality")), type.Name);
            Assert.AreEqual(0, type.GetFields(flags).Length, type.Name);
            var to = type.GetMethod("ToQuantity", flags);
            var from = type.GetMethod("FromQuantity", flags);
            Assert.IsNotNull(to, type.Name);
            Assert.IsNotNull(from, type.Name);
            Assert.AreEqual(typeof(Quantity), to.ReturnType);
            Assert.IsFalse(to.IsStatic);
            Assert.AreEqual(0, to.GetParameters().Length);
            Assert.AreEqual(type, from.ReturnType);
            Assert.IsTrue(from.IsStatic);
            CollectionAssert.AreEqual(new[] { typeof(Quantity), typeof(string), typeof(string) },
                from.GetParameters().Select(x => x.ParameterType).ToArray());
        }
        Console.WriteLine("MATH-RS704-DC-NOMINAL-SHAPES|types=2|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
