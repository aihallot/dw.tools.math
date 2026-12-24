using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ElectromagneticNominalGreenTests
{
    [TestMethod]
    public void FourNominalTypesPreserveExactDimensionsAndExplicitBridges()
    {
        var value = new ExactRational(7, 3);
        var expected0 = new Quantity(value, new DimensionVector(1, 1, -3, -1, 0, 0, 0, 0));
        Assert.AreEqual(expected0, new ElectricFieldStrength(value).ToQuantity());
        Assert.AreEqual(new ElectricFieldStrength(value), ElectricFieldStrength.FromQuantity(expected0, "electric-field-strength", "literal"));
        var expected1 = new Quantity(value, new DimensionVector(3, 1, -3, -1, 0, 0, 0, 0));
        Assert.AreEqual(expected1, new ElectricFlux(value).ToQuantity());
        Assert.AreEqual(new ElectricFlux(value), ElectricFlux.FromQuantity(expected1, "electric-flux", "literal"));
        var expected2 = new Quantity(value, new DimensionVector(0, 1, -2, -1, 0, 0, 0, 0));
        Assert.AreEqual(expected2, new MagneticFluxDensity(value).ToQuantity());
        Assert.AreEqual(new MagneticFluxDensity(value), MagneticFluxDensity.FromQuantity(expected2, "magnetic-flux-density", "literal"));
        var expected3 = new Quantity(value, new DimensionVector(2, 1, -2, -1, 0, 0, 0, 0));
        Assert.AreEqual(expected3, new MagneticFlux(value).ToQuantity());
        Assert.AreEqual(new MagneticFlux(value), MagneticFlux.FromQuantity(expected3, "magnetic-flux", "literal"));
    }

    [TestMethod]
    public void FourSignedKindsPreserveNegativeValuesAndTypedDefaultZero()
    {
        var negative = new ExactRational(-7, 3);
        Assert.AreEqual(negative, new ElectricFieldStrength(negative).BaseValue);
        Assert.AreEqual(new ElectricFieldStrength(negative), ElectricFieldStrength.FromQuantity(new Quantity(negative, new DimensionVector(1, 1, -3, -1, 0, 0, 0, 0)), "electric-field-strength", "literal"));
        Assert.AreEqual(new ElectricFieldStrength(ExactRational.Zero), default(ElectricFieldStrength));
        Assert.AreEqual(ExactRational.Zero, default(ElectricFieldStrength).BaseValue);
        Assert.AreEqual(negative, new ElectricFlux(negative).BaseValue);
        Assert.AreEqual(new ElectricFlux(negative), ElectricFlux.FromQuantity(new Quantity(negative, new DimensionVector(3, 1, -3, -1, 0, 0, 0, 0)), "electric-flux", "literal"));
        Assert.AreEqual(new ElectricFlux(ExactRational.Zero), default(ElectricFlux));
        Assert.AreEqual(ExactRational.Zero, default(ElectricFlux).BaseValue);
        Assert.AreEqual(negative, new MagneticFluxDensity(negative).BaseValue);
        Assert.AreEqual(new MagneticFluxDensity(negative), MagneticFluxDensity.FromQuantity(new Quantity(negative, new DimensionVector(0, 1, -2, -1, 0, 0, 0, 0)), "magnetic-flux-density", "literal"));
        Assert.AreEqual(new MagneticFluxDensity(ExactRational.Zero), default(MagneticFluxDensity));
        Assert.AreEqual(ExactRational.Zero, default(MagneticFluxDensity).BaseValue);
        Assert.AreEqual(negative, new MagneticFlux(negative).BaseValue);
        Assert.AreEqual(new MagneticFlux(negative), MagneticFlux.FromQuantity(new Quantity(negative, new DimensionVector(2, 1, -2, -1, 0, 0, 0, 0)), "magnetic-flux", "literal"));
        Assert.AreEqual(new MagneticFlux(ExactRational.Zero), default(MagneticFlux));
        Assert.AreEqual(ExactRational.Zero, default(MagneticFlux).BaseValue);
    }

    [TestMethod]
    public void EqualDimensionsDoNotAuthorizeSingleSurfaceFluxAsLinkedFlux()
    {
        var value = ExactRational.One;
        var flux = new MagneticFlux(value).ToQuantity();
        var linkage = new FluxLinkage(value).ToQuantity();
        var electricFlux = new ElectricFlux(value).ToQuantity();
        var field = new ElectricFieldStrength(value).ToQuantity();
        var expected = new Quantity(value, new DimensionVector(2, 1, -2, -1, 0, 0, 0, 0));
        Assert.AreEqual(expected, flux);
        Assert.AreEqual(expected, linkage);
        Assert.ThrowsExactly<ArgumentException>(() => FluxLinkage.FromQuantity(flux, "magnetic-flux", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => MagneticFlux.FromQuantity(linkage, "flux-linkage", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricFlux.FromQuantity(electricFlux, "electric-displacement-flux", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => MagneticFluxDensity.FromQuantity(field, "magnetic-flux-density", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricFieldStrength.FromQuantity(field, "Electric-field-strength", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => MagneticFlux.FromQuantity(flux, "magnetic-flux", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => ElectricFlux.FromQuantity(electricFlux, "electric-flux", null!));
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(ElectricFieldStrength), typeof(ElectricFlux), typeof(MagneticFluxDensity), typeof(MagneticFlux)];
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
        Console.WriteLine("MATH-RS706-FIELD-NOMINAL-SHAPES|types=4|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
