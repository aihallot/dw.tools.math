using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Temporal.Tests;

[TestClass]
public sealed class M14ExactElapsedInstantTests
{
    private const string Scale = "uniform-unix-seconds-v1";

    [TestMethod]
    public void SignedElapsedLiteralsAndDefaultAreExact()
    {
        Assert.AreEqual(new ExactRational(-1, 1), new SignedElapsedDuration(new ExactRational(-1, 1)).Seconds);
        var third = new SignedElapsedDuration(new ExactRational(1, 3));
        Assert.AreEqual(new ExactRational(1, 3), third.Seconds);
        Assert.AreEqual(ExactRational.Zero, default(SignedElapsedDuration).Seconds);
        Assert.AreEqual(new SignedElapsedDuration(ExactRational.Zero), default(SignedElapsedDuration));
        Assert.AreEqual(new ExactRational(1, 2), third.Add(new SignedElapsedDuration(new ExactRational(1, 6))).Seconds);
        Assert.AreEqual(new ExactRational(-1, 3), default(SignedElapsedDuration).Subtract(third).Seconds);
        Assert.AreEqual(new ExactRational(1, 3), third.Subtract(default).Seconds);
        Assert.AreEqual(new SignedElapsedDuration(new ExactRational(2, 6)), third);
        Assert.AreEqual(-1, third.CompareTo(new SignedElapsedDuration(new ExactRational(1, 2))));
        Assert.AreEqual(0, third.CompareTo(third));
        Assert.AreEqual(1, third.CompareTo(default));
        Console.WriteLine("MATH-RS800-ELAPSED|D01-D06=PASS|default=true|comparison=true");
    }

    [TestMethod]
    public void UniformScaleInstantsPreserveEpochFractionsAndDifferenceDirection()
    {
        // Exercise the public scale constant through actual construction, then check against the independent literal.
        var origin = new TemporalInstant(TemporalInstant.UniformUnixSecondsScaleId, ExactRational.Zero);
        var before = new TemporalInstant(Scale, new ExactRational(-1, 1));
        var after = origin.Add(new SignedElapsedDuration(new ExactRational(1, 3)));
        Assert.AreEqual(Scale, origin.ScaleId);
        Assert.AreEqual(ExactRational.Zero, origin.EpochSeconds);
        Assert.AreEqual(new ExactRational(-1, 1), before.EpochSeconds);
        Assert.AreEqual(new ExactRational(1, 3), after.EpochSeconds);
        Assert.AreEqual(new ExactRational(-1, 3), origin.DifferenceFrom(after).Seconds);
        Assert.AreEqual(new ExactRational(1, 3), after.DifferenceFrom(origin).Seconds);
        Assert.AreEqual(new ExactRational(-1, 1), before.DifferenceFrom(origin).Seconds);
        Assert.AreEqual(origin, after.Add(new SignedElapsedDuration(new ExactRational(-1, 3))));
        Assert.AreEqual(new TemporalInstant(Scale, new ExactRational(2, 6)), after);
        Assert.AreNotEqual(before, origin);
        Assert.AreEqual(-1, before.CompareTo(origin));
        Assert.AreEqual(0, origin.CompareTo(new TemporalInstant(Scale, ExactRational.Zero)));
        Assert.AreEqual(1, after.CompareTo(origin));
        Console.WriteLine("MATH-RS800-INSTANT|I01-I03=PASS|signedDifference=true|scale=true");
    }

    [TestMethod]
    public void UnsupportedScaleAndNullOperandsRefuseWithoutConstructingAnAlternateScale()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => new TemporalInstant(null!, ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant("", ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant("tai", ExactRational.Zero));
        Assert.ThrowsExactly<ArgumentException>(() => new TemporalInstant("Uniform-Unix-Seconds-v1", ExactRational.Zero));
        var epoch = new TemporalInstant(Scale, ExactRational.Zero);
        Assert.ThrowsExactly<ArgumentNullException>(() => epoch.DifferenceFrom(null!));
        Assert.ThrowsExactly<ArgumentNullException>(() => epoch.CompareTo(null!));
        Console.WriteLine("MATH-RS800-SCALE|I04-I05=unsupported-scale-refused-at-construction|null=true|PASS");
    }

