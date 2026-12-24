using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16KinematicsNominalGreenTests
{
    [TestMethod]
    public void SixNominalTypesPreserveExactMagnitudeDimensionAndExplicitBridges()
    {
        var positive = new ExactRational(7, 3);
        var negative = new ExactRational(-7, 3);
        var length = new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0);
        var time = new DimensionVector(0, 0, 1, 0, 0, 0, 0, 0);
        var velocity = new DimensionVector(1, 0, -1, 0, 0, 0, 0, 0);
        var acceleration = new DimensionVector(1, 0, -2, 0, 0, 0, 0, 0);
        Assert.AreEqual(new Distance(positive), Distance.FromQuantity(new Quantity(positive, length), "distance", "literal control"));
        Assert.AreEqual(new Quantity(positive, length), new Distance(positive).ToQuantity());
        Assert.AreEqual(new Displacement(negative), Displacement.FromQuantity(new Quantity(negative, length), "displacement", "literal control"));
        Assert.AreEqual(new Quantity(negative, length), new Displacement(negative).ToQuantity());
        Assert.AreEqual(new Duration(positive), Duration.FromQuantity(new Quantity(positive, time), "duration", "literal control"));
        Assert.AreEqual(new Quantity(positive, time), new Duration(positive).ToQuantity());
        Assert.AreEqual(new Speed(positive), Speed.FromQuantity(new Quantity(positive, velocity), "speed", "literal control"));
        Assert.AreEqual(new Quantity(positive, velocity), new Speed(positive).ToQuantity());
        Assert.AreEqual(new Velocity(negative), Velocity.FromQuantity(new Quantity(negative, velocity), "velocity", "literal control"));
        Assert.AreEqual(new Quantity(negative, velocity), new Velocity(negative).ToQuantity());
        Assert.AreEqual(new Acceleration(negative), Acceleration.FromQuantity(new Quantity(negative, acceleration), "acceleration", "literal control"));
        Assert.AreEqual(new Quantity(negative, acceleration), new Acceleration(negative).ToQuantity());
        Console.WriteLine("MATH-RS691-NOMINAL|types=6|exactRoundTrips=6|PASS");
    }

    [TestMethod]
    public void NonnegativeMagnitudesRefuseNegativeValuesAndSignedComponentsRetainSign()
    {
        var negative = new ExactRational(-1, 2);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Distance(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Duration(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Speed(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Distance.FromQuantity(
            new Quantity(negative, DimensionVector.LengthDimension), "distance", "literal"));
        Assert.AreEqual(negative, new Displacement(negative).BaseValue);
        Assert.AreEqual(negative, new Velocity(negative).BaseValue);
        Assert.AreEqual(negative, new Acceleration(negative).BaseValue);
    }

    [TestMethod]
    public void DefaultsAreTypedZerosNotImplicitPhysicalModelAdmission()
    {
        Assert.AreEqual(new Distance(ExactRational.Zero), default(Distance));
        Assert.AreEqual(ExactRational.Zero, default(Distance).BaseValue);
        Assert.AreEqual(new Displacement(ExactRational.Zero), default(Displacement));
        Assert.AreEqual(ExactRational.Zero, default(Displacement).BaseValue);
        Assert.AreEqual(new Duration(ExactRational.Zero), default(Duration));
        Assert.AreEqual(ExactRational.Zero, default(Duration).BaseValue);
        Assert.AreEqual(new Speed(ExactRational.Zero), default(Speed));
        Assert.AreEqual(ExactRational.Zero, default(Speed).BaseValue);
        Assert.AreEqual(new Velocity(ExactRational.Zero), default(Velocity));
        Assert.AreEqual(ExactRational.Zero, default(Velocity).BaseValue);
        Assert.AreEqual(new Acceleration(ExactRational.Zero), default(Acceleration));
        Assert.AreEqual(ExactRational.Zero, default(Acceleration).BaseValue);
        Assert.AreEqual(new Quantity(ExactRational.Zero, DimensionVector.LengthDimension), default(Distance).ToQuantity());
        Assert.AreEqual(new Quantity(ExactRational.Zero, DimensionVector.TimeDimension), default(Duration).ToQuantity());
    }

    [TestMethod]
    public void EqualDimensionsDoNotPermitImplicitOrCrossKindAdmission()
    {
        var length = new Distance(ExactRational.One).ToQuantity();
        var speed = new Speed(new ExactRational(2, 1)).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => Displacement.FromQuantity(length, "distance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Distance.FromQuantity(length, "displacement", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Velocity.FromQuantity(speed, "speed", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Speed.FromQuantity(speed, "velocity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Speed.FromQuantity(speed, "Speed", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Duration.FromQuantity(length, "duration", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Distance.FromQuantity(length, "distance", " "));
        Assert.ThrowsExactly<ArgumentNullException>(() => Distance.FromQuantity(length, null!, "literal"));
        Console.WriteLine("MATH-RS691-NOMINAL-REFUSALS|equalDimensionKindsDistinct=true|dimensionKindProvenance=true|PASS");
    }

    [TestMethod]
    public void CompiledNominalShapesAreReadOnlyAndHaveNoCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        Type[] types = [typeof(Distance), typeof(Displacement), typeof(Duration), typeof(Speed), typeof(Velocity), typeof(Acceleration)];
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
        Console.WriteLine("MATH-RS691-NOMINAL-SHAPES|types=6|readonly=true|noImplicitConversions=true|noLawOperators=true|PASS");
    }
}
