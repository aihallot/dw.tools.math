using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ElectricalStorageNominalGreenTests
{
    [TestMethod]
    public void FiveNominalTypesPreserveExactDimensionsAndExplicitBridges()
    {
        var value = new ExactRational(7, 3);
        var expected0 = new Quantity(value, new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0));
        Assert.AreEqual(expected0, new ElectricCharge(value).ToQuantity());
        Assert.AreEqual(new ElectricCharge(value), ElectricCharge.FromQuantity(expected0, "electric-charge", "literal"));
        var expected1 = new Quantity(value, new DimensionVector(-2, -1, 4, 2, 0, 0, 0, 0));
        Assert.AreEqual(expected1, new Capacitance(value).ToQuantity());
        Assert.AreEqual(new Capacitance(value), Capacitance.FromQuantity(expected1, "capacitance", "literal"));
        var expected2 = new Quantity(value, new DimensionVector(2, 1, -2, -2, 0, 0, 0, 0));
        Assert.AreEqual(expected2, new Inductance(value).ToQuantity());
        Assert.AreEqual(new Inductance(value), Inductance.FromQuantity(expected2, "inductance", "literal"));
        var expected3 = new Quantity(value, new DimensionVector(2, 1, -2, -1, 0, 0, 0, 0));
        Assert.AreEqual(expected3, new FluxLinkage(value).ToQuantity());
        Assert.AreEqual(new FluxLinkage(value), FluxLinkage.FromQuantity(expected3, "flux-linkage", "literal"));
        var expected4 = new Quantity(value, new DimensionVector(0, 0, -1, 1, 0, 0, 0, 0));
        Assert.AreEqual(expected4, new ElectricCurrentRate(value).ToQuantity());
        Assert.AreEqual(new ElectricCurrentRate(value), ElectricCurrentRate.FromQuantity(expected4, "electric-current-rate", "literal"));
    }

    [TestMethod]
    public void ThreeSignedAndTwoNonnegativeKindsPreserveTypedDefaultZero()
    {
        var negative = new ExactRational(-7, 3);
        Assert.AreEqual(negative, new ElectricCharge(negative).BaseValue);
        Assert.AreEqual(new ElectricCharge(negative), ElectricCharge.FromQuantity(new Quantity(negative, new DimensionVector(0, 0, 1, 1, 0, 0, 0, 0)), "electric-charge", "literal"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Capacitance(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Capacitance.FromQuantity(new Quantity(negative, new DimensionVector(-2, -1, 4, 2, 0, 0, 0, 0)), "capacitance", "literal"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Inductance(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Inductance.FromQuantity(new Quantity(negative, new DimensionVector(2, 1, -2, -2, 0, 0, 0, 0)), "inductance", "literal"));
        Assert.AreEqual(negative, new FluxLinkage(negative).BaseValue);
        Assert.AreEqual(new FluxLinkage(negative), FluxLinkage.FromQuantity(new Quantity(negative, new DimensionVector(2, 1, -2, -1, 0, 0, 0, 0)), "flux-linkage", "literal"));
        Assert.AreEqual(negative, new ElectricCurrentRate(negative).BaseValue);
        Assert.AreEqual(new ElectricCurrentRate(negative), ElectricCurrentRate.FromQuantity(new Quantity(negative, new DimensionVector(0, 0, -1, 1, 0, 0, 0, 0)), "electric-current-rate", "literal"));
        Assert.AreEqual(new ElectricCharge(ExactRational.Zero), default(ElectricCharge));
        Assert.AreEqual(ExactRational.Zero, default(ElectricCharge).BaseValue);
        Assert.AreEqual(new Capacitance(ExactRational.Zero), default(Capacitance));
        Assert.AreEqual(ExactRational.Zero, default(Capacitance).BaseValue);
        Assert.AreEqual(new Inductance(ExactRational.Zero), default(Inductance));
        Assert.AreEqual(ExactRational.Zero, default(Inductance).BaseValue);
        Assert.AreEqual(new FluxLinkage(ExactRational.Zero), default(FluxLinkage));
        Assert.AreEqual(ExactRational.Zero, default(FluxLinkage).BaseValue);
        Assert.AreEqual(new ElectricCurrentRate(ExactRational.Zero), default(ElectricCurrentRate));
        Assert.AreEqual(ExactRational.Zero, default(ElectricCurrentRate).BaseValue);
    }

    [TestMethod]
    public void KindDimensionAndProvenanceAreNotInferred()
    {
        var value = ExactRational.One;
        var linkage = new FluxLinkage(value).ToQuantity();
        var charge = new ElectricCharge(value).ToQuantity();
        var capacitance = new Capacitance(value).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => FluxLinkage.FromQuantity(linkage, "magnetic-flux", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricCharge.FromQuantity(charge, "charge", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Capacitance.FromQuantity(capacitance, "Capacitance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Inductance.FromQuantity(capacitance, "inductance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricCurrentRate.FromQuantity(new ElectricCurrent(value).ToQuantity(), "electric-current-rate", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => FluxLinkage.FromQuantity(linkage, "flux-linkage", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => ElectricCharge.FromQuantity(charge, "electric-charge", null!));
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(ElectricCharge), typeof(Capacitance), typeof(Inductance), typeof(FluxLinkage), typeof(ElectricCurrentRate)];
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
        Console.WriteLine("MATH-RS705-STORAGE-NOMINAL-SHAPES|types=5|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
