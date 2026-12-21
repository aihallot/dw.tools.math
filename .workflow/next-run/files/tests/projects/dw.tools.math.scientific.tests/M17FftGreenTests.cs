using System.Numerics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Scientific.Tests;

[TestClass]
public sealed class M17FftGreenTests
{
    private static void Near(Complex expected, Complex actual)
    {
        Assert.AreEqual(expected.Real, actual.Real, 1e-10);
        Assert.AreEqual(expected.Imaginary, actual.Imaginary, 1e-10);
    }

    [TestMethod]
    public void ShiftedImpulseHasIndependentUnshiftedForwardBins()
    {
        var result = FiniteRadix2Fft64.Transform([Complex.Zero, Complex.One, Complex.Zero, Complex.Zero]);
        Assert.IsTrue(result.Succeeded);
        Complex[] expected = [Complex.One, -Complex.ImaginaryOne, -Complex.One, Complex.ImaginaryOne];
        for (int i = 0; i < expected.Length; i++) Near(expected[i], result.Bins![i]);
        Assert.IsFalse(result.Inverse);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }

    [TestMethod]
    public void IndependentInverseBinsHavePositiveExponentAndOneNormalization()
    {
        var result = FiniteRadix2Fft64.Transform([Complex.Zero, new Complex(4, 0), Complex.Zero, Complex.Zero], inverse: true);
        Assert.IsTrue(result.Succeeded);
        Complex[] expected = [Complex.One, Complex.ImaginaryOne, -Complex.One, -Complex.ImaginaryOne];
        for (int i = 0; i < expected.Length; i++) Near(expected[i], result.Bins![i]);
        Assert.IsTrue(result.Inverse);
    }

    [TestMethod]
    public void ComplexToneSelectsPositiveFrequency()
    {
        var result = FiniteRadix2Fft64.Transform([Complex.One, Complex.ImaginaryOne, -Complex.One, -Complex.ImaginaryOne]);
        Assert.IsTrue(result.Succeeded);
        Complex[] expected = [Complex.Zero, new Complex(4, 0), Complex.Zero, Complex.Zero];
        for (int i = 0; i < expected.Length; i++) Near(expected[i], result.Bins![i]);
    }

    [TestMethod]
    public void EveryAdmittedLengthMatchesDirectAndExactButterflyReference()
    {
        int[] lengths = [1, 2, 4, 8, 16, 32];
        int[] work = [0, 1, 4, 12, 32, 80];
        for (int k = 0; k < lengths.Length; k++)
        {
            var samples = Enumerable.Range(0, lengths[k]).Select(i => new Complex((i % 5 - 2) / 4d, (i % 7 - 3) / 8d)).ToArray();
            var original = samples.ToArray();
            foreach (bool inverse in new[] { false, true })
            {
                var direct = FiniteSignal64.DirectDft(samples, inverse);
                var actual = FiniteRadix2Fft64.Transform(samples, inverse, work[k]);
                Assert.IsTrue(direct.Succeeded);
                Assert.IsTrue(actual.Succeeded);
                Assert.AreEqual(lengths[k], actual.Bins!.Length);
                Assert.AreEqual(work[k], actual.ButterfliesPerformed);
                Assert.AreEqual(inverse, actual.Inverse);
                for (int i = 0; i < lengths[k]; i++) Near(direct.Bins![i], actual.Bins![i]);
                Assert.AreNotSame(samples, actual.Bins);
                CollectionAssert.AreEqual(original, samples);
            }
            if (work[k] > 0) Refusal(FiniteRadix2Fft64.Transform(samples, butterflyBudget: work[k] - 1), FiniteFftStatus64.BudgetExceeded);
        }
    }

    [TestMethod]
    public void LengthRefusalsNeverPadOrFallback()
    {
        Refusal(FiniteRadix2Fft64.Transform(null), FiniteFftStatus64.InvalidLength);
        foreach (int n in new[] { 0, 3, 5, 6, 31, 33, 64 })
            Refusal(FiniteRadix2Fft64.Transform(new Complex[n]), FiniteFftStatus64.InvalidLength);
        Assert.IsTrue(FiniteSignal64.DirectDft(new Complex[3]).Succeeded);
    }

    [TestMethod]
    public void InputAndBudgetRefusalsAreNonpartial()
    {
        foreach (var value in new[] { new Complex(double.NaN, 0), new Complex(0, double.PositiveInfinity) })
            Refusal(FiniteRadix2Fft64.Transform([value]), FiniteFftStatus64.InvalidInput);
        foreach (var value in new[] { new Complex(1000001, 0), new Complex(0, -1000001) })
            Refusal(FiniteRadix2Fft64.Transform([value]), FiniteFftStatus64.OutsideQualifiedRange);
        Refusal(FiniteRadix2Fft64.Transform([Complex.One], butterflyBudget: -1), FiniteFftStatus64.InvalidBudget);
        var singleton = FiniteRadix2Fft64.Transform([new Complex(-1000000, 1000000)], butterflyBudget: 0);
        Assert.IsTrue(singleton.Succeeded);
        Assert.AreEqual(new Complex(-1000000, 1000000), singleton.Bins![0]);
        Assert.AreEqual(0, singleton.ButterfliesPerformed);
    }

    [TestMethod]
    public void PreCancellationPrecedesLengthAndBudgetValidation()
    {
        Refusal(FiniteRadix2Fft64.Transform(null, butterflyBudget: -1, cancellationToken: new CancellationToken(true)), FiniteFftStatus64.Cancelled);
    }

    [TestMethod]
    public void ForwardOutputMayExceedInverseAdmission()
    {
        var result = FiniteRadix2Fft64.Transform(Enumerable.Repeat(new Complex(1000000, 0), 32).ToArray());
        Assert.IsTrue(result.Succeeded);
        Assert.AreEqual(new Complex(32000000, 0), result.Bins![0]);
        Refusal(FiniteRadix2Fft64.Transform(result.Bins, inverse: true), FiniteFftStatus64.OutsideQualifiedRange);
    }

    private static void Refusal(FiniteFftOutcome64 result, FiniteFftStatus64 expected)
    {
        Assert.AreEqual(expected, result.Status);
        Assert.IsFalse(result.Succeeded);
        Assert.IsNull(result.Bins);
        Assert.AreEqual(0, result.ButterfliesPerformed);
        Assert.IsFalse(result.ErrorBoundGuaranteed);
    }
}
