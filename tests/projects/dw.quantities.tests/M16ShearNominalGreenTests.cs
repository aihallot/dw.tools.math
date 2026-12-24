using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ShearNominalGreenTests
{
    [TestMethod]
    public void ThreeNominalTypesPreserveExactMagnitudeDimensionAndBridges()
    {
        var value = new ExactRational(7, 3);
        var q0 = new Quantity(value, new DimensionVector(-1, 1, -1, 0, 0, 0, 0, 0));
        Assert.AreEqual(new DynamicViscosity(value), DynamicViscosity.FromQuantity(q0, "dynamic-viscosity", "literal"));
        Assert.AreEqual(q0, new DynamicViscosity(value).ToQuantity());
        var q1 = new Quantity(value, new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0));
        Assert.AreEqual(new ShearRate(value), ShearRate.FromQuantity(q1, "shear-rate", "literal"));
        Assert.AreEqual(q1, new ShearRate(value).ToQuantity());
        var q2 = new Quantity(value, new DimensionVector(-1, 1, -2, 0, 0, 0, 0, 0));
        Assert.AreEqual(new ShearStress(value), ShearStress.FromQuantity(q2, "shear-stress", "literal"));
        Assert.AreEqual(q2, new ShearStress(value).ToQuantity());
        Console.WriteLine("MATH-RS694-SHEAR-NOMINAL|types=3|exactRoundTrips=3|PASS");
    }

    [TestMethod]
    public void AllThreeMagnitudesRefuseNegativeValuesAndRetainTypedZero()
    {
        var negative = new ExactRational(-1, 2);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new DynamicViscosity(negative));
        Assert.AreEqual(new DynamicViscosity(ExactRational.Zero), default(DynamicViscosity));
        Assert.AreEqual(ExactRational.Zero, default(DynamicViscosity).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ShearRate(negative));
        Assert.AreEqual(new ShearRate(ExactRational.Zero), default(ShearRate));
        Assert.AreEqual(ExactRational.Zero, default(ShearRate).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ShearStress(negative));
        Assert.AreEqual(new ShearStress(ExactRational.Zero), default(ShearStress));
        Assert.AreEqual(ExactRational.Zero, default(ShearStress).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => DynamicViscosity.FromQuantity(
            new Quantity(negative, new DimensionVector(-1, 1, -1, 0, 0, 0, 0, 0)), "dynamic-viscosity", "literal"));
    }

    [TestMethod]
    public void BridgesRejectEqualDimensionContrastKindsAndInvalidProvenance()
    {
        var one = ExactRational.One;
        var stress = new ShearStress(one).ToQuantity();
        var pressure = new Pressure(one).ToQuantity();
        var rate = new ShearRate(one).ToQuantity();
        var frequency = new Frequency(one).ToQuantity();
        var viscosity = new DynamicViscosity(one).ToQuantity();
        Assert.AreEqual(stress, pressure);
        Assert.AreEqual(rate, frequency);
        Assert.ThrowsExactly<ArgumentException>(() => ShearStress.FromQuantity(pressure, "pressure", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Pressure.FromQuantity(stress, "shear-stress", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ShearRate.FromQuantity(frequency, "frequency", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(rate, "shear-rate", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => DynamicViscosity.FromQuantity(viscosity, "kinematic-viscosity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => DynamicViscosity.FromQuantity(
            new Quantity(one, new DimensionVector(2, 0, -1, 0, 0, 0, 0, 0)), "dynamic-viscosity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ShearStress.FromQuantity(stress, "shear-stress", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => ShearRate.FromQuantity(rate, null!, "literal"));
        Console.WriteLine("MATH-RS694-SHEAR-KINDS|stressNotPressure=true|rateNotFrequency=true|dynamicNotKinematic=true|PASS");
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(DynamicViscosity), typeof(ShearRate), typeof(ShearStress)];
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
        Console.WriteLine("MATH-RS694-SHEAR-NOMINAL-SHAPES|types=3|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
