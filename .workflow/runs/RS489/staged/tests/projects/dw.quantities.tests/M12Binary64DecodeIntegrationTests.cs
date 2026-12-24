using System.Numerics;
using dw.quantities;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Quantities.Tests;

[TestClass]
public sealed class M12Binary64DecodeIntegrationTests
{
    [TestMethod]
    public void SignedZerosRemainCanonical()
    {
        foreach (var bits in new[] { 0UL, 1UL << 63 })
        {
            var actual = ExactBinaryNumber.FromDouble(BitConverter.UInt64BitsToDouble(bits));
            Assert.AreEqual(ExactRational.Zero, actual);
            Assert.AreEqual(BigInteger.Zero, actual.Numerator);
            Assert.AreEqual(BigInteger.One, actual.Denominator);
        }
    }

    [TestMethod]
    public void FiniteDyadicsAndBoundariesRemainExact()
    {
        var one = BigInteger.One;
        (ulong Bits, BigInteger Numerator, BigInteger Denominator)[] cases =
        [
            (0x3fe0000000000000UL, 1, 2),
            (0xbfe0000000000000UL, -1, 2),
            (0x3ff199999999999aUL, 2476979795053773L, 2251799813685248L),
            (0xbff199999999999aUL, -2476979795053773L, 2251799813685248L),
            (0x0000000000000001UL, 1, one << 1074),
            (0x8000000000000001UL, -1, one << 1074),
            (0x0000000000000002UL, 1, one << 1073),
            (0x000fffffffffffffUL, (one << 52) - one, one << 1074),
            (0x0010000000000000UL, 1, one << 1022),
            (0x0170000000000000UL, 1, one << 1000),
            (0x7830000000000000UL, one << 900, 1),
            (0x7fefffffffffffffUL, ((one << 53) - one) << 971, 1)
        ];
        foreach (var item in cases)
        {
            var actual = ExactBinaryNumber.FromDouble(BitConverter.UInt64BitsToDouble(item.Bits));
            Assert.AreEqual(item.Numerator, actual.Numerator, item.Bits.ToString("x16"));
            Assert.AreEqual(item.Denominator, actual.Denominator, item.Bits.ToString("x16"));
        }
    }

    [TestMethod]
    public void NonfiniteInputsRemainTypedRefusals()
    {
        foreach (var fraction in new[] { 0UL, 1UL, 1UL << 51 })
        foreach (var sign in new[] { 0UL, 1UL << 63 })
        {
            var value = BitConverter.UInt64BitsToDouble(sign | (0x7ffUL << 52) | fraction);
            var error = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = ExactBinaryNumber.FromDouble(value));
            Assert.AreEqual("value", error.ParamName);
        }
    }
}
