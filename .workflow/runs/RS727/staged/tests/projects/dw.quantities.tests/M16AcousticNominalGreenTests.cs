using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16AcousticNominalGreenTests
{
    [TestMethod]
    public void LiteralDimensionsAndBridgesKeepAcousticKindsDistinct()
    {
        var value = new ExactRational(7, 3);
        var expectedPower = new Quantity(value, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0));
        var expectedIntensity = new Quantity(value, new DimensionVector(0, 1, -3, 0, 0, 0, 0, 0));
        var power = new AcousticPower(value);
        var intensity = new AcousticIntensity(value);
        Assert.AreEqual(expectedPower, power.ToQuantity());
        Assert.AreEqual(expectedIntensity, intensity.ToQuantity());
        Assert.AreEqual(power, AcousticPower.FromQuantity(expectedPower, "acoustic-power", "literal"));
        Assert.AreEqual(intensity, AcousticIntensity.FromQuantity(expectedIntensity, "acoustic-intensity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticPower.FromQuantity(expectedPower, "electrical-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticPower.FromQuantity(expectedPower, "dissipated-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => ElectricalPower.FromQuantity(expectedPower, "acoustic-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => DissipatedPower.FromQuantity(expectedPower, "acoustic-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticIntensity.FromQuantity(expectedPower, "acoustic-intensity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticPower.FromQuantity(expectedIntensity, "acoustic-power", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticIntensity.FromQuantity(expectedIntensity, "sound-intensity-level", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => AcousticPower.FromQuantity(expectedPower, "acoustic-power", " "));
    }

    [TestMethod]
    public void NonnegativeRepresentationsPreserveTypedZeroAndRejectNegativeMagnitudes()
    {
        var negative = new ExactRational(-7, 3);
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AcousticPower(negative));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new AcousticIntensity(negative));
        Assert.AreEqual(new AcousticPower(ExactRational.Zero), default(AcousticPower));
        Assert.AreEqual(new AcousticIntensity(ExactRational.Zero), default(AcousticIntensity));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AcousticPower.FromQuantity(
            new Quantity(negative, new DimensionVector(2, 1, -3, 0, 0, 0, 0, 0)), "acoustic-power", "literal"));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => AcousticIntensity.FromQuantity(
            new Quantity(negative, new DimensionVector(0, 1, -3, 0, 0, 0, 0, 0)), "acoustic-intensity", "literal"));
    }

    [TestMethod]
    public void CompiledRecordsAreReadOnlyWithoutImplicitCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        foreach (var type in new[] { typeof(AcousticPower), typeof(AcousticIntensity) })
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
