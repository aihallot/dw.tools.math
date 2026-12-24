using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M14TemporalPhysicalDurationTests
{
    [TestMethod]
    public void T09NegativeOneSecondRefusedAndOneThirdSecondPreservedExactly()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new Duration(new ExactRational(-1, 1)));
        var third = new ExactRational(1, 3);
        var dynamicValue = new Quantity(third, DimensionVector.TimeDimension);
        var duration = Duration.FromQuantity(dynamicValue, "duration", "RS788 T09 literal");
        Assert.AreEqual(third, duration.BaseValue);
        Assert.AreEqual(dynamicValue, duration.ToQuantity());
        Assert.AreEqual(new Duration(third), duration);
        Assert.AreEqual(ExactRational.Zero, default(Duration).BaseValue);
        Assert.AreEqual(new Quantity(ExactRational.Zero, DimensionVector.TimeDimension), default(Duration).ToQuantity());
        Console.WriteLine("MATH-RS788-T09|negativeOne=refused|oneThird=exact|default=typed-zero|PASS");
    }
}
