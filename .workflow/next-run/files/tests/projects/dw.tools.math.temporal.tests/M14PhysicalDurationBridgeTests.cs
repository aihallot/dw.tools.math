using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14PhysicalDurationBridgeTests
{
    [TestMethod]
    public void NegativeSignedElapsedCannotBecomePhysicalDuration()
    {
        var negative = new SignedElapsedDuration(new ExactRational(-1, 1));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PhysicalDurationBridge.ToPhysicalDuration(negative));
        var fraction = new SignedElapsedDuration(new ExactRational(-1, 3));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => PhysicalDurationBridge.ToPhysicalDuration(fraction));
        Assert.AreEqual(new ExactRational(-1, 1), negative.Seconds);
        Console.WriteLine("MATH-RS805-PHYSICAL-REFUSAL|D07=PASS|negativeFraction=refused");
    }

    [TestMethod]
    public void PositiveFractionAndTypedZeroRoundTripExactly()
    {
        var third = new ExactRational(1, 3);
        var elapsed = new SignedElapsedDuration(third);
        var physical = PhysicalDurationBridge.ToPhysicalDuration(elapsed);
        Assert.AreEqual(third, physical.BaseValue);
        Assert.AreEqual(new Duration(third), physical);
        Assert.AreEqual(elapsed, PhysicalDurationBridge.FromPhysicalDuration(physical));
        Assert.AreEqual(physical, PhysicalDurationBridge.ToPhysicalDuration(PhysicalDurationBridge.FromPhysicalDuration(physical)));
        Assert.AreEqual(default(Duration), PhysicalDurationBridge.ToPhysicalDuration(default));
        Assert.AreEqual(default(SignedElapsedDuration), PhysicalDurationBridge.FromPhysicalDuration(default));
        Console.WriteLine("MATH-RS805-PHYSICAL-EXACT|fraction=1/3|typedZero=true|roundTrip=true|PASS");
    }

    [TestMethod]
    public void TemporalAdmissionRefusesOversizedPhysicalValuesWithoutChangingPhysicalContract()
    {
        var overflow = BigInteger.One << 2048;
        var wideNumerator = new Duration(new ExactRational(overflow, BigInteger.One));
        var wideDenominator = new Duration(new ExactRational(BigInteger.One, overflow));
        Assert.AreEqual(overflow, wideNumerator.BaseValue.Numerator);
        Assert.AreEqual(overflow, wideDenominator.BaseValue.Denominator);
        Assert.ThrowsExactly<ArithmeticException>(() => PhysicalDurationBridge.FromPhysicalDuration(wideNumerator));
        Assert.ThrowsExactly<ArithmeticException>(() => PhysicalDurationBridge.FromPhysicalDuration(wideDenominator));
        var limit = overflow - BigInteger.One;
        var boundaryNumerator = new Duration(new ExactRational(limit, BigInteger.One));
        var boundaryDenominator = new Duration(new ExactRational(BigInteger.One, limit));
        Assert.AreEqual(boundaryNumerator.BaseValue, PhysicalDurationBridge.FromPhysicalDuration(boundaryNumerator).Seconds);
        Assert.AreEqual(boundaryDenominator.BaseValue, PhysicalDurationBridge.FromPhysicalDuration(boundaryDenominator).Seconds);
        Assert.AreEqual(boundaryNumerator, PhysicalDurationBridge.ToPhysicalDuration(PhysicalDurationBridge.FromPhysicalDuration(boundaryNumerator)));
        Assert.AreEqual(boundaryDenominator, PhysicalDurationBridge.ToPhysicalDuration(PhysicalDurationBridge.FromPhysicalDuration(boundaryDenominator)));
        Console.WriteLine("MATH-RS805-PHYSICAL-BUDGET|normalizedBits=2048|oversizedPhysicalRetained=true|PASS");
    }
}
