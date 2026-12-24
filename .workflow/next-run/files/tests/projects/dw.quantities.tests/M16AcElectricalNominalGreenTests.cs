using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16AcElectricalNominalGreenTests
{
    [TestMethod]
    public void ScalarNominalsHaveExactDimensionsAndExplicitBridges()
    {
        var value = new ExactRational(7, 3);
        var expectedFrequency = new Quantity(value, new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0));
        var expectedReactance = new Quantity(value, new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0));
        Assert.AreEqual(expectedFrequency, new AngularFrequency(value).ToQuantity());
        Assert.AreEqual(expectedReactance, new Reactance(value).ToQuantity());
        Assert.AreEqual(new AngularFrequency(value), AngularFrequency.FromQuantity(expectedFrequency, "angular-frequency", "literal"));
        Assert.AreEqual(new Reactance(value), Reactance.FromQuantity(expectedReactance, "reactance", "literal"));
    }

    [TestMethod]
    public void AngularFrequencyIsNonnegativeReactanceSignedAndZeroRepresentable()
    {
        var negative = new ExactRational(-7, 3);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AngularFrequency(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AngularFrequency.FromQuantity(
            new Quantity(negative, new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0)), "angular-frequency", "literal"));
        Assert.AreEqual(negative, new Reactance(negative).BaseValue);
        Assert.AreEqual(new Reactance(negative), Reactance.FromQuantity(
            new Quantity(negative, new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0)), "reactance", "literal"));
        Assert.AreEqual(new AngularFrequency(ExactRational.Zero), default(AngularFrequency));
        Assert.AreEqual(new Reactance(ExactRational.Zero), default(Reactance));
    }

    [TestMethod]
    public void EqualDimensionsDoNotAuthorizeFrequencyOrResistanceKindConversions()
    {
        var value = ExactRational.One;
        var angular = new AngularFrequency(value).ToQuantity();
        var ordinary = new Frequency(value).ToQuantity();
        var reactance = new Reactance(value).ToQuantity();
        var resistance = new Resistance(value).ToQuantity();
        var expectedFrequency = new Quantity(value, new DimensionVector(0, 0, -1, 0, 0, 0, 0, 0));
        var expectedOhms = new Quantity(value, new DimensionVector(2, 1, -3, -2, 0, 0, 0, 0));
        Assert.AreEqual(expectedFrequency, angular);
        Assert.AreEqual(expectedFrequency, ordinary);
        Assert.AreEqual(expectedOhms, reactance);
        Assert.AreEqual(expectedOhms, resistance);
        Assert.ThrowsExactly<ArgumentException>(() => AngularFrequency.FromQuantity(ordinary, "frequency", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Frequency.FromQuantity(angular, "angular-frequency", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Reactance.FromQuantity(resistance, "resistance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Resistance.FromQuantity(reactance, "reactance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Reactance.FromQuantity(reactance, "impedance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AngularFrequency.FromQuantity(reactance, "angular-frequency", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AngularFrequency.FromQuantity(angular, "angular-frequency", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => Reactance.FromQuantity(reactance, "reactance", null!));
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(AngularFrequency), typeof(Reactance)];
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
        Console.WriteLine("MATH-RS707-AC-NOMINAL-SHAPES|types=2|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }

    [TestMethod]
    public void ImpedanceIsAnExactReadonlyPairWithoutScalarBridgeOrCoercion()
    {
        var expectedReal = new Resistance(new ExactRational(3, 1));
        var expectedImaginary = new Reactance(new ExactRational(-4, 1));
        var pair = new Impedance(expectedReal, expectedImaginary);
        Assert.AreEqual(expectedReal, pair.Real);
        Assert.AreEqual(expectedImaginary, pair.Imaginary);
        Assert.AreEqual(new Impedance(expectedReal, expectedImaginary), pair);
        Assert.AreNotEqual(new Impedance(expectedReal, new Reactance(new ExactRational(4, 1))), pair);
        Assert.AreEqual(new Impedance(default, default), default(Impedance));
        Assert.AreEqual(default(Resistance), default(Impedance).Real);
        Assert.AreEqual(default(Reactance), default(Impedance).Imaginary);

        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var type = typeof(Impedance);
        Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed && !type.IsGenericType);
        Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false));
        Assert.AreEqual(1, type.GetConstructors(flags).Length);
        Assert.IsNotNull(type.GetConstructor(new[] { typeof(Resistance), typeof(Reactance) }));
        Assert.AreEqual(2, type.GetProperties(flags).Length);
        var real = type.GetProperty("Real", flags);
        var imaginary = type.GetProperty("Imaginary", flags);
        Assert.IsNotNull(real);
        Assert.IsNotNull(imaginary);
        Assert.AreEqual(typeof(Resistance), real.PropertyType);
        Assert.AreEqual(typeof(Reactance), imaginary.PropertyType);
        Assert.IsNull(real.SetMethod);
        Assert.IsNull(imaginary.SetMethod);
        Assert.IsNull(type.GetProperty("BaseValue", flags));
        Assert.IsNull(type.GetMethod("ToQuantity", flags));
        Assert.IsNull(type.GetMethod("FromQuantity", flags));
        Assert.AreEqual(0, type.GetFields(flags).Length);
        var methods = type.GetMethods(flags);
        Assert.AreEqual(8, methods.Length);
        Assert.IsFalse(methods.Any(m => m.Name.StartsWith("op_", StringComparison.Ordinal) &&
            m.Name is not ("op_Equality" or "op_Inequality")));
        Console.WriteLine("MATH-RS707-IMPEDANCE-PAIR|readonly=true|scalarBridge=false|signedImaginary=true|PASS");
    }
}
