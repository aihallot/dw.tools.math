using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17RegressionLinearPolynomialGreenTests
{
    private const double Threshold = 1e-12;
    private static void Fit(RegressionFitResult64 actual, int count, double[] expected, double sse)
    {
        Assert.AreEqual(count, actual.ObservationCount);
        Assert.AreEqual(expected.Length, actual.Coefficients.Length);
        for (int i = 0; i < expected.Length; i++) Assert.AreEqual(expected[i], actual.Coefficients[i], 1e-10);
        Assert.AreEqual(sse, actual.ResidualSumOfSquares, 1e-10);
        Assert.AreEqual(Threshold, actual.RelativeRankThreshold);
        Assert.IsTrue(double.IsFinite(actual.ObservedQrThreshold) && actual.ObservedQrThreshold > 0d);
    }

    [TestMethod] public void OrthogonalMultipleReference()
    {
        var result = RegressionStatistics64.FitMultiple(new double[,] {{-1,-1},{-1,1},{1,-1},{1,1}},
            [1,-3,7,3], true, Threshold);
        Fit(result, 4, [2,3,-2], 0);
        Assert.AreEqual(Threshold, result.ObservedQrThreshold);
    }

    [TestMethod] public void ExactQuadraticReference()
    {
        var result = RegressionStatistics64.FitPolynomial([-2,-1,0,1,2], [9,2,1,6,17], 2, Threshold);
        Fit(result, 5, [1,2,3], 0);
        Assert.AreEqual(4 * Threshold, result.ObservedQrThreshold);
    }

    [TestMethod] public void NoisyReferenceSseMeasuredOnOriginalDesign()
    {
        var a = RegressionStatistics64.FitMultiple(new double[,] {{-1},{0},{1}}, [1,3,7], true, Threshold);
        var b = RegressionStatistics64.FitPolynomial([-1,0,1], [1,3,7], 1, Threshold);
        Fit(a, 3, [11d/3d,3], 2d/3d);
        Fit(b, 3, [11d/3d,3], 2d/3d);
    }

    [TestMethod] public void NoInterceptAndIndependentImmutableCoefficients()
    {
        double[,] design = {{1,0},{0,1},{1,1}};
        double[] response = [3,-2,1];
        var result = RegressionStatistics64.FitMultiple(design, response, false, Threshold);
        design[0,0] = 99; response[0] = 99;
        Fit(result, 3, [3,-2], 0);
        var changed = result.Coefficients.SetItem(0, 7);
        Assert.AreEqual(3d, result.Coefficients[0], 1e-10);
        Assert.AreEqual(7d, changed[0]);
    }

    [TestMethod] public void CubicAndMaximumSquareDesign()
    {
        // y = 2 - x + 3x^2 + x^3.
        Fit(RegressionStatistics64.FitPolynomial([-2,-1,0,1,2], [8,5,2,5,20], 3, Threshold),
            5, [2,-1,3,1], 0);
        var identity = new double[16,16];
        var response = Enumerable.Range(1,16).Select(i => (double)i).ToArray();
        for (int i = 0; i < 16; i++) identity[i,i] = 1d;
        Fit(RegressionStatistics64.FitMultiple(identity, response, false, Threshold), 16, response, 0);
    }

    [TestMethod] public void DuplicatePredictorsAndRepeatedPolynomialPredictorsRefuse()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitMultiple(
            new double[,] {{-1,-1},{0,0},{1,1},{2,2}}, [1,2,3,4], true, Threshold));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitPolynomial([2,2,2], [1,2,3], 2, Threshold));
    }

    [TestMethod] public void CallerRankThresholdCanRefuseNearDependentColumns()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitMultiple(
            new double[,] {{1,1},{1,1.000000000001},{1,1.000000000002}}, [1,2,3], false, 1e-6));
    }

    [TestMethod] public void NullAndInvalidShapeRefuse()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => RegressionStatistics64.FitMultiple(null!, [1,2], true, Threshold));
        Assert.ThrowsExactly<ArgumentNullException>(() => RegressionStatistics64.FitPolynomial([1,2], null!, 1, Threshold));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitMultiple(new double[1,1], [1], false, Threshold));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitMultiple(new double[17,1], new double[17], false, Threshold));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitMultiple(new double[2,0], [1,2], false, Threshold));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitMultiple(new double[16,16], new double[16], true, Threshold));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitMultiple(new double[2,2], [1,2], true, Threshold));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitPolynomial([1,2], [1], 1, Threshold));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitPolynomial([1,2], [1,2], 2, Threshold));
    }

    [TestMethod] public void NonfiniteDegreeAndThresholdRefuseBeforeFit()
    {
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitMultiple(new double[,] {{1},{double.NaN}}, [1,2], false, Threshold));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitPolynomial([1,double.PositiveInfinity], [1,2], 1, Threshold));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitPolynomial([1,2], [1,double.NegativeInfinity], 1, Threshold));
        foreach (int degree in new[]{0,4})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitPolynomial([1,2], [1,2], degree, Threshold));
        foreach (double threshold in new[]{0d,-1d,1e-5,double.NaN,double.PositiveInfinity})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitPolynomial([1,2], [1,2], 1, threshold));
    }

    [TestMethod] public void NonfiniteBasisProjectionAndResidualRefuse()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitPolynomial([1,2,double.MaxValue], [1,2,3], 2, Threshold));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitPolynomial([-1,1], [double.MaxValue,double.MaxValue], 1, Threshold));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitPolynomial([-1,0,1], [1e155,-1e155,1e155], 1, Threshold));
    }
}
