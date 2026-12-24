using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16WaveNominalGreenTests
{
    [TestMethod]
    public void LiteralDimensionsAndExplicitBridgesKeepPhysicalRolesDistinct()
    {
        var value = new ExactRational(3, 2);
        var expectedLength = new Quantity(value, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0));
        var expectedIndex = new Quantity(value, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 0));
        var wavelength = new Wavelength(value);
        var index = new RefractiveIndex(value);
        Assert.AreEqual(expectedLength, wavelength.ToQuantity());
        Assert.AreEqual(expectedIndex, index.ToQuantity());
        Assert.AreEqual(wavelength, Wavelength.FromQuantity(expectedLength, "wavelength", "literal"));
        Assert.AreEqual(index, RefractiveIndex.FromQuantity(expectedIndex, "refractive-index", "literal"));
        Assert.AreEqual(new Distance(value).ToQuantity(), wavelength.ToQuantity());
        Assert.AreEqual(new DimensionlessScalar(value).ToQuantity(), index.ToQuantity());
        Assert.ThrowsExactly<ArgumentException>(() => Wavelength.FromQuantity(expectedLength, "distance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Distance.FromQuantity(expectedLength, "wavelength", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => RefractiveIndex.FromQuantity(expectedIndex, "scalar", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => DimensionlessScalar.FromQuantity(expectedIndex, "refractive-index", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => RefractiveIndex.FromQuantity(expectedLength, "refractive-index", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Wavelength.FromQuantity(expectedLength, "wavelength", " "));
    }

    [TestMethod]
    public void NonnegativeRepresentationsPreserveTypedZeroAndSubunityIndex()
    {
        Assert.AreEqual(new Wavelength(ExactRational.Zero), default(Wavelength));
        Assert.AreEqual(new RefractiveIndex(ExactRational.Zero), default(RefractiveIndex));
        var subunity = new ExactRational(3, 4);
        Assert.AreEqual(subunity, new RefractiveIndex(subunity).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Wavelength(new ExactRational(-1, 1)));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new RefractiveIndex(new ExactRational(-1, 1)));
    }

    [TestMethod]
    public void CompiledRecordsAreReadOnlyWithoutImplicitCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var type in new[] { typeof(Wavelength), typeof(RefractiveIndex) })
        {
            Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed, type.Name);
            Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false), type.Name);
            Assert.AreEqual(1, type.GetConstructors(flags).Length, type.Name);
            Assert.IsNotNull(type.GetConstructor([typeof(ExactRational)]), type.Name);
            Assert.AreEqual(1, type.GetProperties(flags).Length, type.Name);
            var property = type.GetProperty("BaseValue", flags);
            Assert.IsNotNull(property, type.Name);
            Assert.AreEqual(typeof(ExactRational), property.PropertyType, type.Name);
            Assert.IsNull(property.SetMethod, type.Name);
            var methods = type.GetMethods(flags);
            Assert.AreEqual(9, methods.Length, type.Name);
            Assert.IsFalse(methods.Any(m => m.Name is "op_Implicit" or "op_Explicit" or "op_Addition" or "op_Subtraction"), type.Name);
        }
    }
}
