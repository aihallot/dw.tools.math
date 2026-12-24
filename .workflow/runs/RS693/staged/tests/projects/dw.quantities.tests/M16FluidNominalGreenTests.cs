using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16FluidNominalGreenTests
{
    [TestMethod]
    public void FiveNominalTypesPreserveExactMagnitudeDimensionAndBridges()
    {
        var value = new ExactRational(7, 3);
        var q0 = new Quantity(value, new DimensionVector(2, 0, 0, 0, 0, 0, 0, 0));
        Assert.AreEqual(new Area(value), Area.FromQuantity(q0, "area", "literal"));
        Assert.AreEqual(q0, new Area(value).ToQuantity());
        var q1 = new Quantity(value, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0));
        Assert.AreEqual(new Volume(value), Volume.FromQuantity(q1, "volume", "literal"));
        Assert.AreEqual(q1, new Volume(value).ToQuantity());
        var q2 = new Quantity(value, new DimensionVector(-1, 1, -2, 0, 0, 0, 0, 0));
        Assert.AreEqual(new Pressure(value), Pressure.FromQuantity(q2, "pressure", "literal"));
        Assert.AreEqual(q2, new Pressure(value).ToQuantity());
        var q3 = new Quantity(value, new DimensionVector(-3, 1, 0, 0, 0, 0, 0, 0));
        Assert.AreEqual(new MassDensity(value), MassDensity.FromQuantity(q3, "mass-density", "literal"));
        Assert.AreEqual(q3, new MassDensity(value).ToQuantity());
        var q4 = new Quantity(value, new DimensionVector(3, 0, -1, 0, 0, 0, 0, 0));
        Assert.AreEqual(new VolumetricFlowRate(value), VolumetricFlowRate.FromQuantity(q4, "volumetric-flow-rate", "literal"));
        Assert.AreEqual(q4, new VolumetricFlowRate(value).ToQuantity());
        Console.WriteLine("MATH-RS693-FLUID-NOMINAL|types=5|exactRoundTrips=5|PASS");
    }

    [TestMethod]
    public void AllFiveMagnitudeRepresentationsRefuseNegativeValuesAndRetainTypedZero()
    {
        var negative = new ExactRational(-1, 2);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Area(negative));
        Assert.AreEqual(new Area(ExactRational.Zero), default(Area));
        Assert.AreEqual(ExactRational.Zero, default(Area).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Volume(negative));
        Assert.AreEqual(new Volume(ExactRational.Zero), default(Volume));
        Assert.AreEqual(ExactRational.Zero, default(Volume).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Pressure(negative));
        Assert.AreEqual(new Pressure(ExactRational.Zero), default(Pressure));
        Assert.AreEqual(ExactRational.Zero, default(Pressure).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new MassDensity(negative));
        Assert.AreEqual(new MassDensity(ExactRational.Zero), default(MassDensity));
        Assert.AreEqual(ExactRational.Zero, default(MassDensity).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new VolumetricFlowRate(negative));
        Assert.AreEqual(new VolumetricFlowRate(ExactRational.Zero), default(VolumetricFlowRate));
        Assert.AreEqual(ExactRational.Zero, default(VolumetricFlowRate).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Volume.FromQuantity(
            new Quantity(negative, new DimensionVector(3, 0, 0, 0, 0, 0, 0, 0)), "volume", "literal"));
    }

    [TestMethod]
    public void BridgesRejectWrongDimensionsContrastKindsAndProvenance()
    {
        var area = new Area(ExactRational.One).ToQuantity();
        var pressure = new Pressure(ExactRational.One).ToQuantity();
        var flow = new VolumetricFlowRate(ExactRational.One).ToQuantity();
        var density = new MassDensity(ExactRational.One).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => Volume.FromQuantity(area, "volume", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Pressure.FromQuantity(pressure, "shear-stress", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => VolumetricFlowRate.FromQuantity(flow, "mass-flow-rate", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => VolumetricFlowRate.FromQuantity(
            new Quantity(ExactRational.One, new DimensionVector(0, 1, -1, 0, 0, 0, 0, 0)), "volumetric-flow-rate", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => MassDensity.FromQuantity(density, "Mass-density", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Area.FromQuantity(area, "area", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => Area.FromQuantity(area, null!, "literal"));
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(Area), typeof(Volume), typeof(Pressure), typeof(MassDensity), typeof(VolumetricFlowRate)];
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
        Console.WriteLine("MATH-RS693-FLUID-NOMINAL-SHAPES|types=5|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
