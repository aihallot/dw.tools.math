using System.Reflection;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M16HydrogenIonActivityGreenTests
{
    [TestMethod]
    public void ActivityHasExplicitDimensionlessNominalBridge()
    {
        var activity = new HydrogenIonActivity(R(1, 4));
        var quantity = new Quantity(R(1, 4), new DimensionVector(0, 0, 0, 0, 0, 0, 0, 0));
        Assert.AreEqual(quantity, activity.ToQuantity());
        Assert.AreEqual(activity, HydrogenIonActivity.FromQuantity(quantity, "hydrogen-ion-activity", "rs747.synthetic"));
        Assert.AreEqual(new RefractiveIndex(R(1, 4)).ToQuantity(), activity.ToQuantity());
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(quantity, "refractive-index", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(quantity, "dimensionless-scalar", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(quantity, "ph", "fixture"));
        Console.WriteLine("MATH-RS747-ACTIVITY-KIND|dimensionless=true|explicitNominalBridge=true|PASS");
    }

    [TestMethod]
    public void NonnegativeDomainAndBridgeRefusalsAreExplicit()
    {
        Assert.AreEqual(new HydrogenIonActivity(ExactRational.Zero), default(HydrogenIonActivity));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new HydrogenIonActivity(R(-1)));
        var quantity = new HydrogenIonActivity(R(1)).ToQuantity();
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(new AmountConcentration(R(1)).ToQuantity(), "hydrogen-ion-activity", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(quantity, "Hydrogen-Ion-Activity", "fixture"));
        Assert.ThrowsExactly<ArgumentException>(() => HydrogenIonActivity.FromQuantity(quantity, "hydrogen-ion-activity", ""));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => HydrogenIonActivity.FromQuantity(new Quantity(R(-1), quantity.Dimension), "hydrogen-ion-activity", "fixture"));
    }

    [TestMethod]
    public void CompiledActivityPreservesTheNominalRecordShape()
    {
        const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
        var type = typeof(HydrogenIonActivity);
        Assert.IsTrue(type.IsPublic && type.IsValueType && !type.IsGenericType);
        Assert.AreEqual(1, type.GetConstructors(flags).Length);
        Assert.IsNotNull(type.GetConstructor([typeof(ExactRational)]));
        var property = type.GetProperty("BaseValue", flags);
        Assert.IsNotNull(property);
        Assert.AreEqual(typeof(ExactRational), property.PropertyType);
        Assert.IsFalse(property.CanWrite);
        Assert.AreEqual(1, type.GetProperties(flags).Length);
        Assert.AreEqual(9, type.GetMethods(flags).Length);
        Assert.AreEqual(0, type.GetFields(flags).Length);
        Assert.IsFalse(type.GetMethods(flags).Any(m => m.Name is "op_Implicit" or "op_Explicit"));
    }

    private static ExactRational R(int n, int d = 1) => new(n, d);
}
