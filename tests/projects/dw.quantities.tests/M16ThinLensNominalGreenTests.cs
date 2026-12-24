using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16ThinLensNominalGreenTests
{
    [TestMethod]
    public void LiteralDimensionsAndBridgesKeepFourLensKindsDistinct()
    {
        var value = new ExactRational(7, 3);
        var expectedLength = new Quantity(value, new DimensionVector(1, 0, 0, 0, 0, 0, 0, 0));
        var expectedScalar = new Quantity(value, new DimensionVector(0, 0, 0, 0, 0, 0, 0, 0));
        var focal = new FocalLength(value);
        var obj = new ObjectDistance(value);
        var image = new ImageDistance(value);
        var magnification = new TransverseMagnification(value);
        Assert.AreEqual(expectedLength, focal.ToQuantity());
        Assert.AreEqual(expectedLength, obj.ToQuantity());
        Assert.AreEqual(expectedLength, image.ToQuantity());
        Assert.AreEqual(expectedScalar, magnification.ToQuantity());
        Assert.AreEqual(focal, FocalLength.FromQuantity(expectedLength, "focal-length", "literal"));
        Assert.AreEqual(obj, ObjectDistance.FromQuantity(expectedLength, "object-distance", "literal"));
        Assert.AreEqual(image, ImageDistance.FromQuantity(expectedLength, "image-distance", "literal"));
        Assert.AreEqual(magnification, TransverseMagnification.FromQuantity(expectedScalar, "transverse-magnification", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => FocalLength.FromQuantity(expectedLength, "image-distance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ObjectDistance.FromQuantity(expectedLength, "focal-length", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ImageDistance.FromQuantity(expectedLength, "object-distance", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => Wavelength.FromQuantity(expectedLength, "focal-length", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => TransverseMagnification.FromQuantity(expectedScalar, "refractive-index", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => RefractiveIndex.FromQuantity(expectedScalar, "transverse-magnification", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => FocalLength.FromQuantity(expectedScalar, "focal-length", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ImageDistance.FromQuantity(expectedLength, "image-distance", " "));
    }

    [TestMethod]
    public void RepresentationsPreserveSignedOrientationAndTypedZero()
    {
        var negative = new ExactRational(-7, 3);
        Assert.AreEqual(negative, new FocalLength(negative).BaseValue);
        Assert.AreEqual(negative, new ImageDistance(negative).BaseValue);
        Assert.AreEqual(negative, new TransverseMagnification(negative).BaseValue);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new ObjectDistance(negative));
        Assert.AreEqual(new FocalLength(ExactRational.Zero), default(FocalLength));
        Assert.AreEqual(new ObjectDistance(ExactRational.Zero), default(ObjectDistance));
        Assert.AreEqual(new ImageDistance(ExactRational.Zero), default(ImageDistance));
        Assert.AreEqual(new TransverseMagnification(ExactRational.Zero), default(TransverseMagnification));
    }

    [TestMethod]
    public void CompiledRecordsAreReadOnlyWithoutImplicitCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var type in new[] { typeof(FocalLength), typeof(ObjectDistance), typeof(ImageDistance), typeof(TransverseMagnification) })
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