    [TestMethod]
    public void NormalizedValueBudgetAdmitsBoundaryAndRefusesBothOversizedComponents()
    {
        var limit = BigInteger.One << 2048;
        var edge = limit - BigInteger.One;
        var max = new ExactRational(edge, BigInteger.One);
        var min = new ExactRational(-edge, BigInteger.One);
        var tiny = new ExactRational(BigInteger.One, edge);
        Assert.AreEqual(max, new SignedElapsedDuration(max).Seconds);
        Assert.AreEqual(min, new SignedElapsedDuration(min).Seconds);
        Assert.AreEqual(tiny, new SignedElapsedDuration(tiny).Seconds);
        Assert.AreEqual(max, new TemporalInstant(Scale, max).EpochSeconds);
        Assert.AreEqual(tiny, new TemporalInstant(Scale, tiny).EpochSeconds);
        Assert.AreEqual(1, new SignedElapsedDuration(max).CompareTo(new SignedElapsedDuration(tiny)));
        Assert.AreEqual(-1, new TemporalInstant(Scale, tiny).CompareTo(new TemporalInstant(Scale, max)));
        foreach (var oversized in new[]
        {
            new ExactRational(limit, BigInteger.One),
            new ExactRational(-limit, BigInteger.One),
            new ExactRational(BigInteger.One, limit)
        })
        {
            Assert.ThrowsExactly<ArithmeticException>(() => new SignedElapsedDuration(oversized));
            Assert.ThrowsExactly<ArithmeticException>(() => new TemporalInstant(Scale, oversized));
        }
        // Admission is on normalized components; the rational construction cost is outside this contract.
        Assert.AreEqual(ExactRational.One, new SignedElapsedDuration(new ExactRational(limit, limit)).Seconds);
        Console.WriteLine("MATH-RS800-VALUE-LIMIT|L05a-L05c=PASS|normalizedBits=2048");
    }

    [TestMethod]
    public void ArithmeticRefusesOversizedReturnedValuesAndConservativeIntermediates()
    {
        var edge = (BigInteger.One << 2048) - BigInteger.One;
        var max = new SignedElapsedDuration(new ExactRational(edge, BigInteger.One));
        var one = new SignedElapsedDuration(ExactRational.One);
        var minusOne = new SignedElapsedDuration(new ExactRational(-1, 1));
        Assert.AreEqual(max, max.Add(default));
        Assert.ThrowsExactly<ArithmeticException>(() => max.Add(one));
        Assert.ThrowsExactly<ArithmeticException>(() => max.Subtract(minusOne));
        var far = new TemporalInstant(Scale, max.Seconds);
        Assert.ThrowsExactly<ArithmeticException>(() => far.Add(one));
        Assert.ThrowsExactly<ArithmeticException>(() => far.DifferenceFrom(new TemporalInstant(Scale, minusOne.Seconds)));

        var left = new SignedElapsedDuration(new ExactRational(edge, edge - 2));
        var right = new SignedElapsedDuration(new ExactRational(edge, edge - 4));
        Assert.ThrowsExactly<ArithmeticException>(() => left.Add(right));
        // Preserve the existing conservative preflight even when an unbounded calculation would cancel.
        Assert.ThrowsExactly<ArithmeticException>(() => left.Subtract(left));
        Assert.ThrowsExactly<ArithmeticException>(() => new TemporalInstant(Scale, left.Seconds).Add(right));
        Assert.ThrowsExactly<ArithmeticException>(() => new TemporalInstant(Scale, left.Seconds)
            .DifferenceFrom(new TemporalInstant(Scale, left.Seconds)));
        Console.WriteLine("MATH-RS800-OPERATION-LIMIT|L06a-L06b=PASS|intermediateBits=4096|noCancellationBypass=true");
    }
}
