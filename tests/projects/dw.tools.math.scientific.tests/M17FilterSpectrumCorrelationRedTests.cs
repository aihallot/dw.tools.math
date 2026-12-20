using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17FilterSpectrumCorrelationRedTests
{
    [TestMethod]
    public void CausalFirPrefixDiscardsTailAndSupportsLongerTaps()
    {
        var convolution = FiniteSignal64.LinearConvolution([2d, -1d], [3d, 4d, -2d]);
        Assert.IsTrue(convolution.Succeeded);
        CollectionAssert.AreEqual(new double[] { 6, 5, -8, 2 }, convolution.Samples!);
        CollectionAssert.AreEqual(new double[] { 6, 5 }, convolution.Samples!.Take(2).ToArray());
        var impulse = FiniteSignal64.LinearConvolution([1d, 0d, 0d], [-2d, 3d]);
        Assert.IsTrue(impulse.Succeeded);
        CollectionAssert.AreEqual(new double[] { -2, 3, 0 }, impulse.Samples!.Take(3).ToArray());
    }

    [TestMethod]
    public void RawSpectrumPreservesOddLengthAndSignedComplexTone()
    {
        CheckSpectrum([new Complex(1, 0), new Complex(2, 0), new Complex(3, 0)], [36d, 3d, 3d]);
        CheckSpectrum([Complex.One, -Complex.ImaginaryOne, -Complex.One, Complex.ImaginaryOne], [0d, 0d, 0d, 16d]);
        CheckSpectrum([new Complex(3, -4)], [25d]);
    }

    private static void CheckSpectrum(Complex[] input, double[] expected)
    {
        var observed = FiniteSignal64.DirectDft(input);
        Assert.IsTrue(observed.Succeeded);
        Assert.AreEqual(expected.Length, observed.Bins!.Length);
        for (int k = 0; k < expected.Length; k++)
        {
            var bin = observed.Bins![k];
            double actual = bin.Real * bin.Real + bin.Imaginary * bin.Imaginary;
            Assert.IsTrue(global::System.Math.Abs(expected[k] - actual) <= 1e-10);
        }
    }

    [TestMethod]
    public void RawAutocorrelationSupportsSignedValuesAndZero()
    {
        CheckCorrelation([2d, -1d, 3d], [14d, -5d, 6d]);
        CheckCorrelation([0d, 0d, 0d], [0d, 0d, 0d]);
        CheckCorrelation([-4d], [16d]);
    }

    private static void CheckCorrelation(double[] input, double[] expected)
    {
        var reversed = input.Reverse().ToArray();
        var convolution = FiniteSignal64.LinearConvolution(reversed, input);
        Assert.IsTrue(convolution.Succeeded);
        CollectionAssert.AreEqual(expected, convolution.Samples!.Skip(input.Length - 1).ToArray());
    }

    [TestMethod]
    public void CandidateProductAndProjectionBudgetReferences()
    {
        foreach (var fixture in new[] { (1, 32, 1, 2, 1), (2, 3, 3, 6, 3), (4, 2, 7, 20, 10), (32, 32, 528, 1056, 528) })
        {
            var (n, m, fir, spectrum, correlation) = fixture;
            Assert.AreEqual(fir, Enumerable.Range(1, n).Sum(i => global::System.Math.Min(i, m)));
            Assert.AreEqual(spectrum, n * n + n);
            Assert.AreEqual(correlation, Enumerable.Range(1, n).Sum());
        }
    }
}
