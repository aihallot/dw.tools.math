using Dw.Tools.Math.Statistics;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Dw.Tools.Math.Statistics.Tests;

[TestClass]
public sealed class M17LogisticRegressionGreenTests
{
    private const double Rank = 1e-12;
    private const double Score = 1e-12;
    private static double[,] Grouped() => new double[,] {{0},{0},{0},{0},{1},{1},{1},{1}};
    private static int[] Outcomes() => [0,0,0,1,0,1,1,1];

    [TestMethod] public void GroupedAnalyticOptimumAndObservedStationarity()
    {
        var result = RegressionStatistics64.FitLogistic(Grouped(), Outcomes(), true, Rank, Score, 64);
        double log3 = global::System.Math.Log(3);
        Assert.AreEqual(8, result.ObservationCount);
        Assert.AreEqual(2, result.Coefficients.Length);
        Assert.AreEqual(-log3, result.Coefficients[0], 1e-8);
        Assert.AreEqual(2 * log3, result.Coefficients[1], 1e-8);
        Assert.AreEqual(2 * global::System.Math.Log(0.25) + 6 * global::System.Math.Log(0.75), result.LogLikelihood, 1e-10);
        Assert.IsTrue(result.ScoreInfinityNorm >= 0d && result.ScoreInfinityNorm <= Score);
        Assert.AreEqual(Rank, result.RelativeRankThreshold);
        Assert.AreEqual(Score, result.ScoreTolerance);
        Assert.IsTrue(result.Iterations > 1 && result.Iterations <= 64);
        double p0 = 1d / (1d + global::System.Math.Exp(-result.Coefficients[0]));
        double p1 = 1d / (1d + global::System.Math.Exp(-result.Coefficients[0] - result.Coefficients[1]));
        Assert.AreEqual(0.25, p0, 1e-10);
        Assert.AreEqual(0.75, p1, 1e-10);
        Assert.AreEqual(0d, 4d - 4d*p0 - 4d*p1, 1e-11);
        Assert.AreEqual(0d, 3d - 4d*p1, 1e-11);
    }

    [TestMethod] public void InterceptFreeGroupedOptimumAndImmutableOutput()
    {
        double[,] design = {{1},{1},{1},{1}};
        int[] response = [0,1,1,1];
        var result = RegressionStatistics64.FitLogistic(design, response, false, Rank, Score, 64);
        Assert.AreEqual(global::System.Math.Log(3), result.Coefficients[0], 1e-8);
        Assert.AreEqual(1, result.Coefficients.Length);
        Assert.IsTrue(result.ScoreInfinityNorm <= Score);
        design[0,0] = 5; response[0] = 1;
        var copy = result.Coefficients.SetItem(0, 0d);
        Assert.AreEqual(0d, copy[0]);
        Assert.AreEqual(global::System.Math.Log(3), result.Coefficients[0], 1e-8);
    }

    [TestMethod] public void BalancedInitialSolutionUsesZeroAcceptedIterations()
    {
        var result = RegressionStatistics64.FitLogistic(new double[,] {{0},{0},{1},{1}}, [0,1,0,1], true, Rank, Score, 1);
        Assert.AreEqual(0, result.Iterations);
        Assert.AreEqual(0d, result.ScoreInfinityNorm);
        CollectionAssert.AreEqual(new[]{0d,0d}, result.Coefficients.ToArray());
        Assert.AreEqual(-4 * global::System.Math.Log(2), result.LogLikelihood, 1e-12);
    }

    [TestMethod] public void IterationBudgetExhaustionReturnsNoModel()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(Grouped(), Outcomes(), true, Rank, Score, 1));
    }

    [TestMethod] public void CompleteAndQuasiSeparationOutsideAdmission()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{-1},{-1},{1},{1}}, [0,0,1,1], true, Rank, Score, 64));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{0},{0},{1},{1}}, [0,1,1,1], true, Rank, Score, 64));
    }

    [TestMethod] public void FullRankMixedButNonspanningAndNonreplicatedRefuse()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{0},{0},{-1},{1}}, [0,1,1,1], true, Rank, Score, 64));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{-2},{-1},{1},{2}}, [0,1,0,1], true, Rank, Score, 64));
    }

    [TestMethod] public void MixedWitnessRankDeficiencyAndNumericalRefusal()
    {
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{1,1},{1,1},{2,2},{2,2}}, [0,1,0,1], false, Rank, Score, 64));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{1,1},{1,1},{1,1.000000000001},{1,1.000000000001}}, [0,1,0,1], false, 1e-6, Score, 64));
        Assert.ThrowsExactly<ArithmeticException>(() => RegressionStatistics64.FitLogistic(new double[,] {{double.MaxValue},{double.MaxValue}}, [0,1], false, Rank, Score, 64));
    }

    [TestMethod] public void InvalidInputAndShapeRefuseBeforeIteration()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => RegressionStatistics64.FitLogistic(null!, [0,1], false, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentNullException>(() => RegressionStatistics64.FitLogistic(Grouped(), null!, true, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitLogistic(Grouped(), [0,1], true, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitLogistic(new double[,] {{1},{1}}, [0,2], false, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitLogistic(new double[,] {{1},{double.NaN}}, [0,1], false, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitLogistic(new double[17,1], new int[17], false, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitLogistic(new double[2,0], [0,1], false, Rank, Score, 64));
        Assert.ThrowsExactly<ArgumentException>(() => RegressionStatistics64.FitLogistic(new double[2,2], [0,1], true, Rank, Score, 64));
    }

    [TestMethod] public void InvalidPoliciesRefuseBeforeIteration()
    {
        foreach (var rank in new[]{0d,1e-5,double.NaN})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitLogistic(Grouped(), Outcomes(), true, rank, Score, 64));
        foreach (var score in new[]{0d,1e-13,1e-5,double.PositiveInfinity})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitLogistic(Grouped(), Outcomes(), true, Rank, score, 64));
        foreach (int budget in new[]{0,65})
            Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => RegressionStatistics64.FitLogistic(Grouped(), Outcomes(), true, Rank, Score, budget));
    }

    [TestMethod] public void MaximumRowsAndConservativeSpanningAdmission()
    {
        var design = new double[16,8];
        var response = new int[16];
        for (int j = 0; j < 8; j++)
        {
            design[2*j,j] = design[2*j+1,j] = 1d;
            response[2*j+1] = 1;
        }
        var result = RegressionStatistics64.FitLogistic(design, response, false, Rank, Score, 64);
        Assert.AreEqual(16, result.ObservationCount);
        Assert.AreEqual(8, result.Coefficients.Length);
        Assert.AreEqual(0, result.Iterations);
        Assert.AreEqual(0d, result.ScoreInfinityNorm);
        Assert.IsTrue(result.Coefficients.All(c => c == 0d));
    }
}
