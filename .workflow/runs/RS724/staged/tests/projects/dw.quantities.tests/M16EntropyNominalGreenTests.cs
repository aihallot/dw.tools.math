using System.Reflection;
using System.Runtime.CompilerServices;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16EntropyNominalGreenTests
{
    [TestMethod]
    public void SignedEntropyChangeHasExactJoulePerKelvinDimensionAndTypedZero()
    {
        var negative = new ExactRational(-7, 3);
        var expected = new Quantity(negative, new DimensionVector(2, 1, -2, 0, -1, 0, 0, 0));
        Assert.AreEqual(expected, new EntropyChange(negative).ToQuantity());
        Assert.AreEqual(new EntropyChange(negative), EntropyChange.FromQuantity(expected, "entropy-change", "literal"));
        Assert.AreEqual(new EntropyChange(ExactRational.Zero), default(EntropyChange));
        Assert.AreEqual(ExactRational.Zero, default(EntropyChange).BaseValue);
        Assert.AreEqual(new ExactRational(7, 3), new EntropyChange(new ExactRational(7, 3)).BaseValue);
    }

    [TestMethod]
    public void EqualDimensionsDoNotConflateEntropyAndHeatCapacity()
    {
        var value = new ExactRational(7, 3);
        var entropy = new EntropyChange(value);
        var capacity = new HeatCapacity(value);
        Assert.AreEqual(capacity.ToQuantity(), entropy.ToQuantity());
        Assert.ThrowsExactly<ArgumentException>(() => EntropyChange.FromQuantity(capacity.ToQuantity(), "heat-capacity", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => HeatCapacity.FromQuantity(entropy.ToQuantity(), "entropy-change", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => EntropyChange.FromQuantity(new HeatTransfer(value).ToQuantity(), "entropy-change", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => EntropyChange.FromQuantity(entropy.ToQuantity(), "Entropy-change", "literal"));
        Assert.ThrowsExactly<ArgumentException>(() => EntropyChange.FromQuantity(entropy.ToQuantity(), "entropy-change", " "));
    }

    [TestMethod]
    public void CompiledRecordIsReadOnlyAndHasNoImplicitCoercionOrLawOperators()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var type = typeof(EntropyChange);
        Assert.IsTrue(type.IsPublic && type.IsValueType && type.IsSealed);
        Assert.IsTrue(type.IsDefined(typeof(IsReadOnlyAttribute), inherit: false));
        Assert.AreEqual(1, type.GetConstructors(flags).Length);
        Assert.IsNotNull(type.GetConstructor([typeof(ExactRational)]));
        Assert.AreEqual(1, type.GetProperties(flags).Length);
        var property = type.GetProperty("BaseValue", flags);
        Assert.IsNotNull(property);
        Assert.AreEqual(typeof(ExactRational), property.PropertyType);
        Assert.IsNull(property.SetMethod);
        var methods = type.GetMethods(flags);
        Assert.AreEqual(9, methods.Length);
        Assert.IsFalse(methods.Any(m => m.Name is "op_Implicit" or "op_Explicit" or "op_Addition" or "op_Subtraction"));
    }
}
