using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ParticleNominalGreenTests
{
    [TestMethod]
    public void ThreeNominalTypesPreserveExactMagnitudeDimensionAndBridges()
    {
        var positive = new ExactRational(7, 3);
        var negative = new ExactRational(-7, 3);
        var mass = new Quantity(positive, new DimensionVector(0, 1, 0, 0, 0, 0, 0, 0));
        var force = new Quantity(negative, new DimensionVector(1, 1, -2, 0, 0, 0, 0, 0));
        var momentum = new Quantity(negative, new DimensionVector(1, 1, -1, 0, 0, 0, 0, 0));
        Assert.AreEqual(new Mass(positive), Mass.FromQuantity(mass, "mass", "literal"));
        Assert.AreEqual(mass, new Mass(positive).ToQuantity());
        Assert.AreEqual(new Force(negative), Force.FromQuantity(force, "force", "literal"));
        Assert.AreEqual(force, new Force(negative).ToQuantity());
        Assert.AreEqual(new Momentum(negative), Momentum.FromQuantity(momentum, "momentum", "literal"));
        Assert.AreEqual(momentum, new Momentum(negative).ToQuantity());
        Console.WriteLine("MATH-RS692-PARTICLE-NOMINAL|types=3|exactRoundTrips=3|PASS");
    }

    [TestMethod]
    public void NonnegativeMassAndSignedComponentsHaveTypedZeroDefaults()
    {
        var negative = new ExactRational(-1, 2);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Mass(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() =>
            Mass.FromQuantity(new Quantity(negative, new DimensionVector(0, 1, 0, 0, 0, 0, 0, 0)), "mass", "literal"));
        Assert.AreEqual(negative, new Force(negative).BaseValue);
        Assert.AreEqual(negative, new Momentum(negative).BaseValue);
        Assert.AreEqual(new Mass(ExactRational.Zero), default(Mass));
        Assert.AreEqual(new Force(ExactRational.Zero), default(Force));
        Assert.AreEqual(new Momentum(ExactRational.Zero), default(Momentum));
        Assert.AreEqual(ExactRational.Zero, default(Mass).BaseValue);
        Assert.AreEqual(ExactRational.Zero, default(Force).BaseValue);
        Assert.AreEqual(ExactRational.Zero, default(Momentum).BaseValue);
    }

    [TestMethod]
    public void BridgesRejectWrongDimensionKindAndProvenance()
    {
        var mass = new Mass(ExactRational.One).ToQuantity();
        var force = new Force(ExactRational.One).ToQuantity();
        var momentum = new Momentum(ExactRational.One).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => Force.FromQuantity(mass, "force", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Momentum.FromQuantity(force, "momentum", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Mass.FromQuantity(mass, "Mass", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Force.FromQuantity(force, "momentum", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Momentum.FromQuantity(momentum, "momentum", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => Mass.FromQuantity(mass, null!, "literal"));
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(Mass), typeof(Force), typeof(Momentum)];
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
        Console.WriteLine("MATH-RS692-PARTICLE-NOMINAL-SHAPES|types=3|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
