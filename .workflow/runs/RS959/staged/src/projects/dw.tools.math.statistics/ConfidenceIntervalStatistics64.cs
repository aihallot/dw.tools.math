using System;

namespace Dw.Tools.Math.Statistics;

/// <summary>Two-sided nominal confidence interval for a normal population mean with known variance.</summary>
public sealed record NormalMeanConfidenceInterval64(double SampleMean, double PopulationStandardDeviation, int SampleCount, double ConfidenceLevel, double Lower, double Upper);

/// <summary>Explicit bounded normal mean interval; caller asserts independent normal observations and known variance.</summary>
public static class ConfidenceIntervalStatistics64
{
    public const int MaximumObservations = 4096;
    public static NormalMeanConfidenceInterval64 NormalMeanKnownVariance(double sampleMean, double populationStandardDeviation, int sampleCount, double confidenceLevel, int maxTailSteps, int maxTotalKernelEvaluations)
    {
        if(!double.IsFinite(sampleMean))throw new ArgumentOutOfRangeException(nameof(sampleMean));
        if(!double.IsFinite(populationStandardDeviation)||populationStandardDeviation<=0d)throw new ArgumentOutOfRangeException(nameof(populationStandardDeviation));
        if(sampleCount is <1 or >MaximumObservations)throw new ArgumentOutOfRangeException(nameof(sampleCount));
        if(!double.IsFinite(confidenceLevel)||confidenceLevel<=0d||confidenceLevel>=1d)throw new ArgumentOutOfRangeException(nameof(confidenceLevel));
        double probability=(1d+confidenceLevel)/2d;
        if(probability<=0.5d||probability>=1d)throw new ArithmeticException("Confidence probability projection collapsed.");
        var normal=new NormalDistribution64(0d,1d,maxTailSteps);
        double critical=normal.Quantile(probability,maxTotalKernelEvaluations);
        double se=DescriptiveStatistics64.RequireFinite(populationStandardDeviation/global::System.Math.Sqrt(sampleCount));
        double margin=DescriptiveStatistics64.RequireFinite(critical*se);
        if(se<=0d||margin<=0d)throw new ArithmeticException("Interval margin not representable.");
        double lower=DescriptiveStatistics64.RequireFinite(sampleMean-margin),upper=DescriptiveStatistics64.RequireFinite(sampleMean+margin);
        if(lower>=sampleMean||upper<=sampleMean)throw new ArithmeticException("Interval projection collapsed.");
        return new(sampleMean,populationStandardDeviation,sampleCount,confidenceLevel,lower,upper);
    }
}
